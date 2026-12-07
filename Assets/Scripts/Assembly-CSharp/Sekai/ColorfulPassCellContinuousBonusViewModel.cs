using System.Collections.Generic;
using System.Linq;
using CP;

namespace Sekai
{
	public class ColorfulPassCellContinuousBonusViewModel
	{
		public readonly int continuousBuyHighTierCount;

		private readonly global::System.Collections.Generic.IReadOnlyList<global::Sekai.UserOfflineEvent> _userOfflineEvents;

		public ColorfulPassCellContinuousBonusViewModel(global::System.Collections.Generic.IReadOnlyList<global::Sekai.UserOfflineEvent> userOfflineEvents)
		{
			int num = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserColorfulPassV2?.continuousBuyHighTierCount ?? 0;
			_userOfflineEvents = userOfflineEvents;
			continuousBuyHighTierCount = num;
		}

		public string GetContinuousBuyHighTierCountText()
		{
			object[] array = new object[1];
			object obj = continuousBuyHighTierCount;
			if (obj != null)
			{
				array[0] = obj;
				return WordingManager.GetFormat("WORD_CONTINUOUS_BUY_HIGH_TIER_COUNT_BUTTON_TEXT", array);
			}
			array[0] = obj;
			return WordingManager.GetFormat("WORD_CONTINUOUS_BUY_HIGH_TIER_COUNT_BUTTON_TEXT", array);
		}

		public bool ShowsRegisterEventButton()
		{
			return true;
		}

		public bool HasAvailableToApplyEvent()
		{
			return _userOfflineEvents?.Any((UserOfflineEvent x) => x.OfflineEventEntryStatus == OfflineEventEntryStatus.entry) ?? false;
		}

		public string GetApplyEventButtonText()
		{
			return WordingManager.Get((!HasAvailableToApplyEvent()) ? "WORD_APPLICATION_DETAIL" : "WORD_COLORFULPASS_APPLY_EVENT_BUTTON");
		}

		public bool EnabledContinuousBonusView()
		{
			long currentTime = TimeUtility.GetCurrentTimestamp();
			return _userOfflineEvents?.Any((UserOfflineEvent x) => x.IsDisplay(currentTime)) ?? false;
		}
	}
}
