using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserDeck
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("deckId")]
		public int deckId;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("leader")]
		public int leader;

		[global::MessagePack.KeyAttribute("subLeader")]
		public int subLeader;

		[global::MessagePack.KeyAttribute("member1")]
		public int member1;

		[global::MessagePack.KeyAttribute("member2")]
		public int member2;

		[global::MessagePack.KeyAttribute("member3")]
		public int member3;

		[global::MessagePack.KeyAttribute("member4")]
		public int member4;

		[global::MessagePack.KeyAttribute("member5")]
		public int member5;

		public UserDeck()
		{
		}

		public UserDeck(long userId, int deckId, string deckName, int[] cardIds)
		{
			name = deckName;
			this.deckId = deckId;
			this.userId = userId;
			int num = cardIds.Length;
			int num2;
			if (num != 0)
			{
				leader = cardIds[0];
				if (num > 1)
				{
					subLeader = cardIds[1];
					member1 = cardIds[0];
					member2 = cardIds[1];
					if (num == 2)
					{
						member3 = 0;
						member4 = 0;
						num2 = 0;
					}
					else
					{
						member3 = cardIds[2];
						if (num <= 3)
						{
							member4 = 0;
							num2 = 0;
						}
						else
						{
							member4 = cardIds[3];
							num2 = ((num != 4) ? cardIds[4] : 0);
						}
					}
					goto IL_0291;
				}
				subLeader = 0;
				member1 = cardIds[0];
				member2 = 0;
			}
			else
			{
				leader = 0;
				subLeader = 0;
				member1 = 0;
				member2 = 0;
			}
			member3 = 0;
			member4 = 0;
			num2 = 0;
			IL_0291:
			member5 = num2;
		}
	}
}
