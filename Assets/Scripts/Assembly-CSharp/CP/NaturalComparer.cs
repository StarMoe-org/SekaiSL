using System;
using System.Collections;
using System.Collections.Generic;
using CP.Extensions;

namespace CP
{
	public class NaturalComparer : global::System.Collections.Generic.IComparer<string>, global::System.Collections.IComparer
	{
		private static global::System.Func<char, char, bool> NumberCharBorder = (char p, char n) =>
		{
			if ((uint)p >= 48u && (uint)p <= 57u)
			{
				return (uint)(ushort)(n + (ushort)65488) > 9u;
			}
			return (uint)n >= 48u && (uint)n < 58u;
		};

		private static NaturalComparer _Default = null;

		public static NaturalComparer Default
		{
			get
			{
				if (_Default == null)
				{
					_Default = new NaturalComparer();
				}
				return _Default;
			}
		}

		public int Compare(string x, string y)
		{
			global::System.Collections.Generic.IEnumerator<string> enumerator = x.SplitBy(NumberCharBorder).GetEnumerator();
			global::System.Func<char, char, bool> numberCharBorder = NumberCharBorder;
			try
			{
				int num = 0;
				global::System.Collections.Generic.IEnumerable<string> enumerable = y.SplitBy(numberCharBorder);
				num = 0;
				num = 0;
				global::System.Collections.Generic.IEnumerator<string> enumerator2 = enumerable.GetEnumerator();
				bool flag;
				bool flag2;
				global::System.Exception ex2;
				try
				{
					while (true)
					{
						flag = enumerator.MoveNext();
						flag2 = enumerator2.MoveNext();
						if (!flag || !flag2)
						{
							break;
						}
						num = ((!ulong.TryParse(enumerator.Current, out var result) || !ulong.TryParse(enumerator2.Current, out var result2)) ? global::System.Collections.Generic.Comparer<string>.Default.Compare(enumerator.Current, enumerator2.Current) : global::System.Collections.Generic.Comparer<ulong>.Default.Compare(result, result2));
						if (num != 0)
						{
							goto IL_01e3;
						}
					}
				}
				catch (global::System.Exception ex)
				{
					ex2 = ex;
					if (enumerator2 != null)
					{
						num = 0;
						enumerator2.Dispose();
						goto IL_0267;
					}
					num = 0;
					goto IL_0267;
				}
				if (enumerator2 != null)
				{
					ex2 = null;
					num = (flag ? 1 : 0) - (flag2 ? 1 : 0);
					enumerator2.Dispose();
					goto IL_0267;
				}
				ex2 = null;
				num = (flag ? 1 : 0) - (flag2 ? 1 : 0);
				goto IL_0267;
				IL_01e3:
				if (enumerator2 != null)
				{
					ex2 = null;
					enumerator2.Dispose();
				}
				else
				{
					ex2 = null;
				}
				IL_0267:
				if (ex2 != null)
				{
					throw ex2;
				}
				return num;
			}
			finally
			{
				enumerator?.Dispose();
			}
		}

		int global::System.Collections.IComparer.Compare(object x, object y)
		{
			try
			{
				if (x != null && !(x is string))
				{
					throw new global::System.InvalidCastException();
				}
				string x2 = x as string;
				if (y != null && !(y is string))
				{
					throw new global::System.InvalidCastException();
				}
				return Compare(x2, y as string);
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.InvalidCastException)
				{
					throw new global::System.ArgumentException(ex.Message);
				}
				throw ex;
			}
		}
	}
}
