using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMaterialAutoExchangeMusicVocal
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("materialId")]
		public int materialId;

		[global::MessagePack.KeyAttribute("musicVocalId")]
		public int musicVocalId;

		[global::MessagePack.KeyAttribute("obtainAt")]
		public long obtainAt;
	}
}
