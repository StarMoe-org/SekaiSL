using System;
using CP;
using Sekai.ApiData;

namespace Sekai
{
	public class TotalPowerDataModel
	{
		public const int INVALID_EVENT_ID = 0;

		private int _totalPowerWithLimit;

		private bool _isTotalPowerLimited;

		private global::Sekai.ApiData.MasterEventTotalPowerLimit _totalPowerLimit;

		public bool IsExistsLimitMaster => _totalPowerLimit != null;

		public int TotalPower
		{
			get
			{
				if (_totalPowerLimit != null)
				{
					if (!_isTotalPowerLimited)
					{
						return TotalPowerWithoutLimit;
					}
					return _totalPowerWithLimit;
				}
				return TotalPowerWithoutLimit;
			}
		}

		public int TotalPowerWithoutLimit { get; private set; }

		public bool IsTotalPowerLimited => _isTotalPowerLimited;

		public int UpperTotalPowerLimit => _totalPowerLimit?.upperTotalPower ?? int.MaxValue;

		public TotalPowerDataModel(int eventId)
		{
			TotalPowerWithoutLimit = 0;
			_totalPowerWithLimit = 0;
			_isTotalPowerLimited = false;
			_totalPowerLimit = ((eventId < 1) ? null : global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventTotalPowerLimit(eventId));
		}

		public void UpdateTotalPower(int totalPowerWithoutLimit)
		{
			int num = global::System.Math.Max(0, totalPowerWithoutLimit);
			global::Sekai.ApiData.MasterEventTotalPowerLimit totalPowerLimit = _totalPowerLimit;
			TotalPowerWithoutLimit = num;
			if (totalPowerLimit != null)
			{
				int num2 = global::System.Math.Min(num, totalPowerLimit.upperTotalPower);
				int num3 = TotalPowerWithoutLimit;
				_totalPowerWithLimit = num2;
				_isTotalPowerLimited = num2 < num3;
			}
			else
			{
				_totalPowerWithLimit = num;
				_isTotalPowerLimited = false;
			}
		}

		public void UpdateDeckData(DeckView.DeckData deckData)
		{
			int totalPowerWithoutLimit;
			if (deckData != null)
			{
				deckData.UpdateMembersDeckInfo();
				deckData.UpdateData();
				int totalPower = deckData.GetTotalPower();
				
			}
			else
			{
				totalPowerWithoutLimit = 0;
			}
			
		}

		public static bool IsTotalPowerLimitEnabled(MasterEvent masterEvent, long currentTime)
		{
			if (masterEvent != null)
			{
				return TimeUtility.IsWithinTime(currentTime, masterEvent.startAt, masterEvent.aggregateAt);
			}
			return false;
		}

		public DeckTotalPowerView.ViewData CreateTotalPowerViewData()
		{
			global::Sekai.ApiData.MasterEventTotalPowerLimit totalPowerLimit = _totalPowerLimit;
			bool isTotalPowerLimited = _isTotalPowerLimited;
			return new DeckTotalPowerView.ViewData(isTotalPowerLimited, ((totalPowerLimit == null || !isTotalPowerLimited) ? TotalPowerWithoutLimit : _totalPowerWithLimit).ToString());
		}
	}
}
