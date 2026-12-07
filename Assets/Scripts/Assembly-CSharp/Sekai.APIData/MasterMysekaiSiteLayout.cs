using CP;
using MessagePack;
using Sekai.Mysekai;
using UnityEngine;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiSiteLayout : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiSiteLevelId")]
		public int mysekaiSiteLevelId;

		[global::MessagePack.KeyAttribute("mysekaiLayoutType")]
		public string mysekaiLayoutType;

		[global::MessagePack.KeyAttribute("width")]
		public int width;

		[global::MessagePack.KeyAttribute("height")]
		public int height;

		[global::MessagePack.KeyAttribute("depth")]
		public int depth;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::UnityEngine.Vector3Int SiteGridCount { get; private set; }

		

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			string text = mysekaiLayoutType;
			SiteGridCount = new global::UnityEngine.Vector3Int(width, height, depth);
			
		}
	}
}
