using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class GetAndroidGpgsSubResponse
	{
		[global::MessagePack.KeyAttribute("sub")]
		public string sub;
	}
}
