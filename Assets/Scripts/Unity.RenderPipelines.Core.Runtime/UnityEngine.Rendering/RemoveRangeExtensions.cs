using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using JetBrains.Annotations;

namespace UnityEngine.Rendering
{
	public static class RemoveRangeExtensions
	{
		[global::JetBrains.Annotations.MustUseReturnValueAttribute]
		[global::JetBrains.Annotations.CollectionAccessAttribute(global::JetBrains.Annotations.CollectionAccessType.ModifyExistingContent)]
		public static bool TryRemoveElementsInRange<TValue>([global::System.Diagnostics.CodeAnalysis.DisallowNullAttribute] this global::System.Collections.Generic.IList<TValue> list, int index, int count, [global::System.Diagnostics.CodeAnalysis.NotNullWhenAttribute(false)] out global::System.Exception error)
		{
			try
			{
				if (list != null && list is global::System.Collections.Generic.List<TValue>)
				{
					(list as global::System.Collections.Generic.List<TValue>).RemoveRange(index, count);
				}
				else
				{
					if ((uint)index >> 31 << 31 != 0)
					{
						throw new global::System.ArgumentOutOfRangeException("index");
					}
					if ((uint)count >> 31 << 31 != 0)
					{
						throw new global::System.ArgumentOutOfRangeException("count");
					}
					if (list.Count - index < count)
					{
						throw new global::System.ArgumentException("index and count do not denote a valid range of elements in the list");
					}
					if (count >= 1)
					{
						int num = count;
						while (true)
						{
							list.RemoveAt(index);
							if (num <= 1)
							{
								break;
							}
							num += -1;
						}
					}
				}
			}
			catch (global::System.Exception ex)
			{
				error = ex;
				return false;
			}
			error = null;
			return true;
		}
	}
}
