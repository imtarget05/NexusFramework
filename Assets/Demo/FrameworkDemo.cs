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
        bool pending;int events;string network="Not started",resource="Not loaded",lifecycleStatus="Stopped";
        readonly ResourceLeaseCache<TextAsset> resources=new ResourceLeaseCache<TextAsset>();
        sealed class Particle{public int Value;}
        sealed class SampleService:IGameService
        {
            readonly string name;readonly bool failOnStart;readonly Action<string> log;
            public SampleService(string name,bool failOnStart,Action<string> log){this.name=name;this.failOnStart=failOnStart;this.log=log;}
            public void Start(){if(failOnStart)throw new InvalidOperationException(name+" start failed");log(name+":start");}
            public void Stop(){log(name+":stop");}
        }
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
        void RunLifecycleRollbackDemo()
        {
            var trace=new System.Collections.Generic.List<string>();
            using(var lc=new Lifecycle())
            {
                lc.Register(new SampleService("Config",false,trace.Add));
                lc.Register(new SampleService("Audio",false,trace.Add));
                lc.Register(new SampleService("BrokenNet",true,trace.Add));
                try{lc.Start();}
                catch(InvalidOperationException){lifecycleStatus="Rollback OK: "+string.Join(" -> ",trace);}
            }
        }
        void OnGUI()
        {
            float w=Mathf.Min(460f,Screen.width-32f);
            float h=Mathf.Min(520f,Screen.height-32f);
            GUILayout.BeginArea(new Rect(16,16,w,h),GUI.skin.box);
            GUILayout.Label("NEXUS FRAMEWORK | Interactive Systems Showcase");
            GUILayout.Label("FSM phase: "+machine.Current+" | EventBus dispatched: "+events);
            foreach(Phase phase in Enum.GetValues(typeof(Phase)))if(GUILayout.Button("Try transition: "+phase))machine.TryMove(phase);
            if(GUILayout.Button("Pool: Rent/return 32 objects"))
            {
                for(int i=0;i<32;i++)if(pool.TryRent(out var p)){p.Value=i;pool.Return(p);}
            }
            GUILayout.Label("Pool Created: "+pool.Created+" | Active: "+pool.Active);
            if(GUILayout.Button("Lifecycle: Simulate failure rollback"))RunLifecycleRollbackDemo();
            GUILayout.Label(lifecycleStatus);
            if(GUILayout.Button("Network: Simulate retryable GET failure"))Probe();
            GUILayout.Label(network);
            if(GUILayout.Button("Resources: Acquire & release lease twice"))
            {using(var a=resources.Acquire("NexusSample"))using(var b=resources.Acquire("NexusSample"))resource=a.Asset.text.Trim()+" | shared: "+ReferenceEquals(a.Asset,b.Asset);resource+=" | cache after release: "+resources.Entries;}
            GUILayout.Label(resource);GUILayout.EndArea();
        }
        void OnDestroy(){cancel?.Cancel();cancel?.Dispose();subscription?.Dispose();}
    }
}
