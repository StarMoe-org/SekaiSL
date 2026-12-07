using System;
using CP;
using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterLiveMissionPath : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("liveMissionPeriodId")]
		public int liveMissionPeriodId;

		[global::MessagePack.KeyAttribute("costumeName")]
		public string costumeName;

		[global::MessagePack.KeyAttribute("character3dId1")]
		public int character3dId1;

		[global::MessagePack.KeyAttribute("character3dId2")]
		public int character3dId2;

		[global::MessagePack.KeyAttribute("maleAssetbundleName")]
		public string maleAssetbundleName;

		[global::MessagePack.KeyAttribute("femaleAssetbundleName")]
		public string femaleAssetbundleName;

		[global::MessagePack.IgnoreMemberAttribute]
		public UnitType CharacterUnitType1 { get; set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public UnitType CharacterUnitType2 { get; set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public int BodyCostume3dId1 { get; set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public int BodyCostume3dId2 { get; set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public int HairCostume3dId1 { get; set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public int HairCostume3dId2 { get; set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public int AccessoryCostume3dId1 { get; set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public int AccessoryCostume3dId2 { get; set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime StartMissionTime { get; set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime EndMissionTime { get; set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public int CharacterId1 { get; set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public int CharacterId2 { get; set; }

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		public void ExtensionSetup()
		{
			CharacterId1 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetCharacter3D(character3dId1).characterId;
			CharacterId2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetCharacter3D(character3dId2).characterId;
			CharacterUnitType1 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetCharacter3D(character3dId1).unit.TryGetEnum<UnitType>();
			CharacterUnitType2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetCharacter3D(character3dId2).unit.TryGetEnum<UnitType>();
			BodyCostume3dId1 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetCharacter3D(character3dId1).bodyCostume3dId;
			BodyCostume3dId2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetCharacter3D(character3dId2).bodyCostume3dId;
			HairCostume3dId1 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetCharacter3D(character3dId1).hairCostume3dId;
			HairCostume3dId2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetCharacter3D(character3dId2).hairCostume3dId;
			AccessoryCostume3dId1 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetCharacter3D(character3dId1).headCostume3dId;
			AccessoryCostume3dId2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetCharacter3D(character3dId2).headCostume3dId;
			StartMissionTime = TimeUtility.TimestampToDateTime(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLiveMissionPeriods(liveMissionPeriodId).startAt);
			EndMissionTime = TimeUtility.TimestampToDateTime(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLiveMissionPeriods(liveMissionPeriodId).endAt);
		}
	}
}
