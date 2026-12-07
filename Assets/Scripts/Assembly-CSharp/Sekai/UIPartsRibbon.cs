using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsRibbon : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup canvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh message;

		[global::UnityEngine.SerializeField]
		private bool disableOnAwake = true;

		public bool Enable
		{
			set
			{
				canvasGroup.alpha = ((!value) ? 0f : 1f);
			}
		}

		public string MessageKey
		{
			set
			{
				global::Sekai.UI.CustomTextMesh customTextMesh = message;
				customTextMesh.UseWordingKey = true;
				customTextMesh.SetWordingText(value);
			}
		}

		public string MessageText
		{
			set
			{
				global::Sekai.UI.CustomTextMesh customTextMesh = message;
				customTextMesh.UseWordingKey = false;
				customTextMesh.text = value;
			}
		}

		private void Awake()
		{
			if (disableOnAwake)
			{
				canvasGroup.alpha = 0f;
			}
		}
	}
}
