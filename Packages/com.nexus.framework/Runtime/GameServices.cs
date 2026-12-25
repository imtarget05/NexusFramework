using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Nexus.Framework
{
    public sealed class StateMachine<T> where T:struct,Enum
    {
        readonly Dictionary<T,HashSet<T>> edges=new Dictionary<T,HashSet<T>>();
        public T Current {get;private set;}
        public event Action<T,T> Changed;
        public StateMachine(T initial){Current=initial;}
        public StateMachine<T> Allow(T from,T to)
        {
            if(!edges.TryGetValue(from,out var set))edges[from]=set=new HashSet<T>();
            set.Add(to);return this;
        }
        public bool TryMove(T to)
        {
            if(!edges.TryGetValue(Current,out var set)||!set.Contains(to))return false;
            var before=Current;Current=to;Changed?.Invoke(before,to);return true;
        }
    }
    // Single-threaded pool. Reuse is explicit; foreign/double release is rejected.
    public sealed class ObjectPool<T> where T:class
    {
        readonly Stack<T> free=new Stack<T>();
        readonly HashSet<T> owned=new HashSet<T>(ReferenceComparer<T>.Instance);
        readonly HashSet<T> busy=new HashSet<T>(ReferenceComparer<T>.Instance);
        readonly Func<T> factory;readonly Action<T> reset;readonly int max;
        public int Created=>owned.Count;public int Active=>busy.Count;
        public ObjectPool(int capacity,Func<T> factory,Action<T> reset=null)
        {if(capacity<=0)throw new ArgumentOutOfRangeException(nameof(capacity));max=capacity;this.factory=factory??throw new ArgumentNullException(nameof(factory));this.reset=reset;}
        public bool TryRent(out T item)
        {
            item=null;if(busy.Count>=max)return false;
            if(free.Count>0)item=free.Pop();
            else {item=factory();if(item==null||!owned.Add(item))throw new InvalidOperationException("Factory must return a fresh non-null instance");}
            busy.Add(item);return true;
        }
        public bool Return(T item)
        {
            if(item==null||!busy.Contains(item))return false;
            reset?.Invoke(item);busy.Remove(item);free.Push(item);return true;
        }
    }
    sealed class ReferenceComparer<T>:IEqualityComparer<T> where T:class
    {
        public static readonly ReferenceComparer<T> Instance=new ReferenceComparer<T>();
        public bool Equals(T a,T b)=>ReferenceEquals(a,b);
        public int GetHashCode(T item)=>System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(item);
    }
    // Snapshot subscriptions permits handlers to unsubscribe during dispatch.
    public sealed class EventBus
    {
        readonly Dictionary<Type,List<Delegate>> handlers=new Dictionary<Type,List<Delegate>>();
        public IDisposable Subscribe<T>(Action<T> fn)
        {
            if(fn==null)throw new ArgumentNullException(nameof(fn));
            if(!handlers.TryGetValue(typeof(T),out var list))handlers[typeof(T)]=list=new List<Delegate>();
            list.Add(fn);return new Token(()=>list.Remove(fn));
        }
        public void Publish<T>(T value)
        {
            if(handlers.TryGetValue(typeof(T),out var list))
                foreach(var handler in list.ToArray())((Action<T>)handler)(value);
        }
        sealed class Token:IDisposable
        {
            Action release;public Token(Action action){release=action;}
            public void Dispose(){Interlocked.Exchange(ref release,null)?.Invoke();}
        }
    }
    public interface IGameService{void Start();void Stop();}
    // Start in registration order, rollback on partial initialization, stop in reverse order.
    public sealed class Lifecycle:IDisposable
    {
        readonly List<IGameService> services=new List<IGameService>();
        readonly List<IGameService> active=new List<IGameService>();
        public bool Running{get;private set;}
        bool transitioning;
        public void Register(IGameService service)
        {
            if(Running||transitioning||active.Count>0)throw new InvalidOperationException("Already starting or running");
            if(service==null)throw new ArgumentNullException(nameof(service));
            if(services.Any(s=>ReferenceEquals(s,service)))throw new InvalidOperationException("Service already registered");
            services.Add(service);
        }
        public void Start()
        {
            if(transitioning)throw new InvalidOperationException("Lifecycle transition already in progress");
            if(Running)return;
            transitioning=true;
            try{foreach(var service in services){active.Add(service);service.Start();}Running=true;}
            catch(Exception error){try{StopCore();}catch(Exception rollback){throw new AggregateException(error,rollback);}throw;}
            finally{transitioning=false;}
        }
        public void Stop()
        {
            if(transitioning)throw new InvalidOperationException("Lifecycle transition already in progress");
            transitioning=true;try{StopCore();}finally{transitioning=false;}
        }
        private void StopCore()
        {
            List<Exception> errors=new List<Exception>();
            for(int i=active.Count-1;i>=0;i--){try{active[i].Stop();}catch(Exception error){errors.Add(error);}}
            active.Clear();Running=false;if(errors.Count>0)throw new AggregateException(errors);
        }
        public void Dispose()=>Stop();
    }
}
