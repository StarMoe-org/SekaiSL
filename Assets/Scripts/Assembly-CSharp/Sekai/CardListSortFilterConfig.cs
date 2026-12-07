namespace Sekai
{
	public class CardListSortFilterConfig : SortFilterConfigBase
	{
		public CardListSortFilterConfig()
		{
			Setup();
			Load();
		}

		public sealed override void Load()
		{
			applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
			settingData = applicationLocalSettings.CardListSortFilterConfig;
		}

		public override void Save()
		{
			applicationLocalSettings.CardListSortFilterConfig = settingData;
			ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
		}
	}
}
