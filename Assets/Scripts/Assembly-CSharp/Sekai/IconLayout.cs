using System;
using System.Collections.Generic;
using CP;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.UI.LayoutGroup))]
	public class IconLayout : global::UnityEngine.MonoBehaviour
	{
		public class IconData
		{
			public UserResource Resource { get; }

			public UIPartsIcon.IconSetting.Setting? IconSetting { get; }

			public string Title { get; }

			public IconData(UserResource resource, string title = null, UIPartsIcon.IconSetting.Setting? iconSetting = null)
			{
				Resource = resource;
				Title = title;
				IconSetting = iconSetting;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 iconSize;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 thumbnailAnchor;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 nameAnchor;

		[global::UnityEngine.SerializeField]
		private UIPartsIcon iconPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.LayoutGroup layoutGroup;

		public void SetIcon(IconData[] iconDataList)
		{
			global::System.Collections.Generic.List<global::Sekai.UIPartsIcon> list = new global::System.Collections.Generic.List<global::Sekai.UIPartsIcon>();
			int num = iconDataList.Length;
			global::System.Collections.Generic.List<global::Sekai.UIPartsIcon>.Enumerator enumerator;
			if (num >= 1)
			{
				long num2 = 0L;
				uint num3 = (uint)num;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					UIPartsIcon uIPartsIcon = iconPrefab;
					if (uIPartsIcon is null)
					{
						throw new global::System.NullReferenceException();
					}
					IconData iconData = iconDataList[(nint)num2];
					UIPartsIcon uIPartsIcon2 = global::CP.GameObjectUtility.Instantiate<UIPartsIcon>(uIPartsIcon.gameObject, layoutGroup.transform);
					SetupIcon(uIPartsIcon2, iconData);
					uIPartsIcon2.SetSize(iconSize);
					list.Add(uIPartsIcon2);
					int num4 = iconDataList.Length;
					if (num2 + 1L >= num4)
					{
						break;
					}
					num2++;
					num3 = (uint)num4;
				}
				SetLayout();
				enumerator = list.GetEnumerator();
			}
			else
			{
				SetLayout();
				enumerator = list.GetEnumerator();
			}
			try
			{
				while (enumerator.MoveNext())
				{
					UIPartsIcon current = enumerator.Current;
					float x = iconSize.x;
					float y = iconSize.y;
					current.SetLayoutContent(thumbnailAnchor, (!(x < y)) ? y : x, nameAnchor);
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private void SetupIcon(UIPartsIcon icon, IconData iconData)
		{
			bool flag = string.IsNullOrEmpty(iconData.Title);
			bool hasValue = iconData.IconSetting.HasValue;
			bool visibleInnerText = iconData.IconSetting.GetValueOrDefault().VisibleInnerText;
			global::UnityEngine.Vector2 positionOffsetNameText = iconData.IconSetting.GetValueOrDefault().PositionOffsetNameText;
			UserResource resource = iconData.Resource;
			if (hasValue && !flag)
			{
				icon.Setup(resource, iconData.Title, iconData.IconSetting.Value);
			}
			else if (flag)
			{
				if (hasValue)
				{
					icon.Setup(resource, iconData.IconSetting.Value);
				}
				else
				{
					icon.Setup(resource);
				}
			}
			else
			{
				icon.Setup(resource, iconData.Title);
			}
		}

		private void SetLayout()
		{
			layoutGroup.CalculateLayoutInputVertical();
			layoutGroup.CalculateLayoutInputHorizontal();
			layoutGroup.SetLayoutVertical();
			layoutGroup.SetLayoutHorizontal();
			global::UnityEngine.Canvas.ForceUpdateCanvases();
		}

		public IconLayout()
		{
			thumbnailAnchor.x = 0.5f;
			thumbnailAnchor.y = 1f;
			nameAnchor.x = 0.5f;
			nameAnchor.y = 0f;
		}
	}
}
