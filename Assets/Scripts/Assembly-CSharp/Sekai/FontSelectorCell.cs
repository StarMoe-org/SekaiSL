using System;
using CP;
using Sekai.CustomProfile;
using Sekai.UI;
using TMPro;
using UnityEngine;

namespace Sekai
{
	public class FontSelectorCell : global::Sekai.UI.ListViewItem
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh text;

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

		public global::System.Action<global::Sekai.CustomProfile.MasterFont> OnClick { get; set; }

		public void Setup(global::Sekai.CustomProfile.MasterFont master)
		{
			selected.SetActive(value: false);
			text.font = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle<global::TMPro.TMP_FontAsset>("custom_profile/font", master.fontName);
			button.onClick.RemoveAllListeners();
			button.onClick.AddListener(() =>
			{
				OnClick?.Invoke(master);
			});
		}
	}
}
