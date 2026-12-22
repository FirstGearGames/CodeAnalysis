using System;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace CodeBoost.Performance
{
 /// <summary>Maintains a separate stack for each thread.</summary>
 public class ThreadLocalStackWrapper<T0>
	{
	    /// <summary>
	    /// Stack for the ThreadLocal.
	    /// </summary>
	    public readonly Stack<T0> LocalStack = [];
	}
}
