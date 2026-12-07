using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.UI
{
	[global::UnityEngine.DisallowMultipleComponent]
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.UI.LoopScrollRect))]
	public sealed class MusicSelectGridView : global::UnityEngine.MonoBehaviour, global::UnityEngine.UI.LoopScrollPrefabSource, global::UnityEngine.UI.LoopScrollDataSource
	{
		private const int FIXED_CELL_COUNT = 18;

		private const int FIXED_COLUMN_COUNT = 3;

		[global::UnityEngine.SerializeField]
		private MusicSelectGridCell cell;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform content;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup listCanvasGroup;

		private global::UnityEngine.UI.LoopScrollRect scrollRect;

		private int dataCount;

		private global::CP.ObjectPool<global::Sekai.UI.MusicSelectGridCell> pool;

		private global::System.Collections.Generic.List<global::Sekai.UI.MusicSelectCellBase.ViewData> cellDataList;

		private global::System.Collections.Generic.IReadOnlyList<int> _checkedMusicIds;

		private global::Sekai.MusicDifficulty difficulty;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicSelectMusicCustomScoreData> _musicCustomScoreDataDic;

		private global::Sekai.MusicSelect.CellViewMode _cellViewMode;

		private global::System.Action<bool, int> _onCheckCellEvent;

		private readonly global::System.Collections.Generic.List<global::Sekai.UI.MusicSelectGridCell> showingCells = new global::System.Collections.Generic.List<global::Sekai.UI.MusicSelectGridCell>();

		private bool isOpenTournament;

		public int SelectedId { get; set; }

		public global::System.Action<global::Sekai.MusicViewDataBase> OnSelectCell { get; set; }

		public bool ShowJacket { get; set; } = true;

		public void SetUserInteractable(bool isInteractable)
		{
			listCanvasGroup.interactable = isInteractable;
			listCanvasGroup.blocksRaycasts = isInteractable;
		}

		public void Setup(global::System.Collections.Generic.List<global::Sekai.MusicViewDataBase> musicDataList, global::System.Collections.Generic.IReadOnlyList<int> checkedMusicIds, global::Sekai.MusicDifficulty difficulty, global::Sekai.MusicSelect.CellViewMode cellViewMode, global::System.Action<bool, int> onCheckCellEvent, bool isOpenTournament = false, global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicSelectMusicCustomScoreData> musicCustomScoreDataDic = null)
		{
			_cellViewMode = cellViewMode;
			ShowJacket = true;
			_onCheckCellEvent = onCheckCellEvent;
			_checkedMusicIds = checkedMusicIds;
			this.isOpenTournament = isOpenTournament;
			_musicCustomScoreDataDic = musicCustomScoreDataDic;
			scrollRect = GetComponent<global::UnityEngine.UI.LoopScrollRect>();
			this.difficulty = difficulty;
			pool = new global::CP.ObjectPool<global::Sekai.UI.MusicSelectGridCell>(() => UnityEngine.Object.Instantiate(cell, content), (MusicSelectGridCell o) =>
			{
				o.gameObject.SetActive(value: true);
			}, (MusicSelectGridCell o) =>
			{
				o.transform.SetParent(transform);
				o.gameObject.SetActive(value: false);
			}, null, collectionCheck: true, 50, 100);
			global::UnityEngine.UI.LoopScrollRect loopScrollRect = scrollRect;
			loopScrollRect.prefabSource = this;
			loopScrollRect.totalCount = -1;
			scrollRect.dataSource = this;
			global::UnityEngine.UI.LoopScrollRect loopScrollRect2 = scrollRect;
			loopScrollRect2.horizontal = false;
			loopScrollRect2.vertical = true;
			SetupListData(musicDataList);
			RefillCell();
			SetupListView();
			global::System.Collections.Generic.List<global::Sekai.UI.MusicSelectCellBase.ViewData> list = cellDataList;
			global::System.Action<global::Sekai.MusicViewDataBase> action;
			global::Sekai.MusicViewDataBase obj;
			if (list != null)
			{
				MusicSelectCellBase.ViewData viewData = list.FirstOrDefault((MusicSelectCellBase.ViewData x) => x.isSelected);
				action = OnSelectCell;
				if (action == null)
				{
					return;
				}
				if (viewData != null)
				{
					obj = viewData.musicData;
					goto IL_0267;
				}
			}
			else
			{
				action = OnSelectCell;
				if (action == null)
				{
					return;
				}
			}
			obj = null;
			IL_0267:
			action(obj);
		}

		private void ScrollToTargetRow()
		{
			int selectedItemIndex = GetSelectedItemIndex();
			scrollRect.ScrollToCell(((int)((ulong)(selectedItemIndex * 1431655766L) >> 32) + (int)((ulong)(selectedItemIndex * 1431655766L) >> 63)) * 3 + -3, 0f);
		}

		private void AddMargin()
		{
			global::UnityEngine.Vector3 localPosition = content.transform.localPosition;
			content.transform.localPosition = new global::UnityEngine.Vector3
			{
				x = localPosition.x,
				y = localPosition.y + -35f,
				z = localPosition.z
			};
		}

		public void UpdateMusicDataList(global::System.Collections.Generic.List<global::Sekai.MusicViewDataBase> musicDataList, global::System.Collections.Generic.IReadOnlyList<int> checkedMusicIds, global::Sekai.MusicDifficulty difficulty, global::Sekai.MusicSelect.CellViewMode cellViewMode, global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicSelectMusicCustomScoreData> musicCustomScoreDataDic = null)
		{
			this.difficulty = difficulty;
			_checkedMusicIds = checkedMusicIds;
			_cellViewMode = cellViewMode;
			_musicCustomScoreDataDic = musicCustomScoreDataDic;
			SetupListData(musicDataList);
			SetupListView();
			global::System.Collections.Generic.List<global::Sekai.UI.MusicSelectCellBase.ViewData> list = cellDataList;
			global::System.Action<global::Sekai.MusicViewDataBase> action;
			global::Sekai.MusicViewDataBase obj;
			if (list != null)
			{
				MusicSelectCellBase.ViewData viewData = list.FirstOrDefault((MusicSelectCellBase.ViewData x) => x.isSelected);
				action = OnSelectCell;
				if (action == null)
				{
					return;
				}
				if (viewData != null)
				{
					obj = viewData.musicData;
					goto IL_0134;
				}
			}
			else
			{
				action = OnSelectCell;
				if (action == null)
				{
					return;
				}
			}
			obj = null;
			IL_0134:
			action(obj);
		}

		private void SetupListData(global::System.Collections.Generic.IReadOnlyList<global::Sekai.MusicViewDataBase> musicDataList)
		{
			cellDataList = CreateCellDataList(musicDataList);
			dataCount = cellDataList?.Count ?? 0;
		}

		private void SetupListView()
		{
			global::System.Collections.Generic.List<global::Sekai.UI.MusicSelectGridCell> list = showingCells;
			int count = list.Count;
			list.Clear();
			global::UnityEngine.Transform transform = content;
			int num = dataCount;
			transform.gameObject.SetActive(num > 0);
			if (num >= 1)
			{
				ScrollToTargetRow();
				AddMargin();
			}
		}

		private void RefreshCell()
		{
			scrollRect.RefreshCells();
		}

		private void RefillCell()
		{
			scrollRect.RefillCells();
		}

		private int GetSelectedRow()
		{
			int selectedItemIndex = GetSelectedItemIndex();
			return (int)((ulong)(selectedItemIndex * 1431655766L) >> 32) + (int)((ulong)(selectedItemIndex * 1431655766L) >> 63);
		}

		private int GetRowFirstIndex()
		{
			int selectedItemIndex = GetSelectedItemIndex();
			return ((int)((ulong)(selectedItemIndex * 1431655766L) >> 32) + (int)((ulong)(selectedItemIndex * 1431655766L) >> 63)) * 3;
		}

		private int GetSelectedItemIndex()
		{
			if (cellDataList.IsNullOrEmpty())
			{
				return 0;
			}
			int num = cellDataList.FindIndex((MusicSelectCellBase.ViewData viewData) =>
			{
				global::Sekai.MusicViewDataBase musicData = viewData.musicData;
				return musicData != null && musicData.SelectedId == SelectedId;
			});
			return (num != -1) ? num : 0;
		}

		public void SetMusicCustomScoreDataDic(global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicSelectMusicCustomScoreData> musicCustomScoreDataDic)
		{
			_musicCustomScoreDataDic = musicCustomScoreDataDic;
		}

		public void UpdateMusicDifficulty(global::Sekai.MusicDifficulty difficulty)
		{
			global::System.Collections.Generic.List<global::Sekai.UI.MusicSelectGridCell> list = showingCells;
			this.difficulty = difficulty;
			foreach (MusicSelectGridCell item in list)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicSelectMusicCustomScoreData> musicCustomScoreDataDic = _musicCustomScoreDataDic;
				if (musicCustomScoreDataDic != null && musicCustomScoreDataDic.TryGetValue(item.Data.musicData?.SelectedId ?? 0, out var value))
				{
					item.Data.selectedCustomScores = value.SelectedCustomMusicScoreDic;
				}
				item.UpdateDifficulty(difficulty);
			}
		}

		private global::System.Collections.Generic.List<global::Sekai.UI.MusicSelectCellBase.ViewData> CreateCellDataList(global::System.Collections.Generic.IReadOnlyList<global::Sekai.MusicViewDataBase> musicDataList)
		{
			global::System.Collections.Generic.List<global::Sekai.UI.MusicSelectCellBase.ViewData> list;
			if (musicDataList != null)
			{
				if (!musicDataList.Any())
				{
					list = null;
				}
				else
				{
					list = new global::System.Collections.Generic.List<global::Sekai.UI.MusicSelectCellBase.ViewData>();
					bool flag;
					using (global::System.Collections.Generic.IEnumerator<global::Sekai.MusicViewDataBase> enumerator = musicDataList.GetEnumerator())
					{
						flag = false;
						flag = false;
						while (enumerator.MoveNext())
						{
							global::Sekai.MusicViewDataBase current = enumerator.Current;
							MusicSelectCellBase.ViewData viewData = new MusicSelectCellBase.ViewData();
							viewData.musicData = current;
							viewData.IsOpenTournament = isOpenTournament;
							if (current != null)
							{
								global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicSelectMusicCustomScoreData> musicCustomScoreDataDic = _musicCustomScoreDataDic;
								if (musicCustomScoreDataDic != null && musicCustomScoreDataDic.TryGetValue(current.MusicId, out var value))
								{
									viewData.selectedCustomScores = value.SelectedCustomMusicScoreDic;
								}
							}
							int num = SelectedId;
							int selectedId = current.SelectedId;
							viewData.isSelected = num == selectedId;
							flag = num == selectedId || flag;
							list.Add(viewData);
						}
					}
					if (!flag)
					{
						MusicSelectCellBase.ViewData nextCell = list.FirstOrDefault();
						MusicSelectCellBase.ViewData viewData2 = nextCell;
						if (viewData2 != null)
						{
							SelectedId = viewData2.musicData.SelectedId;
							list.FirstOrDefault((MusicSelectCellBase.ViewData x) =>
							{
								global::Sekai.MusicViewDataBase musicData = x.musicData;
								global::Sekai.MusicViewDataBase musicData2 = nextCell.musicData;
								return musicData.SelectedId == musicData2.SelectedId;
							}).isSelected = true;
						}
					}
					int count = list.Count;
					int num2 = ((int)((ulong)(count * 1431655766L) >> 32) + (int)((ulong)(count * 1431655766L) >> 63)) * 3;
					if (count != num2)
					{
						int num3 = 3 - (count - num2);
						int num4 = ((num3 <= 1) ? 1 : num3);
						while (true)
						{
							MusicSelectCellBase.ViewData viewData3 = new MusicSelectCellBase.ViewData();
							viewData3.musicData = null;
							viewData3.isSelected = false;
							list.Add(viewData3);
							if (num4 == 1)
							{
								break;
							}
							num4 += -1;
						}
						count = list.Count;
					}
					if (count <= 17)
					{
						int num5 = count + -18;
						while (true)
						{
							MusicSelectCellBase.ViewData viewData4 = new MusicSelectCellBase.ViewData();
							viewData4.musicData = null;
							viewData4.isSelected = false;
							list.Add(viewData4);
							if ((uint)num5 >= uint.MaxValue)
							{
								break;
							}
							num5++;
						}
					}
				}
			}
			else
			{
				list = null;
			}
			return list;
		}

		public void UpdateTournamentBadgeActive()
		{
			foreach (MusicSelectGridCell showingCell in showingCells)
			{
				showingCell.UpdateTournamentBadgeActive();
			}
		}

		void global::UnityEngine.UI.LoopScrollDataSource.ProvideData(global::UnityEngine.Transform trans, int index)
		{
			int num = dataCount;
			if (num >= 1)
			{
				global::System.Collections.Generic.List<global::Sekai.UI.MusicSelectCellBase.ViewData> list = cellDataList;
				int index2;
				if ((((float)index - (float)global::System.Math.Floor((float)index / (float)num) * (float)num < 0f) ? 0f : ((!((float)index - (float)global::System.Math.Floor((float)index / (float)num) * (float)num > (float)num)) ? ((float)index - (float)global::System.Math.Floor((float)index / (float)num) * (float)num) : ((float)num))) == float.PositiveInfinity)
				{
					index2 = int.MinValue;
				}
				else
				{
					float num2 = (((float)index - (float)global::System.Math.Floor((float)index / (float)num) * (float)num < 0f) ? 0f : ((!((float)index - (float)global::System.Math.Floor((float)index / (float)num) * (float)num > (float)num)) ? ((float)index - (float)global::System.Math.Floor((float)index / (float)num) * (float)num) : ((float)num)));
					index2 = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
				}
				MusicSelectCellBase.ViewData viewData = list[index2];
				int index3;
				if ((((float)index - (float)global::System.Math.Floor((float)index / (float)num) * (float)num < 0f) ? 0f : ((!((float)index - (float)global::System.Math.Floor((float)index / (float)num) * (float)num > (float)num)) ? ((float)index - (float)global::System.Math.Floor((float)index / (float)num) * (float)num) : ((float)num))) == float.PositiveInfinity)
				{
					index3 = int.MinValue;
				}
				else
				{
					float num3 = (((float)index - (float)global::System.Math.Floor((float)index / (float)num) * (float)num < 0f) ? 0f : ((!((float)index - (float)global::System.Math.Floor((float)index / (float)num) * (float)num > (float)num)) ? ((float)index - (float)global::System.Math.Floor((float)index / (float)num) * (float)num) : ((float)num)));
					index3 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
				}
				viewData.index = index3;
				viewData.isCheck = global::System.Linq.Enumerable.Contains(source: _checkedMusicIds, value: viewData.musicData?.SelectedId ?? 0);
				MusicSelectGridCell component = trans.gameObject.GetComponent<MusicSelectGridCell>();
				if (viewData.musicData != null)
				{
					component.OnClickCell = OnClickListCell;
					component.ShowJacket = ShowJacket;
					component.Setup(viewData, difficulty, _cellViewMode, _onCheckCellEvent);
					component.Select = (viewData.musicData?.SelectedId ?? 0) == SelectedId;
					showingCells.Add(component);
				}
				else
				{
					component.SetupEmpty();
				}
			}
		}

		private void OnClickListCell(MusicSelectGridCell cell)
		{
			SelectCell(cell);
		}

		private void SelectCell(MusicSelectGridCell gridCell)
		{
			foreach (MusicSelectGridCell showingCell in showingCells)
			{
				showingCell.Select = false;
			}
			gridCell.Select = true;
			global::Sekai.MusicViewDataBase musicData = gridCell.Data.musicData;
			int num = musicData?.SelectedId ?? 0;
			global::System.Action<global::Sekai.MusicViewDataBase> action = OnSelectCell;
			SelectedId = num;
			action?.Invoke(musicData);
		}

		global::UnityEngine.GameObject global::UnityEngine.UI.LoopScrollPrefabSource.GetObject(int index)
		{
			return pool.Get().gameObject;
		}

		void global::UnityEngine.UI.LoopScrollPrefabSource.ReturnObject(global::UnityEngine.Transform trans)
		{
			MusicSelectGridCell gridCell = trans.gameObject.GetComponent<MusicSelectGridCell>();
			if (!(gridCell == null))
			{
				pool.Release(gridCell);
				if (gridCell.Data != null && (bool)showingCells.FirstOrDefault((MusicSelectGridCell showingCell) => showingCell == gridCell))
				{
					showingCells.Remove(gridCell);
				}
			}
		}

		public void RefreshJackets()
		{
			foreach (MusicSelectGridCell item in showingCells.Distinct())
			{
				item.ShowJacket = ShowJacket;
				item.LoadJacket();
			}
		}

		public void ResetScrollVelocity()
		{
			scrollRect.velocity = global::UnityEngine.Vector2.zero;
		}

		public async global::Cysharp.Threading.Tasks.UniTask ExecuteShuffleAsync(int targetMusicId, float power = 100000f, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			foreach (MusicSelectGridCell showingCell in showingCells)
			{
				showingCell.Select = false;
			}
			foreach (MusicSelectCellBase.ViewData cellData in cellDataList)
			{
				cellData.isSelected = false;
			}
			global::UnityEngine.UI.LoopScrollRect loopScrollRect = scrollRect;
			loopScrollRect.velocity = new global::UnityEngine.Vector2
			{
				y = power
			};
			await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => scrollRect.velocity.y > global::Sekai.ClientConfig.SoloLive.ShuffleStopSpeed, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			float num = global::Sekai.ClientConfig.SoloLive.ShuffleTimeout;
			float timeoutForSafety = num;
			while (num >= 0f && !ct.IsCancellationRequested)
			{
				timeoutForSafety -= global::UnityEngine.Time.deltaTime;
				MusicSelectGridCell musicSelectGridCell = showingCells.FirstOrDefault((MusicSelectGridCell x) => (x.Data.musicData?.SelectedId ?? 0) == targetMusicId);
				if (!(musicSelectGridCell == null))
				{
					SelectCell(musicSelectGridCell);
					break;
				}
				await global::Cysharp.Threading.Tasks.UniTask.Yield(ct);
				global::UnityEngine.UI.LoopScrollRect loopScrollRect2 = scrollRect;
				global::UnityEngine.Vector2 velocity = loopScrollRect2.velocity;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				loopScrollRect2.velocity = new global::UnityEngine.Vector2
				{
					x = velocity.x + 0f,
					y = velocity.y + power * deltaTime
				};
				num = timeoutForSafety;
			}
			ScrollToTargetRow();
		}

		public void SetMysekaiSettingBGM()
		{
			foreach (MusicSelectGridCell showingCell in showingCells)
			{
				showingCell.SetMysekaiSettingBGM();
			}
		}
	}
}
