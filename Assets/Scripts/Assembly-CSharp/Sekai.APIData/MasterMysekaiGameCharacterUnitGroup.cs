using System.Linq;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiGameCharacterUnitGroup : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.IgnoreMemberAttribute]
		public int[] GameCharacterUnitIds = new int[5];

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("gameCharacterUnitId1")]
		public int gameCharacterUnitId1;

		[global::MessagePack.KeyAttribute("gameCharacterUnitId2")]
		public int gameCharacterUnitId2;

		[global::MessagePack.KeyAttribute("gameCharacterUnitId3")]
		public int gameCharacterUnitId3;

		[global::MessagePack.KeyAttribute("gameCharacterUnitId4")]
		public int gameCharacterUnitId4;

		[global::MessagePack.KeyAttribute("gameCharacterUnitId5")]
		public int gameCharacterUnitId5;

		[global::MessagePack.IgnoreMemberAttribute]
		public int[] None0GameCharacterUnitIds => GameCharacterUnitIds.Where((int id) => id != 0).ToArray();

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			int[] gameCharacterUnitIds = GameCharacterUnitIds;
			int num = gameCharacterUnitIds.Length;
			gameCharacterUnitIds[0] = gameCharacterUnitId1;
			gameCharacterUnitIds[1] = gameCharacterUnitId2;
			gameCharacterUnitIds[2] = gameCharacterUnitId3;
			gameCharacterUnitIds[3] = gameCharacterUnitId4;
			gameCharacterUnitIds[4] = gameCharacterUnitId5;
		}
	}
}
