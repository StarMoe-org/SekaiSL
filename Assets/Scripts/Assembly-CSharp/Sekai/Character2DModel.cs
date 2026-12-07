using CP;

namespace Sekai
{
	public class Character2DModel
	{
		public enum Character2DType
		{
			game_character,
			sub_game_character,
			mob
		}

		private readonly MasterCharacter2D _master;

		public int Id => _master.id;

		public Character2DType CharacterType { get; }

		public int CharacterId => _master.characterId;

		public UnitType Unit { get; }

		public string AssetName => _master.assetName;

		public bool IsNextGrade => _master.isNextGrade;

		public bool IsEnabledFlipDisplay => _master.isEnabledFlipDisplay;

		public bool IsUseCharacterIconAssetBundle => !string.IsNullOrEmpty(_master.characterIconAssetbundleName);

		public string CharacterIconAssetBundleName => _master.characterIconAssetbundleName;

		public bool Exist => _master != null;

		public Character2DModel(MasterCharacter2D master)
		{
			if (master != null)
			{
				_master = master;
				Character2DType character2DType = global::CP.TextUtility.StringToEnum(_master.characterType, Character2DType.game_character);
				MasterCharacter2D master2 = _master;
				CharacterType = character2DType;
				Unit = global::CP.TextUtility.StringToEnum(master2.unit, UnitType.none);
			}
			else
			{
				global::CP.LogUtility.LogError("MasterCharacter2Dがnullです");
			}
		}

		public Character2DModel(int character2DId)
			: this(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacter2D(character2DId))
		{
		}
	}
}
