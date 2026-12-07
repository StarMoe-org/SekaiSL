using System;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public sealed class UnitFilterDialog : Common2ButtonDialog, global::System.IDisposable
	{
		private enum FilterType
		{
			All,
			Piapro,
			LightSound,
			Idol,
			Street,
			ThemePark,
			SchoolRefusal,
			Other
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomIndexToggleGroup _filterUnitGroup;

		private global::System.Action<global::Sekai.UnitType> _onFiltered;

		public void Setup(UnitType unitType, global::System.Action<global::Sekai.UnitType> onFiltered)
		{
			FilterType selectedIndexWithoutNotify = ConvertUnitTypeToFilterType(unitType);
			_filterUnitGroup.SetSelectedIndexWithoutNotify((int)selectedIndexWithoutNotify);
			_onFiltered = onFiltered;
		}

		private UnitType GetCurrentSelectedUnitType()
		{
			return ConvertFilterTypeToUnitType((FilterType)_filterUnitGroup.SelectedIndex);
		}

		private UnitType ConvertFilterTypeToUnitType(FilterType filterUnitType)
		{
			if ((uint)filterUnitType < 8u)
			{
				return filterUnitType switch
				{
					FilterType.All => UnitType.any, 
					FilterType.Piapro => UnitType.piapro, 
					FilterType.LightSound => UnitType.light_sound, 
					FilterType.Idol => UnitType.idol, 
					FilterType.Street => UnitType.street, 
					FilterType.ThemePark => UnitType.theme_park, 
					FilterType.SchoolRefusal => UnitType.school_refusal, 
					_ => UnitType.none, 
				};
			}
			throw new global::System.ArgumentOutOfRangeException("filterUnitType", filterUnitType, null);
		}

		private FilterType ConvertUnitTypeToFilterType(UnitType unitType)
		{
			if ((uint)unitType < 8u)
			{
				return unitType switch
				{
					UnitType.none => FilterType.Other, 
					UnitType.piapro => FilterType.Piapro, 
					UnitType.theme_park => FilterType.ThemePark, 
					UnitType.idol => FilterType.Idol, 
					UnitType.street => FilterType.Street, 
					UnitType.light_sound => FilterType.LightSound, 
					UnitType.school_refusal => FilterType.SchoolRefusal, 
					_ => FilterType.All, 
				};
			}
			throw new global::System.ArgumentOutOfRangeException("unitType", unitType, null);
		}

		protected override void OnClickOK()
		{
			_onFiltered?.Invoke(GetCurrentSelectedUnitType());
			base.OnClickOK();
		}

		public override void Close()
		{
			_onFiltered = null;
			base.Close();
		}

		public void Dispose()
		{
			_onFiltered = null;
		}
	}
}
