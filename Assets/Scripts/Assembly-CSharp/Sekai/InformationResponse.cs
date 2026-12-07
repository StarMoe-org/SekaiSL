using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class InformationResponse
	{
		[global::MessagePack.KeyAttribute("informations")]
		public UserNews[] informations;
	}
}
