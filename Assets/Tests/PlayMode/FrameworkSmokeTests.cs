using System.Collections;
using NUnit.Framework;
using NexusFramework.Demo;
using UnityEngine;
using UnityEngine.TestTools;
public class FrameworkSmokeTests
{
    [UnityTest]
    public IEnumerator WorkbenchBootsAndCanBeDestroyed()
    {
        var root=new GameObject("Systems workbench test");
        try
        {
            var component=root.AddComponent<FrameworkDemo>();
            yield return null;
            Assert.IsTrue(component.isActiveAndEnabled);
            LogAssert.NoUnexpectedReceived();
        }
        finally{Object.Destroy(root);}
        yield return null;
    }
}
