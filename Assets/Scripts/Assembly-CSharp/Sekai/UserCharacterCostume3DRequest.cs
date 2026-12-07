using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCharacterCostume3DRequest
	{
		[global::MessagePack.KeyAttribute("headCostume3dId")]
		public int headCostume3dId;

		[global::MessagePack.KeyAttribute("bodyCostume3dId")]
		public int bodyCostume3dId;

		[global::MessagePack.KeyAttribute("hairCostume3dId")]
		public int hairCostume3dId;
	}
}
