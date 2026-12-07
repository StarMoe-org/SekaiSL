using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CP;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsGroupMusicDifficultyClearStatus : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		protected MusicDifficultyClearStatusInfo[] _difficultyClearStatusInfoArray;

		public void Setup(MusicViewDataBase viewData)
		{
			MusicDifficultyClearStatusInfo[] difficultyClearStatusInfoArray = _difficultyClearStatusInfoArray;
			if (difficultyClearStatusInfoArray.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				difficultyClearStatusInfoArray[(nint)num].Setup(viewData);
				if (num2 + 1 >= difficultyClearStatusInfoArray.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void Setup(global::Sekai.UI.MusicSelectCellBase.ViewData viewData)
		{
			MusicDifficultyClearStatusInfo[] difficultyClearStatusInfoArray = _difficultyClearStatusInfoArray;
			if (difficultyClearStatusInfoArray.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				difficultyClearStatusInfoArray[(nint)num].Setup(viewData);
				if (num2 + 1 >= difficultyClearStatusInfoArray.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void Setup(MasterMusicAllModel masterMusicAllModel)
		{
			MusicDifficultyClearStatusInfo[] difficultyClearStatusInfoArray = _difficultyClearStatusInfoArray;
			if (difficultyClearStatusInfoArray.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				MusicDifficultyClearStatusInfo musicDifficultyClearStatusInfo = difficultyClearStatusInfoArray[(nint)num];
				musicDifficultyClearStatusInfo.Setup(masterMusicAllModel, MusicUtility.GetClearStatus(masterMusicAllModel, musicDifficultyClearStatusInfo.MusicDifficulty));
				if (num2 + 1 >= difficultyClearStatusInfoArray.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void Setup(MasterMusicAllModel masterMusicAllModel, global::System.Collections.Generic.Dictionary<global::Sekai.MusicDifficulty, global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> selectedCustomMusicScoreDic)
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.MusicClearStatus> customScoreClearStatusDic = BuildCustomScoreClearStatusDic();
			MusicDifficultyClearStatusInfo[] difficultyClearStatusInfoArray = _difficultyClearStatusInfoArray;
			if (difficultyClearStatusInfoArray.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				difficultyClearStatusInfoArray[(nint)num].Setup(masterMusicAllModel, selectedCustomMusicScoreDic, customScoreClearStatusDic);
				if (num2 + 1 >= difficultyClearStatusInfoArray.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private static global::System.Collections.Generic.Dictionary<string, global::Sekai.MusicClearStatus> BuildCustomScoreClearStatusDic()
		{
			global::System.Collections.Generic.Dictionary<string, global::Sekai.MusicClearStatus> dictionary = new global::System.Collections.Generic.Dictionary<string, global::Sekai.MusicClearStatus>();
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> userCustomMusicScorePublisheds = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userCustomMusicScorePublisheds;
			if (userCustomMusicScorePublisheds != null)
			{
				foreach (global::Sekai.ApiData.UserCustomMusicScorePublishedResponse item in userCustomMusicScorePublisheds)
				{
					if (item != null && !string.IsNullOrEmpty(item.userCustomMusicScoreId))
					{
						dictionary[item.userCustomMusicScoreId] = item.GetClearStatus();
					}
				}
			}
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userCustomMusicScoreBookmarks != null)
			{
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse> userCustomMusicScoreBookmarkList = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userCustomMusicScoreBookmarks.userCustomMusicScoreBookmarkList;
				if (userCustomMusicScoreBookmarkList != null)
				{
					foreach (global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse item2 in userCustomMusicScoreBookmarkList)
					{
						if (item2 != null)
						{
							global::Sekai.ApiData.UserCustomMusicScorePublishedResponse userCustomMusicScorePublished = item2.userCustomMusicScorePublished;
							if (userCustomMusicScorePublished != null && !string.IsNullOrEmpty(userCustomMusicScorePublished.userCustomMusicScoreId) && !dictionary.ContainsKey(userCustomMusicScorePublished.userCustomMusicScoreId))
							{
								dictionary[userCustomMusicScorePublished.userCustomMusicScoreId] = userCustomMusicScorePublished.GetClearStatus();
							}
						}
					}
				}
				global::System.Collections.Generic.List<global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedBookmarkResponse> customMusicScoreOfficialCreatorBookmarkList = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userCustomMusicScoreBookmarks.customMusicScoreOfficialCreatorBookmarkList;
				if (customMusicScoreOfficialCreatorBookmarkList != null)
				{
					foreach (global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedBookmarkResponse item3 in customMusicScoreOfficialCreatorBookmarkList)
					{
						if (item3 != null)
						{
							global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedResponse customMusicScoreOfficialCreatorPublished = item3.customMusicScoreOfficialCreatorPublished;
							if (customMusicScoreOfficialCreatorPublished != null && !string.IsNullOrEmpty(customMusicScoreOfficialCreatorPublished.customMusicScoreId) && !dictionary.ContainsKey(customMusicScoreOfficialCreatorPublished.customMusicScoreId))
							{
								string customMusicScoreId = customMusicScoreOfficialCreatorPublished.customMusicScoreId;
								string playResult = customMusicScoreOfficialCreatorPublished.playResult;
								global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
								dictionary[customMusicScoreId] = MusicUtility.GetClearStatusFromPlayResult(playResult);
							}
						}
					}
				}
			}
			return dictionary;
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}
	}
}
