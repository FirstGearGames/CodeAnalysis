using System;
using System.Numerics;
using CodeBoost.Mathematics;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace CodeBoost.Types
{
	/// <summary>Defines independent floating-point bounds for two axes.</summary>
 [Serializable]
	public struct FloatRange2D
	{
	    /// <summary>Bounds along the horizontal axis.</summary>
	    public FloatRange X;
	    /// <summary>Bounds along the vertical axis.</summary>
	    public FloatRange Y;
	    /// <summary>Combines the horizontal and vertical ranges.</summary>
	    public FloatRange2D(FloatRange x, FloatRange y)
	    {
	    }
	
	    /// <summary>Sets the minimum and maximum for each axis.</summary>
	    public FloatRange2D(float xMin, float xMax, float yMin, float yMax)
	    {
	    }
	
	    /// <summary>Clamps the X and Y coordinates to their respective ranges.</summary>
	    public Vector2 Clamp(Vector2 original)
	    {
	        return default !;
	    }
	
	    /// <summary>Clamps the X and Y coordinates to their respective ranges.</summary>
	    public Vector3 Clamp(Vector3 original)
	    {
	        return default !;
	    }
	
	    /// <summary>Clamps a value to the horizontal range.</summary>
	    public float ClampX(float original)
	    {
	        return default !;
	    }
	
	    /// <summary>Clamps a value to the vertical range.</summary>
	    public float ClampY(float original)
	    {
	        return default !;
	    }
	}
}
