using System;
using System.Collections.Generic;
using SRF;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.UI
{
	public abstract class UIPartsFlexibleTabGroup<TViewData> : global::UnityEngine.MonoBehaviour where TViewData : UIPartsSelectorCellBase<TViewData>.ViewDataBase
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _cellPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _cellInstantiateRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _coverObj;

		private readonly global::System.Collections.Generic.List<global::Sekai.UI.UIPartsSelectorCellBase<TViewData>> _cellInstances = new global::System.Collections.Generic.List<global::Sekai.UI.UIPartsSelectorCellBase<TViewData>>();

		private TViewData[] _tabDataList;

		public global::System.Action<int> OnSelectCell { get; set; }

		public int CurrentSelectedIndex { get; private set; }

		public void ShowCover(bool isShow)
		{
			_coverObj.SetActive(isShow);
		}

		public void Setup(int defaultIndex, TViewData[] cellDataList)
		{
			_tabDataList = cellDataList;
			CreateCells(cellDataList);
			SetCellCallback();
			SetSelectedIndex(defaultIndex);
			OnSelectCell?.Invoke(defaultIndex);
		}

		public UIPartsSelectorCellBase<TViewData> GetCurrentCell()
		{
			global::System.Collections.Generic.List<global::Sekai.UI.UIPartsSelectorCellBase<TViewData>> cellInstances = _cellInstances;
			if (cellInstances.Count >= 1)
			{
				return cellInstances[CurrentSelectedIndex];
			}
			return null;
		}

		public void SetSelectedIndex(int selectIndex)
		{
			CurrentSelectedIndex = selectIndex;
			if (_tabDataList.IsNullOrEmpty())
			{
				return;
			}
			TViewData[] tabDataList = _tabDataList;
			int num = tabDataList.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					TViewData val = tabDataList[(nint)num2];
					val.Number = num3 + 1;
					val.IsSelected = num3 == selectIndex;
					int count = _cellInstances.Count;
					val.ShowsLine = num3 != selectIndex && num3 != count + -1;
					if (num3 + 1 >= num)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
			}
			if (selectIndex >= 1)
			{
				tabDataList[selectIndex + -1].ShowsLine = false;
			}
			Refresh();
		}

		public void Refresh()
		{
			global::System.Collections.Generic.List<global::Sekai.UI.UIPartsSelectorCellBase<TViewData>> cellInstances = _cellInstances;
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				if (num >= cellInstances.Count)
				{
					return;
				}
				UIPartsSelectorCellBase<TViewData> uIPartsSelectorCellBase = cellInstances[num2];
				TViewData[] tabDataList = _tabDataList;
				if ((uint)num >= (uint)tabDataList.Length)
				{
					break;
				}
				uIPartsSelectorCellBase.Setup(tabDataList[(nint)num]);
				cellInstances = _cellInstances;
				num++;
				num2++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		public void MovePrevTab()
		{
			TViewData[] tabDataList = _tabDataList;
			int num = CurrentSelectedIndex;
			int num2 = tabDataList.Length;
			int selectedIndex;
			if ((((float)(num + -1) - (float)global::System.Math.Floor((float)(num + -1) / (float)num2) * (float)num2 < 0f) ? 0f : ((!((float)(num + -1) - (float)global::System.Math.Floor((float)(num + -1) / (float)num2) * (float)num2 > (float)num2)) ? ((float)(num + -1) - (float)global::System.Math.Floor((float)(num + -1) / (float)num2) * (float)num2) : ((float)num2))) == float.PositiveInfinity)
			{
				selectedIndex = int.MinValue;
			}
			else
			{
				float num3 = (((float)(num + -1) - (float)global::System.Math.Floor((float)(num + -1) / (float)num2) * (float)num2 < 0f) ? 0f : ((!((float)(num + -1) - (float)global::System.Math.Floor((float)(num + -1) / (float)num2) * (float)num2 > (float)num2)) ? ((float)(num + -1) - (float)global::System.Math.Floor((float)(num + -1) / (float)num2) * (float)num2) : ((float)num2)));
				selectedIndex = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			SetSelectedIndex(selectedIndex);
			global::System.Action<int> action = OnSelectCell;
			if (action != null)
			{
				int obj;
				if ((((float)(num + -1) - (float)global::System.Math.Floor((float)(num + -1) / (float)num2) * (float)num2 < 0f) ? 0f : ((!((float)(num + -1) - (float)global::System.Math.Floor((float)(num + -1) / (float)num2) * (float)num2 > (float)num2)) ? ((float)(num + -1) - (float)global::System.Math.Floor((float)(num + -1) / (float)num2) * (float)num2) : ((float)num2))) == float.PositiveInfinity)
				{
					obj = int.MinValue;
				}
				else
				{
					float num4 = (((float)(num + -1) - (float)global::System.Math.Floor((float)(num + -1) / (float)num2) * (float)num2 < 0f) ? 0f : ((!((float)(num + -1) - (float)global::System.Math.Floor((float)(num + -1) / (float)num2) * (float)num2 > (float)num2)) ? ((float)(num + -1) - (float)global::System.Math.Floor((float)(num + -1) / (float)num2) * (float)num2) : ((float)num2)));
					obj = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
				}
				action(obj);
			}
		}

		public void MoveNextTab()
		{
			TViewData[] tabDataList = _tabDataList;
			int num = CurrentSelectedIndex;
			int num2 = tabDataList.Length;
			int selectedIndex;
			if ((((float)(num + 1) - (float)global::System.Math.Floor((float)(num + 1) / (float)num2) * (float)num2 < 0f) ? 0f : ((!((float)(num + 1) - (float)global::System.Math.Floor((float)(num + 1) / (float)num2) * (float)num2 > (float)num2)) ? ((float)(num + 1) - (float)global::System.Math.Floor((float)(num + 1) / (float)num2) * (float)num2) : ((float)num2))) == float.PositiveInfinity)
			{
				selectedIndex = int.MinValue;
			}
			else
			{
				float num3 = (((float)(num + 1) - (float)global::System.Math.Floor((float)(num + 1) / (float)num2) * (float)num2 < 0f) ? 0f : ((!((float)(num + 1) - (float)global::System.Math.Floor((float)(num + 1) / (float)num2) * (float)num2 > (float)num2)) ? ((float)(num + 1) - (float)global::System.Math.Floor((float)(num + 1) / (float)num2) * (float)num2) : ((float)num2)));
				selectedIndex = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			SetSelectedIndex(selectedIndex);
			global::System.Action<int> action = OnSelectCell;
			if (action != null)
			{
				int obj;
				if ((((float)(num + 1) - (float)global::System.Math.Floor((float)(num + 1) / (float)num2) * (float)num2 < 0f) ? 0f : ((!((float)(num + 1) - (float)global::System.Math.Floor((float)(num + 1) / (float)num2) * (float)num2 > (float)num2)) ? ((float)(num + 1) - (float)global::System.Math.Floor((float)(num + 1) / (float)num2) * (float)num2) : ((float)num2))) == float.PositiveInfinity)
				{
					obj = int.MinValue;
				}
				else
				{
					float num4 = (((float)(num + 1) - (float)global::System.Math.Floor((float)(num + 1) / (float)num2) * (float)num2 < 0f) ? 0f : ((!((float)(num + 1) - (float)global::System.Math.Floor((float)(num + 1) / (float)num2) * (float)num2 > (float)num2)) ? ((float)(num + 1) - (float)global::System.Math.Floor((float)(num + 1) / (float)num2) * (float)num2) : ((float)num2)));
					obj = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
				}
				action(obj);
			}
		}

		private void CreateCells(TViewData[] cellDataList)
		{
			_cellInstantiateRoot.DestroyChildren();
			global::System.Collections.Generic.List<global::Sekai.UI.UIPartsSelectorCellBase<TViewData>> cellInstances = _cellInstances;
			int count = cellInstances.Count;
			cellInstances.Clear();
			if (cellDataList.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				TViewData viewData = cellDataList[(nint)num];
				UIPartsSelectorCellBase<TViewData> component = UnityEngine.Object.Instantiate(_cellPrefab, _cellInstantiateRoot).GetComponent<UIPartsSelectorCellBase<TViewData>>();
				component.Setup(viewData);
				_cellInstances.Add(component);
				if (num + 1L >= cellDataList.Length)
				{
					break;
				}
				num++;
			}
		}

		private void SetCellCallback()
		{
			global::System.Collections.Generic.List<global::Sekai.UI.UIPartsSelectorCellBase<TViewData>> cellInstances = _cellInstances;
			for (int num = 0; num < cellInstances.Count; num++)
			{
				int index = num;
				_cellInstances[num].SetCallback((int _) =>
				{
					OnClickCell(index);
				});
				cellInstances = _cellInstances;
			}
		}

		private void OnClickCell(int selectIndex)
		{
			SetSelectedIndex(selectIndex);
			OnSelectCell?.Invoke(selectIndex);
		}

		private void OnSelected(int index)
		{
			OnSelectCell?.Invoke(index);
		}
	}
}
