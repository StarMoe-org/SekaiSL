using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiGateCharacter
	{
		[global::MessagePack.KeyAttribute("mysekaiGateId")]
		public int mysekaiGateId;

		[global::MessagePack.KeyAttribute("mysekaiGameCharacterUnitGroupId")]
		public int mysekaiGameCharacterUnitGroupId;

		[global::MessagePack.KeyAttribute("isReservation")]
		public bool isReservation;

		[global::MessagePack.KeyAttribute("visitCount")]
		public int visitCount;
	}
}
