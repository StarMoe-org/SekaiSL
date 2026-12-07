using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

namespace Sekai.UI
{
	public class CostumeSelectView : CostumeSelectViewBase, ICostumeSelectView<CostumeSelectView.SelectViewData>
	{
		public class SelectViewData : ICostumeSelectViewData
		{
			
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform costumeRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsSelector selector;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsSelectorCell[] selectorCells;

		[global::UnityEngine.SerializeField]
		private global::Sekai.FixedSizeReuseScroller scroller;

		[global::UnityEngine.SerializeField]
		private CustomScrollRect customScrollRect;

		[global::UnityEngine.SerializeField]
		private SelectedCostumeView selectedCostumeView;

		public global::System.Action<int> OnSelectedIndexChanged;

		public void OnInit(SelectViewData viewData)
		{
			selector.OnSelectCell = (int x) =>
			{
				OnSelectedIndexChanged?.Invoke(selector.GetCellIndex(x));
			};
			global::Sekai.UIPartsSelectorCell[] array = selectorCells;
			
			costumeRoot.gameObject.SetActive(value: true);
			costumeRoot.anchoredPosition = global::UnityEngine.Vector2.zero;
			costumeRoot.localScale = global::UnityEngine.Vector3.one;
		}

		public void OnStart()
		{
			global::DG.Tweening.Tweener tweener = costumeRoot.DOScale(1f, 0.2f).SetEase(global::DG.Tweening.Ease.OutCirc);
			global::DG.Tweening.Tweener tweener2 = costumeRoot.DOAnchorPos(global::UnityEngine.Vector2.zero, 0.2f).SetEase(global::DG.Tweening.Ease.OutCirc);
			costumeRoot.gameObject.SetActive(value: true);
		}

		public void OnExit()
		{
			global::DG.Tweening.Tweener tweener = costumeRoot.DOScale(0f, 0.2f).SetEase(global::DG.Tweening.Ease.OutCirc).OnComplete(() =>
			{
				costumeRoot.gameObject.SetActive(value: false);
			});
			float num = changeStepXRange;
			float y = changeStepYRange;
			costumeRoot.DOAnchorPos(new global::UnityEngine.Vector2
			{
				x = num * -0.5f,
				y = y
			}, 0.2f).SetEase(global::DG.Tweening.Ease.OutCirc);
		}

		public void CreateListView(global::UnityEngine.Events.UnityAction<int, int, global::UnityEngine.GameObject> onCreateCell, int count)
		{
			scroller.onUpdateItem.RemoveAllListeners();
			scroller.onUpdateItem.AddListener(onCreateCell);
			customScrollRect.vertical = true;
			scroller.Refresh(count);
		}

		public void RefreshScroller(bool resetContentPosition = true)
		{
			scroller.Refresh(resetContentPosition);
		}

		public void UpdateSelectedCostumeInfo(SelectedCostumeView.ViewModel viewModel)
		{
			selectedCostumeView.SetUp(viewModel);
		}
	}
}
