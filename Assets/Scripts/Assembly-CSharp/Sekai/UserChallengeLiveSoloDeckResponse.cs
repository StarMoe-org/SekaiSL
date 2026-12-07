using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserChallengeLiveSoloDeckResponse
	{
		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;

		[global::MessagePack.KeyAttribute("userChallengeLiveSoloDeck")]
		private UserChallengeLiveSoloDeck userChallengeLiveSoloDeck;
	}
}
