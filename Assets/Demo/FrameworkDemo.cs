using System;
using System.Threading;
using System.Threading.Tasks;
using Nexus.Framework;
using UnityEngine;

namespace NexusFramework.Demo
{
    public sealed class FrameworkDemo:MonoBehaviour
    {
        enum Phase{Boot,Menu,Playing,Paused,Ended}
        StateMachine<Phase> machine;ObjectPool<Particle> pool;
        EventBus bus;IDisposable subscription;CancellationTokenSource cancel;
        bool pending;int events;string network="Not started",resource="Not loaded";
        readonly ResourceLeaseCache<TextAsset> resources=new ResourceLeaseCache<TextAsset>();
        sealed class Particle{public int Value;}
        sealed class FakeTransport:IReadTransport
        {
            int calls;
            public Task<string> GetAsync(Uri uri,CancellationToken token)
            {token.ThrowIfCancellationRequested();if(++calls==1)throw new TransientNetworkException("Simulated 503");return Task.FromResult("Simulated GET recovered");}
        }
        void Awake()
        {
            machine=new StateMachine<Phase>(Phase.Boot).Allow(Phase.Boot,Phase.Menu).Allow(Phase.Menu,Phase.Playing)
                .Allow(Phase.Playing,Phase.Paused).Allow(Phase.Paused,Phase.Playing).Allow(Phase.Playing,Phase.Ended).Allow(Phase.Ended,Phase.Menu);
            bus=new EventBus();subscription=bus.Subscribe<Phase>(_=>events++);
            machine.Changed+=(a,b)=>bus.Publish(b);machine.TryMove(Phase.Menu);
            pool=new ObjectPool<Particle>(32,()=>new Particle(),p=>p.Value=0);cancel=new CancellationTokenSource();
        }
        async void Probe()
        {
            if(pending)return;pending=true;network="Running simulated transport";
            try{network=await new RetryReadClient(new FakeTransport(),3,250).GetAsync(new Uri("https://example.invalid"),cancel.Token);}
            catch(OperationCanceledException){network="Cancelled";}
            catch(Exception e){network=e.Message;}
            finally{pending=false;}
        }
        void OnGUI()
        {
            GUILayout.BeginArea(new Rect(25,25,440,425),GUI.skin.box);
            GUILayout.Label("NEXUS FRAMEWORK | Systems Workbench");
            GUILayout.Label("Lifecycle phase: "+machine.Current+" | Events dispatched: "+events);
            foreach(Phase phase in Enum.GetValues(typeof(Phase)))if(GUILayout.Button("Try transition: "+phase))machine.TryMove(phase);
            if(GUILayout.Button("Rent/return 32 objects"))
            {
                for(int i=0;i<32;i++)if(pool.TryRent(out var p)){p.Value=i;pool.Return(p);}
            }
            GUILayout.Label("Allocated by pool: "+pool.Created+" | Active: "+pool.Active);
            if(GUILayout.Button("Simulate retryable network failure"))Probe();
            GUILayout.Label(network);
            if(GUILayout.Button("Acquire and release resource twice"))
            {using(var a=resources.Acquire("NexusSample"))using(var b=resources.Acquire("NexusSample"))resource=a.Asset.text.Trim()+" | shared: "+ReferenceEquals(a.Asset,b.Asset);resource+=" | cache after release: "+resources.Entries;}
            GUILayout.Label(resource);GUILayout.EndArea();
        }
        void OnDestroy(){cancel?.Cancel();cancel?.Dispose();subscription?.Dispose();}
    }
}
