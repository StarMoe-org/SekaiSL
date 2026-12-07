using System.Collections.Generic;

namespace UnityEngine.Rendering.Universal.UTess
{
	internal struct XCompare : global::System.Collections.Generic.IComparer<double>
	{
		public int Compare(double a, double b)
		{
			return (!(a < b)) ? 1 : (-1);
		}
	}
}
