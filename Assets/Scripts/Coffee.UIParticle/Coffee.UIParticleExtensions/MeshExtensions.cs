using System;
using UnityEngine;

namespace Coffee.UIParticleExtensions
{
	internal static class MeshExtensions
	{
		public static void Clear(this global::UnityEngine.CombineInstance[] self)
		{
			int num = self.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				MeshPool.Return(self[(nint)num2].mesh);
				if ((uint)num2 >= (uint)self.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				self[(nint)num2].mesh = null;
				int num4 = self.Length;
				if (num2 + 1L >= num4)
				{
					break;
				}
				num2++;
				num3 = (uint)num4;
			}
		}
	}
}
