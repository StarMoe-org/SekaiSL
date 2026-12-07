using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMusicNewlyWrittenInstrumental
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("musicId")]
		public int musicId;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;
	}
}
