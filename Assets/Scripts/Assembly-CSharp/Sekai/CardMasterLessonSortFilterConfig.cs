namespace Sekai
{
	public class CardMasterLessonSortFilterConfig : CardTrainingBase
	{
		public CardMasterLessonSortFilterConfig()
		{
			Setup();
			Load();
		}

		public sealed override void Load()
		{
			applicationLocalSettings = ApplicationLocalSettings.LoadFromStorage();
			settingData = applicationLocalSettings.CardMasterLessonSortFilterConfig;
		}

		public override void Save()
		{
			applicationLocalSettings.CardMasterLessonSortFilterConfig = settingData;
			ApplicationLocalSettings.SaveToStorage(applicationLocalSettings);
		}
	}
}
