using CP;
using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterCostume3D : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("costume3dGroupId")]
		public int costume3dGroupId;

		[global::MessagePack.KeyAttribute("costume3dType")]
		public string costume3dType;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("partType")]
		public string partType;

		[global::MessagePack.KeyAttribute("colorId")]
		public int colorId;

		[global::MessagePack.KeyAttribute("colorName")]
		public string colorName;

		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("costume3dRarity")]
		public string costume3dRarity;

		[global::MessagePack.KeyAttribute("howToObtain")]
		public string howToObtain;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("designer")]
		public string designer;

		[global::MessagePack.KeyAttribute("publishedAt")]
		public long publishedAt;

		[global::MessagePack.KeyAttribute("archivePublishedAt")]
		public long archivePublishedAt;

		[global::MessagePack.KeyAttribute("archiveDisplayType")]
		public string archiveDisplayType;

		[global::MessagePack.IgnoreMemberAttribute]
		public CostumePartType CostumePartType { get; private set; }

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			CostumePartType = partType.TryGetEnum<CostumePartType>();
			global::CP.TextUtility.Intern(ref costume3dType);
			global::CP.TextUtility.Intern(ref name);
			global::CP.TextUtility.Intern(ref partType);
			global::CP.TextUtility.Intern(ref colorName);
			global::CP.TextUtility.Intern(ref costume3dRarity);
			global::CP.TextUtility.Intern(ref howToObtain);
			global::CP.TextUtility.Intern(ref archiveDisplayType);
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
