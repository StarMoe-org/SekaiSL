using CP;

namespace Sekai
{
	public class MasterEventMissionSelectableRewardModel
	{
		private MasterEventMissionSelectableReward _master;

		public int Id => _master.Id;

		public int GroupId => _master.GroupId;

		public int ResourceBoxId => _master.ResourceBoxId;

		public bool IsExist => _master != null;

		public MasterEventMissionSelectableRewardModel(int id)
			: this(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventMissionSelectableReward(id))
		{
		}

		public MasterEventMissionSelectableRewardModel(MasterEventMissionSelectableReward master)
		{
			_master = master;
			if (_master == null)
			{
				global::CP.LogUtility.LogError("MasterEventMissionSelectableRewardが存在しません");
			}
		}
	}
}
