using System;
using System.Collections.Generic;
using CP;

using UnityEngine;

namespace Sekai.Core.Live
{
	public class PraiseTextViewGroup : global::UnityEngine.MonoBehaviour
	{
		

		

		private const float THUMBNAIL_SIZE = 0.72f;

		

		public void Load()
		{
			
		}

		public void Execute(int index)
		{
			{
				global::UnityEngine.Debug.LogError($"player index: {index} の情報が登録されていません");
			}
		}

		public void Clear()
		{
			
		}

		public void Dispose()
		{
			
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(global::Sekai.AssetBundleNames.GetCharacterThumbnailName());
		}
	}
}
