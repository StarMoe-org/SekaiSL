using System;

namespace Sekai.ApiData
{
	public static class UserWorldBloomSupportDeckExtensions
	{
		public static int[] CollectMemberCardIds(this UserWorldBloomSupportDeck self)
		{
			int[] array = new int[25];
			int num = array.Length;
			array[0] = self.member1;
			if (num == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[1] = self.member2;
			array[2] = self.member3;
			if (num == 3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[3] = self.member4;
			array[4] = self.member5;
			if (num == 5)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[5] = self.member6;
			array[6] = self.member7;
			if (num == 7)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[7] = self.member8;
			array[8] = self.member9;
			if (num == 9)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[9] = self.member10;
			array[10] = self.member11;
			if (num == 11)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[11] = self.member12;
			array[12] = self.member13;
			if (num == 13)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[13] = self.member14;
			array[14] = self.member15;
			if (num == 15)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[15] = self.member16;
			array[16] = self.member17;
			if (num == 17)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[17] = self.member18;
			array[18] = self.member19;
			if (num == 19)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[19] = self.member20;
			array[20] = self.member21;
			if (num == 21)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[21] = self.member22;
			array[22] = self.member23;
			if (num == 23)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[23] = self.member24;
			array[24] = self.member25;
			return array;
		}
	}
}
