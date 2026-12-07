using UnityEngine;

namespace Sekai
{
	[global::UnityEngine.RequireComponent(typeof(UIPartsSelectorCell))]
	public class DeckSelectorCell : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _rectTransform;

		[global::UnityEngine.SerializeField]
		private UIPartsSelectorCell cell;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform mainObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject mainCoverObj;

		public UIPartsSelectorCell Cell => cell;

		public global::UnityEngine.RectTransform RectTransform => _rectTransform;

		public void SetActiveMainLabel(bool enable)
		{
			mainObj.gameObject.SetActive(enable);
		}

		public void SetActiveMainLabelCover(bool enable)
		{
			mainCoverObj.gameObject.SetActive(enable);
		}

		public void SetButtonEnable(bool enable)
		{
			cell.SetEnabled(enable);
		}
	}
}
