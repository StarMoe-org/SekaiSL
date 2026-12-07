using System;
using System.Collections.Generic;
using CP;
using Sekai.ScreenLayerExtention;

namespace Sekai
{
	public class OutGameBgmPlayer : global::Sekai.ScreenLayerExtention.IBgmPlayer
	{
		private global::System.Collections.Generic.Dictionary<int, global::System.Action> PlayMap;

		public OutGameBgmPlayer()
		{
			PlayMap = new global::System.Collections.Generic.Dictionary<int, global::System.Action>();
			PlayMap.Add(1, Silence);
			PlayMap.Add(2, PlayArea);
			PlayMap.Add(3, PlayGacha);
			PlayMap.Add(4, PlayMultiLive);
			PlayMap.Add(5, PlayLiveResult);
			PlayMap.Add(6, PlayCustomProfile);
			PlayMap.Add(7, PlayRankLiveTop);
			PlayMap.Add(8, PlayRankLiveFixMatch);
			PlayMap.Add(9, PlayMusicScoreMaker);
		}

		public void Play(ScreenLayerBgmType bgmType)
		{
			if (bgmType != ScreenLayerBgmType.Unrelated)
			{
				PlayMap[(int)bgmType]();
			}
		}

		private void Silence()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopBGM(0.25f);
		}

		private void PlayArea()
		{
			OutGameController.Instance.PlayBgm(OutGameController.OutGameBgmType.Area);
		}

		private void PlayGacha()
		{
			OutGameController.Instance.PlayBgm(OutGameController.OutGameBgmType.Gacha);
		}

		private void PlayMultiLive()
		{
			OutGameController.Instance.PlayBgm(OutGameController.OutGameBgmType.MultiLiveMatching);
		}

		private void PlayLiveResult()
		{
			OutGameController.Instance.PlayBgm(OutGameController.OutGameBgmType.LiveResult);
		}

		private void PlayCustomProfile()
		{
			OutGameController.Instance.PlayBgm(OutGameController.OutGameBgmType.CustomProfile);
		}

		private void PlayRankLiveTop()
		{
			OutGameController.Instance.PlayBgm(OutGameController.OutGameBgmType.RankLiveTop);
		}

		private void PlayRankLiveFixMatch()
		{
			OutGameController.Instance.PlayBgm(OutGameController.OutGameBgmType.RankLiveFixMatch);
		}

		private void PlayMusicScoreMaker()
		{
			OutGameController.Instance.PlayBgm(OutGameController.OutGameBgmType.MusicScoreMaker);
		}
	}
}
