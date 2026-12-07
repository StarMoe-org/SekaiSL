using System;

namespace Sekai.Extensions
{
	public static class DecimalExtensions
	{
		public static decimal TruncatedToDecimalPlaces(this decimal self, int n)
		{
			decimal num = (decimal)global::System.Math.Pow(10.0, n);
			return decimal.Truncate(self * num) / num;
		}
	}
}
