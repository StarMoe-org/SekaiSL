using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.UI
{
	public abstract class GenericTabList<TTabItem, TTabData> : global::UnityEngine.MonoBehaviour, global::System.IDisposable where TTabItem : GenericTabItem<TTabData> where TTabData : GenericTabData
	{
		[global::UnityEngine.SerializeField]
		private ListView _listView;

		[global::UnityEngine.SerializeField]
		private bool _preventSameIndexReselection = true;

		private TTabData[] _dataArray = global::System.Array.Empty<TTabData>();

		private global::System.Action<int> _onSelected;

		public int CurrentSelectedIndex { get; private set; } = -1;

		public void Setup([global::JetBrains.Annotations.NotNullAttribute] TTabData[] dataArray, global::System.Action<int> onSelected, int defaultSelectedIndex = 0)
		{
			_dataArray = dataArray;
			_onSelected = onSelected;
			int num;
			if (dataArray.IsNullOrEmpty())
			{
				num = -1;
			}
			else
			{
				TTabData[] dataArray2 = _dataArray;
				if (dataArray2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if ((uint)defaultSelectedIndex >> 31 << 31 == 0)
				{
					int num2 = dataArray2.Length;
					num = ((num2 + -1 >= defaultSelectedIndex) ? defaultSelectedIndex : (num2 + -1));
				}
				else
				{
					num = 0;
				}
			}
			CurrentSelectedIndex = num;
			_listView.OnCreateCell = OnCreateCell;
		}

		public void Refresh()
		{
			TTabData[] dataArray = _dataArray;
			_listView.CreateViewItem(dataArray.Length);
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}

		private void OnCreateCell(ListViewItem cell, int index)
		{
			if (_dataArray.IsNullOrEmpty())
			{
				return;
			}
			if ((uint)index >> 31 << 31 == 0 && _dataArray.Length > index)
			{
				if (cell is TTabItem val)
				{
					TTabItem val2 = val;
					if (val2 is null)
					{
						throw new global::System.InvalidCastException();
					}
					val2.Setup(_dataArray[index], OnSelectedTab, IsSelectedProvider, _preventSameIndexReselection);
					val2.Refresh();
				}
			}
			else
			{
				global::CP.LogUtility.LogError($"無効なインデックスが指定されました. index: {index}");
			}
		}

		private void OnSelectedTab(int index)
		{
			if (_dataArray.IsNullOrEmpty())
			{
				return;
			}
			int num = index;
			if ((uint)num >> 31 << 31 == 0 && num < _dataArray.Length)
			{
				bool preventSameIndexReselection = _preventSameIndexReselection;
				int num2 = CurrentSelectedIndex;
				if (preventSameIndexReselection && num == num2)
				{
					return;
				}
				int previousSelectedIndex = num2;
				CurrentSelectedIndex = num;
				TTabItem previousTab = null;
				TTabItem newTab = null;
				_listView.OnExcuteAllCell((ListViewItem cell, int cellIndex) =>
				{
					if (cell is TTabItem val)
					{
						TTabItem val2 = val;
						if (val2 is null)
						{
							throw new global::System.InvalidCastException();
						}
						val2.ApplySelected();
						if (previousSelectedIndex == cellIndex)
						{
							previousTab = val2;
						}
						else if (index == cellIndex)
						{
							newTab = val2;
						}
					}
				});
				if (previousSelectedIndex != index)
				{
					OnSelectedTabAsync(previousTab, newTab).Forget();
				}
				_onSelected?.Invoke(CurrentSelectedIndex);
			}
			else
			{
				global::CP.LogUtility.LogError($"無効なインデックスが指定されました. index: {num}");
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid OnSelectedTabAsync(TTabItem previousTab, TTabItem newTab)
		{
			global::System.Threading.CancellationToken cancellationToken = this.GetCancellationTokenOnDestroy();
			if (previousTab != null)
			{
				TTabItem val = previousTab;
				await val.OnDeselectedAsync(cancellationToken);
			}
			if (newTab != null)
			{
				TTabItem val2 = newTab;
				await val2.OnSelectedAsync(cancellationToken);
			}
		}

		public void Dispose()
		{
			_onSelected = null;
			_listView.OnCreateCell = null;
			_listView.OnExcuteAllCell((ListViewItem cell, int _) =>
			{
				if (cell is TTabItem val)
				{
					TTabItem val2 = val;
					if (val2 is null)
					{
						throw new global::System.InvalidCastException();
					}
					val2.Dispose();
				}
			});
			_listView.Clear();
		}

		private bool IsSelectedProvider(int index)
		{
			return CurrentSelectedIndex == index;
		}
	}
}
