using System;
using CP;

namespace Sekai
{
	public class UserLiveMissionModel
	{
		public enum LiveMissionPurchaseStatusDefine
		{
			free,
			premium,
			mysekai,
			premium_and_mysekai
		}

		private UserLiveMission userData;

		public long UserId => userData?.userId ?? 0L;

		public int LiveMissionPeriodId => userData?.liveMissionPeriodId ?? 0;

		public string LiveMissionStatusString
		{
			get
			{
				string text = userData?.liveMissionStatus;
				if (text == null)
				{
					text = string.Empty;
				}
				return text;
			}
		}

		public LiveMissionPurchaseStatusDefine LiveMissionPurchasePurchaseStatus { get; }

		public int Progress => userData?.progress ?? 0;

		public int PaidProgress => userData?.paidProgress ?? 0;

		public int[] AchievedMissionIds
		{
			get
			{
				int[] array = userData?.achievedMissionIds;
				if (array == null)
				{
					array = global::System.Array.Empty<int>();
				}
				return array;
			}
		}

		public bool Exist => userData != null;

		public bool IsPurchasedPremiumPass
		{
			get
			{
				LiveMissionPurchaseStatusDefine liveMissionPurchaseStatusDefine = LiveMissionPurchasePurchaseStatus;
				return ((int)(liveMissionPurchaseStatusDefine & LiveMissionPurchaseStatusDefine.premium) | (int)((uint)liveMissionPurchaseStatusDefine >> 2 << 2)) == 1;
			}
		}

		public bool IsPurchasedMysekaiPass => (uint)LiveMissionPurchasePurchaseStatus >> 1 << 1 == 2;

		public UserLiveMissionModel(UserLiveMission userData)
		{
			if (userData != null)
			{
				this.userData = userData;
				LiveMissionPurchasePurchaseStatus = global::CP.TextUtility.StringToEnum(LiveMissionStatusString.ToLower(), LiveMissionPurchaseStatusDefine.free);
			}
		}
	}
}
