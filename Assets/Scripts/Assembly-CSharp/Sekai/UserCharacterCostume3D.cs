using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCharacterCostume3D
	{
		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("unit")]
		public string unit;

		[global::MessagePack.KeyAttribute("headCostume3dId")]
		public int headCostume3dId;

		[global::MessagePack.KeyAttribute("hairCostume3dId")]
		public int hairCostume3dId;

		[global::MessagePack.KeyAttribute("bodyCostume3dId")]
		public int bodyCostume3dId;

		[global::MessagePack.IgnoreMemberAttribute]
		public UnitType UnitType => global::CP.TextUtility.StringToEnum(unit, UnitType.none);

		public UserCharacterCostume3D()
		{
			characterId = 0;
			unit = string.Empty;
			headCostume3dId = 0;
			hairCostume3dId = 0;
			bodyCostume3dId = 0;
		}

		public UserCharacterCostume3D(int characterId, string unit, int headCostume3dId, int hairCostume3dId, int bodyCostume3dId)
		{
			this.unit = unit;
			this.characterId = characterId;
			this.headCostume3dId = headCostume3dId;
			this.hairCostume3dId = hairCostume3dId;
			this.bodyCostume3dId = bodyCostume3dId;
		}
	}
}
