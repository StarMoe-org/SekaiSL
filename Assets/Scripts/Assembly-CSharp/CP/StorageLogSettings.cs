using MessagePack;

namespace CP
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class StorageLogSettings
	{
		[global::MessagePack.KeyAttribute("FilterRule")]
		public uint FilterRule;
	}
}
