using System;
using System.Collections.Generic;
using CP;
using Sekai.ScreenLayerExtention;

namespace Sekai
{
	public class OutGameBackgroundPlayer : global::Sekai.ScreenLayerExtention.IBackgroundChanger
	{
		private global::System.Collections.Generic.Dictionary<int, global::System.Action> backgroundMap;

		public OutGameBackgroundPlayer()
		{
			backgroundMap = new global::System.Collections.Generic.Dictionary<int, global::System.Action>();
			backgroundMap.Add(1, ChangeNone);
			backgroundMap.Add(2, ChangeCommon);
			backgroundMap.Add(3, ChangeRankLive);
			backgroundMap.Add(4, ChangeMusicSelect);
			backgroundMap.Add(5, ChangeStory);
			backgroundMap.Add(6, ChangeNoteBorder);
			backgroundMap.Add(7, ChangeLiveResult);
			backgroundMap.Add(8, ChangeLiveLoading);
			backgroundMap.Add(9, GachaResult);
			backgroundMap.Add(10, ChangeMysekaiCommon);
			backgroundMap.Add(11, ChangeMusicScoreMaker);
		}

		public void Show(ScreenLayerBackgroundType bgType)
		{
			if (bgType != ScreenLayerBackgroundType.Unrelated)
			{
				backgroundMap[(int)bgType]();
			}
		}

		private void ChangeNone()
		{
			ScreenManager.Instance.HideBackground();
		}

		private void ChangeCommon()
		{
			ScreenManager.Instance.ShowBackground(ScreenLayerBackground.BackgroundType.Common);
		}

		private void ChangeMysekaiCommon()
		{
			ScreenManager.Instance.ShowBackground(ScreenLayerBackground.BackgroundType.MysekaiCommon);
		}

		private void ChangeRankLive()
		{
			ScreenManager.Instance.ShowBackground(ScreenLayerBackground.BackgroundType.RankLive);
		}

		private void ChangeMusicSelect()
		{
			ScreenManager.Instance.ShowBackground(ScreenLayerBackground.BackgroundType.MusicSelect);
		}

		private void ChangeStory()
		{
			ScreenManager.Instance.ShowBackgroundSync(AssetBundleNames.GetStoryBackgroundName("story-top"), "bg_sekai_unit");
		}

		private void ChangeNoteBorder()
		{
			ScreenManager.Instance.ShowBackground(ScreenLayerBackground.BackgroundType.NoteBorder);
		}

		private void ChangeLiveLoading()
		{
			ScreenManager.Instance.ShowBackground(ScreenLayerBackground.BackgroundType.LiveLoading);
		}

		private void GachaResult()
		{
			ScreenManager.Instance.ShowBackgroundSync("gacha/bg", "bg_gacha_result", null, ScreenLayerBackground.BackgroundType.GachaResult);
		}

		private void ChangeLiveResult()
		{
			LiveBootDataBase liveBootDataBase;
			switch (ScreenManager.Instance.GetCurrentUIScreenType())
			{
			default:
				return;
			case MenuScreenType.RankLiveResult:
				
				break;
			case MenuScreenType.CheerfulCarnivalResult:
				
				break;
			case MenuScreenType.ChallengeLiveResult:
				liveBootDataBase = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.ChallengeLiveBootData;
				break;
			case MenuScreenType.MultiLiveResult:
				
				break;
			case MenuScreenType.FreeLiveResult:
				liveBootDataBase = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.FreeLiveBootData;
				break;
			}
			
			int? num = null;
			
			if (num.HasValue)
			{
				string resultBackGroundBundleName = AssetBundleNames.GetResultBackGroundBundleName(num.Value);
				string resultBackGroundFileName = AssetBundleNames.GetResultBackGroundFileName(num.Value);
				ScreenManager.Instance.ShowBackgroundSync(resultBackGroundBundleName, resultBackGroundFileName);
			}
		}

		private void ChangeMusicScoreMaker()
		{
			string resultBackGroundBundleName = AssetBundleNames.GetResultBackGroundBundleName(1);
			string resultBackGroundFileName = AssetBundleNames.GetResultBackGroundFileName(1);
			ScreenManager.Instance.ShowBackgroundSync(resultBackGroundBundleName, resultBackGroundFileName, null, ScreenLayerBackground.BackgroundType.MusicScoreMaker);
		}
	}
}
