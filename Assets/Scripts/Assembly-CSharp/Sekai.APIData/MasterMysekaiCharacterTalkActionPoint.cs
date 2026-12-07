using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiCharacterTalkActionPoint : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.IgnoreMemberAttribute]
		public int[] gameCharacterUnitIdActionPoints = new int[5];

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("gameCharacterUnitId1ActionPoint")]
		public int gameCharacterUnitId1ActionPoint;

		[global::MessagePack.KeyAttribute("gameCharacterUnitId2ActionPoint")]
		public int gameCharacterUnitId2ActionPoint;

		[global::MessagePack.KeyAttribute("gameCharacterUnitId3ActionPoint")]
		public int gameCharacterUnitId3ActionPoint;

		[global::MessagePack.KeyAttribute("gameCharacterUnitId4ActionPoint")]
		public int gameCharacterUnitId4ActionPoint;

		[global::MessagePack.KeyAttribute("gameCharacterUnitId5ActionPoint")]
		public int gameCharacterUnitId5ActionPoint;

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			int[] array = gameCharacterUnitIdActionPoints;
			int num = array.Length;
			array[0] = gameCharacterUnitId1ActionPoint;
			array[1] = gameCharacterUnitId2ActionPoint;
			array[2] = gameCharacterUnitId3ActionPoint;
			array[3] = gameCharacterUnitId4ActionPoint;
			array[4] = gameCharacterUnitId5ActionPoint;
		}

		public global::System.Collections.Generic.Dictionary<int, int> GetGameCharacterUnitIdActionPointDictionary()
		{
			global::System.Collections.Generic.Dictionary<int, int> dictionary = new global::System.Collections.Generic.Dictionary<int, int>();
			int num = gameCharacterUnitId1ActionPoint;
			if (num != 0)
			{
				dictionary.Add(num, 0);
			}
			int num2 = gameCharacterUnitId2ActionPoint;
			if (num2 != 0)
			{
				dictionary.Add(num2, 1);
			}
			int num3 = gameCharacterUnitId3ActionPoint;
			if (num3 != 0)
			{
				dictionary.Add(num3, 2);
			}
			int num4 = gameCharacterUnitId4ActionPoint;
			if (num4 != 0)
			{
				dictionary.Add(num4, 3);
			}
			int num5 = gameCharacterUnitId5ActionPoint;
			if (num5 != 0)
			{
				dictionary.Add(num5, 4);
			}
			return dictionary;
		}
	}
}
