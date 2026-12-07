using System;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	[global::UnityEngine.RequireComponent(typeof(global::Sekai.UI.CustomImage))]
	public class UIPartsCardAttributeView : global::UnityEngine.MonoBehaviour
	{
		private enum AttributeSizeType
		{
			Small,
			Large
		}

		[global::UnityEngine.SerializeField]
		private AttributeSizeType _attributeSize;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _attributeImage;

		public bool ActiveSelf => gameObject.activeSelf;

		public void Setup(CardAttributeType cardAttributeType)
		{
			if (!(_attributeImage == null))
			{
				if (cardAttributeType == CardAttributeType.any || cardAttributeType == CardAttributeType.undefined)
				{
					global::CP.LogUtility.LogError("指定のCardAttributeTypeは無効のため読み込みが行えません");
				}
				_attributeImage.SpriteName = GetSpriteName(cardAttributeType);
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

		private bool IsValidType(CardAttributeType cardAttributeType)
		{
			if (cardAttributeType != CardAttributeType.undefined)
			{
				return cardAttributeType != CardAttributeType.any;
			}
			return false;
		}

		private string GetSpriteName(CardAttributeType cardAttributeType)
		{
			string text = global::System.Enum.GetName(typeof(CardAttributeType), cardAttributeType);
			AttributeSizeType attributeSize = _attributeSize;
			return "icon_attribute_" + text + "_" + attributeSize switch
			{
				AttributeSizeType.Large => "88", 
				AttributeSizeType.Small => "64", 
				_ => throw new global::System.ArgumentOutOfRangeException("AttributeSizeType", attributeSize, null), 
			};
		}
	}
}
