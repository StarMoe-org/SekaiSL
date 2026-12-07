using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.MusicScoreMaker.Ingame.Events;
using Sekai.MusicScoreMaker.Ingame.Input;
using Sekai.MusicScoreMaker.Ingame.Models;
using Sekai.MusicScoreMaker.Ingame.Utilities;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class MusicScorePreview : global::UnityEngine.MonoBehaviour
	{
		private static readonly global::Sekai.MusicScoreMaker.Ingame.Events.IsEditRestrictedEvent IsEditRestrictedEventCache = new global::Sekai.MusicScoreMaker.Ingame.Events.IsEditRestrictedEvent();

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("_toolInputButton")]
		private global::Sekai.MusicScoreMaker.Ingame.Input.ToolInputHandler toolInputHandler;

		[global::UnityEngine.SerializeField]
		private NotesPreview _notesView;

		[global::UnityEngine.SerializeField]
		private MusicScoreEventsPreview _musicScoreEventsView;

		[global::UnityEngine.SerializeField]
		private MusicScoreMinimapView _minimapView;

		[global::UnityEngine.SerializeField]
		private BarLinePreview _barLineView;

		[global::UnityEngine.SerializeField]
		private LaneLinePreview _laneLineView;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _rectTransform;

		[global::UnityEngine.SerializeField]
		private InvalidPlacementMarkersView _invalidPlacementMarkersView;

		private global::UnityEngine.RectTransform _cachedNoteInstanceRect;

		private global::UnityEngine.RectTransform _cachedBalloonInstanceRect;

		private SubWindowSlideAnimationController[] _cachedSubWindows;

		private bool _updateRequested;

		private bool _refreshRequested;

		private global::System.Threading.CancellationTokenSource _cancellationTokenSource;

		public global::UnityEngine.RectTransform NotesViewRectTransform => _notesView.RectTransform;

		public global::UnityEngine.RectTransform EventsViewRectTransform => _musicScoreEventsView.RectTransform;

		public global::UnityEngine.RectTransform RectTransform => _rectTransform;

		public NotesPreview NotesPreview => _notesView;

		public MusicScoreEventsPreview MusicScoreEventsPreview => _musicScoreEventsView;

		public void SetHideNoInGameNotes(bool hide)
		{
			_notesView?.SetHideNoInGameSprite(hide);
		}

		public void Setup(int notePoolCount = 50, int linePoolCount = 10)
		{
			_notesView.Setup(notePoolCount, linePoolCount);
			_musicScoreEventsView.Setup();
			if (_minimapView != null)
			{
				_minimapView.Setup();
			}
			_barLineView.Setup();
			_laneLineView.Setup();
			SetupEventDispatcher();
			toolInputHandler.RemoveAllAndAddListener(OnClick, onPointerUpEvent: OnPointerUp, onLongPressEvent: null, onDragEvent: OnDrag, onPointerDownEvent: OnPointerDown, onPinchEvent: OnPinch);
			UpdateSubWindowCache();
		}

		public void Dispose()
		{
			DisposeEventDispatcher();
			_notesView.Dispose();
			_musicScoreEventsView.Dispose();
			if (_minimapView != null)
			{
				_minimapView.Dispose();
			}
			toolInputHandler.RemoveAllListeners();
			if (_invalidPlacementMarkersView != null)
			{
				_invalidPlacementMarkersView.Dispose();
				_invalidPlacementMarkersView = null;
			}
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _cancellationTokenSource);
			_updateRequested = false;
			_refreshRequested = false;
			_cachedNoteInstanceRect = null;
			_cachedBalloonInstanceRect = null;
			_cachedSubWindows = null;
		}

		public void SetupEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(UpdateMusicScoreEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent>(RefreshMusicScoreEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.RefreshNoteDrawingOrderEvent>(RefreshNoteDrawingOrderEvent);
		}

		public void DisposeEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(UpdateMusicScoreEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent>(RefreshMusicScoreEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.RefreshNoteDrawingOrderEvent>(RefreshNoteDrawingOrderEvent);
		}

		private void UpdateMusicScoreEvent(global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent @event)
		{
			if (!_updateRequested)
			{
				_updateRequested = true;
				DelayedUpdateAsync().Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask DelayedUpdateAsync()
		{
			try
			{
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _cancellationTokenSource);
				await global::Cysharp.Threading.Tasks.UniTask.WaitForEndOfFrame(_cancellationTokenSource.Token);
				_updateRequested = false;
				PerformActualUpdate();
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::System.OperationCanceledException)
				{
					return;
				}
				throw ex;
			}
		}

		private void PerformActualUpdate()
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreMakerData();
			if (musicScoreMakerData == null)
			{
				return;
			}
			bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.IsEditRestrictedEvent, bool>(IsEditRestrictedEventCache);
			_notesView?.SetNotesRaycastEnabled(!flag);
			UpdateInvalidPlacementIfNeeded(musicScoreMakerData);
			UpdateInvalidTimeSignaturePlacementIfNeeded(musicScoreMakerData);
			CalculateVisibleTicksRange(out var startTicks, out var endTicks);
			float currentMusicScoreScale = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetCurrentMusicScoreScale();
			global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.BeginFloatTicksScope(focusTicks: global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetFocusTicks(), startTicksL: startTicks, endTicksL: endTicks, scale: currentMusicScoreScale);
			try
			{
				PerformRefreshIfRequested(musicScoreMakerData);
				musicScoreMakerData.EnsureNoteListTicksOrderIfNeeded();
				bool flag2 = musicScoreMakerData.ConsumeDrawingOrderDirty();
				NotesPreview notesView = _notesView;
				float? num = null;
				notesView.UpdateView(musicScoreMakerData, startTicks, endTicks, currentMusicScoreScale);
				_musicScoreEventsView.UpdateView(musicScoreMakerData, startTicks, endTicks);
				_minimapView?.UpdateView();
				UpdateView(currentMusicScoreScale, startTicks, endTicks, musicScoreMakerData);
				UpdateInvalidPlacementMarkersIfNeeded(musicScoreMakerData, startTicks, endTicks);
				PublishInvalidPlacementCount(musicScoreMakerData);
				PublishSelectedObjectEditUIViewEvent(musicScoreMakerData, startTicks, endTicks);
				NotesPreview notesView2 = _notesView;
				if (flag2)
				{
					if (notesView2 is not null)
					{
						NotePreviewPool notePreviewPool = notesView2._notePreviewPool;
						if (notePreviewPool != null)
						{
							notePreviewPool.MarkSiblingIndicesDirty();
							notesView2.RefreshNoteDrawingOrder();
						}
						else
						{
							notesView2.RefreshNoteDrawingOrder();
						}
					}
				}
				else
				{
					notesView2?.RefreshNoteDrawingOrder();
				}
			}
			finally
			{
				global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.EndFloatTicksScope();
			}
		}

		private static void CalculateVisibleTicksRange(out long startTicks, out long endTicks)
		{
			long currentMusicScoreStartTicks = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetCurrentMusicScoreStartTicks();
			long showTicksRange = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetShowTicksRange();
			startTicks = currentMusicScoreStartTicks;
			endTicks = showTicksRange + currentMusicScoreStartTicks;
		}

		private static void UpdateInvalidPlacementIfNeeded(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScore)
		{
			if (global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.EnableInvalidPlacementCheck)
			{
				global::System.Collections.Generic.IEnumerable<long> recentlyEditedTicks = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetRecentlyEditedTicks();
				if (recentlyEditedTicks != null)
				{
					musicScore.RecalculateInvalidPlacementsForTicks(recentlyEditedTicks);
				}
			}
		}

		private static void UpdateInvalidTimeSignaturePlacementIfNeeded(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScore)
		{
			if (global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.EnableInvalidPlacementCheck)
			{
				musicScore.RecalculateInvalidTimeSignaturePlacements();
			}
		}

		private void PerformRefreshIfRequested(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScore)
		{
			if (_refreshRequested)
			{
				NotesPreview notesView = _notesView;
				_refreshRequested = false;
				notesView.Refresh();
				_musicScoreEventsView.Refresh();
				_cachedNoteInstanceRect = null;
				_cachedBalloonInstanceRect = null;
				if (global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.EnableInvalidPlacementCheck)
				{
					musicScore.RecalculateInvalidPlacementsForTicks(null);
				}
			}
		}

		private void UpdateInvalidPlacementMarkersIfNeeded(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScore, long startTicks, long endTicks)
		{
			if (!(_invalidPlacementMarkersView == null))
			{
				_invalidPlacementMarkersView.UpdateMarkers(musicScore, startTicks, endTicks);
			}
		}

		private void PublishSelectedObjectEditUIViewEvent(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScore, long startTicks, long endTicks)
		{
			int count = musicScore.SelectedNoteTargetIdSet.Count;
			int count2 = musicScore.SelectedEventTargetIdSet.Count;
			bool isShowExpand = GetIsShowExpand(musicScore);
			bool isShowChange = GetIsShowChange(musicScore, count != 0);
			bool isShowCopy = GetIsShowCopy(musicScore, count != 0, count2 != 0);
			bool isShowSelectAllConnectedNotes = GetIsShowSelectAllConnectedNotes(musicScore, count != 0, hasSelectedEvents: false);
			global::UnityEngine.Vector2? sizeDelta;
			global::UnityEngine.Vector2? anchoredPosition;
			if ((count2 | count) == 0)
			{
				sizeDelta = null;
				anchoredPosition = null;
			}
			else
			{
				CalculateSelectedObjectsBounds(musicScore, startTicks, endTicks, out var anchoredPosition2, out var sizeDelta2);
				anchoredPosition = anchoredPosition2;
				sizeDelta = sizeDelta2;
			}
			bool flag = count != 0 && musicScore.SelectedNoteTargetIdSet.Count > 1;
			global::Sekai.MusicScoreMaker.Ingame.Events.ShowSelectedObjectEditUIViewEvent showSelectedObjectEditUIViewEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.ShowSelectedObjectEditUIViewEvent();
			showSelectedObjectEditUIViewEvent.isMirror = flag;
			showSelectedObjectEditUIViewEvent.isInvert = flag;
			showSelectedObjectEditUIViewEvent.isChange = isShowChange;
			showSelectedObjectEditUIViewEvent.isCopy = isShowCopy;
			showSelectedObjectEditUIViewEvent.isLeftExpand = isShowExpand;
			showSelectedObjectEditUIViewEvent.isRightExpand = isShowExpand;
			showSelectedObjectEditUIViewEvent.isSelectAllConnectedNotes = isShowSelectAllConnectedNotes;
			showSelectedObjectEditUIViewEvent.isShow = (count2 | count) != 0;
			showSelectedObjectEditUIViewEvent.isDelete = (count2 | count) != 0;
			showSelectedObjectEditUIViewEvent.anchoredPosition = anchoredPosition;
			showSelectedObjectEditUIViewEvent.sizeDelta = sizeDelta;
			showSelectedObjectEditUIViewEvent.coordinateSpaceTransform = _notesView.RectTransform;
			showSelectedObjectEditUIViewEvent.selectedTargetOperation = musicScore.SelectedTargetOperation;
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(showSelectedObjectEditUIViewEvent);
		}

		private static bool GetIsShowExpand(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScore)
		{
			if (musicScore.SelectedNoteTargetIdSet.Count == 1)
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = musicScore.FindNote(musicScore.SelectedNoteTargetIdSet.FirstOrDefault());
				if (musicScoreNoteBase == null)
				{
					return false;
				}
				return !musicScoreNoteBase.isSkip;
			}
			return false;
		}

		private static bool GetIsShowChange(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScore, bool hasSelectedNotes)
		{
			if (!hasSelectedNotes)
			{
				return false;
			}
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();
			foreach (int item in musicScore.SelectedNoteTargetIdSet)
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = musicScore.FindNote(item);
				if (musicScoreNoteBase != null)
				{
					list.Add(musicScoreNoteBase);
				}
			}
			global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType groupType;
			if (list.Count != 0)
			{
				return global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsSameNoteGroup(list, musicScore.GetNoteIdCacheOrRebuild(), out groupType);
			}
			return false;
		}

		private static bool GetIsShowCopy(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScore, bool hasSelectedNotes, bool hasSelectedEvents)
		{
			if (hasSelectedNotes && !hasSelectedEvents)
			{
				return global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CanCopySelectedNotes(musicScore.SelectedNoteIdList, musicScore.GetNoteIdCacheOrRebuild());
			}
			return hasSelectedEvents;
		}

		private static bool GetIsShowSelectAllConnectedNotes(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScore, bool hasSelectedNotes, bool hasSelectedEvents)
		{
			if (hasSelectedNotes)
			{
				return global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.HasPartiallySelectedConnectedNotes(musicScore.SelectedNoteIdList, musicScore.GetNoteIdCacheOrRebuild());
			}
			return false;
		}

		private void CalculateSelectedObjectsBounds(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScore, long startTicks, long endTicks, out global::UnityEngine.Vector2? anchoredPosition, out global::UnityEngine.Vector2? sizeDelta)
		{
			anchoredPosition = null;
			sizeDelta = null;
			int count = musicScore.SelectedNoteTargetIdSet.Count;
			int count2 = musicScore.SelectedEventTargetIdSet.Count;
			if (count <= 0 && count2 < 1)
			{
				return;
			}
			global::UnityEngine.RectTransform rectTransform = _notesView.RectTransform;
			if (rectTransform == null)
			{
				return;
			}
			global::UnityEngine.Rect rect = rectTransform.rect;
			if (_cachedNoteInstanceRect == null)
			{
				_cachedNoteInstanceRect = _notesView.GetNoteInstanceRectTransform();
			}
			float num = ((_cachedNoteInstanceRect != null) ? (_cachedNoteInstanceRect.rect.height * 0.5f) : 15f);
			bool flag;
			float num2;
			float num3;
			float num4;
			float num5;
			if (count >= 1)
			{
				global::System.Collections.Generic.HashSet<int>.Enumerator enumerator = musicScore.SelectedNoteTargetIdSet.GetEnumerator();
				flag = false;
				num2 = float.MaxValue;
				num3 = float.MinValue;
				num4 = float.MaxValue;
				num5 = float.MinValue;
				try
				{
					while (enumerator.MoveNext())
					{
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = musicScore.FindNote(enumerator.Current);
						if (musicScoreNoteBase == null)
						{
							continue;
						}
						float laneEnd;
						float laneStart;
						long ticks;
						if (musicScoreNoteBase.isSkip)
						{
							global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCacheOrRebuild = musicScore.GetNoteIdCacheOrRebuild();
							global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase2 = musicScoreNoteBase.FindPrevNote(noteIdCacheOrRebuild, isSkip: true);
							global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase3 = musicScoreNoteBase.FindNextNote(noteIdCacheOrRebuild, isSkip: true);
							if (musicScoreNoteBase2 == null || musicScoreNoteBase3 == null)
							{
								continue;
							}
							(long, float, float) tuple = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcSkipNoteLane(musicScoreNoteBase, musicScoreNoteBase2, musicScoreNoteBase3, musicScore);
							long item = tuple.Item1;
							float num6 = (tuple.Item2 + tuple.Item3) * 0.5f;
							laneEnd = (tuple.Item2 + tuple.Item3) * 0.5f;
							laneStart = num6;
							ticks = item;
						}
						else
						{
							ticks = musicScoreNoteBase.ticks;
							int laneStart2 = musicScoreNoteBase.laneStart;
							int laneEnd2 = musicScoreNoteBase.laneEnd;
							global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcNoteOperation(musicScore, ref ticks, ref laneStart2, ref laneEnd2, musicScoreNoteBase);
							laneStart = laneStart2;
							laneEnd = laneEnd2;
						}
						float num7 = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcPreviewPositionYFromTicks(parentPosition: global::UnityEngine.Vector2.zero, startTicks: startTicks, endTicks: endTicks, parentSizeDelta: new global::UnityEngine.Vector2
						{
							x = rect.width,
							y = rect.height
						}, ticks: ticks);
						(float, float) tuple2 = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcPreviewCenterXAndWidth(parentPosition: global::UnityEngine.Vector2.zero, laneStart: laneStart, laneEnd: laneEnd, parentWidth: rect.width);
						float num8 = ((!(tuple2.Item1 - tuple2.Item2 * 0.5f < num2)) ? num2 : (tuple2.Item1 - tuple2.Item2 * 0.5f));
						float num9 = ((!(tuple2.Item1 + tuple2.Item2 * 0.5f > num3)) ? num3 : (tuple2.Item1 + tuple2.Item2 * 0.5f));
						float num10 = ((!(num7 - num < num4)) ? num4 : (num7 - num));
						num5 = ((!(num + num7 > num5)) ? num5 : (num + num7));
						num4 = num10;
						num3 = num9;
						num2 = num8;
						flag = true;
					}
				}
				finally
				{
					enumerator.Dispose();
				}
			}
			else
			{
				if (count2 <= 0)
				{
					return;
				}
				global::UnityEngine.RectTransform rectTransform2 = _musicScoreEventsView.RectTransform;
				if (!(rectTransform2 != null))
				{
					return;
				}
				global::UnityEngine.Rect rect2 = rectTransform2.rect;
				global::System.Collections.Generic.HashSet<int>.Enumerator enumerator = musicScore.SelectedEventTargetIdSet.GetEnumerator();
				flag = false;
				num2 = float.MaxValue;
				num3 = float.MinValue;
				num4 = float.MaxValue;
				num5 = float.MinValue;
				try
				{
					while (enumerator.MoveNext())
					{
						int current = enumerator.Current;
						global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> musicScoreEventDataList = musicScore.MusicScoreEventDataList;
						int num11 = 0;
						while (num11 < musicScoreEventDataList.Count)
						{
							if (musicScoreEventDataList[num11].id != current)
							{
								musicScoreEventDataList = musicScore.MusicScoreEventDataList;
								num11++;
								continue;
							}
							global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData = musicScore.MusicScoreEventDataList[num11];
							if (musicScoreEventData != null)
							{
								float num12 = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcPreviewPositionYFromTicks(ticks: global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcEventOperation(musicScore, musicScoreEventData.ticks, current), parentPosition: global::UnityEngine.Vector2.zero, startTicks: startTicks, endTicks: endTicks, parentSizeDelta: new global::UnityEngine.Vector2
								{
									x = rect2.width,
									y = rect2.height
								});
								float num13 = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcMusicScoreEventPreviewPositionX(musicScoreEventData, new global::UnityEngine.Vector2
								{
									x = rect2.width,
									y = rect2.height
								});
								global::UnityEngine.RectTransform rectTransform3 = _musicScoreEventsView.FindBalloonRectTransformFromId(musicScoreEventData.id);
								float num15;
								float num16;
								if (rectTransform3 != null)
								{
									global::UnityEngine.Rect rect3 = rectTransform3.rect;
									global::UnityEngine.Rect rect4 = rectTransform3.rect;
									float num14 = rect3.width * 0.5f;
									num15 = rect4.height * 0.5f;
									num16 = num14;
								}
								else
								{
									num16 = 20f;
									num15 = 10f;
								}
								float num17 = ((!(num13 - num16 < num2)) ? num2 : (num13 - num16));
								float num18 = ((!(num13 + num16 > num3)) ? num3 : (num13 + num16));
								float num19 = ((!(num12 - num15 < num4)) ? num4 : (num12 - num15));
								num5 = ((!(num12 + num15 > num5)) ? num5 : (num12 + num15));
								num4 = num19;
								num3 = num18;
								num2 = num17;
								flag = true;
							}
							break;
						}
					}
				}
				finally
				{
					enumerator.Dispose();
				}
			}
			if (flag)
			{
				global::UnityEngine.Vector2? vector = null;
				vector = new global::UnityEngine.Vector2
				{
					x = (num2 + num3) * 0.5f,
					y = (num4 + num5) * 0.5f
				};
				anchoredPosition = vector;
				global::UnityEngine.Vector2? vector2 = null;
				vector2 = new global::UnityEngine.Vector2
				{
					x = num3 - num2,
					y = num5 - num4
				};
				sizeDelta = vector2;
			}
		}

		public void UpdateView(float currentMusicScoreScale, long startTicks, long endTicks, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScore)
		{
			_barLineView.UpdateView(currentMusicScoreScale, startTicks, endTicks, musicScore.MusicScoreEventDataList);
			_laneLineView.UpdateView(1f, 0f);
		}

		private void RefreshMusicScoreEvent(global::Sekai.MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent obj)
		{
			_refreshRequested = true;
			UpdateMusicScoreEvent(null);
		}

		private void RefreshNoteDrawingOrderEvent(global::Sekai.MusicScoreMaker.Ingame.Events.RefreshNoteDrawingOrderEvent obj)
		{
			NotesPreview notesView = _notesView;
			if (notesView is not null)
			{
				notesView._notePreviewPool?.MarkSiblingIndicesDirty();
				notesView.RefreshNoteDrawingOrder();
			}
		}

		private void OnClick(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
			global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicScorePreviewClickEvent onMusicScorePreviewClickEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicScorePreviewClickEvent();
			onMusicScorePreviewClickEvent.EventData = eventData;
			instance.Publish(onMusicScorePreviewClickEvent);
		}

		private void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicScorePreviewPointerDownEvent());
		}

		private void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData, bool isLongPress, bool isDragging)
		{
			global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
			global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicScorePreviewPointerUpEvent onMusicScorePreviewPointerUpEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicScorePreviewPointerUpEvent();
			onMusicScorePreviewPointerUpEvent.EventData = eventData;
			onMusicScorePreviewPointerUpEvent.IsDragging = isDragging;
			onMusicScorePreviewPointerUpEvent.IsLongPress = isLongPress;
			instance.Publish(onMusicScorePreviewPointerUpEvent);
		}

		private void OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
			global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicScorePreviewDragEvent onMusicScorePreviewDragEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicScorePreviewDragEvent();
			onMusicScorePreviewDragEvent.EventData = eventData;
			instance.Publish(onMusicScorePreviewDragEvent);
		}

		private void OnPinch(float pinchDelta)
		{
			if (!SelectedObjectEditUIView.IsExpandInputDragging() && !IsDialogOrSubWindowActive())
			{
				global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
				if (pinchDelta > 0f)
				{
					instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.ZoomOutTimelineEvent());
				}
				else
				{
					instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.ZoomInTimelineEvent());
				}
			}
		}

		private bool IsDialogOrSubWindowActive()
		{
			bool flag;
			if (global::Sekai.ScreenManager.Instance != null && global::Sekai.ScreenManager.Instance.ExistsDialog())
			{
				flag = true;
			}
			else
			{
				SubWindowSlideAnimationController[] cachedSubWindows = _cachedSubWindows;
				if (cachedSubWindows != null)
				{
					int num = cachedSubWindows.Length;
					if (num == 0)
					{
						flag = false;
					}
					else
					{
						if (num < 1)
						{
							return false;
						}
						int num2 = 0;
						long num3 = 0L;
						while (true)
						{
							if ((uint)num2 >= (uint)num)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (!(cachedSubWindows[(nint)num3] == null))
							{
								flag = _cachedSubWindows[(nint)num3].gameObject.activeSelf;
								if (flag)
								{
									return flag;
								}
								cachedSubWindows = _cachedSubWindows;
								num = cachedSubWindows.Length;
								if (num2 + 1 >= num)
								{
									break;
								}
								num3 = (uint)(num2 + 1);
								num2++;
								continue;
							}
							_cachedSubWindows = null;
							flag = false;
							break;
						}
					}
				}
				else
				{
					flag = false;
				}
			}
			return flag;
		}

		private void PublishInvalidPlacementCount(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScore)
		{
			if (musicScore != null)
			{
				int invalidPlacementCount = musicScore.InvalidPlacements?.Count ?? 0;
				global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
				global::Sekai.MusicScoreMaker.Ingame.Events.ValidateViewEvent validateViewEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.ValidateViewEvent();
				validateViewEvent.InvalidPlacementCount = invalidPlacementCount;
				instance.Publish(validateViewEvent);
			}
		}

		private void UpdateSubWindowCache()
		{
			_cachedSubWindows = UnityEngine.Object.FindObjectsByType<SubWindowSlideAnimationController>(global::UnityEngine.FindObjectsInactive.Include, global::UnityEngine.FindObjectsSortMode.None);
		}

		private void InvalidateSubWindowCache()
		{
			_cachedSubWindows = null;
		}
	}
}
