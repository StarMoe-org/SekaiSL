using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MVOnlyDeckFixCostumeLocalData : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("unit")]
		public string unit;

		[global::MessagePack.IgnoreMemberAttribute]
		public UnitType UnitType { get; set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsValid
		{
			get
			{
				if (characterId >= 1)
				{
					return UnitType != UnitType.none;
				}
				return false;
			}
		}

		public MVOnlyDeckFixCostumeLocalData()
		{
		}

		public MVOnlyDeckFixCostumeLocalData(UnitType unitType)
		{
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
	}
}
