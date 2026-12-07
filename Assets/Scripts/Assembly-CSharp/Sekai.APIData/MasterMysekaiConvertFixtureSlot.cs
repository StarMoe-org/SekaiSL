using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiConvertFixtureSlot
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("slotNoLowerLimit")]
		public int slotNoLowerLimit;

		[global::MessagePack.KeyAttribute("slotNoUpperLimit")]
		public int slotNoUpperLimit;

		[global::MessagePack.KeyAttribute("slotNoUpperLimitForMysekaiColorfulPass")]
		public int slotNoUpperLimitForMysekaiColorfulPass;
	}
}
