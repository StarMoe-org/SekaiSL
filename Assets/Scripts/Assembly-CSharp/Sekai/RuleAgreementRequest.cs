using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class RuleAgreementRequest
	{
		[global::MessagePack.KeyAttribute("userAuth")]
		public UserAuth userAuth;

		[global::MessagePack.KeyAttribute("ruleTypes")]
		public string[] ruleTypes;
	}
}
