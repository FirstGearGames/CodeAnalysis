using CodeBoost.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace CodeBoost.Extensions
{
 /// <summary>Provides helper methods for <c>UInt32</c> values.</summary>
 public static class UInt32Extensions
	{
	    /// <summary>
	    /// Converts a UInt32 to an Int32 using ZigZag encoding.
	    /// </summary>
	    /// <param name="value">Value to convert.</param>
	    public static int ToInt32(this uint value) => default;
	    /// <summary>
	    /// Converts a UInt32 to a Single without error checking.
	    /// </summary>
	    /// <param name="value">Value to convert.</param>
	    /// <param name="accuracy">Accuracy to use for decimals. This value is typically less than 1f.</param>
	    public static float ToSingleUnsafe(this uint value, float accuracy)
	    {
	        return default !;
	    }
	
	    /// <summary>
	    /// Returns if a flags whole value has part within it.
	    /// </summary>
	    public static bool FastContains(this uint whole, uint part) => default;
	}
}
