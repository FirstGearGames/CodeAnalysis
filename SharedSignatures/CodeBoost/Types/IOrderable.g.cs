using System;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace CodeBoost.Types
{
 /// <summary>Supplies a value for ordering items.</summary>
 public interface IOrderable
	{
	    /// <summary>Gets the item's position in the ordering.</summary>
	    public int Order { get; }
	}
}
