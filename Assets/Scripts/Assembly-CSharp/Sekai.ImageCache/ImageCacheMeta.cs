using System;
using MessagePack;

namespace Sekai.ImageCache
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class ImageCacheMeta
	{
		[global::MessagePack.KeyAttribute("AssetName")]
		public string AssetName { get; set; }

		[global::MessagePack.KeyAttribute("ExpiredDate")]
		public global::System.DateTime ExpiredDate { get; set; }

		public bool HasExpired()
		{
			return (uint)((global::System.DateTime)ExpiredDate).Subtract(global::System.DateTime.Today).Days >> 31 != 0;
		}
	}
}
