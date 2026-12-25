using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nexus.Framework
{
    // Main-thread Resources adapter; this is not an Addressables implementation.
    public sealed class ResourceLeaseCache<T> where T:UnityEngine.Object
    {
        sealed class Entry{public T Value;public int Count;}
        readonly Dictionary<string,Entry> cache=new Dictionary<string,Entry>(StringComparer.Ordinal);
        public int Entries=>cache.Count;
        public Lease Acquire(string path)
        {
            if(string.IsNullOrWhiteSpace(path))throw new ArgumentException(nameof(path));
            if(!cache.TryGetValue(path,out var entry))
            {
                var asset=Resources.Load<T>(path);
                if(!asset)throw new InvalidOperationException("Resource not found: "+path);
                entry=new Entry{Value=asset};cache.Add(path,entry);
            }
            entry.Count++;return new Lease(entry.Value,()=>Release(path,entry));
        }
        void Release(string path,Entry entry)
        {
            if(--entry.Count==0)cache.Remove(path);
            // Do not force-unload; existing Unity scene references may remain.
        }
        public sealed class Lease:IDisposable
        {
            Action release;public T Asset{get;private set;}
            internal Lease(T asset,Action release){Asset=asset;this.release=release;}
            public void Dispose(){var f=release;release=null;Asset=null;f?.Invoke();}
        }
    }
}
