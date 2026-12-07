namespace Sekai
{
	public class CardWaitingRoomSortFilterConfig : SortFilterConfigBase
	{
		public CardWaitingRoomSortFilterConfig()
		{
			Setup();
			Load();
		}

		public sealed override void Load()
		{
			applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
			settingData = applicationLocalSettings.CardWaitingRoomSortFilterConfig;
		}

		public override void Save()
		{
			applicationLocalSettings.CardWaitingRoomSortFilterConfig = settingData;
			ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
		}
	}
}
