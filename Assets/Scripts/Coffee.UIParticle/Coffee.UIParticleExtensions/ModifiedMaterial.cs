using System.Collections.Generic;
using UnityEngine;

namespace Coffee.UIParticleExtensions
{
	internal class ModifiedMaterial
	{
		private class MatEntry
		{
			public global::UnityEngine.Material baseMat;

			public global::UnityEngine.Material customMat;

			public int count;

			public global::UnityEngine.Texture texture;

			public int id;
		}

		private static readonly global::System.Collections.Generic.List<global::Coffee.UIParticleExtensions.ModifiedMaterial.MatEntry> s_Entries = new global::System.Collections.Generic.List<global::Coffee.UIParticleExtensions.ModifiedMaterial.MatEntry>();

		public static global::UnityEngine.Material Add(global::UnityEngine.Material baseMat, global::UnityEngine.Texture texture, int id)
		{
			for (int num = 0; num < s_Entries.Count; num++)
			{
				MatEntry matEntry = s_Entries[num];
				if (!(matEntry.baseMat != baseMat) && !(matEntry.texture != texture) && matEntry.id == id)
				{
					matEntry.count++;
					return matEntry.customMat;
				}
			}
			MatEntry matEntry2 = new MatEntry();
			matEntry2.count = 1;
			matEntry2.baseMat = baseMat;
			matEntry2.texture = texture;
			matEntry2.id = id;
			matEntry2.customMat = new global::UnityEngine.Material(baseMat);
			matEntry2.customMat.hideFlags = global::UnityEngine.HideFlags.HideAndDontSave;
			if ((bool)texture)
			{
				matEntry2.customMat.mainTexture = texture;
			}
			s_Entries.Add(matEntry2);
			return matEntry2.customMat;
		}

		public static void Remove(global::UnityEngine.Material customMat)
		{
			if (!customMat)
			{
				return;
			}
			int num = 0;
			MatEntry matEntry;
			while (true)
			{
				if (num >= s_Entries.Count)
				{
					return;
				}
				matEntry = s_Entries[num];
				if (!(matEntry.customMat != customMat))
				{
					break;
				}
				num++;
			}
			int count = matEntry.count;
			matEntry.count = count + -1;
			if (count == 1)
			{
				DestroyImmediate(matEntry.customMat);
				matEntry.baseMat = null;
				matEntry.texture = null;
				s_Entries.RemoveAt(num);
			}
		}

		private static void DestroyImmediate(global::UnityEngine.Object obj)
		{
			if ((bool)obj)
			{
				if (global::UnityEngine.Application.isEditor)
				{
					global::UnityEngine.Object.DestroyImmediate(obj);
				}
				else
				{
					global::UnityEngine.Object.Destroy(obj);
				}
			}
		}
	}
}
