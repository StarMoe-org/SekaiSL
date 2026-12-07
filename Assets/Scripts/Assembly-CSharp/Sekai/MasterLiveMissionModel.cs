using CP;

namespace Sekai
{
	public class MasterLiveMissionModel
	{
		public enum LiveMissionType
		{
			free,
			premium,
			mysekai
		}

		private MasterLiveMission master;

		public int Id => master?.id ?? 0;

		public int LiveMissionPeriodId => master?.liveMissionPeriodId ?? 0;

		public string LiveMissionTypeString
		{
			get
			{
				string text = master?.liveMissionType;
				if (text == null)
				{
					text = string.Empty;
				}
				return text;
			}
		}

		public int Requirement => master?.requirement ?? 0;

		public MasterMissionReward[] Rewards
		{
			get
			{
				MasterLiveMission masterLiveMission = master;
				if (masterLiveMission != null)
				{
					MasterMissionReward[] rewards = masterLiveMission.rewards;
					if (rewards == null)
					{
						return new MasterMissionReward[0];
					}
					return rewards;
				}
				return new MasterMissionReward[0];
			}
		}

		public string Sentence
		{
			get
			{
				string text = master?.sentence;
				if (text == null)
				{
					text = string.Empty;
				}
				return text;
			}
		}

		public LiveMissionType Type { get; private set; }

		public bool Exist => master != null;

		public MasterLiveMissionModel(MasterLiveMission master)
		{
			this.master = master;
			if (master != null)
			{
				Type = global::CP.TextUtility.StringToEnum(LiveMissionTypeString, LiveMissionType.free);
			}
		}
	}
}
