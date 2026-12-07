using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterHonorLevel
	{
		[global::MessagePack.KeyAttribute("honorId")]
		public int honorId;

		[global::MessagePack.KeyAttribute("level")]
		public int level;

		[global::MessagePack.KeyAttribute("bonus")]
		public int bonus;

		[global::MessagePack.KeyAttribute("description")]
		public string description;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("honorRarity")]
		public string honorRarity;

		
	}
}
