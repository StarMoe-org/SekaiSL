using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using UnityEngine;

namespace Sekai.UI.Dialog.MusicDetail
{
	public sealed class VocalVersionPage : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform listViewContentRoot;

		

		public void Initialize(int musicId, global::System.Action cellTap)
		{
			global::System.Linq.IOrderedEnumerable<global::Sekai.MasterMusicVocalModel> orderedEnumerable = new global::Sekai.MasterMusicAllModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(musicId)).MusicVocals.OrderBy((global::Sekai.MasterMusicVocalModel i) => i.Seq);
			global::Sekai.UserMusic[] userMusics = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicList.userMusics;
			foreach (global::Sekai.MasterMusicVocalModel vocal in orderedEnumerable)
			{
				if (vocal.IsStreamingLiveVersion)
				{
					continue;
				}
				
				
				if (vocal.MusicVocalType != global::Sekai.MusicVocalType.another_vocal)
				{
					continue;
				}
				global::Sekai.MasterReleaseCondition masterReleaseCondition = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterReleaseCondition(vocal.ReleaseConditionId);
				global::Sekai.UserMusic userMusic = userMusics.FirstOrDefault((global::Sekai.UserMusic i) => i.musicId == musicId);
				if (userMusic != null)
				{
					global::System.Collections.Generic.IReadOnlyList<global::Sekai.UserMusicVocal> userMusicVocals = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMusicVocals(userMusic.musicId);
					if (userMusicVocals == null || userMusicVocals.All((global::Sekai.UserMusicVocal i) =>
					{
						global::Sekai.MasterMusicVocalModel masterMusicVocalModel = vocal;
						return i.musicVocalId != masterMusicVocalModel.Id;
					}))
					{
						
					}
				}
				else
				{
					
				}
			}
		}
	}
}
