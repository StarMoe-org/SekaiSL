using CP;
using CP.Extensions;
using MessagePack;
using Sekai.Constants;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class ResourceBoxDetail : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("resourceBoxPurpose")]
		public string resourceBoxPurpose;

		[global::MessagePack.KeyAttribute("resourceBoxId")]
		public int resourceBoxId;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("resourceType")]
		public string resourceType;

		[global::MessagePack.KeyAttribute("resourceId")]
		public int resourceId;

		[global::MessagePack.KeyAttribute("resourceLevel")]
		public int resourceLevel;

		[global::MessagePack.KeyAttribute("resourceQuantity")]
		public int resourceQuantity;

		[global::MessagePack.IgnoreMemberAttribute]
		public int Costume3dId { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public int Costume3dGroupId { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public CostumePartType PartType { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public FigureType Figure { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public int ColorId { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.Constants.ResourceType ResourceType { get; private set; }

		public void CostumeSetup()
		{
			if (resourceType == "costume_3d")
			{
				MasterCostume3D masterCostume3D = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3D(resourceId);
				if (masterCostume3D != null)
				{
					Costume3dId = masterCostume3D.id;
					Costume3dGroupId = masterCostume3D.costume3dGroupId;
					PartType = masterCostume3D.partType.TryGetEnum(CostumePartType.undefined);
					Figure = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterCostume3D.characterId).Figure;
					ColorId = masterCostume3D.colorId;
				}
			}
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			string text = resourceBoxPurpose;
			resourceBoxPurpose = ((text == null) ? null : string.Intern(text));
			string text2 = resourceType;
			resourceType = ((text2 == null) ? null : string.Intern(text2));
			ResourceType = resourceType.TryGetEnum<global::Sekai.Constants.ResourceType>();
		}
	}
}
