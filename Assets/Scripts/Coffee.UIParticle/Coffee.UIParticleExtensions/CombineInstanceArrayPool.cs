using System;
using System.Collections.Generic;
using UnityEngine;

namespace Coffee.UIParticleExtensions
{
	internal static class CombineInstanceArrayPool
	{
		private static readonly global::System.Collections.Generic.Dictionary<int, global::UnityEngine.CombineInstance[]> s_Pool;

		public static void Init()
		{
			s_Pool.Clear();
		}

		static CombineInstanceArrayPool()
		{
			s_Pool = new global::System.Collections.Generic.Dictionary<int, global::UnityEngine.CombineInstance[]>();
		}

		public static global::UnityEngine.CombineInstance[] Get(global::System.Collections.Generic.List<global::UnityEngine.CombineInstance> src)
		{
			int count = src.Count;
			global::UnityEngine.CombineInstance[] array;
			if (s_Pool.TryGetValue(count, out var value))
			{
				array = value;
			}
			else
			{
				array = new global::UnityEngine.CombineInstance[count];
				s_Pool.Add(count, array);
			}
			if (src.Count >= 1)
			{
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.Mesh mesh = src[0].mesh;
				if (0u >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				int num = 0;
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					array[num].mesh = mesh;
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::UnityEngine.Matrix4x4 transform = src[num2].transform;
					if ((uint)num3 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[num].transform = transform;
					if (num3 + 1L >= src.Count)
					{
						return array;
					}
					mesh = src[num2 + 1].mesh;
					if ((uint)(num3 + 1L) >= (uint)array.Length)
					{
						break;
					}
					num = num2 + 1;
					num2++;
					num3++;
				}
				throw new global::System.IndexOutOfRangeException();
			}
			return array;
		}

		public static global::UnityEngine.CombineInstance[] Get(global::System.Collections.Generic.List<global::Coffee.UIParticleExtensions.CombineInstanceEx> src, int count)
		{
			global::UnityEngine.CombineInstance[] array;
			if (s_Pool.TryGetValue(count, out var value))
			{
				array = value;
			}
			else
			{
				array = new global::UnityEngine.CombineInstance[count];
				s_Pool.Add(count, array);
			}
			if (count >= 1)
			{
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				CombineInstanceEx combineInstanceEx = src[0];
				if (combineInstanceEx == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (0u >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				int num = 0;
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					global::UnityEngine.Mesh mesh = combineInstanceEx.mesh;
					array[num].mesh = mesh;
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::UnityEngine.Matrix4x4 transform = src[num2].transform;
					if ((uint)num3 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[num].transform = transform;
					if ((uint)count == num3 + 1L)
					{
						return array;
					}
					combineInstanceEx = src[num2 + 1];
					if (combineInstanceEx == null)
					{
						throw new global::System.NullReferenceException();
					}
					if ((uint)(num3 + 1L) >= (uint)array.Length)
					{
						break;
					}
					num = num2 + 1;
					num2++;
					num3++;
				}
				throw new global::System.IndexOutOfRangeException();
			}
			return array;
		}
	}
}
