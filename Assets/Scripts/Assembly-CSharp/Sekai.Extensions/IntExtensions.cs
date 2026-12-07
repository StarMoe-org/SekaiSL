using System;

namespace Sekai.Extensions
{
	public static class IntExtensions
	{
		public static T TryGetEnum<T>(this int value) where T : struct
		{
			if (global::System.Enum.IsDefined(typeof(T), value))
			{
				object obj = global::System.Enum.ToObject(typeof(T), value);
				if (obj == null)
				{
					throw new global::System.NullReferenceException();
				}
				return (T)obj;
			}
			return default;
		}

		public static bool IsBetWeen<T>(this T value, T min, T max) where T : global::System.IComparable<T>
		{
			if ((uint)value.CompareTo(min) >> 31 << 31 == 0)
			{
				return value.CompareTo(max) < 1;
			}
			return false;
		}

		public static bool IsEven(this int self)
		{
			return (self & 1) == 0;
		}
	}
}
