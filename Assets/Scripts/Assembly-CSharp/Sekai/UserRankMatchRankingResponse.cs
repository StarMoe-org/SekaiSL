using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserRankMatchRankingResponse
	{
		[global::MessagePack.KeyAttribute("rankings")]
		public UserRanking[] rankings;
	}
}
