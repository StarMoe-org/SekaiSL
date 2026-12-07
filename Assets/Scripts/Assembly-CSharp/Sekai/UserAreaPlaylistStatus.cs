using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserAreaPlaylistStatus
	{
		public const string AREA_PLAYLIST_STATUS_UNRELEASED = "unreleased";

		public const string AREA_PLAYLIST_STATUS_RELEASED = "released";

		[global::MessagePack.KeyAttribute("areaPlaylistId")]
		public int areaPlaylistId;

		[global::MessagePack.KeyAttribute("status")]
		public string status;
	}
}
