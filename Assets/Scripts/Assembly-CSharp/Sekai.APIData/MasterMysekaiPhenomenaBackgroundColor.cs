using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiPhenomenaBackgroundColor
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("baseColor")]
		public string baseColor;

		[global::MessagePack.KeyAttribute("groundColor")]
		public string groundColor;

		[global::MessagePack.KeyAttribute("gradationColor")]
		public string gradationColor;

		[global::MessagePack.KeyAttribute("cornerColor")]
		public string cornerColor;

		[global::MessagePack.KeyAttribute("groundHighlightColor")]
		public string groundHighlightColor;
	}
}
