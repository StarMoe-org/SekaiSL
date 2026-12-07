using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserParamRequest
	{
		[global::MessagePack.KeyAttribute("param")]
		public string param;
	}
}
