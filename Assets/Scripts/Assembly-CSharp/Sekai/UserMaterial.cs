using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMaterial
	{
		[global::MessagePack.KeyAttribute("materialId")]
		public int materialId;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;
	}
}
