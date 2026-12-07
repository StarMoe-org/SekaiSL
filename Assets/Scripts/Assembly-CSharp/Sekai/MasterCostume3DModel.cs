using CP;
using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterCostume3DModel : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("costume3dId")]
		public int costume3dId;

		[global::MessagePack.KeyAttribute("unit")]
		public string unit;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("headCostume3dAssetbundleType")]
		public string headCostume3dAssetbundleType;

		[global::MessagePack.KeyAttribute("colorAssetbundleName")]
		public string colorAssetbundleName;

		[global::MessagePack.KeyAttribute("thumbnailAssetbundleName")]
		public string thumbnailAssetbundleName;

		[global::MessagePack.KeyAttribute("part")]
		public string part;

		[global::MessagePack.IgnoreMemberAttribute]
		public UnitType Unit { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public HeadCostume3dAssetbundleType HeadCostume3dAssetbundleType { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			global::CP.TextUtility.Intern(ref unit);
			global::CP.TextUtility.Intern(ref headCostume3dAssetbundleType);
			global::CP.TextUtility.Intern(ref colorAssetbundleName);
			Unit = unit.TryGetEnum<UnitType>();
			HeadCostume3dAssetbundleType = headCostume3dAssetbundleType.TryGetEnum<HeadCostume3dAssetbundleType>();
		}
	}
}
