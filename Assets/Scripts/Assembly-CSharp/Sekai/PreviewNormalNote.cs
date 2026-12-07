using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class PreviewNormalNote : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup canvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage previewImage;

		public global::Sekai.UI.CustomImage PreviewImage => previewImage;

		public float Alpha
		{
			get
			{
				return canvasGroup.alpha;
			}
			set
			{
				canvasGroup.alpha = value;
			}
		}

		private void Awake()
		{
			canvasGroup.alpha = 0f;
		}
	}
}
