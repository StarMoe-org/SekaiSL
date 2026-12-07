using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterGachaInformation
	{
		[global::MessagePack.KeyAttribute("gachaId")]
		public int gachaId;

		[global::MessagePack.KeyAttribute("summary")]
		public string summary;

		[global::MessagePack.KeyAttribute("description")]
		public string description;
	}
}
