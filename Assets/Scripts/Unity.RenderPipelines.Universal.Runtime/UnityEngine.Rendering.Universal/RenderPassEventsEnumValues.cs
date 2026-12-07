using System;
using System.Collections;

namespace UnityEngine.Rendering.Universal
{
	internal static class RenderPassEventsEnumValues
	{
		public static int[] values;

		static RenderPassEventsEnumValues()
		{
			global::System.Array array = global::System.Enum.GetValues(typeof(RenderPassEvent));
			values = new int[array.Length];
			global::System.Collections.IEnumerator enumerator = array.GetEnumerator();
			try
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					if (!enumerator.MoveNext())
					{
						return;
					}
					object current = enumerator.Current;
					if (current == null)
					{
						throw new global::System.NullReferenceException();
					}
					int reference = (int)current;
					int[] array2 = values;
					if ((uint)num >= (uint)array2.Length)
					{
						break;
					}
					array2[(nint)num2] = reference;
					num2 = (uint)(num + 1);
					num++;
				}
				throw new global::System.IndexOutOfRangeException();
			}
			finally
			{
				global::System.IDisposable disposable = enumerator as global::System.IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
		}
	}
}
