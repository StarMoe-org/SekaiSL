using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class RuleAgreements
	{
		[global::MessagePack.KeyAttribute("ruleType")]
		public string ruleType;

		[global::MessagePack.KeyAttribute("isInitial")]
		public bool isInitial;

		[global::MessagePack.IgnoreMemberAttribute]
		public AgreementRuleType RuleType => ruleType.TryGetEnum<AgreementRuleType>();
	}
}
