using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterSkillEnhanceCondition
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("unit")]
		public string unit;

		[global::MessagePack.IgnoreMemberAttribute]
		public UnitType UnitType => global::CP.TextUtility.StringToEnum(unit, UnitType.none);
	}
}
