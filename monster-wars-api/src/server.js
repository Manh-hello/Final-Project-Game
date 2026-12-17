import { attachArena } from './arenaSocket.js';
import { config } from './config.js';
import { prisma } from './db.js';
import { createApp } from './app.js';

const app = createApp();
const server = app.listen(config.port, () => {
  console.log(`Monster Wars API chạy tại http://localhost:${config.port}`);
});

const sockets=attachArena(server);
const shutdown = async () => {
  sockets.close();
  server.close();
  await prisma.$disconnect();
  process.exit(0);
};
process.on('SIGINT', shutdown);
process.on('SIGTERM', shutdown);
