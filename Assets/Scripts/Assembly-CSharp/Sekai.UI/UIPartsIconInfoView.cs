using UnityEngine;

namespace Sekai.UI
{
	public sealed class UIPartsIconInfoView : global::UnityEngine.MonoBehaviour
	{
		public class ViewData
		{
			public string InfoTextKey;

			public bool IsLocked;
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject infoTextRoot;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh infoText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject lockedObject;

		public void Setup(ViewData viewData)
		{
			SetInfoText(viewData.InfoTextKey);
			lockedObject.SetActive(viewData.IsLocked);
		}

		private void SetInfoText(string infoTextKey)
		{
			bool flag = string.IsNullOrEmpty(infoTextKey);
			infoTextRoot.SetActive(!flag);
			if (!flag)
			{
				string value = global::Sekai.WordingManager.Get(infoTextKey);
				infoText.SetText(value);
			}
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}
	}
}
