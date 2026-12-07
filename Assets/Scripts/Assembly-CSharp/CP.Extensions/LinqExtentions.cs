using System;
using System.Collections.Generic;
using System.Linq;

namespace CP.Extensions
{
	public static class LinqExtentions
	{
		public static global::System.Linq.IOrderedEnumerable<T> NaturallyOrderBy<T>(this global::System.Collections.Generic.IEnumerable<T> Source, global::System.Func<T, string> KeySelector)
		{
			return Source.OrderBy(KeySelector, global::CP.NaturalComparer.Default);
		}

		public static global::System.Linq.IOrderedEnumerable<string> NaturallyOrderBy(this global::System.Collections.Generic.IEnumerable<string> Source)
		{
			return Source.OrderBy((string p) => p, global::CP.NaturalComparer.Default);
		}

		public static global::System.Linq.IOrderedEnumerable<T> NaturallyOrderByDescending<T>(this global::System.Collections.Generic.IEnumerable<T> Source, global::System.Func<T, string> KeySelector)
		{
			return Source.OrderByDescending(KeySelector, global::CP.NaturalComparer.Default);
		}

		public static global::System.Linq.IOrderedEnumerable<string> NaturallyOrderByDescending(this global::System.Collections.Generic.IEnumerable<string> Source)
		{
			return Source.OrderByDescending((string p) => p, global::CP.NaturalComparer.Default);
		}

		public static global::System.Linq.IOrderedEnumerable<T> NaturallyThenBy<T>(this global::System.Linq.IOrderedEnumerable<T> Source, global::System.Func<T, string> KeySelector)
		{
			return Source.ThenBy(KeySelector, global::CP.NaturalComparer.Default);
		}

		public static global::System.Linq.IOrderedEnumerable<string> NaturallyThenBy(this global::System.Linq.IOrderedEnumerable<string> Source)
		{
			return Source.ThenBy((string p) => p, global::CP.NaturalComparer.Default);
		}

		public static global::System.Linq.IOrderedEnumerable<T> NaturallyThenByDescending<T>(this global::System.Linq.IOrderedEnumerable<T> Source, global::System.Func<T, string> KeySelector)
		{
			return Source.ThenByDescending(KeySelector, global::CP.NaturalComparer.Default);
		}

		public static global::System.Linq.IOrderedEnumerable<string> NaturallyThenByDescending(this global::System.Linq.IOrderedEnumerable<string> Source)
		{
			return Source.ThenByDescending((string p) => p, global::CP.NaturalComparer.Default);
		}
	}
}
