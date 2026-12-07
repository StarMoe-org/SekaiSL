using UnityEngine;

namespace Sekai
{
	public class UIPartsUnitSelectorCell : UIPartsSelectorCell
	{
		[global::UnityEngine.SerializeField]
		private UnitLogoLoader unitLogoLoader;

		public UnitType UnitType => unitLogoLoader.UnitType;
	}
}
