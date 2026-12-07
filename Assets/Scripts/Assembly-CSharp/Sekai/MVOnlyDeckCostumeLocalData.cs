using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MVOnlyDeckCostumeLocalData : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("memberIndex")]
		public int memberIndex;

		[global::MessagePack.KeyAttribute("headCostume3dId")]
		public int headCostume3dId;

		[global::MessagePack.KeyAttribute("hairCostume3dId")]
		public int hairCostume3dId;

		[global::MessagePack.KeyAttribute("bodyCostume3dId")]
		public int bodyCostume3dId;

		[global::MessagePack.KeyAttribute("unit")]
		public string unit;

		[global::MessagePack.IgnoreMemberAttribute]
		public UnitType UnitType { get; private set; }

		public MVOnlyDeckCostumeLocalData()
		{
		}

		public MVOnlyDeckCostumeLocalData(int memberIndex, UnitType unitType)
		{
			this.memberIndex = memberIndex;
			UnitType = unitType;
			unit = unitType.ToString();
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			UnitType = unit.TryGetEnum<UnitType>();
		}

		public void SetUnitType(UnitType unitType)
		{
			UnitType = unitType;
			unit = unitType.ToString();
		}
	}
}
