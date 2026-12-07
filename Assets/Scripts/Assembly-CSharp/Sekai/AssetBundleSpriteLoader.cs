using System;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class AssetBundleSpriteLoader : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		public struct Element
		{
			public string assetbundleName;

			public string resourceName;

			public global::Sekai.UI.CustomImage image;
		}

		public enum LoadTiming
		{
			Awake,
			OnEnable
		}

		public enum DisposeTiming
		{
			OnDestroy,
			OnDisable
		}

		[global::UnityEngine.SerializeField]
		private LoadTiming loadTiming;

		[global::UnityEngine.SerializeField]
		private DisposeTiming disposeTiming;

		[global::UnityEngine.SerializeField]
		private Element[] targets;

		private void Awake()
		{
			if (loadTiming == LoadTiming.Awake)
			{
				Load();
			}
		}

		private void OnEnable()
		{
			if (loadTiming == LoadTiming.OnEnable)
			{
				Load();
			}
		}

		private void OnDisable()
		{
			if (disposeTiming == DisposeTiming.OnDisable)
			{
				Dispose();
			}
		}

		private void OnDestroy()
		{
			if (disposeTiming == DisposeTiming.OnDestroy)
			{
				Dispose();
			}
		}

		private void Load()
		{
			Element[] array = targets;
			if (array == null)
			{
				return;
			}
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				if ((uint)num2 >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				string assetbundleName = array[(nint)num3].assetbundleName;
				string resourceName = array[(nint)num3].resourceName;
				array[(nint)num3].image.sprite = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(assetbundleName).LoadResource<global::UnityEngine.Sprite>(resourceName);
				num = array.Length;
				if (num2 + 1 >= num)
				{
					break;
				}
				num2++;
				num3++;
			}
		}

		private void Dispose()
		{
			Element[] array = targets;
			if (array == null || array.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				string assetbundleName = array[(nint)num].assetbundleName;
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(assetbundleName);
				if (num + 1L >= array.Length)
				{
					break;
				}
				num++;
			}
		}
	}
}
