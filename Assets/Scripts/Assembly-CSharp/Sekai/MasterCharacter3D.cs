using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterCharacter3D : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("characterType")]
		public string characterType;

		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("headCostume3dId")]
		public int headCostume3dId;

		[global::MessagePack.KeyAttribute("hairCostume3dId")]
		public int hairCostume3dId;

		[global::MessagePack.KeyAttribute("bodyCostume3dId")]
		public int bodyCostume3dId;

		[global::MessagePack.KeyAttribute("unit")]
		public string unit;

		[global::MessagePack.KeyAttribute("lookAtLimitX")]
		public float lookAtLimitX;

		[global::MessagePack.KeyAttribute("lookAtLimitY")]
		public float lookAtLimitY;

		public UnitType GetUnitType()
		{
			return global::CP.TextUtility.StringToEnum(unit, UnitType.none);
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			string text = characterType;
			characterType = ((text == null) ? null : string.Intern(text));
			string text2 = unit;
			unit = ((text2 == null) ? null : string.Intern(text2));
		}
	}
}
