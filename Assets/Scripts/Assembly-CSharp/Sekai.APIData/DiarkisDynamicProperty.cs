using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DiarkisDynamicProperty
	{
		[global::MessagePack.KeyAttribute("isRSend")]
		public byte isRSend;

		[global::MessagePack.KeyAttribute("values")]
		public global::System.Collections.Generic.Dictionary<int, byte[]> values;
	}
}
