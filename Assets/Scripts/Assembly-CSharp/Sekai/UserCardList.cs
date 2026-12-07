using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCardList
	{
		[global::MessagePack.IgnoreMemberAttribute]
		private UserCard[] hiddenUserCards;

		[global::MessagePack.KeyAttribute("userCards")]
		public UserCard[] userCards
		{
			get
			{
				return hiddenUserCards;
			}
			set
			{
				hiddenUserCards = value;
				ulong num = Version;
				Version = ((num >= ulong.MaxValue) ? 1uL : (num + 1L));
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public ulong Version { get; private set; } = 1uL;
	}
}
