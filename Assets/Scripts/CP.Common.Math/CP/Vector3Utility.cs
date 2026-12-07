using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace CP
{
	public static class Vector3Utility
	{
		[MethodImpl((MethodImplOptions)256)]
		public static float Normalize(ref global::UnityEngine.Vector3 inValue, out global::UnityEngine.Vector3 outValue)
		{
			float x = inValue.x;
			float y = inValue.y;
			float z = inValue.z;
			float x2 = inValue.x;
			float y2 = inValue.y;
			float z2 = inValue.z;
			outValue = new global::UnityEngine.Vector3
			{
				x = x2 / (float)global::System.Math.Sqrt(x * x + y * y + z * z),
				y = y2 / (float)global::System.Math.Sqrt(x * x + y * y + z * z),
				z = z2 / (float)global::System.Math.Sqrt(x * x + y * y + z * z)
			};
			return (float)global::System.Math.Sqrt(x * x + y * y + z * z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static float Magnitude(ref global::UnityEngine.Vector3 inValue)
		{
			float x = inValue.x;
			float y = inValue.y;
			float z = inValue.z;
			return (float)global::System.Math.Sqrt(x * x + y * y + z * z);
		}
	}
}
