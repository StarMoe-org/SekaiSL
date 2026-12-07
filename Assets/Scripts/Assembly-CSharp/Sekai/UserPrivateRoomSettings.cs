using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserPrivateRoomSettings
	{
		[global::MessagePack.KeyAttribute("liveRuleType")]
		public string liveRuleType;

		[global::MessagePack.KeyAttribute("scoreCalculateType")]
		public string scoreCalculateType;

		[global::MessagePack.KeyAttribute("musicSelectionType")]
		public string musicSelectionType;

		[global::MessagePack.KeyAttribute("musicDifficultyTypes")]
		public string[] musicDifficultyTypes;

		[global::MessagePack.KeyAttribute("deckTotalPowerRangeUpper")]
		public int? deckTotalPowerRangeUpper;

		[global::MessagePack.KeyAttribute("deckTotalPowerRangeLower")]
		public int? deckTotalPowerRangeLower;
	}
}
