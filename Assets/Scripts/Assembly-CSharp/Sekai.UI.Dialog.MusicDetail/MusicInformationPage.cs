using System;
using System.Runtime.CompilerServices;
using CP;
using UnityEngine;

namespace Sekai.UI.Dialog.MusicDetail
{
	public sealed class MusicInformationPage : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader thumbnailLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsMVIconGroup mvIconGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh titleText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh artistNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh composerText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh lyricistText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh arrangerText;

		public void Initialize(int musicId)
		{
			global::Sekai.MasterMusicAllModel masterMusicAllModel = new global::Sekai.MasterMusicAllModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(musicId));
			(string, string) jacketResourceInfo = global::Sekai.MusicUtility.GetJacketResourceInfo(masterMusicAllModel);
			global::Sekai.UI.UITextureLoader uITextureLoader = thumbnailLoader;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.LruAssetCache).TypeHandle);
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.LruAssetCache).TypeHandle);
			if (uITextureLoader is null)
			{
				throw new global::System.NullReferenceException();
			}
			uITextureLoader.Load(lruCache: global::Sekai.LruAssetCache.MusicJacket, assetBundleName: jacketResourceInfo.Item1, fileName: jacketResourceInfo.Item2);
			mvIconGroup.Setup(masterMusicAllModel);
			titleText.text = masterMusicAllModel.Music.Title;
			artistNameText.text = masterMusicAllModel.ArtistName;
			composerText.text = masterMusicAllModel.Music.Composer;
			lyricistText.text = masterMusicAllModel.Music.Lyricist;
			arrangerText.text = masterMusicAllModel.Music.Arranger;
		}
	}
}
