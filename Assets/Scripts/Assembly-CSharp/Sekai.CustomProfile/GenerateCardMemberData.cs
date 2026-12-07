using MessagePack;

namespace Sekai.CustomProfile
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class GenerateCardMemberData
	{
		[global::MessagePack.KeyAttribute(0)]
		public global::Sekai.UserCard UserCard;

		[global::MessagePack.KeyAttribute(1)]
		public CardMemberType type;

		[global::MessagePack.KeyAttribute(2)]
		public bool useAfterSpecialTraining;

		[global::MessagePack.KeyAttribute(3)]
		public bool showDetail;

		public GenerateCardMemberData(global::Sekai.UserCard userCard, CardMemberType type, bool useAfterSpecialTraining, bool showDetail)
		{
			UserCard = userCard;
			this.type = type;
			this.useAfterSpecialTraining = useAfterSpecialTraining;
			this.showDetail = showDetail;
		}

		public GenerateCardMemberData()
		{
			UserCard = null;
			type = CardMemberType.Invalid;
			useAfterSpecialTraining = false;
			showDetail = false;
		}
	}
}
