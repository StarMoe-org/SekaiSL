using System;
using Beebyte.Obfuscator;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsTabListCellBase : global::Sekai.UI.ListViewItem
	{
		public class ViewData
		{
			public int Id { get; set; }

			public ViewData[] SubTabListViewData { get; set; }

			public ViewData(int id, ViewData[] subTabListViewData = null)
			{
				SubTabListViewData = subTabListViewData;
				Id = id;
			}
		}

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject attentionBadge;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject subTabListArrow;

		private bool reverseArrowRotation;

		protected ViewData viewData;

		public global::System.Action<global::Sekai.UIPartsTabListCellBase.ViewData> onSelectEvent;

		public bool IsShowBadge
		{
			get
			{
				if (attentionBadge == null)
				{
					return false;
				}
				return attentionBadge.activeSelf;
			}
			set
			{
				if (!(attentionBadge == null))
				{
					attentionBadge.SetActive(value);
				}
			}
		}

		public virtual void Setup(ViewData data, global::System.Action<global::Sekai.UIPartsTabListCellBase.ViewData> onSelect)
		{
			viewData = data;
			onSelectEvent = onSelect;
			IsShowBadge = false;
			if (subTabListArrow != null)
			{
				subTabListArrow.gameObject.SetActive(!data.SubTabListViewData.IsNullOrEmpty());
			}
		}

		public virtual void ChangeSelectDisplay()
		{
		}

		public virtual void ChangeNotSelectedDisplay()
		{
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public virtual void OnClick()
		{
			global::CP.SystemUtility.SafeCallback(onSelectEvent, viewData);
		}

		public void SetSubTabListArrowRotation(bool reverse)
		{
			if (subTabListArrow != null)
			{
				global::UnityEngine.Transform transform = subTabListArrow.transform;
				reverseArrowRotation = reverse;
				(transform as global::UnityEngine.RectTransform).rotation = new global::UnityEngine.Quaternion
				{
					z = ((!reverse) ? 180f : 0f),
					w = 1f
				};
			}
		}

		public void ReverseSubTabListArrowRotation()
		{
			if (subTabListArrow != null)
			{
				global::UnityEngine.Transform transform = subTabListArrow.transform;
				bool flag = reverseArrowRotation;
				reverseArrowRotation = (byte)(sbyte)((flag ? 1u : 0u) ^ 1u) != 0;
				(transform as global::UnityEngine.RectTransform).rotation = new global::UnityEngine.Quaternion
				{
					z = (flag ? 180f : 0f),
					w = 1f
				};
			}
		}
	}
}
