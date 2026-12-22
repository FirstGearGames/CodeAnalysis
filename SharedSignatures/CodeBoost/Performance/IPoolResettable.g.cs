using System;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace CodeBoost.Performance
{
 /// <summary>
	/// Implement to reset values when returning to a pool, as well to initialize when renting from a pool.
	/// </summary>
	public interface IPoolResettable
	{
		/// <summary>Resets state when the instance returns to its pool.</summary>
		public void OnReturn();
		/// <summary>Prepares the instance for use after it leaves its pool.</summary>
		public void OnRent();
	}
}
