using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Beebyte.Obfuscator;
using CP;
using Cysharp.Threading.Tasks;
using ReSekai.Decompiler;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai
{
	public class PlayListWorldsController : global::UnityEngine.MonoBehaviour
	{
		private static int NOT_NEED_SCALE_ADJUSTMENT = 5;

		private static float SCALE_RATE = 0.86f;

		private const float DEFAULT_BALLOON_Y_POSITION = 140f;

		private const float ADJUSTED_BALLOON_Y_POSITION = 76f;

		private const float DEFAULT_HERE_ICON_Y_POSITION = 105f;

		private const float ADJUSTED_HERE_ICON_Y_POSITION = 41f;

		[global::UnityEngine.SerializeField]
		private PlayListWorldCell worldCellPrefab;

		private float currentAngle;

		[global::UnityEngine.SerializeField]
		private float RADIUS = 345f;

		[global::UnityEngine.SerializeField]
		private float X_RADIUS_RATE = 1.75f;

		[global::UnityEngine.SerializeField]
		private float Y_RADIUS_RATE = 0.7f;

		[global::UnityEngine.SerializeField]
		private global::CP.ClickDetector flickArea;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _outOfRingAreaTransform;

		[global::UnityEngine.SerializeField]
		private PlayListWorldCell _centerOfRingCellPrefab;

		private int currentIndex;

		public global::System.Action<global::Sekai.PlayListWorldCell> OnClickCell;

		public global::System.Action<global::Sekai.PlayListWorldCell> OnSelectedCell;

		public global::System.Action<global::Sekai.PlayListWorldCell, int> OnSelectGroupArea;

		

		private global::Cysharp.Threading.Tasks.UniTask selectTask;

		private global::System.Threading.CancellationTokenSource snapCancellationTokenSource;

		private float iconTimer;

		private readonly global::System.Threading.CancellationTokenSource selectCts = new global::System.Threading.CancellationTokenSource();

		private global::UnityEngine.RectTransform baseObject;

		private float beforeAngle;

		private float dragTotalAngle;

		private bool isDrag;

		private global::System.Collections.Generic.List<global::Sekai.PlayListWorldCell> allWorlldCells;

		private global::System.Collections.Generic.List<global::Sekai.PlayListWorldCell> worldCellsInRing;

		private global::System.Collections.Generic.List<global::Sekai.PlayListWorldCell> worldCellsOutOfRing;

		private global::System.Collections.Generic.List<global::Sekai.PlayListWorldCell> _worldCellsCenterOfRing;

		private AreaTimeType areaTimeType;

		private int? lastSelectedIndex;

		private bool isDragFirstFrame;

		public global::UnityEngine.Transform OutOfRingAreaTransform => _outOfRingAreaTransform;

		public int CurrentIndex => currentIndex;

		public void Setup(int currentAreaId, global::System.Action<global::Sekai.PlayListWorldCell> onClickCell, global::System.Action<global::Sekai.PlayListWorldCell> onSelectedCell, global::System.Action<global::Sekai.PlayListWorldCell, int> onSelectGroupArea, global::UnityEngine.RectTransform rect, AreaTimeType areaTimeType)
		{
			
			OnClickCell = onClickCell;
			OnSelectedCell = onSelectedCell;
			OnSelectGroupArea = onSelectGroupArea;
			baseObject = rect;
			this.areaTimeType = areaTimeType;
			try
			{
				global::System.Collections.Generic.List<global::Sekai.MasterArea> availableAreaOf = AreaUtility.GetAvailableAreaOf("spirit_world", areaTimeType);
				global::System.Collections.Generic.List<global::Sekai.MasterAreaModel> list = new global::System.Collections.Generic.List<global::Sekai.MasterAreaModel>();
				global::System.Collections.Generic.List<global::Sekai.MasterAreaModel> list2 = new global::System.Collections.Generic.List<global::Sekai.MasterAreaModel>();
				global::System.Collections.Generic.List<global::Sekai.MasterAreaModel> list3 = new global::System.Collections.Generic.List<global::Sekai.MasterAreaModel>();
				foreach (MasterArea item in availableAreaOf)
				{
					MasterAreaModel masterAreaModel = new MasterAreaModel(item);
					if (masterAreaModel.IsCenterOfRing)
					{
						list3.Add(masterAreaModel);
					}
					else if (masterAreaModel.IsOutOfRing)
					{
						list2.Add(masterAreaModel);
					}
					else
					{
						list.Add(masterAreaModel);
					}
				}
				if (worldCellsInRing == null)
				{
					worldCellsInRing = new global::System.Collections.Generic.List<global::Sekai.PlayListWorldCell>(list.Count());
				}
				if (worldCellsOutOfRing == null)
				{
					worldCellsOutOfRing = new global::System.Collections.Generic.List<global::Sekai.PlayListWorldCell>(list2.Count());
				}
				if (_worldCellsCenterOfRing == null)
				{
					_worldCellsCenterOfRing = new global::System.Collections.Generic.List<global::Sekai.PlayListWorldCell>(list3.Count());
				}
				worldCellPrefab.gameObject.SetActive(value: true);
				if (worldCellsInRing.Count < list.Count())
				{
					int num = worldCellsInRing.Count;
					if (num < list.Count)
					{
						while (true)
						{
							PlayListWorldCell playListWorldCell = worldCellPrefab;
							worldCellsInRing.Add(UnityEngine.Object.Instantiate(playListWorldCell, playListWorldCell.transform.parent));
							if (num + 1 >= list.Count)
							{
								break;
							}
							num++;
						}
					}
				}
				if (worldCellsOutOfRing.Count < list2.Count())
				{
					using global::System.Collections.Generic.List<global::Sekai.MasterAreaModel>.Enumerator enumerator2 = list2.GetEnumerator();
					while (enumerator2.MoveNext())
					{
						PlayListWorldCell playListWorldCell2 = worldCellPrefab;
						worldCellsOutOfRing.Add(UnityEngine.Object.Instantiate(playListWorldCell2, playListWorldCell2.transform.parent));
					}
				}
				worldCellPrefab.gameObject.SetActive(value: false);
				if (_worldCellsCenterOfRing.Count < list3.Count())
				{
					int num2 = _worldCellsCenterOfRing.Count;
					if (num2 < list3.Count)
					{
						while (true)
						{
							PlayListWorldCell centerOfRingCellPrefab = _centerOfRingCellPrefab;
							PlayListWorldCell playListWorldCell3 = UnityEngine.Object.Instantiate(centerOfRingCellPrefab, centerOfRingCellPrefab.transform.parent);
							playListWorldCell3.gameObject.SetActive(value: true);
							global::UnityEngine.Vector3 localScale = playListWorldCell3.transform.localScale;
							float sCALE_RATE = SCALE_RATE;
							playListWorldCell3.SetScale(localScale.x * sCALE_RATE);
							_worldCellsCenterOfRing.Add(playListWorldCell3);
							if (num2 + 1 >= list3.Count)
							{
								break;
							}
							num2++;
						}
					}
				}
				_centerOfRingCellPrefab.gameObject.SetActive(value: false);
				SetupAreas(currentAreaId, onClickCell, list, worldCellsInRing);
				SetupAreas(currentAreaId, onClickCell, list2, worldCellsOutOfRing);
				SetupAreas(currentAreaId, onClickCell, list3, _worldCellsCenterOfRing);
				while (true)
				{
					global::System.Collections.Generic.List<global::Sekai.PlayListWorldCell> list4 = worldCellsInRing;
					int count = list.Count;
					int count2 = list4.Count;
					if (count >= count2)
					{
						break;
					}
					UnityEngine.Object.Destroy(list4[count2 + -1].gameObject);
					global::System.Collections.Generic.List<global::Sekai.PlayListWorldCell> list5 = worldCellsInRing;
					list5.RemoveAt(list5.Count + -1);
				}
				while (true)
				{
					global::System.Collections.Generic.List<global::Sekai.PlayListWorldCell> list6 = worldCellsOutOfRing;
					int count3 = list2.Count;
					int count4 = list6.Count;
					if (count3 >= count4)
					{
						break;
					}
					UnityEngine.Object.Destroy(list6[count4 + -1].gameObject);
					global::System.Collections.Generic.List<global::Sekai.PlayListWorldCell> list7 = worldCellsOutOfRing;
					list7.RemoveAt(list7.Count + -1);
				}
				while (true)
				{
					global::System.Collections.Generic.List<global::Sekai.PlayListWorldCell> worldCellsCenterOfRing = _worldCellsCenterOfRing;
					int count5 = list3.Count;
					int count6 = worldCellsCenterOfRing.Count;
					if (count5 >= count6)
					{
						break;
					}
					UnityEngine.Object.Destroy(worldCellsCenterOfRing[count6 + -1].gameObject);
					global::System.Collections.Generic.List<global::Sekai.PlayListWorldCell> worldCellsCenterOfRing2 = _worldCellsCenterOfRing;
					worldCellsCenterOfRing2.RemoveAt(worldCellsCenterOfRing2.Count + -1);
				}
				global::System.Collections.Generic.List<global::Sekai.PlayListWorldCell> list8 = allWorlldCells;
				if (list8 == null)
				{
					allWorlldCells = new global::System.Collections.Generic.List<global::Sekai.PlayListWorldCell>();
					list8 = allWorlldCells;
				}
				int count7 = list8.Count;
				list8.Clear();
				global::System.Collections.Generic.HashSet<global::Sekai.PlayListWorldCell> hashSet = new global::System.Collections.Generic.HashSet<global::Sekai.PlayListWorldCell>();
				foreach (PlayListWorldCell item2 in worldCellsInRing)
				{
					bool flag = hashSet.Add(item2);
				}
				foreach (PlayListWorldCell item3 in worldCellsOutOfRing)
				{
					bool flag2 = hashSet.Add(item3);
				}
				foreach (PlayListWorldCell item4 in _worldCellsCenterOfRing)
				{
					bool flag3 = hashSet.Add(item4);
				}
				allWorlldCells.AddRange(hashSet);
				int count8 = worldCellsInRing.Count;
				global::System.Collections.Generic.List<global::Sekai.PlayListWorldCell> list9 = worldCellsInRing;
				int nOT_NEED_SCALE_ADJUSTMENT = NOT_NEED_SCALE_ADJUSTMENT;
				int count9 = list9.Count;
				global::System.Collections.Generic.List<global::Sekai.PlayListWorldCell> list10 = worldCellsInRing;
				int nOT_NEED_SCALE_ADJUSTMENT2 = NOT_NEED_SCALE_ADJUSTMENT;
				foreach (PlayListWorldCell item5 in list10)
				{
					item5.AdjustBalloonHeight((count8 <= nOT_NEED_SCALE_ADJUSTMENT) ? 140f : 76f);
					item5.AdjustHereIconHeight((count9 <= nOT_NEED_SCALE_ADJUSTMENT2) ? 105f : 41f);
				}
				foreach (PlayListWorldCell item6 in _worldCellsCenterOfRing)
				{
					item6.AdjustBalloonHeight((count8 <= nOT_NEED_SCALE_ADJUSTMENT) ? 140f : 76f);
					item6.AdjustHereIconHeight((count9 <= nOT_NEED_SCALE_ADJUSTMENT2) ? 105f : 41f);
				}
				int num3 = list.FindIndex((MasterAreaModel x) => x.GroupId == global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterArea(currentAreaId).groupId);
				SelectByIndexAsync((worldCellsInRing.Count > num3 && num3 > -1) ? num3 : 0, 0f, invokeDecide: false).Forget();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
			InitializeWorld();
		}

		private void SetupAreas(int currentAreaId, global::System.Action<global::Sekai.PlayListWorldCell> onClickCell, global::System.Collections.Generic.List<global::Sekai.MasterAreaModel> areas, global::System.Collections.Generic.List<global::Sekai.PlayListWorldCell> targetCellList)
		{
			if (areas.Count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				if (!targetCellList[num].gameObject.activeSelf)
				{
					targetCellList[num].gameObject.SetActive(value: true);
				}
				MasterAreaModel area = areas[num];
				
				MasterAreaPlaylist masterAreaPlaylistByAreaId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAreaPlaylistByAreaId(area.Id);
				MasterAreaModel masterAreaModel = area;
				
				
				targetCellList[num].OnClickCell = (area.IsOutOfRing ? ((global::System.Action<global::Sekai.PlayListWorldCell>)((PlayListWorldCell cell) =>
				{
					OnSelectGroupArea?.Invoke(cell, area.Id);
				})) : onClickCell);
				targetCellList[num].OnClickGroupArea = (PlayListWorldCell cell, int areaId) =>
				{
					OnSelectGroupArea?.Invoke(cell, areaId);
				};
				if (targetCellList[num].CellData.MasterAreaModel.IsOutOfRing)
				{
					targetCellList[num].transform.parent = _outOfRingAreaTransform;
					targetCellList[num].transform.localPosition = global::UnityEngine.Vector3.zero;
				}
				int id = area.Id;
				MasterAreaModel masterAreaModel2 = area;
				int num2 = currentAreaId;
				bool flag = AreaUtility.GetGroupAreas(masterAreaModel2.Id).Any((MasterArea x) => x.id == currentAreaId);
				bool isOutOfRing = area.IsOutOfRing;
				targetCellList[num].ChangeActiveHereIcon((id == num2 || flag) && !isOutOfRing);
				if (area.IsCollaborationRealityWorld)
				{
					targetCellList[num].SetHereIconRealityCollaboWorld();
				}
				if (area.Id == currentAreaId)
				{
					currentIndex = num;
				}
				if (num + 1 >= areas.Count)
				{
					break;
				}
				num++;
			}
		}

		public void SetupAreaName()
		{
			foreach (PlayListWorldCell allWorlldCell in allWorlldCells)
			{
				allWorlldCell.SetupAreaName();
			}
		}

		public void ShowWorlds()
		{
			foreach (PlayListWorldCell allWorlldCell in allWorlldCells)
			{
				allWorlldCell.SetupAreaName();
				allWorlldCell.Show(0.35f, 0f);
			}
		}

		public void HideWorlds()
		{
			foreach (PlayListWorldCell allWorlldCell in allWorlldCells)
			{
				allWorlldCell.Hide();
			}
		}

		public void Transition(int areaId)
		{
			foreach (PlayListWorldCell allWorlldCell in allWorlldCells)
			{
				if (allWorlldCell.CellData.MasterAreaModel.Id == areaId)
				{
					allWorlldCell.Hide(0.5f, 0f);
				}
				else
				{
					allWorlldCell.Hide(0.25f, 0f);
				}
			}
		}

		public void EnableTap()
		{
			flickArea.enabled = true;
		}

		public void DisableTap()
		{
			flickArea.enabled = false;
		}

		private void Update()
		{
			
		}

		private void SwitchBalloonWorldCells()
		{
			float num = iconTimer;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			iconTimer = num + deltaTime;
			if (!(num + deltaTime >= 2f))
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.PlayListWorldCell> list = worldCellsInRing;
			object first = ((list == null) ? ((object)(PlayListWorldCell[])global::System.Linq.Enumerable.Empty<PlayListWorldCell>()) : ((object)list));
			global::System.Collections.Generic.List<global::Sekai.PlayListWorldCell> worldCellsCenterOfRing = _worldCellsCenterOfRing;
			foreach (PlayListWorldCell item in ((global::System.Collections.Generic.IEnumerable<global::Sekai.PlayListWorldCell>)first).Concat((worldCellsCenterOfRing == null) ? ((global::System.Collections.Generic.IEnumerable<global::Sekai.PlayListWorldCell>)(PlayListWorldCell[])global::System.Linq.Enumerable.Empty<PlayListWorldCell>()) : ((global::System.Collections.Generic.IEnumerable<global::Sekai.PlayListWorldCell>)worldCellsCenterOfRing)))
			{
				item.SwitchBalloon();
			}
			iconTimer = 0f;
		}

		private void OnClickWorldCell(PlayListWorldCell cell)
		{
			OnClickCell?.Invoke(cell);
		}

		private bool CheckEnableControl()
		{
			if (isDrag)
			{
				return false;
			}
			return !CheckExitPlayingReleaseAnimation();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Next()
		{
			if (!isDrag && !CheckExitPlayingReleaseAnimation() && selectTask.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
			{
				int num = currentIndex;
				currentIndex = num + -1;
				if (num + -1 < 0)
				{
					currentIndex = worldCellsInRing.Count + (num + -1);
				}
				DeactivateAllGroupArea();
				selectTask = SelectWorld(currentIndex, selectCts.Token, 0.1f, false);
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Prev()
		{
			if (!isDrag && !CheckExitPlayingReleaseAnimation() && new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in selectTask).IsCompleted)
			{
				int num = currentIndex;
				global::System.Collections.Generic.List<global::Sekai.PlayListWorldCell> list = worldCellsInRing;
				currentIndex = num + 1;
				int count = list.Count;
				if (num + 1 >= count)
				{
					currentIndex = num + 1 - count;
				}
				DeactivateAllGroupArea();
				selectTask = SelectWorld(currentIndex, selectCts.Token, 0.1f, false);
			}
		}

		private void SelectByIndex(int index, float time = 0.1f, bool invokeDecide = true)
		{
			if (currentIndex != index && selectTask.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
			{
				global::System.Threading.CancellationTokenSource cancellationTokenSource = selectCts;
				currentIndex = index;
				selectTask = SelectWorld(index, cancellationTokenSource.Token, time, invokeDecide);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask SelectByIndexAsync(int index, float time = 0.1f, bool invokeDecide = true)
		{
			_ = selectTask;
			if (selectTask.Status == global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
			{
				selectCts.Cancel();
			}
			global::System.Threading.CancellationTokenSource cancellationTokenSource = selectCts;
			currentIndex = index;
			await SelectWorld(index, cancellationTokenSource.Token, time, invokeDecide);
		}

		public void DecideByIndex(int index)
		{
			if (selectTask.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
			{
				selectTask = DecideWorld(index, 0.1f);
				currentIndex = index;
			}
		}

		public void SelectByAreaId(int areaId)
		{
			if (selectTask.Status == global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.PlayListWorldCell> list = worldCellsInRing;
			int num = 0;
			while (true)
			{
				if (num < list.Count)
				{
					if (list[num].CellData.MasterAreaModel.Id == areaId)
					{
						break;
					}
					list = worldCellsInRing;
					num++;
					continue;
				}
				num = 0;
				break;
			}
			if (currentIndex != num)
			{
				global::System.Threading.CancellationTokenSource cancellationTokenSource = selectCts;
				currentIndex = num;
				selectTask = SelectWorld(num, cancellationTokenSource.Token, 0.1f);
			}
		}

		public void DeactivateAllGroupArea()
		{
			foreach (PlayListWorldCell item in worldCellsInRing)
			{
				item.SetActiveAreaGroup(isActive: false);
			}
		}

		public void InitializeWorld()
		{
			int num = worldCellsInRing.Count();
			int num2 = currentIndex;
			currentAngle = -360f / (float)num * (float)num2 + -90f;
			DeactivateAllGroupArea();
			SelectWorld((!((int?)lastSelectedIndex).HasValue) ? currentIndex : ((int?)lastSelectedIndex).GetValueOrDefault(), selectCts.Token, 0f, invokeDecide: false).Forget();
		}

		public void ChangeActiveHereIcon(PlayListWorldCell cell = null)
		{
			if (cell == null)
			{
				foreach (PlayListWorldCell allWorlldCell in allWorlldCells)
				{
					allWorlldCell.ChangeActiveHereIcon(active: false);
				}
				return;
			}
			foreach (PlayListWorldCell item in worldCellsInRing)
			{
				bool flag = item.Equals(cell);
				global::UnityEngine.GameObject hereIcon = item.hereIcon;
				if (flag)
				{
					hereIcon.SetActive(value: true);
				}
				else
				{
					hereIcon.SetActive(value: false);
				}
			}
			foreach (PlayListWorldCell item2 in worldCellsOutOfRing)
			{
				item2.ChangeActiveHereIcon(active: false);
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask DecideWorld(int index, float t = 0f)
		{
			if (isDrag || CheckExitPlayingReleaseAnimation())
			{
				return;
			}
			int num = currentIndex;
			if (num == index)
			{
				OnSelectedCell?.Invoke(worldCellsInRing[num]);
				return;
			}
			global::System.Threading.CancellationTokenSource cancellationTokenSource = snapCancellationTokenSource;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
				snapCancellationTokenSource?.Dispose();
			}
			snapCancellationTokenSource = new global::System.Threading.CancellationTokenSource();
			await CalcWorldPositions(index, t);
			OnSelectedCell?.Invoke(worldCellsInRing[currentIndex]);
		}

		private async global::Cysharp.Threading.Tasks.UniTask SelectWorld(int index, global::System.Threading.CancellationToken ct, float t = 0f, bool invokeDecide = true)
		{
			if (!isDrag && !CheckExitPlayingReleaseAnimation())
			{
				global::System.Threading.CancellationTokenSource cancellationTokenSource = snapCancellationTokenSource;
				if (cancellationTokenSource != null)
				{
					cancellationTokenSource.Cancel();
					snapCancellationTokenSource?.Dispose();
				}
				snapCancellationTokenSource = new global::System.Threading.CancellationTokenSource();
				await CalcWorldPositions(index, t, ct);
				if (invokeDecide)
				{
					OnSelectedCell?.Invoke(worldCellsInRing[currentIndex]);
				}
			}
		}

		private float Trans360(float origin)
		{
			return (((!(origin > 360f)) ? origin : (origin + -360f)) < 0f) ? (((!(origin > 360f)) ? origin : (origin + -360f)) + 360f) : ((!(origin > 360f)) ? origin : (origin + -360f));
		}

		private async global::Cysharp.Threading.Tasks.UniTask CalcWorldPositions(int index, float t = 0f, global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			int num = worldCellsInRing.Count();
			int num2 = index;
			float targetAngle = ((((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) < 0f) ? (((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) + 360f) : ((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)));
			float num3 = currentAngle;
			float moveAngle = ((((!(num3 - ((((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) < 0f) ? (((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) + 360f) : ((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f))) > 360f)) ? (num3 - ((((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) < 0f) ? (((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) + 360f) : ((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)))) : (num3 - ((((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) < 0f) ? (((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) + 360f) : ((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f))) + -360f)) < 0f) ? (((!(num3 - ((((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) < 0f) ? (((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) + 360f) : ((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f))) > 360f)) ? (num3 - ((((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) < 0f) ? (((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) + 360f) : ((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)))) : (num3 - ((((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) < 0f) ? (((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) + 360f) : ((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f))) + -360f)) + 360f) : ((!(num3 - ((((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) < 0f) ? (((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) + 360f) : ((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f))) > 360f)) ? (num3 - ((((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) < 0f) ? (((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) + 360f) : ((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)))) : (num3 - ((((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) < 0f) ? (((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) + 360f) : ((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f))) + -360f)));
			float num4 = moveAngle;
			if (global::System.Math.Abs((((!(num3 - ((((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) < 0f) ? (((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) + 360f) : ((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f))) > 360f)) ? (num3 - ((((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) < 0f) ? (((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) + 360f) : ((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)))) : (num3 - ((((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) < 0f) ? (((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) + 360f) : ((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f))) + -360f)) < 0f) ? (((!(num3 - ((((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) < 0f) ? (((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) + 360f) : ((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f))) > 360f)) ? (num3 - ((((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) < 0f) ? (((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) + 360f) : ((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)))) : (num3 - ((((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) < 0f) ? (((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) + 360f) : ((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f))) + -360f)) + 360f) : ((!(num3 - ((((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) < 0f) ? (((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) + 360f) : ((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f))) > 360f)) ? (num3 - ((((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) < 0f) ? (((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) + 360f) : ((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)))) : (num3 - ((((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) < 0f) ? (((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f)) + 360f) : ((!(-360f / (float)num * (float)num2 + -90f > 360f)) ? (-360f / (float)num * (float)num2 + -90f) : (-360f / (float)num * (float)num2 + -90f + -360f))) + -360f))) > 180f)
			{
				moveAngle = ((!(num4 > 0f)) ? (360f - global::System.Math.Abs(num4)) : (-(360f - global::System.Math.Abs(num4))));
				num4 = ((!(num4 > 0f)) ? (360f - global::System.Math.Abs(num4)) : (-(360f - global::System.Math.Abs(num4))));
			}
			if (t > 0f)
			{
				float dAngle = num4 / (t * 60f);
				int num5 = 0;
				float num6 = num4 / (t * 60f);
				while (true)
				{
					int cnt = num5 + 1;
					float num7 = currentAngle;
					float num8 = ((!(num6 > 0f)) ? (global::System.Math.Abs(num6) + num7) : (num7 - global::System.Math.Abs(num6)));
					currentAngle = ((((!(num8 > 360f)) ? num8 : (num8 + -360f)) < 0f) ? (((!(num8 > 360f)) ? num8 : (num8 + -360f)) + 360f) : ((!(num8 > 360f)) ? num8 : (num8 + -360f)));
					if (global::System.Math.Abs(moveAngle) <= global::System.Math.Abs(dAngle) * (float)cnt)
					{
						currentAngle = targetAngle;
					}
					CalcCellPosions();
					try
					{
						await global::Cysharp.Threading.Tasks.UniTask.Yield(global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
					}
					catch (global::System.Exception ex)
					{
						if (ex is global::System.OperationCanceledException)
						{
							break;
						}
						throw ex;
					}
					if (targetAngle == currentAngle)
					{
						break;
					}
					num5 = cnt;
					num6 = dAngle;
				}
			}
			else
			{
				currentAngle = targetAngle;
				CalcCellPosions();
			}
			if (!cancellationToken.IsCancellationRequested)
			{
				int num9 = index;
				int num10 = worldCellsInRing.Count();
				index = ((num9 >= 0) ? ((num9 <= num10 + -1) ? num9 : (num10 + -1)) : 0);
				if (AreaUtility.IsExistAvailableGroupArea(worldCellsInRing[(num9 >= 0) ? ((num9 <= num10 + -1) ? num9 : (num10 + -1)) : 0].CellData.MasterAreaModel.GroupId, areaTimeType))
				{
					DeactivateAllGroupArea();
					WaitAndActivateAreaGroup(worldCellsInRing[index], cancellationToken).Forget();
				}
				lastSelectedIndex = index;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask WaitAndActivateAreaGroup(PlayListWorldCell cell, global::System.Threading.CancellationToken ct)
		{
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => cell == null || cell.gameObject.activeInHierarchy, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			if (!ct.IsCancellationRequested && !(cell == null) && AreaUtility.IsExistAvailableGroupArea(cell.CellData.MasterAreaModel.GroupId, areaTimeType))
			{
				cell.SetActiveAreaGroup(isActive: true);
			}
		}

		public void DragStart(global::UnityEngine.EventSystems.PointerEventData gestureData)
		{
			if (selectTask.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending && !CheckExitPlayingReleaseAnimation())
			{
				global::System.Threading.CancellationTokenSource cancellationTokenSource = snapCancellationTokenSource;
				dragTotalAngle = 0f;
				isDrag = true;
				isDragFirstFrame = true;
				cancellationTokenSource?.Cancel();
			}
		}

		public void Drag(PointerGestureData gestureData)
		{
			if (!isDrag)
			{
				return;
			}
			global::UnityEngine.Vector2 localPosition = GetLocalPosition(gestureData.ScreenPosition[0]);
			global::UnityEngine.Vector3 position = baseObject.position;
			global::UnityEngine.Vector3 up = baseObject.up;
			float num;
			if ((float)global::System.Math.Sqrt(((localPosition.x - position.x) * (localPosition.x - position.x) + (localPosition.y - position.y) * (localPosition.y - position.y) + 0f) * (up.z * up.z + (up.x * up.x + up.y * up.y))) < 1E-15f)
			{
				num = 0f;
			}
			else
			{
				float num7;
				if (!((up.z * 0f + ((localPosition.x - position.x) * up.x + (localPosition.y - position.y) * up.y)) / (float)global::System.Math.Sqrt(((localPosition.x - position.x) * (localPosition.x - position.x) + (localPosition.y - position.y) * (localPosition.y - position.y) + 0f) * (up.z * up.z + (up.x * up.x + up.y * up.y))) < -1f))
				{
					float num2 = (up.z * 0f + ((localPosition.x - position.x) * up.x + (localPosition.y - position.y) * up.y)) / (float)global::System.Math.Sqrt(((localPosition.x - position.x) * (localPosition.x - position.x) + (localPosition.y - position.y) * (localPosition.y - position.y) + 0f) * (up.z * up.z + (up.x * up.x + up.y * up.y)));
					float num3 = 1f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
				}
				else
				{
					num7 = -1f;
				}
				num = (float)global::ReSekai.Decompiler.NativeImports.acos(num7) * 57.29578f;
			}
			float num8 = beforeAngle;
			if (num8 != float.PositiveInfinity)
			{
				float num9 = num8;
				if (num9 != num9 || ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) == 0)
				{
					goto IL_09e4;
				}
			}
			if (isDragFirstFrame)
			{
				if (worldCellsInRing.Count() >= 1)
				{
					int num10 = 0;
					while (true)
					{
						worldCellsInRing[num10].SetShowAlivableTimeText(show: false);
						worldCellsInRing[num10].SetActiveAreaGroup(isActive: false);
						if (num10 + 1 >= worldCellsInRing.Count())
						{
							break;
						}
						num10++;
					}
					num8 = beforeAngle;
					isDragFirstFrame = false;
				}
				else
				{
					num8 = beforeAngle;
					isDragFirstFrame = false;
				}
			}
			float num11 = currentAngle;
			float num12 = dragTotalAngle;
			float num14;
			if (num11 + (((!(localPosition.x < 0f)) ? (-num) : num) + -90f - num8) > 180f)
			{
				float num13 = -360f;
				num14 = num11 + (((!(localPosition.x < 0f)) ? (-num) : num) + -90f - num8) + num13;
			}
			else if (!(num11 + (((!(localPosition.x < 0f)) ? (-num) : num) + -90f - num8) < -180f))
			{
				num14 = num11 + (((!(localPosition.x < 0f)) ? (-num) : num) + -90f - num8);
			}
			else
			{
				float num13 = 360f;
				num14 = num11 + (((!(localPosition.x < 0f)) ? (-num) : num) + -90f - num8) + num13;
			}
			currentAngle = num14;
			float num16;
			if (((!(localPosition.x < 0f)) ? (-num) : num) + -90f - num8 + num12 > 180f)
			{
				float num15 = -360f;
				num16 = ((!(localPosition.x < 0f)) ? (-num) : num) + -90f - num8 + num12 + num15;
			}
			else if (!(((!(localPosition.x < 0f)) ? (-num) : num) + -90f - num8 + num12 < -180f))
			{
				num16 = ((!(localPosition.x < 0f)) ? (-num) : num) + -90f - num8 + num12;
			}
			else
			{
				float num15 = 360f;
				num16 = ((!(localPosition.x < 0f)) ? (-num) : num) + -90f - num8 + num12 + num15;
			}
			dragTotalAngle = num16;
			CalcCellPosions();
			IL_09e4:
			beforeAngle = ((!(localPosition.x < 0f)) ? (-num) : num) + -90f;
		}

		private float RotateAngle(float angle)
		{
			if (!(angle > 180f))
			{
				if (!(angle < -180f))
				{
					return angle;
				}
				return angle + 360f;
			}
			return angle + -360f;
		}

		public void DragEnd()
		{
			if (isDrag)
			{
				beforeAngle = 0f;
				int num = worldCellsInRing.Count();
				float num2 = global::ReSekai.Decompiler.NativeImports.fmodf(global::System.Math.Abs(dragTotalAngle), 360f / (float)num);
				PlayListWorldCell playListWorldCell = worldCellsInRing.OrderBy((PlayListWorldCell x) => x.transform.position.y).ToList()[((num2 / (360f / (float)num) > 0.075f && num2 / (360f / (float)num) <= 0.5f) ? 1 : 0) & 1];
				int index = playListWorldCell.CellData.Index;
				global::System.Threading.CancellationTokenSource cancellationTokenSource = snapCancellationTokenSource;
				currentIndex = index;
				cancellationTokenSource?.Cancel();
				snapCancellationTokenSource = new global::System.Threading.CancellationTokenSource();
				PlayListWorldCell.Data cellData = playListWorldCell.CellData;
				CalcWorldPositions(cellData.Index, 0.125f, snapCancellationTokenSource.Token).Forget();
				dragTotalAngle = 0f;
				isDrag = false;
			}
		}

		public void ClickWorld(global::UnityEngine.EventSystems.PointerEventData e)
		{
			if (isDrag || CheckExitPlayingReleaseAnimation())
			{
				return;
			}
			beforeAngle = 0f;
			global::UnityEngine.Vector2 localPosition = GetLocalPosition(e.position);
			foreach (PlayListWorldCell item in allWorlldCells.OrderBy((PlayListWorldCell playListWorldCell) => playListWorldCell.transform.position.y))
			{
				PlayListGroupAreaView groupAreaView = item.GroupAreaView;
				if (groupAreaView.isShow)
				{
					if (CheckIntoRect(e.position, groupAreaView.LeftButton.ImageRectTransform))
					{
						item.GroupAreaView.LeftButton.Button.onClick?.Invoke();
						break;
					}
					if (CheckIntoRect(e.position, item.GroupAreaView.RightButton.ImageRectTransform))
					{
						item.GroupAreaView.RightButton.Button.onClick?.Invoke();
						break;
					}
				}
				float y;
				float num;
				if (item.CellData.MasterAreaModel.IsOutOfRing)
				{
					global::UnityEngine.Vector3 localPosition2 = item.transform.parent.localPosition;
					float x = localPosition2.x;
					y = localPosition2.y;
					num = x;
				}
				else
				{
					global::UnityEngine.Vector3 localPosition3 = item.transform.localPosition;
					float x2 = localPosition3.x;
					y = localPosition3.y;
					num = x2;
				}
				global::UnityEngine.Vector3 localScale = item.transform.localScale;
				if (!((float)global::System.Math.Sqrt((num - localPosition.x) * (num - localPosition.x) + (y - localPosition.y) * (y - localPosition.y)) < localScale.x * 175f))
				{
					continue;
				}
				OnClickCell?.Invoke(item);
				break;
			}
		}

		public bool CheckIntoRect(global::UnityEngine.Vector2 clickScreenPosition, global::UnityEngine.RectTransform targetRectTransform)
		{
			global::UnityEngine.Vector3[] array = new global::UnityEngine.Vector3[4];
			targetRectTransform.GetWorldCorners(array);
			global::UnityEngine.Vector2 vector = global::UnityEngine.RectTransformUtility.WorldToScreenPoint(global::UnityEngine.Camera.main, array[0]);
			global::UnityEngine.Vector2 vector2 = global::UnityEngine.RectTransformUtility.WorldToScreenPoint(global::UnityEngine.Camera.main, array[2]);
			return clickScreenPosition.y <= vector2.y && clickScreenPosition.y >= vector.y && clickScreenPosition.x >= vector.x && clickScreenPosition.x <= vector2.x;
		}

		private global::UnityEngine.Vector2 GetLocalPosition(global::UnityEngine.Vector2 screenPosition)
		{
			bool flag = global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(baseObject, screenPosition, global::UnityEngine.Camera.main, out var localPoint);
			return localPoint;
		}

		private void CalcCellPosions()
		{
			int count = worldCellsInRing.Count;
			global::System.Collections.Generic.List<global::Sekai.PlayListWorldCell> list = worldCellsInRing;
			int nOT_NEED_SCALE_ADJUSTMENT = NOT_NEED_SCALE_ADJUSTMENT;
			float sine = default;
			float cosine = default;
			for (int num = 0; num < list.Count; num++)
			{
				float rADIUS = RADIUS;
				float x_RADIUS_RATE = X_RADIUS_RATE;
				float y_RADIUS_RATE = Y_RADIUS_RATE;
				int num2 = list.Count();
				global::System.Collections.Generic.List<global::Sekai.PlayListWorldCell> list2 = worldCellsInRing;
				float num3 = currentAngle;
				global::UnityEngine.Vector3 localPosition = list2[num].transform.localPosition;
				int num4 = 360;
				int num5 = num2;
				int num6 = num4;
				global::ReSekai.Decompiler.NativeImports.sincosf((num3 + (float)(num5 switch
				{
					0 => 0, 
					-1 => -num6, 
					_ => num6 / num5, 
				} * num)) * ((float)3.141592653589793 / 180f), ref sine, ref cosine);
				worldCellsInRing[num].transform.localPosition = new global::UnityEngine.Vector3
				{
					x = rADIUS * x_RADIUS_RATE * cosine,
					y = rADIUS * y_RADIUS_RATE * sine,
					z = localPosition.z
				};
				float num7 = ((count > nOT_NEED_SCALE_ADJUSTMENT) ? SCALE_RATE : 1f);
				worldCellsInRing[num].SetScale(((rADIUS * y_RADIUS_RATE + rADIUS * y_RADIUS_RATE * sine) / (rADIUS * y_RADIUS_RATE + rADIUS * y_RADIUS_RATE) * -0.44f + 1f) * num7);
				list = worldCellsInRing;
			}
			PlayListWorldCell[] array = (from x in list.Concat(_worldCellsCenterOfRing)
				orderby x.transform.position.y descending
				select x).ToArray();
			int num8 = array.Length;
			if (num8 >= 1)
			{
				long num9 = 0L;
				int num10 = 0;
				while (true)
				{
					array[(nint)num9].transform.SetSiblingIndex(num10);
					num8 = array.Length;
					if (num10 + 1 >= num8)
					{
						break;
					}
					num9 = (uint)(num10 + 1);
					num10++;
				}
			}
			if (num8 < 1)
			{
				return;
			}
			long num11 = 0L;
			int num12 = 0;
			while (true)
			{
				array[(nint)num11].SetShowAlivableTimeText(num8 + -1 == num12);
				if (num12 + 1 >= array.Length)
				{
					break;
				}
				num11++;
				num12++;
			}
		}

		public bool CheckExitPlayingReleaseAnimation()
		{
			return worldCellsInRing.Any((PlayListWorldCell x) => x.GroupAreaView.IsPlayingReleaseAnimation);
		}
	}
}
