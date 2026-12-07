using System;
using CP;

namespace Sekai
{
	public class MasterEventMissionModel
	{
		private readonly MasterEventMission _master;

		public int Id => _master.id;

		public int EventId => _master.eventId;

		public int EventMissionSelectableRewardGroupId => _master.eventMissionSelectableRewardGroupId;

		public int Seq => _master.seq;

		

		

		public int Requirement1 => _master.requirement1;

		public int Requirement2 => _master.requirement2;

		public string Sentence => _master.sentence;

		public MasterMissionReward[] Rewards => _master.rewards;

		public bool IsExist => _master != null;

		

		public MasterEventMissionModel(int id)
			: this(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventMission(id))
		{
		}

		public MasterEventMissionModel(MasterEventMission master)
		{
			_master = master;
			if (_master != null)
			{
				
				
			}
			else
			{
				global::CP.LogUtility.LogError("MasterEventMissionが存在しません");
			}
		}

		

		
	}
}
