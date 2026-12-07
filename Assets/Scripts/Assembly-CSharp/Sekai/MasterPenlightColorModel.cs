using CP;
using UnityEngine;

namespace Sekai
{
	public class MasterPenlightColorModel
	{
		private const int OffId = -1;

		private MasterPenlightColor master;

		public int Id => master.id;

		public int Seq => master.seq;

		public string Name => master.name;

		public string Description => master.description;

		private string colorCode => master.colorCode;

		public string AssetbundleName => master.assetbundleName;

		public int CharacterId => master.characterId;

		public string Unit => master.unit;

		public UnitType UnitType { get; }

		public global::UnityEngine.Color Color { get; }

		public string SmallIconName { get; }

		public string PenlightIconName { get; }

		public bool IsExist => master != null;

		public bool IsOff => master.id == -1;

		public MasterPenlightColorModel(MasterPenlightColor master)
		{
			this.master = master;
			if (master != null)
			{
				Color = ColorUtility.Create(master.colorCode);
				UnitType = ((!string.IsNullOrEmpty(master.unit)) ? global::CP.TextUtility.StringToEnum(master.unit, UnitType.none) : UnitType.none);
				SmallIconName = GetCharacterSmallIconSpriteName();
				PenlightIconName = GetPenlightIconSpriteName();
			}
		}

		public static MasterPenlightColorModel CreateDummyModel(int id, string colorCode, UnitType unitType = UnitType.none)
		{
			MasterPenlightColor masterPenlightColor = new MasterPenlightColor();
			masterPenlightColor.id = id;
			masterPenlightColor.colorCode = colorCode;
			masterPenlightColor.unit = unitType.ToString();
			return new MasterPenlightColorModel(masterPenlightColor);
		}

		private string GetPenlightIconSpriteName()
		{
			MasterPenlightColor masterPenlightColor = master;
			int characterId = masterPenlightColor.characterId;
			if (characterId != 0)
			{
				return $"chr_ts_{characterId}_penlight";
			}
			if (!string.IsNullOrEmpty(masterPenlightColor.unit))
			{
				UnitType unitType = UnitType;
				if ((uint)(unitType + -2) > 4u)
				{
					return string.Empty;
				}
				return (unitType + -2) switch
				{
					UnitType.street => "unit_ts_5_penlight", 
					UnitType.idol => "unit_ts_1_penlight", 
					UnitType.theme_park => "unit_ts_3_penlight", 
					UnitType.piapro => "unit_ts_2_penlight", 
					_ => "unit_ts_4_penlight", 
				};
			}
			return string.Empty;
		}

		private string GetCharacterSmallIconSpriteName()
		{
			MasterPenlightColor masterPenlightColor = master;
			int characterId = masterPenlightColor.characterId;
			if (characterId != 0)
			{
				return $"chr_ts_90_{characterId}_g2";
			}
			if (!string.IsNullOrEmpty(masterPenlightColor.unit))
			{
				UnitType unitType = master.UnitType;
				if ((uint)(unitType + -1) > 5u)
				{
					return string.Empty;
				}
				return (unitType + -1) switch
				{
					UnitType.light_sound => "icon_unit_square_25", 
					UnitType.street => "icon_unit_square_ln", 
					UnitType.idol => "icon_unit_square_vbs", 
					UnitType.theme_park => "icon_unit_square_mmj", 
					UnitType.piapro => "icon_unit_square_ws", 
					_ => "icon_unit_square_vs", 
				};
			}
			return string.Empty;
		}
	}
}
