using System;
using System.IO;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

// One read and one write at a time. Only the latest complete frame is useful to Unity.
internal sealed class ArenaConnection : IDisposable
{
    readonly ClientWebSocket socket = new ClientWebSocket();
    readonly CancellationTokenSource lifetime = new CancellationTokenSource();
    string latest;
    int writing;
    volatile bool failed;
    public volatile int CloseCode;
    public volatile int Ping = -1;
    public bool Failed => failed;
    public bool Writable => !failed && socket.State == WebSocketState.Open && Volatile.Read(ref writing)==0;
    public string Take() => Interlocked.Exchange(ref latest,null);
    public static long Now => (long)(System.Diagnostics.Stopwatch.GetTimestamp()*(1000.0/System.Diagnostics.Stopwatch.Frequency));

    public ArenaConnection(string url,string token)
    {
        var endpoint=new UriBuilder(url) { Scheme=url.StartsWith("https:")?"wss":"ws",Path="/api/zones/ws" };
        socket.Options.SetRequestHeader("Authorization","Bearer "+token);
        _=Receive(endpoint.Uri,lifetime.Token);
    }

    async Task Receive(Uri uri,CancellationToken cancel)
    {
        try {
            await socket.ConnectAsync(uri,cancel).ConfigureAwait(false);
            var bytes=new byte[65536];
            while(!cancel.IsCancellationRequested){
                int size=0;
                WebSocketReceiveResult part;
                do {
                    if(size==bytes.Length)throw new InvalidDataException();
                    part=await socket.ReceiveAsync(new ArraySegment<byte>(bytes,size,bytes.Length-size),cancel).ConfigureAwait(false);
                    if(part.MessageType==WebSocketMessageType.Close){
                        CloseCode=(int)(part.CloseStatus??WebSocketCloseStatus.Empty);
                        return;
                    }
                    size+=part.Count;
                }while(!part.EndOfMessage);
                string text=Encoding.UTF8.GetString(bytes,0,size);
                if(text.StartsWith("{\"pong\":",StringComparison.Ordinal)){
                    if(long.TryParse(text.Substring(8,text.Length-9),out var at)) Ping=(int)Math.Max(0,Now-at);
                }else Interlocked.Exchange(ref latest,text);
            }
        }catch(Exception e) when(e is WebSocketException || e is OperationCanceledException || e is IOException || e is ObjectDisposedException || e is System.Net.Http.HttpRequestException){}
        finally { failed=true; }
    }

    public async Task Send(string input)
    {
        Interlocked.Exchange(ref writing,1);
        try {
            await socket.SendAsync(new ArraySegment<byte>(Encoding.UTF8.GetBytes(input)),
                WebSocketMessageType.Text,true,lifetime.Token).ConfigureAwait(false);
        }catch(Exception){failed=true;}
        finally {Interlocked.Exchange(ref writing,0);}
    }

    public void Dispose()
    {
        lifetime.Cancel();
        socket.Dispose();
        lifetime.Dispose();
    }
}
