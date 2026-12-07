using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CP;
using UnityEngine;

namespace Sekai
{
	public class BaseMusicSelectJacket : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		protected UIPartsThumbnail jacket;

		private global::System.Collections.Generic.HashSet<string> cacheJacketNames = new global::System.Collections.Generic.HashSet<string>();

		public void Setup(MusicItemData data)
		{
			(string, string) jacketResourceInfo = MusicUtility.GetJacketResourceInfo(new MasterMusicAllModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(data.MusicId)));
			UIPartsThumbnail uIPartsThumbnail = jacket;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(LruAssetCache).TypeHandle);
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(LruAssetCache).TypeHandle);
			uIPartsThumbnail.Load(lruCache: LruAssetCache.MusicJacket, bundleName: jacketResourceInfo.Item1, fileName: jacketResourceInfo.Item2);
			MasterMusicVocalModel vocalData = data.VocalData;
			cacheJacketNames.Add(vocalData.AssetBundleName);
		}

		public void UnLoad()
		{
			jacket.Unload();
			cacheJacketNames.Clear();
		}
	}
}
