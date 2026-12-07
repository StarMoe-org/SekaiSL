using System;
using System.Collections.Generic;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsLogoThumbnail : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		public class LogoSetting
		{
			[global::UnityEngine.SerializeField]
			public UnitType Type;

			[global::UnityEngine.SerializeField]
			public global::UnityEngine.Sprite Image;
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage logo;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh any;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.UIPartsLogoThumbnail.LogoSetting> logoSmallOutLineSettings;

		private global::System.Collections.Generic.Dictionary<global::Sekai.LogoThumbnailSize, global::System.Collections.Generic.List<global::Sekai.UIPartsLogoThumbnail.LogoSetting>> logoSettings = new global::System.Collections.Generic.Dictionary<global::Sekai.LogoThumbnailSize, global::System.Collections.Generic.List<global::Sekai.UIPartsLogoThumbnail.LogoSetting>>();

		public void SetActive(bool active)
		{
			gameObject.SetActive(active);
		}

		public void Setup(UnitType type, LogoThumbnailSize size)
		{
			SetupLogoSettings();
			UnitType unitType = type;
			global::Sekai.UI.CustomTextMesh customTextMesh;
			bool flag;
			if (unitType != UnitType.any && unitType != UnitType.none)
			{
				global::System.Collections.Generic.Dictionary<global::Sekai.LogoThumbnailSize, global::System.Collections.Generic.List<global::Sekai.UIPartsLogoThumbnail.LogoSetting>> dictionary = logoSettings;
				logo.sprite = dictionary[size].Find((LogoSetting x) => x.Type == type).Image;
				logo.enabled = true;
				customTextMesh = any;
				flag = false;
			}
			else
			{
				logo.enabled = false;
				customTextMesh = any;
				flag = true;
			}
			customTextMesh.enabled = flag;
		}

		private void SetupLogoSettings()
		{
			if (!logoSettings.ContainsKey(LogoThumbnailSize.SmailOutline))
			{
				logoSettings[LogoThumbnailSize.SmailOutline] = logoSmallOutLineSettings;
			}
		}
	}
}
