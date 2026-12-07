using System;
using System.Collections.Generic;

namespace UiEffect
{
	public static class UiEffectListPool<T>
	{
		private static readonly UiEffectObjectPool<global::System.Collections.Generic.List<T>> s_ListPool = new UiEffectObjectPool<global::System.Collections.Generic.List<T>>(null, (global::System.Collections.Generic.List<T> l) =>
		{
			if (l == null)
			{
				throw new global::System.NullReferenceException();
			}
			l.Clear();
		});

		public static global::System.Collections.Generic.List<T> Get()
		{
			UiEffectObjectPool<global::System.Collections.Generic.List<T>> uiEffectObjectPool = s_ListPool;
			if (uiEffectObjectPool == null)
			{
				throw new global::System.NullReferenceException();
			}
			return uiEffectObjectPool.Get();
		}

		public static void Release(global::System.Collections.Generic.List<T> toRelease)
		{
			s_ListPool.Release(toRelease);
		}
	}
}
