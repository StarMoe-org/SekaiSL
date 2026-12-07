using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterCostume3DShopItem : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("groupId")]
		public int groupId;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("headCostume3dId")]
		public int headCostume3dId;

		[global::MessagePack.KeyAttribute("bodyCostume3dId")]
		public int bodyCostume3dId;

		[global::MessagePack.KeyAttribute("releaseConditionId")]
		public int releaseConditionId;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("endAt")]
		public long? endAt;

		[global::MessagePack.KeyAttribute("costs")]
		public MasterCostume3dShopItemCost[] costs;

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			string text = name;
			name = ((text == null) ? null : string.Intern(text));
		}
	}
}
