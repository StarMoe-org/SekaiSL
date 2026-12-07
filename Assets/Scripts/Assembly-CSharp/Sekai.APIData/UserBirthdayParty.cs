using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserBirthdayParty
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("birthdayPartyId")]
		public int birthdayPartyId;

		[global::MessagePack.KeyAttribute("deliveryTotalPoint")]
		public int deliveryTotalPoint;

		[global::MessagePack.KeyAttribute("droppedMysekaiMaterialCount")]
		public int droppedMysekaiMaterialCount;

		[global::MessagePack.KeyAttribute("obtainedMysekaiMaterialCount")]
		public int obtainedMysekaiMaterialCount;
	}
}
