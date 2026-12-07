using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using JetBrains.Annotations;

namespace UnityEngine.Rendering
{
	public static class SwapCollectionExtensions
	{
		[global::JetBrains.Annotations.MustUseReturnValueAttribute]
		[global::JetBrains.Annotations.CollectionAccessAttribute(global::JetBrains.Annotations.CollectionAccessType.ModifyExistingContent)]
		public static bool TrySwap<TValue>([global::System.Diagnostics.CodeAnalysis.DisallowNullAttribute] this global::System.Collections.Generic.IList<TValue> list, int from, int to, [global::System.Diagnostics.CodeAnalysis.NotNullWhenAttribute(false)] out global::System.Exception error)
		{
			TValue val = default;
			TValue val2 = default;
			error = null;
			if (list != null)
			{
				if ((uint)from >> 31 << 31 == 0)
				{
					if (list.Count <= from)
					{
						error = new global::System.ArgumentOutOfRangeException("from");
					}
				}
				else
				{
					error = new global::System.ArgumentOutOfRangeException("from");
				}
				if ((uint)to >> 31 << 31 == 0)
				{
					if (list.Count <= to)
					{
						error = new global::System.ArgumentOutOfRangeException("to");
					}
				}
				else
				{
					error = new global::System.ArgumentOutOfRangeException("to");
				}
				if (error != null)
				{
					return false;
				}
				val = list[from];
				val2 = list[to];
				list[to] = val;
				list[from] = val2;
				return true;
			}
			error = new global::System.ArgumentNullException("list");
			if (error == null)
			{
				throw new global::System.NullReferenceException();
			}
			return false;
		}
	}
}
