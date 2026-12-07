using System;
using MessagePack;
using UnityEngine.Serialization;

namespace Sekai.CustomProfile
{
	[global::System.SerializableAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class GeneralData
	{
		[global::MessagePack.KeyAttribute("objectData")]
		public ObjectData objectData;

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("PlayerInfoResourceId")]
		[global::MessagePack.KeyAttribute("type")]
		public int playerInfoResourceId;

		public GeneralData()
		{
			objectData = new ObjectData();
			playerInfoResourceId = 0;
		}

		
	}
}
