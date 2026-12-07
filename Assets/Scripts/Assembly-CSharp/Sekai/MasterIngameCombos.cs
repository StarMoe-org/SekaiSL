using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterIngameCombos
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("fromCount")]
		public int fromCount;

		[global::MessagePack.KeyAttribute("toCount")]
		public int toCount;

		[global::MessagePack.KeyAttribute("scoreCoefficient")]
		public float scoreCoefficient;
	}
}
