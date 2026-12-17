import { WebSocketServer, WebSocket } from 'ws';
import { requireAuth } from './middleware/auth.js';
import { arenaInput, arenaFrame, input } from './routes/zones.js';

export function attachArena(server) {
  const wss = new WebSocketServer({ noServer: true, maxPayload: 1024, perMessageDeflate: false });
  const peers = new Map();
  server.on('upgrade', (req, socket, head) => {
    socket.on('error', () => socket.destroy());
    if (req.url !== '/api/zones/ws') return socket.destroy();
    requireAuth(req, null, err => {
      if (err) return socket.end('HTTP/1.1 401 Unauthorized\r\nConnection: close\r\n\r\n');
      wss.handleUpgrade(req, socket, head, ws => {
        const id = req.user.id;
        let count = 0, reset = Date.now(), seen = reset;
        ws.on('error', () => ws.terminate());
        ws.on('close', () => {
          if (peers.get(id)?.ws === ws) peers.delete(id);
        });
        ws.idle = now => now - seen > 6000;
        ws.on('message', (raw, binary) => {
          if (ws.readyState !== WebSocket.OPEN) return;
          seen = Date.now();
          if (seen-reset >= 1000) { count=0; reset=seen; }
          if (binary || ++count > 80) return ws.close(1008, 'Invalid input rate');
          try {
            const body = input.parse(JSON.parse(raw.toString()));
            const pair = arenaInput({ user:req.user, body });
            if (!pair) return ws.close(1000, 'Left');
            let peer = peers.get(id);
            if (peer?.ws !== ws) {
              peer?.ws.close(4001, 'Replaced');
              peer = {ws, ...pair};
              peers.set(id, peer);
            }
            Object.assign(peer, pair);
            if (body.stamp) ws.send(JSON.stringify({pong:body.stamp}));
          } catch {
            ws.close(4004, 'Invalid session or input');
          }
        });
      });
    });
  });

  // Snapshots are independent of input rate. Never queue stale frames for a slow peer.
  const timer = setInterval(() => {
    const now = Date.now();
    for (const ws of wss.clients) if (ws.idle?.(now)) ws.terminate();
    for (const peer of peers.values()) {
      const {ws,r,p} = peer;
      if (ws.readyState !== WebSocket.OPEN || peer.pending || ws.bufferedAmount > 16384) continue;
      if (p.left) { ws.close(4004, 'Left'); continue; }
      peer.pending = true;
      arenaFrame(r,p,now).then(frame => {
        if (ws.readyState === WebSocket.OPEN) ws.send(JSON.stringify(frame));
      }).catch(() => ws.close(1011,'Snapshot unavailable'))
        .finally(() => {peer.pending=false;});
    }
  },40);
  timer.unref();
  return { close() {
    clearInterval(timer);
    for (const ws of wss.clients) ws.terminate();
    wss.close();
  }};
}
