using CP;
using UnityEngine;

namespace Sekai
{
	public class LoadingLiveBackgroundView : LoadingBackgroundViewBase
	{
		protected override string BackgroundImagePath => "LiveResult/Images/bg_liveResult_test";

		protected override void Load()
		{
			LiveBootDataBase lastLiveBootData = ResultUtility.GetLastLiveBootData();
			string resultBackGroundBundleName = AssetBundleNames.GetResultBackGroundBundleName(lastLiveBootData.StageId);
			string resultBackGroundFileName = AssetBundleNames.GetResultBackGroundFileName(lastLiveBootData.StageId);
			_backgroundTexture2D = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle<global::UnityEngine.Texture2D>(resultBackGroundBundleName, resultBackGroundFileName);
		}
	}
}
