using System;
using CP.Extensions;
using Sekai.Extensions;
using Sekai.Mysekai;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class UIPartsIcon : global::UnityEngine.MonoBehaviour
	{
		public class IconSetting
		{
			public struct Setting
			{
				public bool VisibleInnerText;

				public global::UnityEngine.Vector2 PositionOffsetNameText;

				public int FontSizeOffsetNameText;

				public bool VisibleMask;

				public Setting(bool visibleInnerText)
				{
					VisibleInnerText = visibleInnerText;
					global::UnityEngine.Vector2 zero = global::UnityEngine.Vector2.zero;
					FontSizeOffsetNameText = 0;
					VisibleMask = false;
					PositionOffsetNameText = zero;
				}

				public Setting(bool visibleInnerText, global::UnityEngine.Vector2 positionOffsetNameText, int fontSizeOffsetNameText, bool visibleMask = false)
				{
					PositionOffsetNameText = positionOffsetNameText;
					FontSizeOffsetNameText = fontSizeOffsetNameText;
					VisibleInnerText = visibleInnerText;
					VisibleMask = visibleMask;
				}
			}

			public static readonly Setting InventoryAreaItemSetting;

			public static readonly Setting InventoryItemSetting;

			public static readonly Setting ItemDetail;

			static IconSetting()
			{
				global::UnityEngine.Vector2 zero = global::UnityEngine.Vector2.zero;
				InventoryAreaItemSetting = new Setting
				{
					PositionOffsetNameText = zero
				};
				global::UnityEngine.Vector2 zero2 = global::UnityEngine.Vector2.zero;
				InventoryItemSetting = new Setting
				{
					PositionOffsetNameText = zero2
				};
				global::UnityEngine.Vector2 zero3 = global::UnityEngine.Vector2.zero;
				ItemDetail = new Setting
				{
					PositionOffsetNameText = zero3
				};
			}
		}

		[global::UnityEngine.SerializeField]
		private new global::Sekai.UI.CustomTextMesh name;

		private UIPartsThumbnail thumbnail;

		public void Setup(UserResource userResource)
		{
			if (thumbnail != null)
			{
				UnityEngine.Object.Destroy(thumbnail.gameObject);
			}
			thumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(userResource, transform);
		}

		public void Setup(UserResource userResource, string param)
		{
			Setup(userResource);
			name.text = ((!param.IsNullOrEmpty()) ? param.Replace(" ", "\u00a0") : "");
		}

		public void Setup(UserResource userResource, IconSetting.Setting setting)
		{
			Setup(userResource);
			thumbnail.VisibleInnerText = setting.VisibleInnerText;
			UIPartsThumbnail uIPartsThumbnail = thumbnail;
			
		}

		public void Setup(UserResource userResource, string param, IconSetting.Setting setting)
		{
			Setup(userResource);
			thumbnail.VisibleInnerText = setting.VisibleInnerText;
			name.text = ((!param.IsNullOrEmpty()) ? param : "");
			global::UnityEngine.Vector3 localPosition = name.rectTransform.localPosition;
			name.rectTransform.localPosition = new global::UnityEngine.Vector3
			{
				x = localPosition.x + setting.PositionOffsetNameText.x,
				y = localPosition.y + setting.PositionOffsetNameText.y,
				z = localPosition.z
			};
			global::Sekai.UI.CustomTextMesh customTextMesh = name;
			customTextMesh.fontSize += (float)setting.FontSizeOffsetNameText;
		}

		public void SetSize(global::UnityEngine.Vector2 size)
		{
			(transform as global::UnityEngine.RectTransform).sizeDelta = size;
			global::UnityEngine.UI.LayoutElement component = gameObject.GetComponent<global::UnityEngine.UI.LayoutElement>();
			if (component != null)
			{
				component.preferredWidth = size.x;
				component.preferredHeight = size.y;
			}
		}

		public void SetLayoutContent(global::UnityEngine.Vector2 thumbnailAnchor, float thumbnailSize, global::UnityEngine.Vector2 nameAnchor)
		{
			global::UnityEngine.Transform transform = thumbnail.transform;
			if (transform is not null && transform is global::UnityEngine.RectTransform)
			{
				global::UnityEngine.RectTransform rectTransform = transform as global::UnityEngine.RectTransform;
				rectTransform.InitializeAnchor(thumbnailAnchor, withPos: true);
				rectTransform.sizeDelta = new global::UnityEngine.Vector2
				{
					x = thumbnailSize,
					y = thumbnailSize
				};
				name.rectTransform.InitializeAnchor(nameAnchor);
				return;
			}
			((global::UnityEngine.RectTransform)null).InitializeAnchor(thumbnailAnchor, withPos: true);
			throw new global::System.NullReferenceException();
		}

		public void SetQuantity(int quantity)
		{
			if (thumbnail != null)
			{
				thumbnail.SetQuantity(quantity);
			}
		}
	}
}
