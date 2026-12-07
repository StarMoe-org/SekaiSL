using System;
using System.Collections.Generic;
using CP;
using UnityEngine;

namespace Sekai.UI
{
	public class UIPartsUnitIcon : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		public class UnitSetting
		{
			[global::UnityEngine.SerializeField]
			public global::Sekai.UnitType Type;

			[global::UnityEngine.SerializeField]
			public global::UnityEngine.Sprite Sprite;
		}

		[global::UnityEngine.SerializeField]
		private CustomImage _unit;

		[global::UnityEngine.SerializeField]
		private CustomImage _baseImage;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.UI.UIPartsUnitIcon.UnitSetting> _unitSettings;

		public void Setup(global::Sekai.UnitType type)
		{
			UnitSetting unitSetting = _unitSettings.Find((UnitSetting x) => x.Type == type);
			CustomImage unit = _unit;
			if (unitSetting != null)
			{
				unit.sprite = unitSetting.Sprite;
				_unit.SetActive(active: true);
				global::UnityEngine.Color unitColor = global::Sekai.UnitUtility.GetUnitColor(type);
				_baseImage.color = unitColor;
				_baseImage.SetActive(active: true);
				global::Sekai.MasterGameCharacterUnit masterGameCharacterUnit = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(21, global::Sekai.UnitType.piapro);
				global::Sekai.UnitType unitType = type;
				CustomImage unit2 = _unit;
				float a;
				float b2;
				float g2;
				float r2;
				if (unitType == global::Sekai.UnitType.piapro)
				{
					global::UnityEngine.Color color = masterGameCharacterUnit.Color;
					float r = color.r;
					float g = color.g;
					float b = color.b;
					a = color.a;
					b2 = b;
					g2 = g;
					r2 = r;
				}
				else
				{
					r2 = 1f;
					g2 = 1f;
					b2 = 1f;
					a = 1f;
				}
				unit2.color = new global::UnityEngine.Color
				{
					r = r2,
					g = g2,
					b = b2,
					a = a
				};
			}
			else
			{
				unit.SetActive(active: false);
				_baseImage.SetActive(active: false);
			}
		}
	}
}
