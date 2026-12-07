using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsFillCover : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private ColorFader fader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage fillImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton closeButton;

		public global::UnityEngine.Color FillColor
		{
			get
			{
				return fader.CurrentColor;
			}
			set
			{
				fader.Set(value);
			}
		}

		public ColorFader Fader => fader;

		public global::Sekai.UI.CustomButton CloseButton => closeButton;

		public bool EnableClick
		{
			get
			{
				return fillImage.raycastTarget;
			}
			set
			{
				fillImage.raycastTarget = value;
			}
		}

		private void Awake()
		{
			fillImage.rectTransform.anchorMin = global::UnityEngine.Vector2.zero;
			fillImage.rectTransform.anchorMax = global::UnityEngine.Vector2.one;
			fillImage.rectTransform.offsetMin = global::UnityEngine.Vector2.zero;
			fillImage.rectTransform.offsetMax = global::UnityEngine.Vector2.zero;
		}
	}
}
