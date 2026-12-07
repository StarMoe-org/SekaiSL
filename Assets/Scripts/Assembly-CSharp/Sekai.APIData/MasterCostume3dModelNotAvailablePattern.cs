using CP;
using CP.Extensions;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterCostume3dModelNotAvailablePattern : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("headCostume3dId")]
		public int headCostume3dId;

		[global::MessagePack.KeyAttribute("hairCostume3dId")]
		public int hairCostume3dId;

		[global::MessagePack.KeyAttribute("unit")]
		public string unit;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.UnitType Unit { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			global::CP.TextUtility.Intern(ref unit);
			Unit = unit.TryGetEnum<global::Sekai.UnitType>();
		}
	}
}
