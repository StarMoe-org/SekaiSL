using System;
using MessagePack;

namespace Sekai.CustomProfile
{
	[global::System.SerializableAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class BondsHonorData
	{
		[global::MessagePack.KeyAttribute("objectData")]
		public ObjectData objectData;

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("fullSize")]
		public bool fullSize;

		[global::MessagePack.KeyAttribute("wordId")]
		public int wordId;

		[global::MessagePack.KeyAttribute("inverse")]
		public bool inverse;

		[global::MessagePack.KeyAttribute("useUnitVirtualSinger")]
		public bool useUnitVirtualSinger;

		public BondsHonorData()
		{
			objectData = new ObjectData();
			id = 0;
			fullSize = false;
			wordId = 0;
			inverse = false;
			useUnitVirtualSinger = false;
		}

		
	}
}
