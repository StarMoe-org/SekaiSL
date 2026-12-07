using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserArea
	{
		[global::MessagePack.KeyAttribute("areaId")]
		public int areaId;

		[global::MessagePack.KeyAttribute("actionSets")]
		public UserActionSet[] actionSets;

		[global::MessagePack.KeyAttribute("areaItems")]
		public UserAreaItem[] areaItems;

		[global::MessagePack.KeyAttribute("userAreaStatus")]
		public UserAreaStatus userAreaStatus;
	}
}
