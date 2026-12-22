using System;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace CodeBoost.Types
{
 /// <summary>
	/// Indicates feature is exposed for convenience but is primarily for internal use, and that usage may change without warning.
	/// </summary>
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class | AttributeTargets.Struct)]
	public sealed class InternalAPIAttribute : Attribute
	{
	    /// <summary>Explains the intended internal use of the annotated API.</summary>
	    public string Details;
	    /// <summary>Records why the annotated API is intended for internal use.</summary>
	    public InternalAPIAttribute(string details = "") => Details = details;
	}
}
