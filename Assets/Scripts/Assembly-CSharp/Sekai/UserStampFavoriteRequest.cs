using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserStampFavoriteRequest
	{
		[global::MessagePack.KeyAttribute("userStampFavoriteResource")]
		public UserStampFavoriteResource UserStampFavoriteResource;
	}
}
