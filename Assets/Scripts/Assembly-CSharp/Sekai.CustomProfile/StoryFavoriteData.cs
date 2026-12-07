using System;
using MessagePack;
using Sekai.StoryFavorite;

namespace Sekai.CustomProfile
{
	[global::System.SerializableAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class StoryFavoriteData
	{
		[global::MessagePack.KeyAttribute("objectData")]
		public ObjectData objectData;

		public StoryFavoriteData()
		{
			objectData = new ObjectData();
		}

		
	}
}
