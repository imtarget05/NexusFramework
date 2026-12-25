using Nexus.Framework;
Check("FSM legal transitions",()=>{var s=new StateMachine<Phase>(Phase.Boot).Allow(Phase.Boot,Phase.Menu);return !s.TryMove(Phase.Play)&&s.TryMove(Phase.Menu)&&s.Current==Phase.Menu;});
Check("bounded object reuse",()=>{var p=new ObjectPool<object>(1,()=>new object());p.TryRent(out var a);return !p.TryRent(out _)&&p.Return(a)&&!p.Return(a)&&p.TryRent(out var b)&&ReferenceEquals(a,b);});
Check("event unsubscribe",()=>{var b=new EventBus();int n=0;using(b.Subscribe<int>(v=>n+=v))b.Publish(3);b.Publish(10);return n==3;});
Check("lifecycle order",()=>{var l=new Lifecycle();var log=new List<string>();l.Register(new Service("a",log));l.Register(new Service("b",log));l.Start();l.Stop();return log.SequenceEqual(new[]{"+a","+b","-b","-a"});});
Check("rollback on failure",()=>{var l=new Lifecycle();var log=new List<string>();l.Register(new Service("a",log));l.Register(new Service("b",log,true));try{l.Start();return false;}catch(InvalidOperationException){return !l.Running&&log.SequenceEqual(new[]{"+a","+b","-b","-a"});}});
Check("duplicate service rejected",()=>{var l=new Lifecycle();var s=new Service("a",new List<string>());l.Register(s);try{l.Register(s);return false;}catch(InvalidOperationException){return true;}});
var f=new Fake();
var msg=await new RetryReadClient(f,2,0).GetAsync(new Uri("https://example.invalid"));
Check("transient GET retry",()=>msg=="ok"&&f.Calls==2);
var stopped=new Fake();
using(var c=new CancellationTokenSource()){c.Cancel();try{await new RetryReadClient(stopped,2,0).GetAsync(new Uri("https://example.invalid"),c.Token);throw new Exception("Cancellation ignored");}catch(OperationCanceledException){}}
Check("cancellation before network",()=>stopped.Calls==0);
Console.WriteLine("All core checks passed.");
static void Check(string name,Func<bool> test){if(!test())throw new InvalidOperationException("FAIL: "+name);Console.WriteLine("PASS: "+name);}
enum Phase{Boot,Menu,Play}
sealed class Service(string name,List<string> log,bool fail=false):IGameService
{public void Start(){log.Add("+"+name);if(fail)throw new InvalidOperationException();}public void Stop()=>log.Add("-"+name);}
sealed class Fake:IReadTransport
{public int Calls;public Task<string> GetAsync(Uri u,CancellationToken t){t.ThrowIfCancellationRequested();if(++Calls==1)throw new TransientNetworkException("mock 503");return Task.FromResult("ok");}}
