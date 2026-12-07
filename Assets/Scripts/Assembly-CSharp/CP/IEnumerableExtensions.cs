using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CP
{
	public static class IEnumerableExtensions
	{
		private sealed class CommonSelector<T, TKey> : global::System.Collections.Generic.IEqualityComparer<T>
		{
			private readonly global::System.Func<T, TKey> m_selector;

			public CommonSelector(global::System.Func<T, TKey> selector)
			{
				m_selector = selector;
			}

			public bool Equals(T x, T y)
			{
				//IL_001d: Expected VT, but got Obj
				//IL_0021: Expected Obj, but got VT
				//IL_003d: Expected VT, but got Obj
				//IL_0041: Expected Obj, but got VT
				return m_selector(x).Equals(m_selector(y));
			}

			public int GetHashCode(T obj)
			{
				//IL_001d: Expected VT, but got Obj
				//IL_0021: Expected Obj, but got VT
				return m_selector(obj).GetHashCode();
			}
		}

		public static global::System.Collections.Generic.IEnumerable<T> Distinct<T, TKey>(this global::System.Collections.Generic.IEnumerable<T> source, global::System.Func<T, TKey> selector)
		{
			return source.Distinct(new CommonSelector<T, TKey>(selector));
		}

		public static int Nearest(this global::System.Collections.Generic.IEnumerable<int> source, int targetValue)
		{
			if (source.Any())
			{
				int min = source.Min((int x) =>
				{
					int num = targetValue;
					return (x - num < 0) ? (-(x - num)) : (x - num);
				});
				return source.First((int value) =>
				{
					int num = targetValue;
					int num2 = min;
					return ((value - num < 0) ? (-(value - num)) : (value - num)) == num2;
				});
			}
			return targetValue;
		}

		public static float Nearest(this global::System.Collections.Generic.IEnumerable<float> source, float targetValue)
		{
			if (source.Any())
			{
				float min = source.Min((float x) => global::System.Math.Abs(x - targetValue));
				return source.First((float x) =>
				{
					float num = targetValue;
					float num2 = min;
					float epsilon = global::UnityEngine.Mathf.Epsilon;
					return global::System.Math.Abs(num2 - global::System.Math.Abs(x - num)) < ((!(((!(global::System.Math.Abs(x - num) > global::System.Math.Abs(num2))) ? global::System.Math.Abs(num2) : global::System.Math.Abs(x - num)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(x - num) > global::System.Math.Abs(num2))) ? global::System.Math.Abs(num2) : global::System.Math.Abs(x - num)) * 1E-06f));
				});
			}
			return targetValue;
		}
	}
}
