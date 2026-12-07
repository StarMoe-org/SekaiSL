using System.Collections.Generic;
using CP;
using UnityEngine;

namespace Sekai
{
	public static class UnitUtility
	{
		public static readonly global::System.Collections.Generic.Dictionary<int, global::Sekai.UnitType> DisplayOrderUnitType = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UnitType>
		{
			{
				0,
				UnitType.any
			},
			{
				1,
				UnitType.piapro
			},
			{
				2,
				UnitType.light_sound
			},
			{
				3,
				UnitType.idol
			},
			{
				4,
				UnitType.street
			},
			{
				5,
				UnitType.theme_park
			},
			{
				6,
				UnitType.school_refusal
			},
			{
				7,
				UnitType.none
			}
		};

		public static global::UnityEngine.Color GetUnitColor(UnitType unitType)
		{
			float r;
			float g;
			float b;
			float a;
			if (!UnityEngine.ColorUtility.TryParseHtmlString(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitProfile(unitType.ToString()).colorCode, out var color))
			{
				r = 1f;
				g = 1f;
				b = 1f;
				a = 1f;
			}
			else
			{
				float r2 = color.r;
				float g2 = color.g;
				float b2 = color.b;
				a = color.a;
				b = b2;
				g = g2;
				r = r2;
			}
			return new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			};
		}

		public static int GetSeq(UnitType unitType)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitProfile(unitType.ToString()).seq;
		}

		public static string GetName(UnitType unitType)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitProfile(unitType.ToString()).unitName;
		}

		public static string GetUnitNameForProfile(UnitType unitType)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterUnitProfile(unitType.ToString()).unitProfileName;
		}

		public static string GetImageRuleName(UnitType unitType)
		{
			return ((uint)(unitType + -1) >= 6u) ? string.Empty : (unitType switch
			{
				UnitType.piapro => "vs", 
				UnitType.theme_park => "ws", 
				UnitType.idol => "mj", 
				UnitType.street => "vb", 
				UnitType.light_sound => "ln", 
				_ => "25", 
			});
		}

		public static string GetUnitNonLineIconSpriteName(UnitType unitType)
		{
			return "icon_unit_" + GetImageRuleName(unitType) + "_wh";
		}

		public static string GetUnitNonLineLargeIconSpriteName(UnitType unitType)
		{
			return "icon_unit_" + GetImageRuleName(unitType) + "_l_wh";
		}
	}
}
