using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsMusicCollaborationRibbon : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh collaborationText;

		[global::UnityEngine.SerializeField]
		private float collaborationTextPadding = 18f;

		[global::UnityEngine.SerializeField]
		private float widthMax = 856f;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage coverImage;

		public bool Lock
		{
			get
			{
				return coverImage.gameObject.activeSelf;
			}
			set
			{
				coverImage.gameObject.SetActive(value);
			}
		}

		public void SetText(string text)
		{
			collaborationText.text = text;
			global::UnityEngine.RectTransform rectTransform = (global::UnityEngine.RectTransform)transform;
			global::UnityEngine.Vector2 sizeDelta = rectTransform.sizeDelta;
			float preferredWidth = collaborationText.preferredWidth;
			float num = collaborationTextPadding;
			float num2 = widthMax;
			rectTransform.sizeDelta = new global::UnityEngine.Vector2
			{
				x = ((!(preferredWidth + num > num2)) ? (preferredWidth + num) : num2),
				y = sizeDelta.y
			};
		}
	}
}
