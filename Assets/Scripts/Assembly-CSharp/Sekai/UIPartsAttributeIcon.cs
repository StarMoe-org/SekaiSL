using System;
using System.Collections.Generic;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsAttributeIcon : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		public class AttributeSetting
		{
			[global::UnityEngine.SerializeField]
			public CardAttributeType Type;

			[global::UnityEngine.SerializeField]
			public global::UnityEngine.Sprite sprite;
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage attribute;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.UIPartsAttributeIcon.AttributeSetting> attributeSettings;

		public void Setup(CardAttributeType type)
		{
			AttributeSetting attributeSetting = attributeSettings.Find((AttributeSetting x) => x.Type == type);
			global::Sekai.UI.CustomImage customImage = attribute;
			bool active;
			if (attributeSetting != null)
			{
				customImage.sprite = attributeSetting.sprite;
				customImage = attribute;
				active = true;
			}
			else
			{
				active = false;
			}
			customImage.SetActive(active);
		}
	}
}
