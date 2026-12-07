using System;
using System.Collections.Generic;
using UnityEngine;

namespace Coffee.UISoftMask
{
	internal static class MaterialCache
	{
		private static readonly global::System.Collections.Generic.Dictionary<global::UnityEngine.Hash128, global::Coffee.UISoftMask.MaterialEntry> s_MaterialMap = new global::System.Collections.Generic.Dictionary<global::UnityEngine.Hash128, global::Coffee.UISoftMask.MaterialEntry>();

		public static global::UnityEngine.Material Register(global::UnityEngine.Material material, global::UnityEngine.Hash128 hash, global::System.Action<global::UnityEngine.Material> onModify)
		{
			global::UnityEngine.Hash128 key = hash;
			global::UnityEngine.Material result;
			if (!key.isValid)
			{
				result = null;
			}
			else
			{
				MaterialEntry materialEntry;
				if (s_MaterialMap.TryGetValue(key, out var value))
				{
					materialEntry = value;
				}
				else
				{
					materialEntry = new MaterialEntry();
					global::UnityEngine.Material material2 = new global::UnityEngine.Material(material);
					material2.hideFlags = global::UnityEngine.HideFlags.HideAndDontSave;
					materialEntry.material = material2;
					onModify(materialEntry.material);
					s_MaterialMap.Add(key, materialEntry);
				}
				int referenceCount = materialEntry.referenceCount;
				result = materialEntry.material;
				materialEntry.referenceCount = referenceCount + 1;
			}
			return result;
		}

		public static void Unregister(global::UnityEngine.Hash128 hash)
		{
			global::UnityEngine.Hash128 key = hash;
			if (key.isValid && s_MaterialMap.TryGetValue(key, out var value))
			{
				int referenceCount = value.referenceCount;
				value.referenceCount = referenceCount + -1;
				if (referenceCount + -1 <= 0)
				{
					value.Release();
					bool flag = s_MaterialMap.Remove(key);
				}
			}
		}
	}
}
