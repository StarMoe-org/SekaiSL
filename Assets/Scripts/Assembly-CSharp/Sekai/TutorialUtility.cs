using System;
using CP;
using UnityEngine;

namespace Sekai
{
	public class TutorialUtility
	{
		public static void ShowTutorialSlide(string bundleName, global::System.Action onFinished)
		{
			TutorialSlideDialog tutorialSlideDialog = ShowTutorialSlideDialog();
			if (tutorialSlideDialog != null)
			{
				tutorialSlideDialog.Setup(bundleName, onFinished);
			}
		}

		public static bool ShowTutorialSlideByType(string slideType, global::System.Action onFinished, bool ignoreTopic = false)
		{
			if (ignoreTopic)
			{
				MasterRuleSlide masterRuleSlideByType = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRuleSlideByType(slideType);
				TutorialSlideDialog tutorialSlideDialog = ShowTutorialSlideDialog();
				if (!(tutorialSlideDialog != null))
				{
					return true;
				}
				tutorialSlideDialog.Setup(masterRuleSlideByType.assetbundleName, () =>
				{
					onFinished?.Invoke();
				});
				return true;
			}
			MasterTopic[] unreadRuleSlideTopics = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUnreadRuleSlideTopics();
			if (unreadRuleSlideTopics == null)
			{
				return false;
			}
			if (unreadRuleSlideTopics.Length >= 1)
			{
				long num = 0L;
				MasterTopic topic;
				MasterRuleSlide masterRuleSlide;
				while (true)
				{
					topic = unreadRuleSlideTopics[(nint)num];
					masterRuleSlide = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRuleSlide(topic.topicTypeId);
					if (masterRuleSlide.ruleSlideType == slideType)
					{
						break;
					}
					if (num + 1L < unreadRuleSlideTopics.Length)
					{
						num++;
						continue;
					}
					return false;
				}
				TutorialSlideDialog tutorialSlideDialog = ShowTutorialSlideDialog();
				if (!(tutorialSlideDialog != null))
				{
					return true;
				}
				tutorialSlideDialog.Setup(masterRuleSlide.assetbundleName, () =>
				{
					UIUtility.ExecuteTopicAPI(topic);
					onFinished?.Invoke();
				});
				return true;
			}
			return false;
		}

		private static TutorialSlideDialog ShowTutorialSlideDialog()
		{
			return ScreenManager.Instance.Show2ButtonDialog<TutorialSlideDialog>(DialogType.TutorialSlideDialog, null, null, DisplayLayerType.Layer_Dialog, DialogSize.Manual, allowCloseExternal: false);
		}

		public static bool IsUnreadRuleSlideTopic(string type)
		{
			MasterTopic[] unreadRuleSlideTopics = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUnreadRuleSlideTopics();
			int num = unreadRuleSlideTopics.Length;
			if (num < 1)
			{
				return num > 0;
			}
			bool result = num > 0;
			int num2 = 0;
			long num3 = 0L;
			int num4;
			while (true)
			{
				MasterTopic masterTopic = unreadRuleSlideTopics[(nint)num3];
				if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterRuleSlide(masterTopic.topicTypeId).ruleSlideType == type)
				{
					return result;
				}
				num4 = unreadRuleSlideTopics.Length;
				if (num2 + 1 >= num4)
				{
					break;
				}
				ulong num5 = (uint)(num2 + 1);
				int num6 = num2 + 1;
				result = num2 + 1 < num4;
				num2 = num6;
				num3 = (long)num5;
			}
			return num2 + 1 < num4;
		}



	}
}
