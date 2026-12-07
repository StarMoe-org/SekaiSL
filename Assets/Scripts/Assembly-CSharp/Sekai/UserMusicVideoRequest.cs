using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMusicVideoRequest
	{
		[global::MessagePack.KeyAttribute("musicVocal")]
		public int musicVocal;

		[global::MessagePack.KeyAttribute("musicPlayStatus")]
		public string musicPlayStatus;

		[global::MessagePack.KeyAttribute("musicCategoryName")]
		public string musicCategoryName;
	}
}
