using System;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsSortFilterButton : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomTextMesh text;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomButton button;

		private global::System.Action onClick;

		public global::Sekai.UI.CustomButton Button => button;

		public string TextKey
		{
			get
			{
				return text.WordingKey;
			}
			set
			{
				text.SetWordingText(value);
			}
		}

		public string Text => text.text;

		public void Setup(global::System.Action onClick)
		{
			this.onClick = onClick;
			try
			{
				global::Sekai.UI.CustomButton component = GetComponent<global::Sekai.UI.CustomButton>();
				component.onClick.RemoveAllListeners();
				component.onClick.AddListener(OnClick);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void OnClick()
		{
			onClick?.Invoke();
		}
	}
}
