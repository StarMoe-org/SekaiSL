using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiRoomRequest
	{
		[global::MessagePack.KeyAttribute("roomProperty")]
		public DiarkisDynamicProperty roomProperty;
	}
}
