using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public sealed class CommonVerticalTextListCell : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _productNameText;

		public void Initialize(CommonTextListCellViewData viewData)
		{
			_productNameText.SetText(viewData.DisplayText);
		}
	}
}
