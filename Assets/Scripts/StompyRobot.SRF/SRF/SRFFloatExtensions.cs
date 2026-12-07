using System;
using UnityEngine;

namespace SRF
{
	public static class SRFFloatExtensions
	{
		public static float Sqr(this float f)
		{
			return f * f;
		}

		public static float SqrRt(this float f)
		{
			return (float)global::System.Math.Sqrt(f);
		}

		public static bool ApproxZero(this float f)
		{
			float epsilon = global::UnityEngine.Mathf.Epsilon;
			return global::System.Math.Abs(f) < ((!(global::System.Math.Abs(f) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (global::System.Math.Abs(f) * 1E-06f));
		}

		public static bool Approx(this float f, float f2)
		{
			float epsilon = global::UnityEngine.Mathf.Epsilon;
			return global::System.Math.Abs(f2 - f) < ((!(((!(global::System.Math.Abs(f) > global::System.Math.Abs(f2))) ? global::System.Math.Abs(f2) : global::System.Math.Abs(f)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(f) > global::System.Math.Abs(f2))) ? global::System.Math.Abs(f2) : global::System.Math.Abs(f)) * 1E-06f));
		}
	}
}
