using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserDiarkisAuthResponse
	{
		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("clientKey")]
		public string clientKey;

		[global::MessagePack.KeyAttribute("tcpHost")]
		public string tcpHost;

		[global::MessagePack.KeyAttribute("tcpPort")]
		public int tcpPort;

		[global::MessagePack.KeyAttribute("udpHost")]
		public string udpHost;

		[global::MessagePack.KeyAttribute("udpPort")]
		public int udpPort;

		[global::MessagePack.KeyAttribute("sid")]
		public string sid;

		[global::MessagePack.KeyAttribute("encryptionKey")]
		public string encryptionKey;

		[global::MessagePack.KeyAttribute("encryptionIv")]
		public string encryptionIv;

		[global::MessagePack.KeyAttribute("encryptionMacKey")]
		public string encryptionMacKey;

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsValidTCP => !string.IsNullOrEmpty(tcpHost);

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsValidUDP => !string.IsNullOrEmpty(udpHost);
	}
}
