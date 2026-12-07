using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMusicMyList
	{
		[global::MessagePack.KeyAttribute("listNo")]
		public int listNo;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("musicIds")]
		public int[] musicIds;
	}
}
