using Beebyte.Obfuscator;
using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterAppeal
	{
		[global::Beebyte.Obfuscator.SkipAttribute]
		public enum TargetType
		{
			gacha,
			billing_shop,
			mysekai,
			none
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public enum AppealType
		{
			daily_once,
			billing,
			ever,
			once,
			none
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public enum ReadConditionType
		{
			transition,
			purchase,
			none
		}

		public enum ReadConditionTransitionType
		{
			gacha = 1,
			billing_shop
		}

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("appealTargetType")]
		public string appealTargetType;

		[global::MessagePack.KeyAttribute("appealType")]
		public string appealType;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("endAt")]
		public long endAt;

		[global::MessagePack.KeyAttribute("appealReadConditionType")]
		public string appealReadConditionType;

		[global::MessagePack.KeyAttribute("conditionId")]
		public int conditionId;

		[global::MessagePack.KeyAttribute("text")]
		public string text;

		[global::Beebyte.Obfuscator.SkipAttribute]
		[global::MessagePack.IgnoreMemberAttribute]
		public TargetType GetTargetType => appealTargetType.TryGetEnum(TargetType.none);

		[global::MessagePack.IgnoreMemberAttribute]
		[global::Beebyte.Obfuscator.SkipAttribute]
		public AppealType GetAppealType => appealType.TryGetEnum(AppealType.none);

		[global::MessagePack.IgnoreMemberAttribute]
		[global::Beebyte.Obfuscator.SkipAttribute]
		public ReadConditionType GetReadConditionType => appealReadConditionType.TryGetEnum(ReadConditionType.none);
	}
}
