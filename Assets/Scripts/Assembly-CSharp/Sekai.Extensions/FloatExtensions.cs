using System;

namespace Sekai.Extensions
{
	public static class FloatExtensions
	{
		public static float TruncatedToDecimalPlaces(this float self, int n)
		{
			double num = global::System.Math.Pow(10.0, n);
			return (float)(global::System.Math.Truncate(num * (double)self) / num);
		}

		public static float RoundedToDecimalPlaces(this float self, int n)
		{
			double num = global::System.Math.Pow(10.0, n);
			return (float)(global::System.Math.Round(num * (double)self, 0, global::System.MidpointRounding.AwayFromZero) / num);
		}

		public static string ConvertStringWithTruncating(this float self, int n)
		{
			int num = n;
			string text = "F" + num;
			double num2 = global::System.Math.Pow(10.0, num + 1);
			double num3 = global::System.Math.Round(num2 * (double)self, 0, global::System.MidpointRounding.AwayFromZero);
			double num4 = global::System.Math.Pow(10.0, num);
			return (global::System.Math.Truncate(num3 / num2 * num4) / num4).ToString(text);
		}

		public static float Remap(this float self, float fromSrc, float toSrc, float fromDest, float toDest)
		{
			return ((self - fromSrc) / (toSrc - fromSrc) * (toDest - fromDest) + fromDest < fromDest) ? fromDest : ((!((self - fromSrc) / (toSrc - fromSrc) * (toDest - fromDest) + fromDest > toDest)) ? ((self - fromSrc) / (toSrc - fromSrc) * (toDest - fromDest) + fromDest) : toDest);
		}
	}
}
