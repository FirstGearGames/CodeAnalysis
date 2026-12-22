using System.Diagnostics;
using System.Runtime.CompilerServices;
using CodeBoost.Environment;
using CodeBoost.Extensions;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace CodeBoost.Logging
{
 /// <summary>
	/// A static Logger which uses the currently registered ILogger.
	/// </summary>
	public static class Logger<T0, T1>
	{
	    /// <summary>Logs an informational message with its calling context.</summary>
	    public static void LogInformation(string message, [CallerMemberName] string methodName = "")
	    {
	    }
	
	    /// <summary>Logs a warning with its calling context.</summary>
	    public static void LogWarning(string message, [CallerMemberName] string methodName = "")
	    {
	    }
	
	    /// <summary>Logs an error with its calling context.</summary>
	    public static void LogError(string message, [CallerMemberName] string methodName = "")
	    {
	    }
	}
}
