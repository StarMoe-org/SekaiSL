using System;
using MessagePack;
using UnityEngine;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiCustomFixture : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiFixtureId")]
		public int mysekaiFixtureId;

		[global::MessagePack.KeyAttribute("mysekaiCustomFixtureType")]
		public string mysekaiCustomFixtureType;

		[global::MessagePack.KeyAttribute("mysekaiCustomFixtureOrnamentType")]
		public string mysekaiCustomFixtureOrnamentType;

		[global::MessagePack.KeyAttribute("customProfileResourceCollectionType")]
		public string customProfileResourceCollectionType;

		[global::MessagePack.KeyAttribute("width")]
		public int width;

		[global::MessagePack.KeyAttribute("height")]
		public int height;

		[global::MessagePack.KeyAttribute("depth")]
		public int depth;

		[global::MessagePack.KeyAttribute("baseAssetBundleName")]
		public string baseAssetBundleName;

		[global::MessagePack.KeyAttribute("ornamentAssetBundleName")]
		public string ornamentAssetBundleName;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::UnityEngine.Vector3Int GridSize { get; set; }

		

		

		

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			string value = customProfileResourceCollectionType;
			GridSize = new global::UnityEngine.Vector3Int(width, height, depth);
			if (!string.IsNullOrEmpty(value))
			{
				
				
				
			}
			if (!string.IsNullOrEmpty(customProfileResourceCollectionType))
			{
				
				
				
			}
			if (!string.IsNullOrEmpty(mysekaiCustomFixtureOrnamentType))
			{
				
				
				
			}
			if (!string.IsNullOrEmpty(mysekaiCustomFixtureType))
			{
				
				
				
			}
		}
	}
}
