using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserActionSetResponse
	{
		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;

		[global::MessagePack.KeyAttribute("unitExpResults")]
		public UnitUpdateExpResult[] unitExpResults;

		[global::MessagePack.KeyAttribute("playerRankRewards")]
		public UserResource[] playerRankRewards;
	}
}
