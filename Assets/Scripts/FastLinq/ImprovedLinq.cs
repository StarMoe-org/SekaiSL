using System;
using System.Collections.Generic;

public static class ImprovedLinq
{
	public static bool All<TSource>(this TSource[] source, global::System.Func<TSource, bool> predicate)
	{
		//IL_008e: Expected VT, but got Obj
		string paramName;
		if (source != null)
		{
			if (predicate != null)
			{
				bool flag;
				if (source.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						flag = predicate(source[(nint)num]);
						if (!flag || num + 1L >= source.Length)
						{
							break;
						}
						num++;
					}
				}
				else
				{
					flag = true;
				}
				return flag;
			}
			paramName = "predicate";
		}
		else
		{
			paramName = "source";
		}
		throw new global::System.ArgumentNullException(paramName);
	}

	public static bool All<TSource>(this global::System.Collections.Generic.List<TSource> source, global::System.Func<TSource, bool> predicate)
	{
		//IL_00a2: Expected VT, but got Obj
		string paramName;
		if (source != null)
		{
			if (predicate != null)
			{
				using global::System.Collections.Generic.List<TSource>.Enumerator enumerator = source.GetEnumerator();
				bool flag;
				do
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						return !flag;
					}
				}
				while (predicate(enumerator.Current));
				return !flag;
			}
			paramName = "predicate";
		}
		else
		{
			paramName = "source";
		}
		throw new global::System.ArgumentNullException(paramName);
	}

	public static bool All<TKey, TValue>(this global::System.Collections.Generic.Dictionary<TKey, TValue> source, global::System.Func<global::System.Collections.Generic.KeyValuePair<TKey, TValue>, bool> predicate)
	{
		global::System.Collections.Generic.Dictionary<TKey, TValue>.Enumerator enumerator = default;
		global::System.Collections.Generic.KeyValuePair<TKey, TValue> keyValuePair = default;
		string paramName;
		if (source != null)
		{
			if (predicate != null)
			{
				using global::System.Collections.Generic.Dictionary<TKey, TValue>.Enumerator enumerator2 = source.GetEnumerator();
				bool flag;
				do
				{
					flag = enumerator2.MoveNext();
					if (!flag)
					{
						return !flag;
					}
				}
				while (predicate(enumerator2.Current));
				return !flag;
			}
			paramName = "predicate";
		}
		else
		{
			paramName = "source";
		}
		throw new global::System.ArgumentNullException(paramName);
	}

	public static bool Any<TSource>(this TSource[] source)
	{
		if (source != null)
		{
			return source.Length != 0;
		}
		throw new global::System.ArgumentNullException("source");
	}

	public static bool Any<TSource>(this global::System.Collections.Generic.List<TSource> source)
	{
		if (source != null)
		{
			return source.Count > 0;
		}
		throw new global::System.ArgumentNullException("source");
	}

	public static bool Any<TKey, TValue>(this global::System.Collections.Generic.Dictionary<TKey, TValue> source)
	{
		if (source != null)
		{
			return source.Count > 0;
		}
		throw new global::System.ArgumentNullException("source");
	}

	public static bool Any<TSource>(this TSource[] source, global::System.Func<TSource, bool> predicate)
	{
		//IL_008e: Expected VT, but got Obj
		string paramName;
		if (source != null)
		{
			if (predicate != null)
			{
				bool flag;
				if (source.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						flag = predicate(source[(nint)num]);
						if (flag || num + 1L >= source.Length)
						{
							break;
						}
						num++;
					}
				}
				else
				{
					flag = false;
				}
				return flag;
			}
			paramName = "predicate";
		}
		else
		{
			paramName = "source";
		}
		throw new global::System.ArgumentNullException(paramName);
	}

	public static bool Any<TSource>(this global::System.Collections.Generic.List<TSource> source, global::System.Func<TSource, bool> predicate)
	{
		//IL_008e: Expected VT, but got Obj
		string paramName;
		if (source != null)
		{
			if (predicate != null)
			{
				bool flag;
				using (global::System.Collections.Generic.List<TSource>.Enumerator enumerator = source.GetEnumerator())
				{
					do
					{
						flag = enumerator.MoveNext();
					}
					while (flag && !predicate(enumerator.Current));
				}
				return flag;
			}
			paramName = "predicate";
		}
		else
		{
			paramName = "source";
		}
		throw new global::System.ArgumentNullException(paramName);
	}

	public static bool Any<TKey, TValue>(this global::System.Collections.Generic.Dictionary<TKey, TValue> source, global::System.Func<global::System.Collections.Generic.KeyValuePair<TKey, TValue>, bool> predicate)
	{
		string paramName;
		if (source != null)
		{
			if (predicate != null)
			{
				bool flag;
				using (global::System.Collections.Generic.Dictionary<TKey, TValue>.Enumerator enumerator = source.GetEnumerator())
				{
					do
					{
						flag = enumerator.MoveNext();
					}
					while (flag && !predicate(enumerator.Current));
				}
				return flag;
			}
			paramName = "predicate";
		}
		else
		{
			paramName = "source";
		}
		throw new global::System.ArgumentNullException(paramName);
	}

	public static int Count<TSource>(this TSource[] source)
	{
		if (source != null)
		{
			return source.Length;
		}
		throw new global::System.ArgumentNullException("source");
	}

	public static int Count<TSource>(this TSource[] source, global::System.Func<TSource, bool> predicate)
	{
		//IL_0097: Expected VT, but got Obj
		string paramName;
		if (source != null)
		{
			if (predicate != null)
			{
				if (source.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					bool flag;
					while (true)
					{
						flag = predicate(source[(nint)num]);
						if (num + 1L >= source.Length)
						{
							break;
						}
						num++;
						num2 += (flag ? 1 : 0);
					}
					return num2 + (flag ? 1 : 0);
				}
				return 0;
			}
			paramName = "predicate";
		}
		else
		{
			paramName = "source";
		}
		throw new global::System.ArgumentNullException(paramName);
	}

	public static int Count<TSource>(this global::System.Collections.Generic.List<TSource> source)
	{
		if (source != null)
		{
			return source.Count;
		}
		throw new global::System.ArgumentNullException("source");
	}

	public static int Count<TSource>(this global::System.Collections.Generic.List<TSource> source, global::System.Func<TSource, bool> predicate)
	{
		//IL_0097: Expected VT, but got Obj
		string paramName;
		if (source != null)
		{
			if (predicate != null)
			{
				global::System.Collections.Generic.List<TSource>.Enumerator enumerator = source.GetEnumerator();
				int num = 0;
				try
				{
					while (enumerator.MoveNext())
					{
						num += (predicate(enumerator.Current) ? 1 : 0);
					}
					return num;
				}
				finally
				{
					enumerator.Dispose();
				}
			}
			paramName = "predicate";
		}
		else
		{
			paramName = "source";
		}
		throw new global::System.ArgumentNullException(paramName);
	}

	public static int Count<TKey, TValue>(this global::System.Collections.Generic.Dictionary<TKey, TValue> source)
	{
		if (source != null)
		{
			return source.Count;
		}
		throw new global::System.ArgumentNullException("source");
	}

	public static T First<T>(this T[] source)
	{
		global::System.SystemException ex;
		if (source != null)
		{
			if (source.Length != 0)
			{
				return source[0];
			}
			ex = new global::System.InvalidOperationException();
		}
		else
		{
			ex = new global::System.ArgumentNullException("source");
		}
		throw ex;
	}

	public static T First<T>(this T[] source, global::System.Func<T, bool> predicate)
	{
		//IL_008e: Expected VT, but got Obj
		global::System.SystemException ex;
		if (source != null)
		{
			if (predicate != null)
			{
				if (source.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						T val = source[(nint)num];
						if (!predicate(val))
						{
							if (num + 1L >= source.Length)
							{
								break;
							}
							num++;
							continue;
						}
						return val;
					}
					ex = new global::System.InvalidOperationException();
				}
				else
				{
					ex = new global::System.InvalidOperationException();
				}
			}
			else
			{
				ex = new global::System.ArgumentNullException("predicate");
			}
		}
		else
		{
			ex = new global::System.ArgumentNullException("source");
		}
		throw ex;
	}

	public static T First<T>(this global::System.Collections.Generic.List<T> source)
	{
		global::System.SystemException ex;
		if (source != null)
		{
			if (source.Count != 0)
			{
				return source[0];
			}
			ex = new global::System.InvalidOperationException();
		}
		else
		{
			ex = new global::System.ArgumentNullException("source");
		}
		throw ex;
	}

	public static T First<T>(this global::System.Collections.Generic.List<T> source, global::System.Func<T, bool> predicate)
	{
		//IL_00a0: Expected VT, but got Obj
		global::System.SystemException ex;
		if (source != null)
		{
			if (predicate != null)
			{
				using (global::System.Collections.Generic.List<T>.Enumerator enumerator = source.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						T current = enumerator.Current;
						if (!predicate(current))
						{
							continue;
						}
						return current;
					}
					T val = default;
				}
				ex = new global::System.InvalidOperationException();
			}
			else
			{
				ex = new global::System.ArgumentNullException("predicate");
			}
		}
		else
		{
			ex = new global::System.ArgumentNullException("source");
		}
		throw ex;
	}

	public static global::System.Collections.Generic.KeyValuePair<TKey, TValue> First<TKey, TValue>(this global::System.Collections.Generic.Dictionary<TKey, TValue> source)
	{
		global::System.Collections.Generic.Dictionary<TKey, TValue>.Enumerator enumerator = default;
		global::System.Collections.Generic.KeyValuePair<TKey, TValue> keyValuePair = default;
		global::System.SystemException ex;
		if (source != null)
		{
			using (global::System.Collections.Generic.Dictionary<TKey, TValue>.Enumerator enumerator2 = source.GetEnumerator())
			{
				if (enumerator2.MoveNext())
				{
					return enumerator2.Current;
				}
			}
			ex = new global::System.InvalidOperationException();
		}
		else
		{
			ex = new global::System.ArgumentNullException("source");
		}
		throw ex;
	}

	public static global::System.Collections.Generic.KeyValuePair<TKey, TValue> First<TKey, TValue>(this global::System.Collections.Generic.Dictionary<TKey, TValue> source, global::System.Func<global::System.Collections.Generic.KeyValuePair<TKey, TValue>, bool> predicate)
	{
		global::System.SystemException ex;
		if (source != null)
		{
			if (predicate != null)
			{
				using (global::System.Collections.Generic.Dictionary<TKey, TValue>.Enumerator enumerator = source.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						global::System.Collections.Generic.KeyValuePair<TKey, TValue> current = enumerator.Current;
						if (!predicate(current))
						{
							continue;
						}
						return current;
					}
					global::System.Collections.Generic.KeyValuePair<TKey, TValue> keyValuePair = default;
				}
				ex = new global::System.InvalidOperationException();
			}
			else
			{
				ex = new global::System.ArgumentNullException("predicate");
			}
		}
		else
		{
			ex = new global::System.ArgumentNullException("source");
		}
		throw ex;
	}

	public static TSource FirstOrDefault<TSource>(this TSource[] source)
	{
		if (source != null)
		{
			if (source.Length != 0)
			{
				return source[0];
			}
			return default;
		}
		throw new global::System.ArgumentNullException("source");
	}

	public static TSource FirstOrDefault<TSource>(this global::System.Collections.Generic.List<TSource> source)
	{
		if (source != null)
		{
			if (source.Count != 0)
			{
				return source[0];
			}
			return default;
		}
		throw new global::System.ArgumentNullException("source");
	}

	public static global::System.Collections.Generic.KeyValuePair<TKey, TSource> FirstOrDefault<TKey, TSource>(this global::System.Collections.Generic.Dictionary<TKey, TSource> source)
	{
		global::System.Collections.Generic.Dictionary<TKey, TSource>.Enumerator enumerator = default;
		global::System.Collections.Generic.KeyValuePair<TKey, TSource> keyValuePair = default;
		keyValuePair = default;
		if (source != null)
		{
			if (source.Count != 0)
			{
				using global::System.Collections.Generic.Dictionary<TKey, TSource>.Enumerator enumerator2 = source.GetEnumerator();
				keyValuePair = ((!enumerator2.MoveNext()) ? default(global::System.Collections.Generic.KeyValuePair<TKey, TSource>) : enumerator2.Current);
			}
			else
			{
				keyValuePair = default;
			}
			return keyValuePair;
		}
		throw new global::System.ArgumentNullException("source");
	}

	public static TSource FirstOrDefault<TSource>(this TSource[] source, global::System.Func<TSource, bool> predicate)
	{
		//IL_008e: Expected VT, but got Obj
		string paramName;
		if (source != null)
		{
			if (predicate != null)
			{
				TSource val;
				if (source.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						val = source[(nint)num];
						if (predicate(val))
						{
							break;
						}
						if (num + 1L < source.Length)
						{
							num++;
							continue;
						}
						val = default;
						break;
					}
				}
				else
				{
					val = default;
				}
				return val;
			}
			paramName = "predicate";
		}
		else
		{
			paramName = "source";
		}
		throw new global::System.ArgumentNullException(paramName);
	}

	public static TSource FirstOrDefault<TSource>(this global::System.Collections.Generic.List<TSource> source, global::System.Func<TSource, bool> predicate)
	{
		//IL_0086: Expected VT, but got Obj
		string paramName;
		if (source != null)
		{
			if (predicate != null)
			{
				global::System.Collections.Generic.List<TSource>.Enumerator enumerator = source.GetEnumerator();
				global::System.Exception ex2;
				int num;
				TSource result;
				while (true)
				{
					bool flag;
					try
					{
						if (enumerator.MoveNext())
						{
							flag = predicate(enumerator.Current);
							goto IL_00b4;
						}
					}
					catch (global::System.Exception ex)
					{
						ex2 = ex;
						num = 0;
						result = default;
						break;
					}
					ex2 = null;
					num = 11;
					result = default;
					break;
					IL_00b4:
					if (!flag)
					{
						continue;
					}
					result = enumerator.Current;
					num = 10;
					ex2 = null;
					break;
				}
				enumerator.Dispose();
				if (ex2 == null)
				{
					if (num == 11)
					{
						result = default;
					}
					return result;
				}
				throw ex2;
			}
			paramName = "predicate";
		}
		else
		{
			paramName = "source";
		}
		throw new global::System.ArgumentNullException(paramName);
	}

	public static global::System.Collections.Generic.KeyValuePair<TKey, TSource> FirstOrDefault<TKey, TSource>(this global::System.Collections.Generic.Dictionary<TKey, TSource> source, global::System.Func<global::System.Collections.Generic.KeyValuePair<TKey, TSource>, bool> predicate)
	{
		string paramName;
		if (source != null)
		{
			if (predicate != null)
			{
				global::System.Collections.Generic.Dictionary<TKey, TSource>.Enumerator enumerator = source.GetEnumerator();
				global::System.Exception ex2;
				global::System.Collections.Generic.KeyValuePair<TKey, TSource> result;
				int num;
				while (true)
				{
					bool flag;
					try
					{
						if (enumerator.MoveNext())
						{
							flag = predicate(enumerator.Current);
							goto IL_00af;
						}
					}
					catch (global::System.Exception ex)
					{
						ex2 = ex;
						result = default;
						num = 0;
						break;
					}
					result = default;
					num = 11;
					ex2 = null;
					break;
					IL_00af:
					if (!flag)
					{
						continue;
					}
					result = enumerator.Current;
					num = 10;
					ex2 = null;
					break;
				}
				enumerator.Dispose();
				if (ex2 == null)
				{
					if (num == 11)
					{
						result = default;
					}
					return result;
				}
				throw ex2;
			}
			paramName = "predicate";
		}
		else
		{
			paramName = "source";
		}
		throw new global::System.ArgumentNullException(paramName);
	}

	public static T Last<T>(this T[] source)
	{
		global::System.SystemException ex;
		if (source != null)
		{
			int num = source.Length;
			if (num != 0)
			{
				if (num == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				return source[num + -1];
			}
			ex = new global::System.InvalidOperationException();
		}
		else
		{
			ex = new global::System.ArgumentNullException("source");
		}
		throw ex;
	}

	public static T Last<T>(this T[] source, global::System.Func<T, bool> predicate)
	{
		//IL_0092: Expected VT, but got Obj
		global::System.SystemException ex;
		if (source != null)
		{
			if (predicate != null)
			{
				int num = source.Length;
				while (num + -1 >= 0)
				{
					if (!predicate(source[num + -1]))
					{
						num += -1;
						continue;
					}
					return source[num + -1];
				}
				ex = new global::System.InvalidOperationException();
			}
			else
			{
				ex = new global::System.ArgumentNullException("predicate");
			}
		}
		else
		{
			ex = new global::System.ArgumentNullException("source");
		}
		throw ex;
	}

	public static T Last<T>(this global::System.Collections.Generic.List<T> source)
	{
		global::System.SystemException ex;
		if (source != null)
		{
			int count = source.Count;
			if (count != 0)
			{
				return source[count + -1];
			}
			ex = new global::System.InvalidOperationException();
		}
		else
		{
			ex = new global::System.ArgumentNullException("source");
		}
		throw ex;
	}

	public static global::System.Collections.Generic.KeyValuePair<TKey, TValue> Last<TKey, TValue>(this global::System.Collections.Generic.Dictionary<TKey, TValue> source)
	{
		global::System.Collections.Generic.Dictionary<TKey, TValue>.Enumerator enumerator = default;
		global::System.Collections.Generic.KeyValuePair<TKey, TValue> keyValuePair = default;
		keyValuePair = default;
		global::System.SystemException ex;
		if (source != null)
		{
			if (source.Count != 0)
			{
				using global::System.Collections.Generic.Dictionary<TKey, TValue>.Enumerator enumerator2 = source.GetEnumerator();
				if (enumerator2.MoveNext())
				{
					do
					{
						keyValuePair = enumerator2.Current;
					}
					while (enumerator2.MoveNext());
					return keyValuePair;
				}
			}
			ex = new global::System.InvalidOperationException();
		}
		else
		{
			ex = new global::System.ArgumentNullException("source");
		}
		throw ex;
	}

	public static T LastOrDefault<T>(this T[] source)
	{
		if (source != null)
		{
			int num = source.Length;
			if (num != 0)
			{
				if (num == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				return source[num + -1];
			}
			return default;
		}
		throw new global::System.ArgumentNullException("source");
	}

	public static T LastOrDefault<T>(this T[] source, global::System.Func<T, bool> predicate)
	{
		//IL_0092: Expected VT, but got Obj
		string paramName;
		if (source != null)
		{
			if (predicate != null)
			{
				int num = source.Length;
				while (num + -1 >= 0)
				{
					if (!predicate(source[num + -1]))
					{
						num += -1;
						continue;
					}
					return source[num + -1];
				}
				return default;
			}
			paramName = "predicate";
		}
		else
		{
			paramName = "source";
		}
		throw new global::System.ArgumentNullException(paramName);
	}

	public static T LastOrDefault<T>(this global::System.Collections.Generic.List<T> source)
	{
		if (source != null)
		{
			int count = source.Count;
			if (count != 0)
			{
				return source[count + -1];
			}
			return default;
		}
		throw new global::System.ArgumentNullException("source");
	}

	public static T LastOrDefault<T>(this global::System.Collections.Generic.List<T> source, global::System.Func<T, bool> predicate)
	{
		//IL_0095: Expected VT, but got Obj
		string paramName;
		if (source != null)
		{
			if (predicate != null)
			{
				int num = source.Count;
				while (num + -1 >= 0)
				{
					if (!predicate(source[num + -1]))
					{
						num += -1;
						continue;
					}
					return source[num + -1];
				}
				return default;
			}
			paramName = "predicate";
		}
		else
		{
			paramName = "source";
		}
		throw new global::System.ArgumentNullException(paramName);
	}

	public static bool SequenceEqual<TSource>(this global::System.Collections.Generic.List<TSource> first, global::System.Collections.Generic.List<TSource> second)
	{
		string paramName;
		if (first != null)
		{
			if (second != null)
			{
				if (first.Count == second.Count)
				{
					return first.SequenceEqual(second, null);
				}
				return false;
			}
			paramName = "second";
		}
		else
		{
			paramName = "first";
		}
		throw new global::System.ArgumentNullException(paramName);
	}

	public static bool SequenceEqual<TSource>(this global::System.Collections.Generic.List<TSource> first, global::System.Collections.Generic.List<TSource> second, global::System.Collections.Generic.IEqualityComparer<TSource> comparer)
	{
		string paramName;
		global::System.Collections.Generic.IEqualityComparer<TSource> equalityComparer;
		if (comparer != null)
		{
			if (first == null)
			{
				paramName = "first";
				throw new global::System.ArgumentNullException(paramName);
			}
			equalityComparer = comparer;
		}
		else
		{
			global::System.Collections.Generic.EqualityComparer<TSource> equalityComparer2 = global::System.Collections.Generic.EqualityComparer<TSource>.Default;
			if (first == null)
			{
				paramName = "first";
				throw new global::System.ArgumentNullException(paramName);
			}
			equalityComparer = equalityComparer2;
		}
		if (second != null)
		{
			int count = first.Count;
			bool flag;
			if (count == second.Count)
			{
				if (count >= 1)
				{
					int num = 0;
					while (true)
					{
						flag = equalityComparer.Equals(first[num], second[num]);
						if (num + 1 == count || !flag)
						{
							break;
						}
						num++;
					}
				}
				else
				{
					flag = true;
				}
			}
			else
			{
				flag = false;
			}
			return flag;
		}
		paramName = "second";
		throw new global::System.ArgumentNullException(paramName);
	}
}
