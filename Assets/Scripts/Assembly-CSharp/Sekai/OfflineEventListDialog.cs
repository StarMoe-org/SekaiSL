using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class OfflineEventListDialog : Common2ButtonDialog
	{
		private const int START_CELL_INDEX = 0;

		[global::UnityEngine.SerializeField]
		private FixedSizeReuseScroller scroller;

		private UIPartsOfflineEventListCellViewModel[] _viewModels;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomScrollRect scrollRect;

		[global::UnityEngine.SerializeField]
		private UIPartsBalloon canEntryBalloon;

		private int currentSelectedDataIndex;

		public UserOfflineEvent SelectedUserOfflineEvent
		{
			get
			{
				UIPartsOfflineEventListCellViewModel[] viewModels = _viewModels;
				if (viewModels != null)
				{
					return viewModels[currentSelectedDataIndex].UserOfflineEvent;
				}
				return null;
			}
		}

		protected override void OnFinishOpenAnimation()
		{
			base.OnFinishOpenAnimation();
			scrollRect.movementType = global::UnityEngine.UI.ScrollRect.MovementType.Elastic;
		}

		protected override void Awake()
		{
			base.Awake();
			scroller.onUpdateItem.AddListener((int dataIndex, int itemIndex, global::UnityEngine.GameObject obj) =>
			{
				int dataIndex2 = dataIndex;
				UIPartsOfflineEventListCellViewModel[] viewModels = _viewModels;
				if ((uint)dataIndex >= (uint)viewModels.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (obj is null)
				{
					throw new global::System.NullReferenceException();
				}
				UIPartsOfflineEventListCellViewModel viewModel = viewModels[dataIndex];
				UIPartsOfflineEventListCell component = obj.GetComponent<UIPartsOfflineEventListCell>();
				component.Setup(viewModel);
				component.SetIsOnWithoutNotify(dataIndex2 == currentSelectedDataIndex);
				component.SetSelectCallback(() =>
				{
					OnSelectCell(dataIndex2);
				});
			});
		}

		public void Setup([global::JetBrains.Annotations.NotNullAttribute] global::System.Collections.Generic.IReadOnlyList<global::Sekai.UserOfflineEvent> displayOfflineEvents)
		{
			canEntryBalloon.gameObject.SetActive(value: false);
			global::System.DateTime targetDateTime = TimeUtility.GetCurrentTime();
			_viewModels = displayOfflineEvents.Select((UserOfflineEvent userOfflineEvent, int i) => new UIPartsOfflineEventListCellViewModel(userOfflineEvent, i, targetDateTime)).ToArray();
			UIPartsOfflineEventListCellViewModel[] viewModels = _viewModels;
			scroller.Refresh(viewModels.Length);
			scrollRect.movementType = global::UnityEngine.UI.ScrollRect.MovementType.Clamped;
			OnSelectCell(0);
		}

		public void SetOnClickOkButton(global::System.Action<global::Sekai.UserOfflineEvent> action)
		{
			positiveButton.RemoveAllAndAddListener(() =>
			{
				action?.Invoke(SelectedUserOfflineEvent);
			});
		}

		private void OnSelectCell(int selectedDataIndex)
		{
			FixedSizeReuseScroller fixedSizeReuseScroller = scroller;
			currentSelectedDataIndex = selectedDataIndex;
			foreach (global::UnityEngine.RectTransform item in (global::System.Collections.Generic.IEnumerable<global::UnityEngine.RectTransform>)(global::UnityEngine.RectTransform[])fixedSizeReuseScroller.GetPoolItemAll())
			{
				UIPartsOfflineEventListCell component = item.GetComponent<UIPartsOfflineEventListCell>();
				int? dataIndex = component.DataIndex;
				int num = currentSelectedDataIndex;
				component.SetIsOnWithoutNotify(((!dataIndex.HasValue) ? (-1) : dataIndex.GetValueOrDefault()) == num);
			}
			UIPartsOfflineEventListCellViewModel uIPartsOfflineEventListCellViewModel = _viewModels[selectedDataIndex];
			positiveButton.enabled = uIPartsOfflineEventListCellViewModel.IsAvailableEntryEvent();
			canEntryBalloon.gameObject.SetActive(uIPartsOfflineEventListCellViewModel.IsAvailableEntryEvent());
		}
	}
}
