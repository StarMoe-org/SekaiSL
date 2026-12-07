using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using SRF;
using UnityEngine;

namespace Sekai
{
	public class DeckSelector : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private UIPartsSelector selector;

		[global::UnityEngine.SerializeField]
		private DeckSelectorCell cellPrefab;

		[global::UnityEngine.SerializeField]
		private int cellCount = 10;

		private global::System.Collections.Generic.List<global::Sekai.DeckSelectorCell> selectorCells = new global::System.Collections.Generic.List<global::Sekai.DeckSelectorCell>();

		private int mainIndex;

		public global::System.Action<int> OnSelectCell
		{
			set
			{
				selector.OnSelectCell = value;
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask Initialize(int startIndex)
		{
			CreateCells();
			global::System.Collections.Generic.IEnumerable<global::Sekai.UIPartsSelectorCell> cellList = selectorCells.Select((DeckSelectorCell x) => x.Cell);
			selector.Setup(startIndex, 10, cellList);
			await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1);
			UpdateMain(DeckUtility.GetMainDeckId());
			selector.OnUpdatePage = () =>
			{
				UpdateMain(DeckUtility.GetMainDeckId());
			};
		}

		private void CreateCells()
		{
			selector.CellRoot.DestroyChildren();
			global::System.Collections.Generic.List<global::Sekai.DeckSelectorCell> list = selectorCells;
			int count = list.Count;
			list.Clear();
			if (cellCount < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				DeckSelectorCell deckSelectorCell = UnityEngine.Object.Instantiate(cellPrefab, selector.CellRoot);
				deckSelectorCell.SetActiveMainLabel(enable: false);
				deckSelectorCell.SetActiveMainLabelCover(enable: false);
				selectorCells.Add(deckSelectorCell);
				if (num + 1 >= cellCount)
				{
					break;
				}
				num++;
			}
		}

		public void UpdateMain(int selectedNumber)
		{
			bool flag = selector.IsShowingSelectedCell(selectedNumber);
			global::System.Collections.Generic.List<global::Sekai.DeckSelectorCell> list = selectorCells;
			if (flag)
			{
				list[mainIndex].SetActiveMainLabel(enable: false);
				int cellIndex = selector.GetCellIndex(selectedNumber);
				global::System.Collections.Generic.List<global::Sekai.DeckSelectorCell> list2 = selectorCells;
				mainIndex = cellIndex;
				list2[cellIndex].SetActiveMainLabel(enable: true);
				return;
			}
			foreach (DeckSelectorCell item in list)
			{
				item.SetActiveMainLabel(enable: false);
				item.SetActiveMainLabelCover(enable: false);
			}
		}

		public void SetInteractive(bool interactive, int selectedNumber)
		{
			selector.SetInteractive(interactive);
			selectorCells[mainIndex].SetActiveMainLabelCover(!interactive && selector.IsShowingSelectedCell(selectedNumber));
		}

		public void UpdateSelector(int selectNumber)
		{
			selector.UpdateSelector(selectNumber);
		}

		public void SetButtonEnable(bool enable)
		{
			selectorCells.ForEach((DeckSelectorCell x) =>
			{
				x.SetButtonEnable(enable);
			});
		}
	}
}
