using System;
using System.Collections.Generic;
using MessagePack;

namespace Sekai.MusicScoreMaker.Ingame.Models
{
	[global::System.SerializableAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class ClipboardCacheListData
	{
		[global::MessagePack.KeyAttribute(0)]
		public global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData> Caches { get; set; }

		public ClipboardCacheListData()
		{
			Caches = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData>();
		}
	}
}
