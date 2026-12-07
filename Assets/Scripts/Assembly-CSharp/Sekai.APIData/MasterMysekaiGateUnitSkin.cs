using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiGateUnitSkin : global::MessagePack.IMessagePackSerializationCallbackReceiver, IMasterMysekaiGateSkin
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("unit")]
		public string unit;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.IgnoreMemberAttribute]
		public int Id => id;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.UnitType Unit => UnitType;

		[global::MessagePack.IgnoreMemberAttribute]
		public string Name => name.ToString();

		[global::MessagePack.IgnoreMemberAttribute]
		public string AssetBundleName => assetbundleName;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.UnitType UnitType { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			UnitType = global::CP.TextUtility.StringToEnum(unit, global::Sekai.UnitType.none);
		}
	}
}
