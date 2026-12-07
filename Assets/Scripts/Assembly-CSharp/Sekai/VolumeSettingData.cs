using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class VolumeSettingData
	{
		[global::MessagePack.KeyAttribute("Bgm")]
		public float Bgm;

		[global::MessagePack.KeyAttribute("Se")]
		public float Se;

		[global::MessagePack.KeyAttribute("Voice")]
		public float Voice;
	}
}
