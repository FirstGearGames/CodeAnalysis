using System;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace CodeBoost.Extensions
{
 /// <summary>Provides helper methods for <c>UInt64</c> values.</summary>
 public static class UInt64Extensions
	{
	    /// <summary>
	    /// Returns how many packed bytes a number of bits require.
	    /// </summary>
	    /// <returns>Bytes required to pack bitCount.</returns>
	    /// <remarks>Returns zero when <paramref name="bitCount"/> is zero.</remarks>
	    public static uint ToPackedByteCount(this ulong bitCount) => default;
	    /// <summary>
	    /// Converts a UInt64 to an Int64 using ZigZag encoding.
	    /// </summary>
	    /// <param name="value">Value to convert.</param>
	    public static long ToInt64(this ulong value) => default;
	    /// <summary>
	    /// Returns if a flags whole value has part within it.
	    /// </summary>
	    public static bool FastContains(this ulong whole, ulong part) => default;
	}
}
