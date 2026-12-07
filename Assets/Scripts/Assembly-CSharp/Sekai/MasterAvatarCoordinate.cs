using MessagePack;
using UnityEngine;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterAvatarCoordinate : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("skinColorCode")]
		public string skinColorCode;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("costumeAssetbundleName")]
		public string costumeAssetbundleName;

		[global::MessagePack.KeyAttribute("accessoryPart")]
		public string accessoryPart;

		[global::MessagePack.KeyAttribute("accessoryAssetbundleName")]
		public string accessoryAssetbundleName;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::UnityEngine.Color SkinColor { get; private set; }

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			SkinColor = ColorUtility.Create(skinColorCode);
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
