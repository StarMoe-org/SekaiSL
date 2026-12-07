using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMusicList
	{
		[global::MessagePack.KeyAttribute("userMusics")]
		public UserMusic[] userMusics;

		[global::MessagePack.KeyAttribute("userMusicResults")]
		public UserMusicResult[] userMusicResults;
	}
}
