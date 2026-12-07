namespace Sekai
{
	public class SupportDeckEditCardSortFilterConfig : SortFilterConfigBase
	{
		private MasterGameCharacter GameCharacter { get; }

		public SupportDeckEditCardSortFilterConfig(int gameCharacterId)
		{
			GameCharacter = CharacterUtility.GetMasterGameCharacter(gameCharacterId);
			Setup();
			Load();
		}

		public sealed override void Load()
		{
			applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
			settingData = applicationLocalSettings.SupportDeckEditCardSortFilterConfig;
			UnitType unitType = GameCharacter.UnitType;
			settingData.FilterUnit = CharacterUtility.UnitTypeToFilterType(unitType);
		}

		public override void Save()
		{
			applicationLocalSettings.SupportDeckEditCardSortFilterConfig = settingData;
			ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
		}
	}
}
