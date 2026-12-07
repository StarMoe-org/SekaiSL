namespace Sekai
{
	public class DeckEditCardSortFilterConfig : SortFilterConfigBase
	{
		public DeckEditCardSortFilterConfig()
		{
			Setup();
			Load();
		}

		public sealed override void Load()
		{
			applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
			settingData = applicationLocalSettings.DeckEditCardSortFilterConfig;
		}

		public override void Save()
		{
			applicationLocalSettings.DeckEditCardSortFilterConfig = settingData;
			ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
		}
	}
}
