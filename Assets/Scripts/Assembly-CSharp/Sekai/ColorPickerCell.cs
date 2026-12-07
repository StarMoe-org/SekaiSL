using System;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class ColorPickerCell : global::Sekai.UI.ListViewItem
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage colorImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject selected;

		public bool IsSelected
		{
			get
			{
				return selected.activeSelf;
			}
			set
			{
				selected.SetActive(value);
			}
		}

		public global::System.Action<global::UnityEngine.Color> OnClick { get; set; }

		public void Setup(global::UnityEngine.Color colorData)
		{
			selected.SetActive(value: false);
			colorImage.color = colorData;
			button.onClick.RemoveAllListeners();
			button.onClick.AddListener(() =>
			{
				global::CP.SystemUtility.SafeCallback(OnClick, colorImage.color);
			});
		}
	}
}
