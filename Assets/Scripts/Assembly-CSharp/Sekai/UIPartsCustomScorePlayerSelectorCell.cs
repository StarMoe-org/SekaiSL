using Sekai.UI;
using UnityEngine;
using uPalette.Generated;

namespace Sekai
{
	public class UIPartsCustomScorePlayerSelectorCell : global::Sekai.UI.UIPartsSelectorCellBase<global::Sekai.UIPartsCustomScorePlayerSelectorCell.ViewData>
	{
		public class ViewData : global::Sekai.UI.UIPartsSelectorCellBase<global::Sekai.UIPartsCustomScorePlayerSelectorCell.ViewData>.ViewDataBase
		{
			public int MemberIndex { get; set; }

			public ViewData(int index, string title)
				: base(index)
			{
				Title = title;
				MemberIndex = index;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _indexColor;

		public override void Setup(ViewData viewData)
		{
			base.Setup(viewData);
			int memberIndex = viewData.MemberIndex;
			_indexColor.color = ColorUtility.GetMultiLivePanelPlayerColor(memberIndex);
		}

		protected override global::UnityEngine.Color GetTextColor(bool isSelected)
		{
			return PaletteUtility.GetColor((!isSelected) ? global::uPalette.Generated.ColorEntry.base_wh : global::uPalette.Generated.ColorEntry.base_dbl);
		}
	}
}
