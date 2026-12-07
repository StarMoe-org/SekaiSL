using System;
using System.Linq;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class StoryUnlockDialog : SubWindowDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage bannerImage;

		public override void OpenFromChain()
		{
			base.Open();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Open()
		{
		}

		public void Setup(MasterUnitStoryEpisode episode)
		{
			try
			{
				MasterUnitStoryEpisodeGroup masterUnitStoryEpisodeGroup = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStoryEpisodeGroup(episode.unitStoryEpisodeGroupId);
				string storyEpisodeImageName = AssetBundleNames.GetStoryEpisodeImageName(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitStory(masterUnitStoryEpisodeGroup.unit).chapters.Where((MasterUnitStoryChapter x) =>
				{
					MasterUnitStoryEpisode masterUnitStoryEpisode = episode;
					return x.chapterNo == masterUnitStoryEpisode.chapterNo;
				}).FirstOrDefault().assetbundleName);
				AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(storyEpisodeImageName);
				if (assetBundleLoader != null)
				{
					string assetbundleName = episode.assetbundleName;
					bannerImage.texture = assetBundleLoader.LoadResource<global::UnityEngine.Texture2D>(assetbundleName);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
			if (!IsChain)
			{
				base.Open();
			}
		}

		public void Setup(MasterUnitStoryEpisode episode, OpenSE se)
		{
			openSE = se;
			Setup(episode);
		}

		

		private void OnDownloadFinish(AssetManager.BundleElement el)
		{
			global::Sekai.UI.CustomRawImage customRawImage = bannerImage;
			if (customRawImage is null)
			{
				throw new global::System.NullReferenceException();
			}
			UnityEngine.Object loadedResource = el.LoadedResource;
			if (loadedResource is not null && !(loadedResource is global::UnityEngine.Texture2D))
			{
				throw new global::System.InvalidCastException();
			}
			customRawImage.texture = loadedResource as global::UnityEngine.Texture2D;
		}

		
	}
}
