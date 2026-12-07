using CP;

namespace Sekai
{
	public sealed class MasterInGameCutInCharactersModel
	{
		public enum InGameCutInCharacterType
		{
			normal,
			sp,
			bonds
		}

		internal readonly MasterIngameCutinCharacters _master;

		public int Id => _master.id;

		public int Priority => _master.priority;

		public int CallGameCharacterUnitId => _master.gameCharacterUnitId1;

		public string AssetBundleName1 => _master.assetbundleName1;

		public int ResponseGameCharacterUnitId => _master.gameCharacterUnitId2;

		public string AssetBundleName2 => _master.assetbundleName2;

		public InGameCutInCharacterType CutInType { get; }

		public int ReleaseConditionId => _master.releaseConditionId;

		public bool IsLotteryTarget => _master.isLotteryTarget;

		public int FirstCharacterArchiveVoiceId => _master.firstCharacterArchiveVoiceId;

		public int SecondCharacterArchiveVoiceId => _master.secondCharacterArchiveVoiceId;

		public MasterInGameCutInCharactersModel(int id)
			: this(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterIngameCutinCharacter(id))
		{
		}

		public MasterInGameCutInCharactersModel(MasterIngameCutinCharacters master)
		{
			if (master != null)
			{
				_master = master;
				CutInType = global::CP.TextUtility.StringToEnum(master.ingameCutinCharacterType, InGameCutInCharacterType.normal);
			}
			else
			{
				global::CP.LogUtility.LogError("MasterIngameCutinCharactersがnullです");
			}
		}
	}
}
