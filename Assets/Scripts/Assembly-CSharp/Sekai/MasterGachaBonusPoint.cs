using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterGachaBonusPoint
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("resourceType")]
		public string resourceType;

		[global::MessagePack.KeyAttribute("point")]
		public float point;
	}
}
