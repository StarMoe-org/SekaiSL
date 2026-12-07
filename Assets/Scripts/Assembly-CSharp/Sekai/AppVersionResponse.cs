namespace Sekai
{
	public class AppVersionResponse
	{
		public const string STATUS_SNAPSHOT = "snapshot";

		public const string STATUS_AVAILABLE = "available";

		public const string STATUS_NOT_AVAILABLE = "not_available";

		public string AppVersionStatus { get; set; }
	}
}
