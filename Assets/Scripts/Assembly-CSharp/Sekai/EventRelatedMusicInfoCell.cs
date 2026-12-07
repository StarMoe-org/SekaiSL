using System;
using System.Runtime.CompilerServices;
using System.Threading;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public sealed class EventRelatedMusicInfoCell : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh musicTitleText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader jacketThumbnailLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton cellButton;

		private int cachedMusicId;

		public event global::System.Action<int> CellClicked;

		public void Setup(int musicId)
		{
			cachedMusicId = musicId;
			LoadJacket();
			this.CellClicked = null;
			cellButton.onClick.RemoveAllListeners();
			cellButton.onClick.AddListener(OnClickCell);
		}

		private void LoadJacket()
		{
			if (cachedMusicId == 0)
			{
				return;
			}
			MasterMusicAllModel masterMusicAllModel = new MasterMusicAllModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(cachedMusicId));
			if (masterMusicAllModel != null)
			{
				(string, string) jacketResourceInfo = MusicUtility.GetJacketResourceInfo(masterMusicAllModel);
				musicTitleText.text = masterMusicAllModel.Music.Title;
				global::Sekai.UI.UITextureLoader uITextureLoader = jacketThumbnailLoader;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(LruAssetCache).TypeHandle);
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(LruAssetCache).TypeHandle);
				if (uITextureLoader is null)
				{
					throw new global::System.NullReferenceException();
				}
				uITextureLoader.Load(lruCache: LruAssetCache.MusicJacket, assetBundleName: jacketResourceInfo.Item1, fileName: jacketResourceInfo.Item2);
			}
			else
			{
				global::CP.LogUtility.LogError($"{cachedMusicId}に該当するMasterMusicAllが存在しません。");
			}
		}

		private void OnEnable()
		{
			LoadJacket();
		}

		private void OnDisable()
		{
			jacketThumbnailLoader.Unload();
		}

		private void OnClickCell()
		{
			this.CellClicked?.Invoke(cachedMusicId);
		}
	}
}
