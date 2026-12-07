using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class PostUserRuleAgreementResponse
	{
		[global::MessagePack.KeyAttribute("ruleInfoList")]
		public RuleAgreements[] ruleAgreements;
	}
}
