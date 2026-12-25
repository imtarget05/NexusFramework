using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Nexus.Framework
{
    public interface IReadTransport
    {
        Task<string> GetAsync(Uri uri,CancellationToken token);
    }
    public sealed class HttpReadTransport:IReadTransport,IDisposable
    {
        readonly HttpClient client=new HttpClient{Timeout=TimeSpan.FromSeconds(5)};
        public async Task<string> GetAsync(Uri uri,CancellationToken token)
        {
            if(uri==null||!uri.IsAbsoluteUri||(uri.Scheme!=Uri.UriSchemeHttps&&!(uri.IsLoopback&&uri.Scheme==Uri.UriSchemeHttp)))
                throw new ArgumentException("HTTPS required except local loopback");
            using(var response=await client.GetAsync(uri,token))
            {
                if((int)response.StatusCode>=500||response.StatusCode==(HttpStatusCode)429)
                    throw new TransientNetworkException("Retryable HTTP status "+(int)response.StatusCode);
                response.EnsureSuccessStatusCode();return await response.Content.ReadAsStringAsync();
            }
        }
        public void Dispose()=>client.Dispose();
    }
    public sealed class TransientNetworkException:Exception
    {public TransientNetworkException(string message):base(message){}}
    public sealed class RetryReadClient
    {
        readonly IReadTransport transport;readonly int attempts;readonly TimeSpan delay;
        public RetryReadClient(IReadTransport transport,int attempts=3,int delayMs=150)
        {
            this.transport=transport??throw new ArgumentNullException(nameof(transport));
            if(attempts<1||attempts>5||delayMs<0||delayMs>2000)throw new ArgumentOutOfRangeException();
            this.attempts=attempts;delay=TimeSpan.FromMilliseconds(delayMs);
        }
        public async Task<string> GetAsync(Uri uri,CancellationToken token=default)
        {
            for(int i=1;;i++)
            {
                token.ThrowIfCancellationRequested();
                try{return await transport.GetAsync(uri,token);}
                catch(TransientNetworkException) when(i<attempts){await Task.Delay(delay,token);}
            }
        }
    }
}
