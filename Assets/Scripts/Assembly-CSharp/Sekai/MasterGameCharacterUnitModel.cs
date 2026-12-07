using CP;
using UnityEngine;

namespace Sekai
{
	public class MasterGameCharacterUnitModel
	{
		private readonly MasterGameCharacterUnit _master;

		public int Id => _master.id;

		public int GameCharacterId => _master.gameCharacterId;

		public UnitType Unit { get; }

		public string SkinColorCode => _master.skinColorCode;

		public global::UnityEngine.Color SkinColor { get; }

		public global::UnityEngine.Color SkinShadowColor1 { get; }

		public global::UnityEngine.Color SkinShadowColor2 { get; }

		public global::UnityEngine.Color ColorCode { get; }

		public MasterGameCharacterUnitModel(int masterGameCharacterUnitId)
			: this(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(masterGameCharacterUnitId))
		{
			if (_master == null)
			{
				global::CP.LogUtility.LogError($"MasterGameCharacterUnitがnullです > masterGameCharacterUnitId:{masterGameCharacterUnitId}");
			}
		}

		public MasterGameCharacterUnitModel(MasterGameCharacterUnit master)
		{
			if (master != null)
			{
				_master = master;
				UnitType unitType = _master.UnitType;
				MasterGameCharacterUnit master2 = _master;
				Unit = unitType;
				global::UnityEngine.Color skinColor = master2.SkinColor;
				MasterGameCharacterUnit master3 = _master;
				SkinColor = skinColor;
				global::UnityEngine.Color skinShadowColor = master3.SkinShadowColor1;
				MasterGameCharacterUnit master4 = _master;
				SkinShadowColor1 = skinShadowColor;
				global::UnityEngine.Color skinShadowColor2 = master4.SkinShadowColor2;
				MasterGameCharacterUnit master5 = _master;
				SkinShadowColor2 = skinShadowColor2;
				ColorCode = master5.Color;
			}
		}
	}
}
