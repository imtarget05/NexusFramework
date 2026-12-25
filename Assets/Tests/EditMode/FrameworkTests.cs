using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Nexus.Framework;
using NUnit.Framework;

public class FrameworkTests
{
    enum Phase{Boot,Menu,Play}
    [Test]public void FsmRejectsIllegalEdge(){var s=new StateMachine<Phase>(Phase.Boot).Allow(Phase.Boot,Phase.Menu);Assert.IsFalse(s.TryMove(Phase.Play));Assert.AreEqual(Phase.Boot,s.Current);}
    [Test]public void FsmDispatchesTransition(){var s=new StateMachine<Phase>(Phase.Boot).Allow(Phase.Boot,Phase.Menu);int called=0;s.Changed+=(a,b)=>called++;Assert.IsTrue(s.TryMove(Phase.Menu));Assert.AreEqual(1,called);}
    [Test]public void PoolBounded(){var p=new ObjectPool<object>(1,()=>new object());Assert.IsTrue(p.TryRent(out var first));Assert.IsFalse(p.TryRent(out _));Assert.IsTrue(p.Return(first));Assert.IsTrue(p.TryRent(out var next));Assert.AreSame(first,next);Assert.AreEqual(1,p.Created);}
    [Test]public void PoolRejectsForeignAndDoubleReturn(){var p=new ObjectPool<object>(1,()=>new object());Assert.IsFalse(p.Return(new object()));p.TryRent(out var item);Assert.IsTrue(p.Return(item));Assert.IsFalse(p.Return(item));}
    [Test]public void BusDisposesSubscription(){var b=new EventBus();int n=0;var sub=b.Subscribe<int>(x=>n+=x);b.Publish(2);sub.Dispose();sub.Dispose();b.Publish(3);Assert.AreEqual(2,n);}
    [Test]public void BusAllowsUnsubscribeDuringPublish(){var b=new EventBus();IDisposable sub=null;int n=0;sub=b.Subscribe<int>(_=>{n++;sub.Dispose();});b.Publish(1);b.Publish(1);Assert.AreEqual(1,n);}
    class Service:IGameService{readonly string id;readonly List<string> log;readonly bool fail;public Service(string id,List<string> log,bool fail=false){this.id=id;this.log=log;this.fail=fail;}public void Start(){log.Add("+"+id);if(fail)throw new InvalidOperationException();}public void Stop(){log.Add("-"+id);}}
    [Test]public void LifecycleReversesOrder(){var l=new Lifecycle();var log=new List<string>();l.Register(new Service("A",log));l.Register(new Service("B",log));l.Start();l.Stop();CollectionAssert.AreEqual(new[]{"+A","+B","-B","-A"},log);}
    [Test]public void LifecycleRollsBack(){var l=new Lifecycle();var log=new List<string>();l.Register(new Service("A",log));l.Register(new Service("B",log,true));Assert.Throws<InvalidOperationException>(()=>l.Start());Assert.IsFalse(l.Running);CollectionAssert.AreEqual(new[]{"+A","+B","-B","-A"},log);}
    [Test]public void ResourceLeasesReleaseAtZero(){var cache=new ResourceLeaseCache<UnityEngine.TextAsset>();var a=cache.Acquire("NexusSample");var b=cache.Acquire("NexusSample");Assert.AreSame(a.Asset,b.Asset);Assert.AreEqual(1,cache.Entries);a.Dispose();a.Dispose();Assert.AreEqual(1,cache.Entries);b.Dispose();Assert.AreEqual(0,cache.Entries);}
    sealed class Fake:IReadTransport{public int Calls;public Task<string> GetAsync(Uri u,CancellationToken t){if(++Calls==1)throw new TransientNetworkException("503");return Task.FromResult("ok");}}
    [Test]public async Task NetworkRetries(){var f=new Fake();var result=await new RetryReadClient(f,2,0).GetAsync(new Uri("https://example.invalid"));Assert.AreEqual("ok",result);Assert.AreEqual(2,f.Calls);}
    [Test]public void NetworkHonorsCancellation(){var c=new CancellationTokenSource();c.Cancel();var f=new Fake();try{Assert.ThrowsAsync<OperationCanceledException>(async()=>await new RetryReadClient(f,2,0).GetAsync(new Uri("https://example.invalid"),c.Token));Assert.AreEqual(0,f.Calls);}finally{c.Dispose();}}
}
