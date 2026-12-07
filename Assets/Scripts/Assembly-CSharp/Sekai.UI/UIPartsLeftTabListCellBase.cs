using System;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.UI
{
	public abstract class UIPartsLeftTabListCellBase : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		public abstract class ViewData
		{
			[global::UnityEngine.SerializeField]
			public ViewData[] SubTabListViewData;

			public int Id { get; }

			public bool IsSelected { get; set; }

			public bool IsLocked { get; set; }

			public bool IsLast { get; set; }

			public bool IsShowBadge { get; set; }

			public bool Interactive { get; set; } = true;

			public global::System.Action<global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData> OnSelectEvent { get; set; }

			public global::System.Action<global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData> OnLockedEvent { get; set; }

			public bool IsDefault
			{
				get
				{
					if (IsSub)
					{
						return false;
					}
					return !HasSubData;
				}
			}

			public bool HasSubData => !SubTabListViewData.IsNullOrEmpty();

			public bool IsSub { get; }

			public bool IsDisplayingSubTab { get; set; }

			public bool ShowsLockBalloon { get; set; }

			public string LockBalloonText { get; set; }

			public void OnSelect()
			{
				OnSelectEvent?.Invoke(this);
			}

			public void OnLocked()
			{
				OnLockedEvent?.Invoke(this);
			}

			protected ViewData(ViewData[] subTabData = null, bool isSub = false)
			{
				SubTabListViewData = subTabData;
				IsSub = isSub;
			}

			protected ViewData(int id, ViewData[] subTabData = null, bool isSub = false)
			{
				SubTabListViewData = subTabData;
				Id = id;
				IsSub = isSub;
			}

			public bool ContainsSubData(ViewData subData)
			{
				if (HasSubData)
				{
					return SubTabListViewData.Any((ViewData x) => x == subData);
				}
				return false;
			}
		}

		[global::UnityEngine.SerializeField]
		protected CustomButton button;

		[global::UnityEngine.SerializeField]
		protected UIPartsLeftTabListCellView cellView;

		protected ViewData viewData;

		public void Setup(ViewData data)
		{
			viewData = data;
			SetView();
			SetCallback();
		}

		protected virtual void SetView()
		{
			ViewData viewData = this.viewData;
			cellView.SetLocked(viewData.IsLocked);
			SetSelected(this.viewData.IsSelected);
			SetLine();
			SetAttentionBadge();
			SetInteractive();
			SetSubTabObject();
		}

		protected void SetText(string name)
		{
			cellView.SetText(name);
		}

		protected void SetActiveText(bool isActive)
		{
			cellView.SetActiveText(isActive);
		}

		private void SetLine()
		{
			ViewData viewData = this.viewData;
			cellView.SetLine(viewData.IsSub);
		}

		protected void SetAttentionBadge()
		{
			ViewData viewData = this.viewData;
			cellView.attentionBadge.SetActive(viewData.IsShowBadge);
		}

		private void SetInteractive()
		{
			ViewData viewData = this.viewData;
			button.interactable = viewData.Interactive;
		}

		protected virtual void SetSubTabObject()
		{
			ViewData viewData = this.viewData;
			UIPartsLeftTabListCellView uIPartsLeftTabListCellView = cellView;
			bool hasSubData = viewData.HasSubData;
			ViewData viewData2 = this.viewData;
			uIPartsLeftTabListCellView.SetSubTabObject(isDisplayingSubTab: viewData2.IsDisplayingSubTab, hasSubData: hasSubData, isSelected: viewData2.IsSelected);
		}

		private void SetCallback()
		{
			button.RemoveAllAndAddListener(OnClick);
		}

		protected virtual void SetSelected(bool isSelected)
		{
			cellView.SetSelected(isSelected);
		}

		protected void SetLocked(bool isLocked)
		{
			cellView.SetLocked(isLocked);
		}

		protected virtual void OnClick()
		{
			ViewData viewData = this.viewData;
			if (viewData.IsLocked)
			{
				global::System.Action<global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData> onLockedEvent = viewData.OnLockedEvent;
				if (onLockedEvent != null)
				{
					onLockedEvent(viewData);
					viewData = this.viewData;
				}
				cellView.SetLockBalloon(text: viewData.LockBalloonText, showsBalloon: viewData.ShowsLockBalloon);
			}
			else
			{
				viewData.OnSelectEvent?.Invoke(viewData);
			}
		}
	}
}
