namespace Sekai
{
	public class HomeBootData : BootDataBase
	{
		public MasterSpecialStoryEpisode NeedMasterSpecialStoryEpisode { get; }

		public HomeBootData(MasterSpecialStoryEpisode needMasterSpecialStoryEpisode)
		{
			NeedMasterSpecialStoryEpisode = needMasterSpecialStoryEpisode;
		}
	}
}
