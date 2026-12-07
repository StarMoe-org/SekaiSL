namespace Sekai
{
	public class OutGameBootData
	{
		public MenuScreenType BootScreenType { get; set; }

		public bool IsDownloadStartApp { get; set; }

		public bool IsConfirmDownload { get; set; }

		public bool IsCameFromTitle { get; set; }

		public OutGameBootData()
		{
			BootScreenType = MenuScreenType.Home;
			IsDownloadStartApp = true;
			IsConfirmDownload = true;
			IsCameFromTitle = false;
		}
	}
}
