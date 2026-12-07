using System;
using System.Collections.Generic;
using Sekai.UI;
using UnityEngine;
using uPalette.Generated;

namespace Sekai
{
	public class UIPartsSelectorCell : global::Sekai.UI.UIPartsSelectorCellBase<global::Sekai.UIPartsSelectorCell.ViewData>
	{
		public class ViewData : global::Sekai.UI.UIPartsSelectorCellBase<global::Sekai.UIPartsSelectorCell.ViewData>.ViewDataBase
		{
			public ViewData(int index)
				: base(index)
			{
			}
		}

		private static readonly global::System.Lazy<global::System.Collections.Generic.Dictionary<bool, global::UnityEngine.Color>> ActiveTextColorTable = new global::System.Lazy<global::System.Collections.Generic.Dictionary<bool, global::UnityEngine.Color>>(() => new global::System.Collections.Generic.Dictionary<bool, global::UnityEngine.Color>
		{
			{
				true,
				PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.base_dbl)
			},
			{
				false,
				PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.base_wh)
			}
		});

		protected override global::UnityEngine.Color GetTextColor(bool isSelected)
		{
			return ActiveTextColorTable.Value[isSelected];
		}

		protected override global::UnityEngine.Color GetIconColor(bool isSelected)
		{
			return ActiveTextColorTable.Value[isSelected];
		}
	}
}
