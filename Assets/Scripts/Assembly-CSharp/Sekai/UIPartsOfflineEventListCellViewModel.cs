using System;
using CP;

namespace Sekai
{
	public sealed class UIPartsOfflineEventListCellViewModel
	{
		public UserOfflineEvent UserOfflineEvent { get; }

		public int ListDataIndex { get; }

		public global::System.DateTime TargetDateTime { get; }

		public string GetEventName()
		{
			return UserOfflineEvent.name;
		}

		public UIPartsOfflineEventListCellViewModel(UserOfflineEvent userOfflineEvent, int listDataIndex, global::System.DateTime targetDateTime)
		{
			UserOfflineEvent = userOfflineEvent;
			ListDataIndex = listDataIndex;
			TargetDateTime = targetDateTime;
		}

		public string GetEntryEvaluationPeriodMessage()
		{
			string text = UserOfflineEvent.GetEntryEvaluationStartAt().ToString("yyyy/MM/dd HH:mm");
			string text2 = UserOfflineEvent.GetEntryEvaluationEndAt().ToString("yyyy/MM/dd HH:mm");
			object[] array = new object[2] { text, null };
			if (text2 != null)
			{
				array[1] = text2;
				return WordingManager.GetFormat("MSG_OFFLINE_EVENT_EVALUATION_PERIOD", array);
			}
			array[1] = text2;
			return WordingManager.GetFormat("MSG_OFFLINE_EVENT_EVALUATION_PERIOD", array);
		}

		public string GetRequiredMonthMessage()
		{
			int conditionContinuousBuyHighTierCount = UserOfflineEvent.conditionContinuousBuyHighTierCount;
			object[] array = new object[1];
			object obj = conditionContinuousBuyHighTierCount;
			if (obj != null)
			{
				array[0] = obj;
				return WordingManager.GetFormat("WORD_CONTINUOUS_BUY_HIGH_TIER_COUNT_BUTTON_TEXT", array);
			}
			array[0] = obj;
			return WordingManager.GetFormat("WORD_CONTINUOUS_BUY_HIGH_TIER_COUNT_BUTTON_TEXT", array);
		}

		public string GetDescriptionText()
		{
			UserOfflineEvent userOfflineEvent = UserOfflineEvent;
			if (userOfflineEvent != null)
			{
				OfflineEventEntryStatus offlineEventEntryStatus = userOfflineEvent.OfflineEventEntryStatus;
				if ((uint)offlineEventEntryStatus <= 3u)
				{
					return offlineEventEntryStatus switch
					{
						OfflineEventEntryStatus.can_entry_continuous_buy => GetCanEntryContinuousBuyText(), 
						OfflineEventEntryStatus.before_entry => GetBeforeEntryText(), 
						OfflineEventEntryStatus.not_applicable => GetNotApplicableText(), 
						_ => GetEntryText(), 
					};
				}
				throw new global::System.ArgumentOutOfRangeException();
			}
			return string.Empty;
		}

		public bool IsAvailableEntryEvent()
		{
			UserOfflineEvent userOfflineEvent = UserOfflineEvent;
			if (userOfflineEvent != null)
			{
				if (!TimeUtility.IsWithinCurrentTime(userOfflineEvent.entryStartAt, userOfflineEvent.entryEndAt))
				{
					return false;
				}
				return UserOfflineEvent.OfflineEventEntryStatus == OfflineEventEntryStatus.entry;
			}
			return false;
		}

		private int GetUserContinuousMonths()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserColorfulPassV2?.continuousBuyHighTierCount ?? 0;
		}

		private string GetNotApplicableText()
		{
			object[] array = new object[1];
			object obj = UserOfflineEvent.conditionContinuousBuyHighTierCount;
			if (obj != null)
			{
				array[0] = obj;
				return WordingManager.GetFormat("MSG_OFFLINE_EVENT_CELL_NOT_APPLICABLE", array);
			}
			array[0] = obj;
			return WordingManager.GetFormat("MSG_OFFLINE_EVENT_CELL_NOT_APPLICABLE", array);
		}

		private string GetEntryText()
		{
			string text = UserOfflineEvent.GetEntryStartAt().ToString("MM/dd HH:mm");
			string text2 = UserOfflineEvent.GetEntryEndAt().ToString("MM/dd HH:mm");
			object[] array = new object[2] { text, null };
			if (text2 != null)
			{
				array[1] = text2;
				return WordingManager.GetFormat("MSG_OFFLINE_EVENT_CELL_ENTRY", array);
			}
			array[1] = text2;
			return WordingManager.GetFormat("MSG_OFFLINE_EVENT_CELL_ENTRY", array);
		}

		private string GetBeforeEntryText()
		{
			string text = UserOfflineEvent.GetEntryStartAt().ToString("MM/dd HH:mm");
			object[] array = new object[1];
			if (text != null)
			{
				array[0] = text;
				return WordingManager.GetFormat("MSG_OFFLINE_EVENT_CELL_BEFORE_ENTRY", array);
			}
			array[0] = text;
			return WordingManager.GetFormat("MSG_OFFLINE_EVENT_CELL_BEFORE_ENTRY", array);
		}

		private string GetCanEntryContinuousBuyText()
		{
			return WordingManager.GetFormat("MSG_OFFLINE_EVENT_CELL_CAN_ENTRY_CONTINUOUS_BUY");
		}
	}
}
