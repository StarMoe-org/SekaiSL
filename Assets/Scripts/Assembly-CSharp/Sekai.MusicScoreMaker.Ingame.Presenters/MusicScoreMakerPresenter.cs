using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CP;
using CriWare;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using JetBrains.Annotations;
using ReSekai.Decompiler;
using Sekai.ApiData;
using Sekai.Core;
using Sekai.Extensions;
using Sekai.Live;
using Sekai.MusicScoreMaker.Common;
using Sekai.MusicScoreMaker.Ingame.Events;
using Sekai.MusicScoreMaker.Ingame.Models;
using Sekai.MusicScoreMaker.Ingame.Utilities;
using Sekai.MusicScoreMaker.Ingame.Views;
using Sekai.MusicScoreMaker.OutGame;


using Sekai.SUS;
using Sekai.Service;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai.MusicScoreMaker.Ingame.Presenters
{
	public class MusicScoreMakerPresenter
	{
		private struct ConnectedNoteTypeChangeInfo
		{
			public global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase Note;

			public global::Sekai.Live.NoteType BeforeType;

			public global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType BeforeBaseType;
		}

		private struct ConnectedNoteGuideConversionInfo
		{
			public global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase Note;

			public global::Sekai.Live.NoteCategory BeforeCategory;

			public global::Sekai.Live.NoteType BeforeType;

			public global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType BeforeBaseType;
		}

		private struct NoteDataSnapshot
		{
			public global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase Note;

			public global::Sekai.Live.NoteCategory Category;

			public global::Sekai.Live.NoteDirection Direction;

			public global::Sekai.Live.NoteType Type;

			public global::Sekai.Live.NoteLineType LineType;

			public bool IsSkip;

			public global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType BaseType;
		}

		private struct ChangeNoteDataInfo
		{
			public global::Sekai.Live.NoteCategory BeforeCategory;

			public global::Sekai.Live.NoteDirection BeforeDirection;

			public global::Sekai.Live.NoteType BeforeType;

			public global::Sekai.Live.NoteLineType BeforeLineType;

			public bool BeforeIsSkip;

			public global::Sekai.Live.NoteCategory AfterCategory;

			public global::Sekai.Live.NoteDirection AfterDirection;

			public global::Sekai.Live.NoteType AfterType;

			public global::Sekai.Live.NoteLineType AfterLineType;

			public bool AfterIsSkip;

			public global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase TargetNote;
		}

		private struct NoteTicksComparer : global::System.Collections.Generic.IComparer<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>
		{
			public int Compare(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase x, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase y)
			{
				if (x != null)
				{
					if (y != null)
					{
						long ticks = y.ticks;
						return x.ticks.CompareTo(ticks);
					}
					return 1;
				}
				return (y != null) ? (-1) : 0;
			}
		}

		private enum AreaSelectDragMode
		{
			Undecided,
			Scroll,
			AreaSelect
		}



		private global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel _model;

		private global::Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerView _view;

		private global::Sekai.MenuScreenType _fromScreenType;

		private readonly global::System.Action<global::System.Action, global::System.Action> _finishTransitionCallback;

		private bool _isFinishedFadeBGM;

		private global::System.Threading.CancellationTokenSource _musicReadyCts;

		private bool _isFirstMusicReady = true;

		private global::System.Threading.CancellationTokenSource _musicUpdateCts;

		private bool _isPlaybackStarting;

		private global::System.Collections.Generic.Dictionary<int, string> _tapSeDict;

		private global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteType, uint> _longPlaybackIds = new global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteType, uint>();

		private readonly global::System.Collections.Generic.List<global::Sekai.Live.NoteType> _workStopLongNoteTypes = new global::System.Collections.Generic.List<global::Sekai.Live.NoteType>(4);

		private const long DefaultLongNoteLengthTicks = 240L;

		private readonly global::System.Collections.Generic.List<long> _workTicksForLongNoteCategoryRecheck = new global::System.Collections.Generic.List<long>(64);

		private static readonly NoteTicksComparer _noteTicksComparer = default;

		private global::UnityEngine.EventSystems.PointerEventData _musicScorePreviewDragPointerEventData;

		private float _accumulatedScrollDeltaTicks;

		private float _scrollVelocityTicksPerSecond;

		private float _smoothedScrollVelocity;

		private const float SCROLL_VELOCITY_SMOOTHING = 0.4f;

		private bool _isApplyingInertiaScroll;

		private readonly global::Sekai.MusicScoreMaker.Ingame.Events.SetFocusTicksEvent _setFocusTicksEventForInertia = new global::Sekai.MusicScoreMaker.Ingame.Events.SetFocusTicksEvent();

		private readonly global::Sekai.MusicScoreMaker.Ingame.Events.UpdateTimelineSliderValueWithoutNotifyEvent _updateTimelineSliderEventForInertia = new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateTimelineSliderValueWithoutNotifyEvent();

		private const float SCROLL_INERTIA_DECAY_PER_SECOND = 0.04f;

		private const float SCROLL_INERTIA_MAX_VELOCITY = 200000f;

		private const float SCROLL_INERTIA_VELOCITY_EPSILON = 10f;

		private const float SCROLL_INERTIA_MIN_DELTA_TIME = 1E-06f;

		private const float AREA_SELECT_DRAG_DEAD_ZONE = 15f;

		private const float VERTICAL_DRAG_ANGLE_THRESHOLD = 30f;

		private AreaSelectDragMode _areaSelectDragMode;

		private bool _isTemporaryAreaSelectionActive;

		private static readonly global::Sekai.MusicScoreMaker.Ingame.Events.GetFocusTicksEvent _getFocusTicksEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.GetFocusTicksEvent();

		private global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> _pasteNoteListCache = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();

		private global::System.Collections.Generic.Dictionary<int, int> _pasteIdMappingCache = new global::System.Collections.Generic.Dictionary<int, int>();

		private global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> _pasteEventListCache = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>();

		private readonly global::System.Collections.Generic.HashSet<long> _pasteEditedTicksCache = new global::System.Collections.Generic.HashSet<long>();

		private global::System.Collections.Generic.List<int> _tempSelectedNoteIds = new global::System.Collections.Generic.List<int>();

		private long _prevDragDeltaTicks;

		private int _prevDragDeltaLane;

		private long _prevDragQuantizedTicks;

		private int _prevExpandLeftDeltaLane;

		private int _prevExpandRightDeltaLane;

		private long _dragStartFocusTicks;

		private readonly global::System.Collections.Generic.List<int> _cycleSelectionNoteIds = new global::System.Collections.Generic.List<int>();

		private int _cycleSelectionIndex;

		private readonly global::System.Collections.Generic.List<int> _overlappingNotesCache = new global::System.Collections.Generic.List<int>();

		private bool _maxFocusableTicksCacheValid;

		private int _maxFocusableTicksEventHashCache;

		private int _maxFocusableTicksMasterMusicSecCache;

		private float _maxFocusableTicksFillerSecCache;

		private long _maxFocusableTicksCache;

		private readonly global::System.Collections.Generic.List<long> _workInvalidTicks = new global::System.Collections.Generic.List<long>(64);

		private long _lastJumpedTicks = -1L;

		private int _sameTicksCount;

		private int _sameTicksSubIndex;

		public global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel Model => _model;

		private void SetupBackKeyEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.BackKeyPressedEvent>(OnBackKeyPressed);
			global::Sekai.ScreenManager.Instance.SetSceneExecuteBackKeyProcess(global::Sekai.SceneManager.Scene.MusicScoreMaker, OnExecuteBackKeyProcess);
			global::Sekai.ScreenManager.Instance.SetSceneEnableBackKeyProcess(global::Sekai.SceneManager.Scene.MusicScoreMaker, enable: true);
		}

		private void DisposeBackKeyEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.BackKeyPressedEvent>(OnBackKeyPressed);
			global::Sekai.ScreenManager.Instance.RemoveSceneBackKeyHandler(global::Sekai.SceneManager.Scene.MusicScoreMaker);
		}

		private void OnBackKeyPressed(global::Sekai.MusicScoreMaker.Ingame.Events.BackKeyPressedEvent e)
		{
			HandleBackKey();
		}

		private void OnExecuteBackKeyProcess()
		{
			HandleBackKey();
		}

		private void HandleBackKey()
		{
			if (!_view.TryExecuteBackKeyProcessOnOpenedSubWindow())
			{
				if (_model.HasUnsavedChanges())
				{
					OpenSaveConfirmationDialog();
				}
				else
				{
					ExitToOutGame();
				}
			}
		}

		private void OpenSaveConfirmationDialog()
		{
			global::Sekai.CommonMultiButtonDialog dialog = null;
			global::Sekai.ScreenManager instance = global::Sekai.ScreenManager.Instance;
			global::System.Collections.Generic.Dictionary<string, global::System.Action> dictionary = new global::System.Collections.Generic.Dictionary<string, global::System.Action>();
			dictionary.Add("WORD_CANCEL", () =>
			{
				OnCancelDialog(dialog);
			});
			dictionary.Add("WORD_SAVE_RETURN", () =>
			{
				OnSaveAndExit(dialog);
			});
			dictionary.Add("WORD_NOT_SAVE_RETURN", () =>
			{
				OnDiscardAndExit(dialog);
			});
			dialog = instance.ShowMultiButtonDialog<global::Sekai.MusicScoreMaker.Ingame.MusicScoreMakerSaveConfirmationDialog>(global::Sekai.DialogType.MusicScoreMakerSaveConfirmationDialog, dictionary, global::Sekai.DisplayLayerType.Layer_Overlay);
		}

		private void OnCancelDialog(global::Sekai.CommonMultiButtonDialog dialog)
		{
			dialog.Close();
		}

		private void OnSaveAndExit(global::Sekai.CommonMultiButtonDialog dialog)
		{
			dialog.Close();
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.QuickSaveMusicScoreEvent(isExitOnSave: true));
		}

		private void OnDiscardAndExit(global::Sekai.CommonMultiButtonDialog dialog)
		{
			dialog.Close();
			ExitToOutGame();
		}

		private void ExitToOutGame()
		{
			Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.RequestTransitionToOutGame();
		}

		private MusicScoreMakerPresenter(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model, global::Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerView view, global::System.Action<global::System.Action, global::System.Action> finishTransitionCallback)
		{
			_model = model;
			_view = view;
			_finishTransitionCallback = finishTransitionCallback;
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter> Create(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model, global::Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerView MusicScoreMakerView, global::System.Threading.CancellationToken token, global::System.Action<global::System.Action, global::System.Action> finishTransitionCallback)
		{
			return new MusicScoreMakerPresenter(model, MusicScoreMakerView, finishTransitionCallback);
		}

		public void RestoreQuantizeDivision(int division)
		{
			if (division >= 1)
			{
				_model.SetQuantizeDivision(division);
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask Setup(global::Sekai.MenuScreenType fromScreenType, global::System.Threading.CancellationToken token)
		{
			_fromScreenType = fromScreenType;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.HasSavedUndoRedoStack())
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.RestoreUndoRedoStack();
			}
			SetupEventDispatcher();
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.ResetAutoSaveTimer();
			global::System.Action<global::System.Action, global::System.Action> finishTransitionCallback = _finishTransitionCallback;
			_isFinishedFadeBGM = true;
			if (finishTransitionCallback != null)
			{
				_isFinishedFadeBGM = false;
				finishTransitionCallback(null, () =>
				{
					_isFinishedFadeBGM = true;
				});
			}
			global::Cysharp.Threading.Tasks.UniTask[] array = new global::Cysharp.Threading.Tasks.UniTask[2]
			{
				WaitMusicReady(token),
				default
			};
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			array[1] = _view.Setup(token, model.MusicId);
			await global::Cysharp.Threading.Tasks.UniTask.WhenAll(array);
			_view.SetUpdatePresenterAction(Update);
			global::CP.StatsView.SetPosition(new global::UnityEngine.Vector2
			{
				x = 0.5f,
				y = 1f
			}, new global::UnityEngine.Vector2
			{
				x = 0.5f,
				y = 1f
			}, new global::UnityEngine.Vector2
			{
				y = -100f
			});
			global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerRuleSlideTutorialUtility.TryShowTutorialSlideIfFirstTime("enter");
		}

		private async global::Cysharp.Threading.Tasks.UniTask WaitMusicReady(global::System.Threading.CancellationToken token)
		{
			if (await global::Cysharp.Threading.Tasks.UniTask.WhenAny(global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => _isFinishedFadeBGM, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token), global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(2.0), ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token)) == 1)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "BGMフェードアウト完了待ちがタイムアウトしました");
				_isFinishedFadeBGM = true;
			}
			await MusicReady(_model.MusicId, _model.VocalId);
		}

		private async global::Cysharp.Threading.Tasks.UniTask UpdateBackground2DJacketAsync(int musicId, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			if (musicId >= 1)
			{
				await _view.UpdateBackground2DJacketAsync(musicId, ct);
			}
		}

		public void ExecuteAutoSaveMusicScore()
		{
			try
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
				if (model != null)
				{
					if (model.HasChangesFromLastAutoSave())
					{
						global::Sekai.MusicScoreMaker.Ingame.Events.AutoSaveMusicScoreEvent autoSaveMusicScoreEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.AutoSaveMusicScoreEvent();
						AutoSaveMusicScore(null);
					}
				}
				else
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "モデルクラスが破棄されているため譜面情報の保存が行えません");
				}
			}
			catch (global::System.Exception arg)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"自動保存に失敗しました: {arg}");
			}
		}

		public void Dispose()
		{
			global::CP.StatsView.ResetPosition();
			_model.Dispose();
			_view.Dispose();
			DisposeEventDispatcher();
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.ClearSavedUndoRedoStackIfNotTestPlay();
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Dispose();
		}

		private void SetupEventDispatcher()
		{
			SetupEventDataEventDispatcher();
			SetupNoteEventDispatcher();
			SetupOperationEventDispatcher();
			SetupPlaybackEventDispatcher();
			SetupPreviewEventDispatcher();
			SetupTimelineEventDispatcher();
			SetupToolEventDispatcher();
			SetupBackKeyEventDispatcher();
		}

		private void DisposeEventDispatcher()
		{
			DisposeEventDataEventDispatcher();
			DisposeNoteEventDispatcher();
			DisposeOperationEventDispatcher();
			DisposePlaybackEventDispatcher();
			DisposePreviewEventDispatcher();
			DisposeTimelineEventDispatcher();
			DisposeToolEventDispatcher();
			DisposeBackKeyEventDispatcher();
		}

		private void Update()
		{
			UpdateInputStartTicks();
			UpdateScrollInertia();
		}

		private void SetupEventDataEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.ShowAddMusicScoreEventDataDialogEvent>(ShowAddMusicScoreEventDataDialog);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.RemoveMusicScoreEventDataEvent>(RemoveMusicScoreEventData);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.OnClickMusicScoreEventDataEvent>(OnClickMusicScoreEventData);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.OnEventPreviewDragEvent>(OnEventPreviewDrag);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.OnEventPreviewPointerUpEvent>(OnEventPreviewPointerUp);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.EnterBPMEventSettingModeEvent>(EnterBPMEventSettingMode);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.EnterHighSpeedEventSettingModeEvent>(EnterHighSpeedEventSettingMode);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.EnterTimeSignatureEventSettingModeEvent>(EnterTimeSignatureEventSettingMode);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.OnClickEventSettingTicksEvent>(OnClickEventSettingTicks);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.GetIsEventSettingModeEvent, bool>(GetIsEventSettingMode);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedEventSettingModeTypeEvent, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType?>(GetSelectedEventSettingModeType);
		}

		private void DisposeEventDataEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.ShowAddMusicScoreEventDataDialogEvent>(ShowAddMusicScoreEventDataDialog);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.RemoveMusicScoreEventDataEvent>(RemoveMusicScoreEventData);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.OnClickMusicScoreEventDataEvent>(OnClickMusicScoreEventData);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.OnEventPreviewDragEvent>(OnEventPreviewDrag);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.OnEventPreviewPointerUpEvent>(OnEventPreviewPointerUp);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.EnterBPMEventSettingModeEvent>(EnterBPMEventSettingMode);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.EnterHighSpeedEventSettingModeEvent>(EnterHighSpeedEventSettingMode);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.EnterTimeSignatureEventSettingModeEvent>(EnterTimeSignatureEventSettingMode);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.OnClickEventSettingTicksEvent>(OnClickEventSettingTicks);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.GetIsEventSettingModeEvent, bool>(GetIsEventSettingMode);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedEventSettingModeTypeEvent, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType?>(GetSelectedEventSettingModeType);
		}

		private void ShowAddMusicScoreEventDataDialog(global::Sekai.MusicScoreMaker.Ingame.Events.ShowAddMusicScoreEventDataDialogEvent obj)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> musicScoreEventDataList = _model.MusicScoreMakerData.MusicScoreEventDataList;
			if (musicScoreEventDataList != null)
			{
				global::Sekai.MusicScoreMaker.Ingame.Events.ShowAddMusicScoreEventDataDialogEvent showAddMusicScoreEventDataDialogEvent = obj;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData = FindExistingEventAtTicks(musicScoreEventDataList, showAddMusicScoreEventDataDialogEvent.Ticks, showAddMusicScoreEventDataDialogEvent.EventType);
				global::Sekai.AddMusicScoreEventDataDialog dialog = null;
				int? existingEventId = null;
				global::System.Action onClickDelete;
				int num2;
				if (musicScoreEventData != null)
				{
					int id = musicScoreEventData.id;
					int? num = null;
					existingEventId = id;
					onClickDelete = () =>
					{
						RemoveMusicScoreEventData(existingEventId.Value);
					};
					num2 = (((int?)existingEventId).HasValue ? ((int?)existingEventId).GetValueOrDefault() : _model.MusicScoreMakerData.GetNewId());
				}
				else
				{
					onClickDelete = null;
					num2 = _model.MusicScoreMakerData.GetNewId();
				}
				int eventId = num2;
				dialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.AddMusicScoreEventDataDialog>(global::Sekai.DialogType.AddMusicScoreEventDataDialog, null, "WORD_DECIDE", "WORD_CANCEL", () =>
				{
					MusicScoreMakerPresenter musicScoreMakerPresenter = this;
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = musicScoreMakerPresenter._model;
					global::Sekai.MusicScoreMaker.Ingame.Events.ShowAddMusicScoreEventDataDialogEvent showAddMusicScoreEventDataDialogEvent3 = obj;
					musicScoreMakerPresenter.AddMusicScoreEventData(dialog, model.MusicScoreMakerData, eventId, showAddMusicScoreEventDataDialogEvent3.EventType, showAddMusicScoreEventDataDialogEvent3.Ticks, ((int?)existingEventId).HasValue);
				}, null);
				global::Sekai.MusicScoreMaker.Ingame.Events.ShowAddMusicScoreEventDataDialogEvent showAddMusicScoreEventDataDialogEvent2 = obj;
				decimal? initialBpm;
				float? initialHighSpeed;
				(int, int)? tuple;
				switch (showAddMusicScoreEventDataDialogEvent2.EventType)
				{
				case global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.BPM:
					if (musicScoreEventData != null)
					{
						initialBpm = GetBpmFromChangeValue(musicScoreEventData.changeValue);
					}
					else
					{
						decimal value2 = (decimal)Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetBpmAtTicks(showAddMusicScoreEventDataDialogEvent2.Ticks, musicScoreEventDataList);
						initialBpm = null;
						initialBpm = value2;
					}
					tuple = null;
					initialHighSpeed = null;
					showAddMusicScoreEventDataDialogEvent2 = obj;
					break;
				default:
					initialBpm = null;
					tuple = null;
					initialHighSpeed = null;
					break;
				case global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.HighSpeed:
					if (musicScoreEventData != null)
					{
						initialHighSpeed = GetHighSpeedFromChangeValue(musicScoreEventData.changeValue);
						initialBpm = null;
						tuple = null;
						showAddMusicScoreEventDataDialogEvent2 = obj;
					}
					else
					{
						float highSpeedAtTicks = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetHighSpeedAtTicks(showAddMusicScoreEventDataDialogEvent2.Ticks, musicScoreEventDataList);
						initialHighSpeed = null;
						initialHighSpeed = highSpeedAtTicks;
						initialBpm = null;
						tuple = null;
						showAddMusicScoreEventDataDialogEvent2 = obj;
					}
					break;
				case global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature:
				{
					(int, int) value = ((musicScoreEventData == null) ? Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTimeSignatureAtTicks(showAddMusicScoreEventDataDialogEvent2.Ticks, musicScoreEventDataList) : Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTimeSignatureFromChangeValue(musicScoreEventData.changeValue));
					tuple = null;
					tuple = value;
					initialBpm = null;
					initialHighSpeed = null;
					showAddMusicScoreEventDataDialogEvent2 = obj;
					break;
				}
				}
				dialog.Setup(showAddMusicScoreEventDataDialogEvent2.EventType, initialBpm, initialHighSpeed, tuple);
				if (musicScoreEventData != null)
				{
					if (obj.Ticks == 0L)
					{
						dialog.HideDeleteButton();
					}
					else
					{
						dialog.ShowDeleteButton(onClickDelete);
					}
				}
				else
				{
					dialog.HideDeleteButton();
				}
			}
			else
			{
				global::CP.LogUtility.LogError("音楽スコアが見つかりませんでした。");
			}
		}

		private static global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData FindExistingEventAtTicks(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> list, long ticks, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType eventType)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData;
			if (list != null)
			{
				if (list.Count < 1)
				{
					musicScoreEventData = null;
				}
				else
				{
					int num = 0;
					while (true)
					{
						musicScoreEventData = list[num];
						if (musicScoreEventData != null && musicScoreEventData.ticks == ticks && musicScoreEventData.eventType == eventType)
						{
							break;
						}
						if (num + 1 < list.Count)
						{
							num++;
							continue;
						}
						musicScoreEventData = null;
						break;
					}
				}
			}
			else
			{
				musicScoreEventData = null;
			}
			return musicScoreEventData;
		}

		private static global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData FindEventById(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> list, int id)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData;
			if (list != null)
			{
				if (list.Count < 1)
				{
					musicScoreEventData = null;
				}
				else
				{
					int num = 0;
					while (true)
					{
						musicScoreEventData = list[num];
						if (musicScoreEventData != null && musicScoreEventData.id == id)
						{
							break;
						}
						if (num + 1 < list.Count)
						{
							num++;
							continue;
						}
						musicScoreEventData = null;
						break;
					}
				}
			}
			else
			{
				musicScoreEventData = null;
			}
			return musicScoreEventData;
		}

		private long SnapTicksForTimeSignatureEvent(long ticks, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData data, int eventId, bool isUpdate)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> musicScoreEventDataList = data.MusicScoreEventDataList;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData;
			if (isUpdate)
			{
				musicScoreEventData = FindEventById(musicScoreEventDataList, eventId);
				if (musicScoreEventData == null)
				{
					musicScoreEventData = null;
				}
				else
				{
					bool flag = data.RemoveEvent(musicScoreEventData);
				}
			}
			else
			{
				musicScoreEventData = null;
			}
			long result = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.SnapToBarStartOrTimeSignature(ticks, musicScoreEventDataList);
			if (musicScoreEventData != null)
			{
				data.AddEvent(musicScoreEventData);
			}
			return result;
		}

		private bool TryApplyBpmChangeWithNotesBeyondRangeConfirmation(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData data, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData oldEventData, bool isUpdate, long ticks)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = data;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData2 = musicScoreEventData;
			bool flag = CollectBeyondRangeData(newMaxTicks: ComputeMaxTicksForEventList(BuildSimulatedEventList(musicScoreMakerData.MusicScoreEventDataList, musicScoreEventData2.id, musicScoreEventData2)), excludeEventId: musicScoreEventData.id, data: data, removeNoteList: out var removeNoteList, removeTicks: out var removeTicks, removeEventList: out var removeEventList);
			if (flag)
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> removeNoteListCopy = CopyList(removeNoteList);
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> list = removeEventList;
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> removeEventListCopy = ((list.Count < 1) ? null : CopyList(list));
				CaptureSelectionState(out var selectedNoteIdListCopy, out var selectedEventIdListCopy, out var selectedTemporaryEventIdListCopy);
				global::Sekai.Common2ButtonDialog common2ButtonDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.Common2ButtonDialog>(global::Sekai.DialogType.Common2ButtonDialog, "MSG_BPM_CHANGE_NOTES_OUTSIDE_AUDIO_REMOVE_CONFIRM", "WORD_DECIDE", "WORD_CANCEL", () =>
				{
					global::System.Action redoAction = () =>
					{
						ExecuteBpmChangeWithNotesRemoval(musicScoreEventData, data, removeNoteList, removeEventList, removeTicks);
					};
					global::System.Action undoAction = () =>
					{
						MusicScoreMakerPresenter musicScoreMakerPresenter = this;
						if (musicScoreMakerPresenter == null)
						{
							throw new global::System.NullReferenceException();
						}
						musicScoreMakerPresenter.UndoBpmChangeWithNotesRemoval(musicScoreEventData, data, oldEventData, isUpdate, removeNoteListCopy, removeEventListCopy, selectedNoteIdListCopy, selectedEventIdListCopy, selectedTemporaryEventIdListCopy, removeTicks);
					};
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PushUndoableActionAndDoAction(undoAction, redoAction);
				}, null);
			}
			return flag;
		}

		private void ExecuteBpmChangeWithNotesRemoval(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData data, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> removeNoteList, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> removeEventList, global::System.Collections.Generic.HashSet<long> removeTicks)
		{
			if (removeNoteList == null)
			{
				throw new global::System.NullReferenceException();
			}
			RemoveNotesAndEventsForBpmOperation(data, removeNoteList, removeEventList, removeTicks);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent());
			data.RemoveEventsWhere((global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData e) =>
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData2 = musicScoreEventData;
				return e.id == musicScoreEventData2.id;
			});
			data.AddEvent(musicScoreEventData);
			PublishEditedTicksAndRecheck(musicScoreEventData.ticks);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
		}

		private void UndoBpmChangeWithNotesRemoval(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData data, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData oldEventData, bool isUpdate, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> removeNoteListCopy, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> removeEventListCopy, global::System.Collections.Generic.List<int> selectedNoteIdListCopy, global::System.Collections.Generic.List<int> selectedEventIdListCopy, global::System.Collections.Generic.List<int> selectedTemporaryEventIdListCopy, global::System.Collections.Generic.HashSet<long> removeTicks)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.InvalidateMaxFocusableTicksCacheEvent());
			data.RemoveEventsWhere((global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData e) =>
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData2 = musicScoreEventData;
				return e.id == musicScoreEventData2.id;
			});
			if (oldEventData != null && isUpdate)
			{
				data.AddEvent(oldEventData);
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent());
			RestoreNotesAndEventsForBpmOperation(data, removeNoteListCopy, removeEventListCopy, selectedNoteIdListCopy, selectedEventIdListCopy, selectedTemporaryEventIdListCopy, removeTicks);
			PublishEditedTicksAndRecheck(musicScoreEventData.ticks);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent());
		}

		private bool TryRemoveBpmEventWithNotesBeyondRangeConfirmation(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData data)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = data;
			bool flag = CollectBeyondRangeData(newMaxTicks: ComputeMaxTicksForEventList(BuildSimulatedEventList(musicScoreMakerData.MusicScoreEventDataList, musicScoreEventData.id, null)), excludeEventId: musicScoreEventData.id, data: data, removeNoteList: out var removeNoteList, removeTicks: out var removeTicks, removeEventList: out var removeEventList);
			if (flag)
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> removeNoteListCopy = CopyList(removeNoteList);
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> list = removeEventList;
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> removeEventListCopy = ((list.Count < 1) ? null : CopyList(list));
				CaptureSelectionState(out var selectedNoteIdListCopy, out var selectedEventIdListCopy, out var selectedTemporaryEventIdListCopy);
				global::Sekai.Common2ButtonDialog common2ButtonDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.Common2ButtonDialog>(global::Sekai.DialogType.Common2ButtonDialog, "MSG_BPM_CHANGE_NOTES_OUTSIDE_AUDIO_REMOVE_CONFIRM", "WORD_DECIDE", "WORD_CANCEL", () =>
				{
					global::System.Action redoAction = () =>
					{
						ExecuteBpmRemovalWithNotesRemoval(musicScoreEventData, data, removeNoteList, removeEventList, removeTicks);
					};
					global::System.Action undoAction = () =>
					{
						UndoBpmRemovalWithNotesRemoval(musicScoreEventData, data, removeNoteListCopy, removeEventListCopy, selectedNoteIdListCopy, selectedEventIdListCopy, selectedTemporaryEventIdListCopy, removeTicks);
					};
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PushUndoableActionAndDoAction(undoAction, redoAction);
				}, null);
			}
			return flag;
		}

		private void ExecuteBpmRemovalWithNotesRemoval(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData data, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> removeNoteList, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> removeEventList, global::System.Collections.Generic.HashSet<long> removeTicks)
		{
			if (removeNoteList == null)
			{
				throw new global::System.NullReferenceException();
			}
			RemoveNotesAndEventsForBpmOperation(data, removeNoteList, removeEventList, removeTicks);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent());
			bool flag = data.RemoveEvent(musicScoreEventData);
			PublishEditedTicksAndRecheck(musicScoreEventData.ticks);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
		}

		private void UndoBpmRemovalWithNotesRemoval(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData data, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> removeNoteListCopy, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> removeEventListCopy, global::System.Collections.Generic.List<int> selectedNoteIdListCopy, global::System.Collections.Generic.List<int> selectedEventIdListCopy, global::System.Collections.Generic.List<int> selectedTemporaryEventIdListCopy, global::System.Collections.Generic.HashSet<long> removeTicks)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.InvalidateMaxFocusableTicksCacheEvent());
			data.AddEvent(musicScoreEventData);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent());
			RestoreNotesAndEventsForBpmOperation(data, removeNoteListCopy, removeEventListCopy, selectedNoteIdListCopy, selectedEventIdListCopy, selectedTemporaryEventIdListCopy, removeTicks);
			PublishEditedTicksAndRecheck(musicScoreEventData.ticks);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent());
		}

		private global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> BuildSimulatedEventList(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> sourceList, int excludeId, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData addEvent)
		{
			int count = sourceList.Count;
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> list = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>((addEvent != null) ? (count + 1) : count);
			if (sourceList.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					if (sourceList[num].id != excludeId)
					{
						list.Add(sourceList[num]);
					}
					if (num + 1 >= sourceList.Count)
					{
						break;
					}
					num++;
				}
			}
			if (addEvent != null)
			{
				list.Add(addEvent);
			}
			return list;
		}

		private bool CollectBeyondRangeData(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData data, int excludeEventId, long newMaxTicks, out global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> removeNoteList, out global::System.Collections.Generic.HashSet<long> removeTicks, out global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> removeEventList)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteList = data.NoteList;
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();
			if (noteList != null && noteList.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = noteList[num];
					if (musicScoreNoteBase != null && musicScoreNoteBase.ticks > newMaxTicks)
					{
						list.Add(musicScoreNoteBase);
					}
					if (num + 1 >= noteList.Count)
					{
						break;
					}
					num++;
				}
			}
			removeNoteList = BuildRemoveNoteListFromSelectedNotes(list);
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list2 = removeNoteList;
			if (list2 != null)
			{
				if (list2.Count == 0)
				{
					removeTicks = null;
					removeEventList = null;
					return false;
				}
				removeTicks = new global::System.Collections.Generic.HashSet<long>();
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list3 = removeNoteList;
				int num2 = 0;
				long num3 = long.MaxValue;
				long num4 = long.MinValue;
				while (num2 < list3.Count)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase2 = list3[num2];
					global::System.Collections.Generic.HashSet<long> hashSet = removeTicks;
					long ticks = musicScoreNoteBase2.ticks;
					bool flag = hashSet.Add(ticks);
					list3 = removeNoteList;
					if (list3 == null)
					{
						throw new global::System.NullReferenceException();
					}
					int num5 = num2 + 1;
					long num6 = ((ticks >= num3) ? num3 : ticks);
					num4 = ((ticks <= num4) ? num4 : ticks);
					num3 = num6;
					num2 = num5;
				}
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> musicScoreEventDataList = data.MusicScoreEventDataList;
				removeEventList = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>();
				if (num3 <= num4)
				{
					if (musicScoreEventDataList.Count < 1)
					{
						return true;
					}
					int num7 = 0;
					while (true)
					{
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData = musicScoreEventDataList[num7];
						if (musicScoreEventData != null && musicScoreEventData.id != excludeEventId)
						{
							long ticks2 = musicScoreEventData.ticks;
							if (ticks2 >= num3 && ticks2 <= num4)
							{
								removeEventList.Add(musicScoreEventData);
							}
						}
						if (num7 + 1 >= musicScoreEventDataList.Count)
						{
							break;
						}
						num7++;
					}
					return true;
				}
				return true;
			}
			removeTicks = null;
			removeEventList = null;
			return false;
		}

		private void CaptureSelectionState(out global::System.Collections.Generic.List<int> selectedNoteIdListCopy, out global::System.Collections.Generic.List<int> selectedEventIdListCopy, out global::System.Collections.Generic.List<int> selectedTemporaryEventIdListCopy)
		{
			selectedNoteIdListCopy = new global::System.Collections.Generic.List<int>(_model.MusicScoreMakerData.SelectedNoteIdList);
			selectedEventIdListCopy = new global::System.Collections.Generic.List<int>(_model.MusicScoreMakerData.SelectedEventIdList);
			selectedTemporaryEventIdListCopy = new global::System.Collections.Generic.List<int>(_model.MusicScoreMakerData.SelectedTemporaryEventIdList);
		}

		private void RemoveNotesAndEventsForBpmOperation(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData data, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> removeNoteList, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> removeEventList, global::System.Collections.Generic.HashSet<long> removeTicks)
		{
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>(removeNoteList.Count);
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			bool flag = removeNoteList.Count > 0;
			int num = 0;
			bool flag2 = flag;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData;
			while (true)
			{
				musicScoreMakerData = model.MusicScoreMakerData;
				if (!flag2)
				{
					break;
				}
				if (musicScoreMakerData.SelectedNoteIdList.Contains(removeNoteList[num].id))
				{
					list.Add(removeNoteList[num].id);
				}
				int count = removeNoteList.Count;
				model = _model;
				bool flag3 = num + 1 < count;
				num++;
				flag2 = flag3;
			}
			musicScoreMakerData.RemoveSelectedNoteRange(list);
			RemoveNoteList(removeNoteList);
			int count2 = removeEventList.Count;
			if (count2 >= 1)
			{
				global::System.Collections.Generic.List<int> list2 = new global::System.Collections.Generic.List<int>(count2);
				if (removeEventList.Count >= 1)
				{
					int num2 = 0;
					while (true)
					{
						list2.Add(removeEventList[num2].id);
						if (num2 + 1 >= removeEventList.Count)
						{
							break;
						}
						num2++;
					}
				}
				_model.MusicScoreMakerData.RemoveSelectedEventRange(list2);
				_model.MusicScoreMakerData.RemoveSelectedTemporaryEventRange(list2);
				data.RemoveEventRange(removeEventList);
			}
			if (global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.EnableInvalidPlacementCheck)
			{
				Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTicks(removeTicks);
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.InvalidateMaxFocusableTicksCacheEvent());
		}

		private void RestoreNotesAndEventsForBpmOperation(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData data, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> removeNoteListCopy, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> removeEventListCopy, global::System.Collections.Generic.List<int> selectedNoteIdListCopy, global::System.Collections.Generic.List<int> selectedEventIdListCopy, global::System.Collections.Generic.List<int> selectedTemporaryEventIdListCopy, global::System.Collections.Generic.HashSet<long> removeTicks)
		{
			_model.MusicScoreMakerData.ClearSelectedNotes();
			_model.MusicScoreMakerData.AddSelectedNoteRange(selectedNoteIdListCopy);
			RestoreRemovedNoteList(removeNoteListCopy);
			if (removeEventListCopy != null && removeEventListCopy.Count >= 1)
			{
				data.AddEventRange(removeEventListCopy);
				_model.MusicScoreMakerData.ClearSelectedEvents();
				_model.MusicScoreMakerData.AddSelectedEventRange(selectedEventIdListCopy);
				_model.MusicScoreMakerData.ClearSelectedTemporaryEvents();
				_model.MusicScoreMakerData.AddSelectedTemporaryEventRange(selectedTemporaryEventIdListCopy);
			}
			if (global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.EnableInvalidPlacementCheck)
			{
				Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTicks(removeTicks);
			}
		}

		private void PublishEditedTicksAndRecheck(long ticks)
		{
			global::System.Collections.Generic.List<long> list = new global::System.Collections.Generic.List<long>();
			list.Add(ticks);
			Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTicks(list);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent());
		}

		private void LogBpmOperation(string operation, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData eventData, int removeCount = -1)
		{
		}

		private global::System.Collections.Generic.List<T> CopyList<T>(global::System.Collections.Generic.List<T> source)
		{
			global::System.Collections.Generic.List<T> list = new global::System.Collections.Generic.List<T>(source.Count);
			if (source.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					list.Add(source[num]);
					if (num + 1 >= source.Count)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return list;
		}

		private void AddMusicScoreEventData(global::Sekai.AddMusicScoreEventDataDialog dialog, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData data, int id, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType eventType, long ticks, bool isUpdate)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = data;
			bool isUpdate2 = isUpdate;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType musicScoreEventType = eventType;
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> musicScoreEventDataList = musicScoreMakerData.MusicScoreEventDataList;
			long num = ((musicScoreEventType == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature) ? SnapTicksForTimeSignatureEvent(ticks, musicScoreMakerData, id, isUpdate) : ticks);
			long num2 = num & ~((long)((ulong)num >> 63 << 63) >> 63);
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData = new global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData();
			musicScoreEventData.id = id;
			musicScoreEventData.eventType = eventType;
			long maxFocusableTicks = GetMaxFocusableTicks();
			musicScoreEventData.ticks = ((num2 <= maxFocusableTicks) ? num2 : maxFocusableTicks);
			musicScoreEventData.changeValue = GetEventChangeValue(eventType, dialog);
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData2 = musicScoreEventData;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData oldEventData = null;
			if (isUpdate2)
			{
				oldEventData = FindEventById(musicScoreEventDataList, id);
			}
			if (eventType == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.BPM && TryApplyBpmChangeWithNotesBeyondRangeConfirmation(musicScoreEventData2, data, oldEventData, isUpdate2, 0L))
			{
				return;
			}
			global::System.Predicate<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> predicate2 = default;
			global::System.Action redoAction = () =>
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType musicScoreEventType2 = eventType;
				if (musicScoreEventType2 == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature || musicScoreEventType2 == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.BPM)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.InvalidateMaxFocusableTicksCacheEvent());
				}
				global::System.Predicate<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> predicate = predicate2;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData2 = data;
				if (predicate == null)
				{
					predicate = (predicate2 = (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData e) =>
					{
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData6 = musicScoreEventData2;
						return e.id == musicScoreEventData6.id;
					});
				}
				musicScoreMakerData2.RemoveEventsWhere(predicate);
				data.AddEvent(musicScoreEventData2);
				global::System.Collections.Generic.List<long> list = new global::System.Collections.Generic.List<long>();
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData3 = musicScoreEventData2;
				if (list == null)
				{
					throw new global::System.NullReferenceException();
				}
				list.Add(musicScoreEventData3.ticks);
				if (isUpdate2)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData4 = oldEventData;
					if (musicScoreEventData4 != null)
					{
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData5 = musicScoreEventData2;
						long ticks2 = musicScoreEventData4.ticks;
						if (ticks2 != musicScoreEventData5.ticks)
						{
							list.Add(ticks2);
						}
					}
				}
				Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTicks(list);
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent());
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
			};
			global::System.Action undoAction = () =>
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType musicScoreEventType2 = eventType;
				if (musicScoreEventType2 == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature || musicScoreEventType2 == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.BPM)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.InvalidateMaxFocusableTicksCacheEvent());
				}
				global::System.Predicate<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> predicate = predicate2;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData2 = data;
				if (predicate == null)
				{
					predicate = (predicate2 = (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData e) =>
					{
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData7 = musicScoreEventData2;
						return e.id == musicScoreEventData7.id;
					});
				}
				musicScoreMakerData2.RemoveEventsWhere(predicate);
				if (isUpdate2)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData3 = oldEventData;
					if (musicScoreEventData3 != null)
					{
						data.AddEvent(musicScoreEventData3);
					}
				}
				global::System.Collections.Generic.List<long> list = new global::System.Collections.Generic.List<long>();
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData4 = musicScoreEventData2;
				if (list == null)
				{
					throw new global::System.NullReferenceException();
				}
				list.Add(musicScoreEventData4.ticks);
				if (isUpdate2)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData5 = oldEventData;
					if (musicScoreEventData5 != null)
					{
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData6 = musicScoreEventData2;
						long ticks2 = musicScoreEventData5.ticks;
						if (ticks2 != musicScoreEventData6.ticks)
						{
							list.Add(ticks2);
						}
					}
				}
				Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTicks(list);
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent());
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent());
			};
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PushUndoableActionAndDoAction(undoAction, redoAction);
		}

		private object GetEventChangeValue(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType eventType, global::Sekai.AddMusicScoreEventDataDialog dialog)
		{
			if (eventType != global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature)
			{
				float num;
				switch (eventType)
				{
				case global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.BPM:
				{
					decimal num2 = ((!decimal.TryParse(dialog.InputFieldText, global::System.Globalization.NumberStyles.Number, global::System.Globalization.CultureInfo.InvariantCulture, out var result2)) ? 1m : ((result2 < 1m) ? 1m : result2));
					decimal num3 = 0m;
					num3 = 999m;
					decimal d = num2;
					decimal d2 = num3;
					num = (float)decimal.Round(global::System.Math.Min(d, d2), 3, global::System.MidpointRounding.AwayFromZero);
					break;
				}
				default:
					throw new global::System.ArgumentOutOfRangeException("eventType", eventType, null);
				case global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.HighSpeed:
				{
					bool flag = float.TryParse(dialog.InputFieldText, out var result);
					num = result;
					break;
				}
				}
				return num;
			}
			return dialog.InputFieldText + "/" + dialog.DropdownText;
		}

		private void RemoveMusicScoreEventData(global::Sekai.MusicScoreMaker.Ingame.Events.RemoveMusicScoreEventDataEvent obj)
		{
			RemoveMusicScoreEventData(obj.Id);
		}

		private void OnClickMusicScoreEventData(global::Sekai.MusicScoreMaker.Ingame.Events.OnClickMusicScoreEventDataEvent obj)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			if (model.IsEditRestricted)
			{
				return;
			}
			bool isEventSettingMode = model.IsEventSettingMode;
			int id = obj.Id;
			if (isEventSettingMode)
			{
				if (!TryGetMusicScoreEventTypeById(id, out var eventType))
				{
					return;
				}
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType? currentEventSettingType = _model.CurrentEventSettingType;
				if (currentEventSettingType.HasValue)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType value = currentEventSettingType.Value;
					if (eventType == value)
					{
						EditMusicScoreEventData(id);
					}
				}
			}
			else if (model.SelectedToolType != Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ToolType.Remove)
			{
				EditMusicScoreEventData(id);
			}
			else
			{
				RemoveMusicScoreEventData(id);
			}
		}

		private void EditMusicScoreEventData(int id)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> musicScoreEventDataList = _model.MusicScoreMakerData.MusicScoreEventDataList;
			if (musicScoreEventDataList != null)
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData data = FindEventById(musicScoreEventDataList, id);
				if (data != null)
				{
					global::Sekai.AddMusicScoreEventDataDialog dialog = null;
					dialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.AddMusicScoreEventDataDialog>(global::Sekai.DialogType.AddMusicScoreEventDataDialog, null, "WORD_DECIDE", "WORD_CANCEL", () =>
					{
						MusicScoreMakerPresenter musicScoreMakerPresenter = this;
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = musicScoreMakerPresenter._model;
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData2 = data;
						musicScoreMakerPresenter.AddMusicScoreEventData(dialog, model.MusicScoreMakerData, musicScoreEventData2.id, musicScoreEventData2.eventType, musicScoreEventData2.ticks, isUpdate: true);
					}, null);
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData = data;
					decimal? initialBpm;
					if (musicScoreEventData.eventType != global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.BPM)
					{
						initialBpm = null;
					}
					else
					{
						initialBpm = GetBpmFromChangeValue(musicScoreEventData.changeValue);
						musicScoreEventData = data;
					}
					float? initialHighSpeed;
					if (musicScoreEventData.eventType == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.HighSpeed)
					{
						initialHighSpeed = GetHighSpeedFromChangeValue(musicScoreEventData.changeValue);
						musicScoreEventData = data;
					}
					else
					{
						initialHighSpeed = null;
					}
					(int, int)? tuple;
					if (musicScoreEventData.eventType == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature)
					{
						(int, int) timeSignatureFromChangeValue = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTimeSignatureFromChangeValue(musicScoreEventData.changeValue);
						tuple = null;
						tuple = timeSignatureFromChangeValue;
						musicScoreEventData = data;
					}
					else
					{
						tuple = null;
					}
					dialog.Setup(musicScoreEventData.eventType, initialBpm, initialHighSpeed, tuple);
					long ticks = data.ticks;
					global::Sekai.AddMusicScoreEventDataDialog addMusicScoreEventDataDialog = dialog;
					if (ticks != 0L)
					{
						addMusicScoreEventDataDialog.ShowDeleteButton(() =>
						{
							global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData2 = data;
							RemoveMusicScoreEventData(musicScoreEventData2.id);
						});
					}
					else
					{
						addMusicScoreEventDataDialog.HideDeleteButton();
					}
				}
				else
				{
					global::CP.LogUtility.LogError($"音楽スコアが見つかりませんでした。id:{id}");
				}
			}
			else
			{
				global::CP.LogUtility.LogError("音楽スコアが見つかりませんでした。");
			}
		}

		private static decimal? GetBpmFromChangeValue(object changeValue)
		{
			if (changeValue == null)
			{
				return null;
			}
			decimal d;
			if (!(changeValue is float))
			{
				if (!(changeValue is double))
				{
					return null;
				}
				d = (decimal)(double)changeValue;
			}
			else
			{
				d = (decimal)(float)changeValue;
			}
			decimal value = decimal.Round(d, 3, global::System.MidpointRounding.AwayFromZero);
			decimal? num = null;
			return value;
		}

		private static float? GetHighSpeedFromChangeValue(object changeValue)
		{
			float? num;
			if (changeValue == null)
			{
				num = null;
				return num;
			}
			if (!(changeValue is float))
			{
				if (!(changeValue is double))
				{
					num = null;
					return num;
				}
				float value = (float)(double)changeValue;
				num = null;
				num = value;
			}
			else
			{
				float value = (float)changeValue;
				num = null;
				num = value;
			}
			return num;
		}

		private void OnEventPreviewDrag(global::Sekai.MusicScoreMaker.Ingame.Events.OnEventPreviewDragEvent obj)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			_scrollVelocityTicksPerSecond = 0f;
			_smoothedScrollVelocity = 0f;
			if (!model.MusicScoreMakerData.SelectedTemporaryEventIdList.Contains(obj.Id))
			{
				_model.MusicScoreMakerData.AddSelectedTemporaryEvent(obj.Id);
			}
			global::Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerView view = _view;
			global::UnityEngine.EventSystems.PointerEventData pointerEventData = obj.PointerEventData;
			global::UnityEngine.RectTransform eventsViewRectTransform = view.EventsViewRectTransform;
			long deltaTicks = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CreateEventPreviewDragEvent(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcLocalPoint(pointerEventData, pointerEventData.pressPosition, eventsViewRectTransform), Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcLocalPoint(pointerEventData, pointerEventData.position, eventsViewRectTransform), eventsViewRectTransform);
			_model.MusicScoreMakerData.SelectedTargetOperation = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CreateSelectedOperation(global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition.none, 0, deltaTicks);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
		}

		private void OnEventPreviewPointerUp(global::Sekai.MusicScoreMaker.Ingame.Events.OnEventPreviewPointerUpEvent obj)
		{
			global::Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerView view = _view;
			global::UnityEngine.EventSystems.PointerEventData pointerEventData = obj.PointerEventData;
			global::UnityEngine.RectTransform eventsViewRectTransform = view.EventsViewRectTransform;
			if (!obj.IsLongPress && obj.IsDragging)
			{
				RegisterAndExecuteOperationAction(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CreateSelectedOperation(global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition.none, 0, Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CreateEventPreviewDragEvent(position: Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcLocalPoint(pointerEventData, pointerEventData.position, eventsViewRectTransform), pressPosition: Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcLocalPoint(pointerEventData, pointerEventData.pressPosition, eventsViewRectTransform), parentRectTransform: eventsViewRectTransform)));
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = model.MusicScoreMakerData;
				if (musicScoreMakerData.SelectedTemporaryEventIdList.Count >= 1)
				{
					musicScoreMakerData.ClearSelectedTemporaryEvents();
					model = _model;
				}
				model.MusicScoreMakerData.SelectedTargetOperation = null;
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
			}
		}

		private void RemoveMusicScoreEventData(int id)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData data = _model.MusicScoreMakerData;
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> musicScoreEventDataList = data.MusicScoreEventDataList;
			if (musicScoreEventDataList != null)
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData = FindEventById(musicScoreEventDataList, id);
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData2 = musicScoreEventData;
				if (musicScoreEventData2 != null)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType eventType = musicScoreEventData2.eventType;
					if ((eventType == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature || eventType == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.BPM) && TryRemoveBpmEventWithNotesBeyondRangeConfirmation(musicScoreEventData2, data))
					{
						return;
					}
					global::System.Action redoAction = () =>
					{
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType eventType2 = musicScoreEventData.eventType;
						if (eventType2 == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature || eventType2 == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.BPM)
						{
							global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.InvalidateMaxFocusableTicksCacheEvent());
						}
						bool flag = data.RemoveEvent(musicScoreEventData);
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType eventType3 = musicScoreEventData.eventType;
						if (eventType3 == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature || eventType3 == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.BPM)
						{
							global::System.Collections.Generic.List<long> list = new global::System.Collections.Generic.List<long>();
							global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData3 = musicScoreEventData;
							if (list == null)
							{
								throw new global::System.NullReferenceException();
							}
							list.Add(musicScoreEventData3.ticks);
							Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTicks(list);
							global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent());
						}
						global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent());
					};
					global::System.Action undoAction = () =>
					{
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType eventType2 = musicScoreEventData.eventType;
						if (eventType2 == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature || eventType2 == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.BPM)
						{
							global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.InvalidateMaxFocusableTicksCacheEvent());
						}
						data.AddEvent(musicScoreEventData);
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType eventType3 = musicScoreEventData.eventType;
						if (eventType3 == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature || eventType3 == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.BPM)
						{
							global::System.Collections.Generic.List<long> list = new global::System.Collections.Generic.List<long>();
							global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData3 = musicScoreEventData;
							if (list == null)
							{
								throw new global::System.NullReferenceException();
							}
							list.Add(musicScoreEventData3.ticks);
							Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTicks(list);
							global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent());
						}
						global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
					};
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PushUndoableActionAndDoAction(undoAction, redoAction);
				}
				else
				{
					global::CP.LogUtility.LogError($"削除対象のIDが見つかりませんでした。id:{id}");
				}
			}
			else
			{
				global::CP.LogUtility.LogError("音楽スコアが見つかりませんでした。");
			}
		}

		private void EnterBPMEventSettingMode(global::Sekai.MusicScoreMaker.Ingame.Events.EnterBPMEventSettingModeEvent obj)
		{
			EnterEventSettingMode(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.BPM);
		}

		private void EnterHighSpeedEventSettingMode(global::Sekai.MusicScoreMaker.Ingame.Events.EnterHighSpeedEventSettingModeEvent obj)
		{
			EnterEventSettingMode(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.HighSpeed);
		}

		private void EnterTimeSignatureEventSettingMode(global::Sekai.MusicScoreMaker.Ingame.Events.EnterTimeSignatureEventSettingModeEvent obj)
		{
			EnterEventSettingMode(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature);
		}

		private void DisableEventSettingModeInternal()
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			bool isEventSettingMode = model.IsEventSettingMode;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType? currentEventSettingType = model.CurrentEventSettingType;
			int num = (isEventSettingMode ? ((((long)(uint)currentEventSettingType.GetValueOrDefault() == 3L && currentEventSettingType.HasValue) ? 1 : 0) & 1) : 0);
			_view.MusicPlayTimeView.SetFocusTickActive(active: true);
			_view.MusicPlayTimeView.HideEventSettingModeObject();
			_model.DisableEventSettingMode();
			_model.SelectedEventSettingModeType = null;
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateButtonSelectionStateEvent());
			if (currentEventSettingType.HasValue)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
			}
			if (num != 0)
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model2 = _model;
				model2.CurrentMusicScoreScale = model2.PreviousMusicScoreScale;
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreSelectAreaEvent());
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicScorePreviewDragEvent());
				PublishZoomScaleChanged();
			}
		}

		private void PublishZoomScaleChanged()
		{
			global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
			global::Sekai.MusicScoreMaker.Ingame.Events.ZoomTimelineScaleChangedEvent zoomTimelineScaleChangedEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.ZoomTimelineScaleChangedEvent();
			zoomTimelineScaleChangedEvent.Scale = _model.CurrentMusicScoreScale;
			instance.Publish(zoomTimelineScaleChangedEvent);
		}

		private void EnterEventSettingMode(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType eventType)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			if (model.IsEditRestricted)
			{
				return;
			}
			if (model.IsEventSettingMode && model.CurrentEventSettingType.HasValue && model.CurrentEventSettingType.GetValueOrDefault() == eventType)
			{
				DisableEventSettingModeInternal();
				return;
			}
			if (model.SelectedEventSettingModeType.HasValue)
			{
				if (model.SelectedEventSettingModeType.GetValueOrDefault() != eventType)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType? musicScoreEventType = null;
					model.SelectedEventSettingModeType = eventType;
				}
				else
				{
					model.SelectedEventSettingModeType = null;
				}
			}
			else
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType? musicScoreEventType = null;
				model.SelectedEventSettingModeType = eventType;
			}
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model2 = _model;
			bool isEventSettingMode = model2.IsEventSettingMode;
			model2.IsNoteDataSelected = false;
			if (isEventSettingMode)
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType? currentEventSettingType = model2.CurrentEventSettingType;
				if ((long)(uint)currentEventSettingType.GetValueOrDefault() == 3L && currentEventSettingType.HasValue)
				{
					model2.CurrentMusicScoreScale = model2.PreviousMusicScoreScale;
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreSelectAreaEvent());
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicScorePreviewDragEvent());
					PublishZoomScaleChanged();
					model2 = _model;
				}
			}
			model2.MusicScoreMakerData.ClearSelectedNotes();
			_model.MusicScoreMakerData.ClearSelectedEvents();
			_view.MusicPlayTimeView.SetFocusTickActive(active: false);
			Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.SetFocusTicks(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateSnapQuantizedTicks(0L, Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetFocusTicks()));
			if (eventType == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature)
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model3 = _model;
				float currentMusicScoreScale = model3.CurrentMusicScoreScale;
				model3.CurrentMusicScoreScale = 4f;
				model3.PreviousMusicScoreScale = currentMusicScoreScale;
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreSelectAreaEvent());
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicScorePreviewDragEvent());
				PublishZoomScaleChanged();
			}
			_view.MusicPlayTimeView.ShowEventSettingModeObject(eventType);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
			_model.EnableEventSettingMode(eventType);
			if (eventType == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature || eventType == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.BPM)
			{
				bool flag = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerRuleSlideTutorialUtility.TryShowTutorialSlideIfFirstTime("bpm");
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateButtonSelectionStateEvent());
		}

		private bool GetIsEventSettingMode(global::Sekai.MusicScoreMaker.Ingame.Events.GetIsEventSettingModeEvent obj)
		{
			return _model.IsEventSettingMode;
		}

		private global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType? GetSelectedEventSettingModeType(global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedEventSettingModeTypeEvent obj)
		{
			return _model.SelectedEventSettingModeType;
		}

		private void OnClickEventSettingTicks(global::Sekai.MusicScoreMaker.Ingame.Events.OnClickEventSettingTicksEvent obj)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType? currentEventSettingType = _model.CurrentEventSettingType;
			if (currentEventSettingType.HasValue)
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType value = currentEventSettingType.Value;
				long eventSettingModeSnappedTicks = _view.MusicPlayTimeView.GetEventSettingModeSnappedTicks(value);
				global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
				global::Sekai.MusicScoreMaker.Ingame.Events.ShowAddMusicScoreEventDataDialogEvent showAddMusicScoreEventDataDialogEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.ShowAddMusicScoreEventDataDialogEvent();
				showAddMusicScoreEventDataDialogEvent.EventType = value;
				showAddMusicScoreEventDataDialogEvent.Ticks = eventSettingModeSnappedTicks;
				instance.Publish(showAddMusicScoreEventDataDialogEvent);
			}
		}

		private void SetupPlaybackEventDispatcher()
		{
			SetupTapSe();
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.SwitchPlayPauseMusicEvent, bool>(SwitchPlayPauseMusic);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.PlayMusicEvent>(OnPlayMusic);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.PauseMusicEvent>(OnPauseMusic);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.IsMusicPlayingEvent, bool>(IsMusicPlaying);
		}

		private void DisposePlaybackEventDispatcher()
		{
			DisposeTapSe();
			StopLongNoteSe(); // SekaiSL: left while playing — the cancelled loop no longer gets to its own stop
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _musicUpdateCts);
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _musicReadyCts);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.SwitchPlayPauseMusicEvent, bool>(SwitchPlayPauseMusic);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.PlayMusicEvent>(OnPlayMusic);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.PauseMusicEvent>(OnPauseMusic);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.IsMusicPlayingEvent, bool>(IsMusicPlaying);
		}

		private bool SwitchPlayPauseMusic(global::Sekai.MusicScoreMaker.Ingame.Events.SwitchPlayPauseMusicEvent evt)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			bool isMusicPlaying = model.IsMusicPlaying;
			model.IsMusicPlaying = (byte)(sbyte)((isMusicPlaying ? 1u : 0u) ^ 1u) != 0;
			global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model2;
			if (isMusicPlaying)
			{
				instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.PauseMusicEvent());
				model2 = _model;
			}
			else
			{
				instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.PlayMusicEvent());
				model2 = _model;
			}
			return model2.IsMusicPlaying;
		}

		private void PauseMusic()
		{
			StopLongNoteSe();
			_isPlaybackStarting = false;
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _musicUpdateCts);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.HideMusicPlayTimePreviewEvent());
			if (!_model.IsMusicPlaying && global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.IsAudioSyncedUnityTimerEnabled)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopIngame();
			}
		}

		private void OnPlayMusic(global::Sekai.MusicScoreMaker.Ingame.Events.PlayMusicEvent evt)
		{
			_model.IsMusicPlaying = true;
			PlayMusic().Forget();
		}

		private void OnPauseMusic(global::Sekai.MusicScoreMaker.Ingame.Events.PauseMusicEvent evt)
		{
			_model.IsMusicPlaying = false;
			PauseMusic();
		}

		private bool IsMusicPlaying(global::Sekai.MusicScoreMaker.Ingame.Events.IsMusicPlayingEvent evt)
		{
			return _model.IsMusicPlaying;
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayMusic()
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			float timeFromTicks = model.MusicScoreMakerData.GetTimeFromTicks(model.FocusTicks);
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model2 = _model;
			float num = 0f;
			float num2 = timeFromTicks;
			uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
			model2.CurrentMusicTime = ((num2 == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 & num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : ((!(num2 > num)) ? num : num2))))));
			_isPlaybackStarting = true;
			if (model2.FillerSec < 0f)
			{
				model2.FillerSec = 0f;
			}
			global::Sekai.SoundManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model3 = _model;
			float fillerSec = model3.FillerSec;
			string assetbundleName = model3.AssetbundleName;
			float num5 = 0f;
			float num6 = timeFromTicks;
			uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
			uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
			uint playBackId = instance.PrepareIngameBGM(assetbundleName, ((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 & num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : ((!(num6 > num5)) ? num5 : num6)))))) + fillerSec);
			global::CriWare.CriAtomExPlayback playback = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetPlayback(playBackId).GetValueOrDefault();
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _musicUpdateCts);
			global::System.Threading.CancellationTokenSource cancellationTokenSource = _musicUpdateCts;
			while (playback.status != global::CriWare.CriAtomExPlayback.Status.Playing && !cancellationTokenSource.IsCancellationRequested)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
			}
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			if (cancellationTokenSource.IsCancellationRequested)
			{
				return;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.ResumePreparedPlaybackIngame();
			bool flag = await WaitForValidPlaybackTime(cancellationTokenSource);
			if (cancellationTokenSource.IsCancellationRequested)
			{
				return;
			}
			if (flag)
			{
				UpdatePlayingMusicCurrentMusicScoreStartTicks(cancellationTokenSource).Forget();
				if (!_model.IsMusicPlaying)
				{
					PauseMusic();
				}
			}
			else
			{
				PauseMusic();
				_model.IsMusicPlaying = false;
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.PauseMusicEvent());
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask UpdatePlayingMusicCurrentMusicScoreStartTicks(global::System.Threading.CancellationTokenSource cancellationTokenSource)
		{
			long focusTicks = _model.FocusTicks;
			long beforeTicks = focusTicks;
			StartActiveLongNoteSe(focusTicks);
			bool isMusicEndedFlag = false;
			while (_model.IsMusicPlaying && !cancellationTokenSource.IsCancellationRequested)
			{
				await global::Cysharp.Threading.Tasks.UniTask.Yield(cancellationTokenSource.Token);
				bool flag = UpdateMusicTime();
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
				long num = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTicksFromTime(model.CurrentMusicTime, model.MusicScoreMakerData.MusicScoreEventDataList);
				SetFocusTicks(num);
				UpdateMusicScoreSe(num, beforeTicks);
				beforeTicks = num;
				global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
				global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicPlayTimePreviewEvent updateMusicPlayTimePreviewEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicPlayTimePreviewEvent();
				updateMusicPlayTimePreviewEvent.Ticks = _model.FocusTicks;
				instance.Publish(updateMusicPlayTimePreviewEvent);
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateTimelineSliderValueWithoutNotifyEvent());
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicTimeTextEvent(_model.CurrentMusicTime));
				if (!flag)
				{
					continue;
				}
				isMusicEndedFlag = true;
				break;
			}
			StopLongNoteSe();
			if (isMusicEndedFlag && !cancellationTokenSource.IsCancellationRequested)
			{
				PauseMusic();
				_model.IsMusicPlaying = false;
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.PauseMusicEvent());
			}
		}

		private void UpdateMusicTimeTextEventFromFocusTicks()
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			if (!model.IsMusicPlaying)
			{
				float timeFromTicks = model.MusicScoreMakerData.GetTimeFromTicks(model.FocusTicks);
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicTimeTextEvent(timeFromTicks));
			}
		}

		private void SetupTapSe()
		{
			global::Sekai.Live.LiveConfig.SetNoteSeName(global::Sekai.LiveSettingData.LoadFromStorage().NoteSeIndex);
			bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle(global::Sekai.AssetBundleNames.GetLiveNoteSeAssetPathName(global::Sekai.Live.LiveConfig.NoteSeName));
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.ResumeIngameSe();
			global::System.Collections.Generic.Dictionary<int, string> dictionary = new global::System.Collections.Generic.Dictionary<int, string>();
			dictionary[0] = global::Sekai.Live.LiveSoundDefine.SE_LIVE_PERFECT;
			dictionary[10] = global::Sekai.Live.LiveSoundDefine.SE_LIVE_CRITICAL;
			dictionary[3] = global::Sekai.Live.LiveSoundDefine.SE_LIVE_FLICK;
			dictionary[13] = global::Sekai.Live.LiveSoundDefine.SE_LIVE_FLICK_CRITICAL;
			dictionary[1] = global::Sekai.Live.LiveSoundDefine.SE_LIVE_PERFECT;
			dictionary[11] = global::Sekai.Live.LiveSoundDefine.SE_LIVE_PERFECT;
			dictionary[4] = global::Sekai.Live.LiveSoundDefine.SE_LIVE_FRICTION;
			dictionary[14] = global::Sekai.Live.LiveSoundDefine.SE_LIVE_FRICTION_CRITICAL;
			dictionary[6] = global::Sekai.Live.LiveSoundDefine.SE_LIVE_FRICTION;
			dictionary[16] = global::Sekai.Live.LiveSoundDefine.SE_LIVE_FRICTION_CRITICAL;
			dictionary[8] = global::Sekai.Live.LiveSoundDefine.SE_LIVE_FLICK;
			dictionary[18] = global::Sekai.Live.LiveSoundDefine.SE_LIVE_FLICK_CRITICAL;
			dictionary[2] = global::Sekai.Live.LiveSoundDefine.SE_LIVE_CONNECT;
			dictionary[12] = global::Sekai.Live.LiveSoundDefine.SE_LIVE_CONNECT_CRITICAL;
			_tapSeDict = dictionary;
		}

		private void DisposeTapSe()
		{
			_tapSeDict?.Clear();
		}

		private void UpdateMusicScoreSe(long ticks, long beforeTicks)
		{
			bool playMusicSEEnabled = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.PlayMusicSEEnabled;
			if (ticks == beforeTicks || !playMusicSEEnabled)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCacheOrRebuild = _model.MusicScoreMakerData.GetNoteIdCacheOrRebuild();
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			int num = 0;
			while (true)
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteList = model.MusicScoreMakerData.NoteList;
				if (num >= noteList.Count)
				{
					break;
				}
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = noteList[num];
				long ticks2 = musicScoreNoteBase.ticks;
				if (ticks2 >= beforeTicks && ticks2 <= ticks)
				{
					global::Sekai.Live.NoteCategory category;
					global::Sekai.Live.NoteType type;
					global::Sekai.Live.NoteType type2;
					bool isLongFirst;
					bool isLongEnd;
					if (Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsNoteCategoryWithoutSe(musicScoreNoteBase.category))
					{
						category = musicScoreNoteBase.category;
						type = musicScoreNoteBase.type;
						type2 = type;
						isLongFirst = false;
						isLongEnd = false;
					}
					else
					{
						bool isConnectedLast = musicScoreNoteBase.IsConnectedLast;
						type = musicScoreNoteBase.type;
						if (isConnectedLast)
						{
							global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase2 = musicScoreNoteBase.FindStartNote(noteIdCacheOrRebuild);
							if (musicScoreNoteBase2 != null)
							{
								type = musicScoreNoteBase2.type;
							}
							isLongEnd = true;
						}
						else
						{
							isLongEnd = false;
						}
						category = musicScoreNoteBase.category;
						type2 = musicScoreNoteBase.type;
						isLongFirst = musicScoreNoteBase.IsConnectedFirst;
					}
					global::Sekai.Live.NoteType? noteType = null;
					PlaySe(category, type2, isLongFirst, isLongEnd, type);
				}
				model = _model;
				num++;
			}
		}

		private void PlayToolTypeToNoteSe()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_SCORE_NOTES_SET");
		}

		private void PlayNotePlacementFailSe()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_CANCEL");
		}

		private void PlaySe(global::Sekai.Live.NoteCategory category, global::Sekai.Live.NoteType type, bool isLongFirst, bool isLongEnd, global::Sekai.Live.NoteType? longEndStopType = null)
		{
			if (!Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsNoteCategoryWithoutSe(category))
			{
				if (_tapSeDict.TryGetValue((int)(category + (int)type * 10), out var value))
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayIngameSEOneShot(value);
				}
				if (isLongFirst)
				{
					StartLongNoteSe(type);
				}
				if (isLongEnd)
				{
					global::Sekai.Live.NoteType? type2 = null;
					type2 = (longEndStopType.HasValue ? longEndStopType.GetValueOrDefault() : type);
					StopLongNoteSe(type2);
				}
			}
		}

		private void StartActiveLongNoteSe(long currentTicks)
		{
			if (!global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.PlayMusicSEEnabled)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCacheOrRebuild = _model.MusicScoreMakerData.GetNoteIdCacheOrRebuild();
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			int num = 0;
			while (true)
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteList = model.MusicScoreMakerData.NoteList;
				if (num >= noteList.Count)
				{
					break;
				}
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = noteList[num];
				if (musicScoreNoteBase.ticks >= currentTicks)
				{
					break;
				}
				if (musicScoreNoteBase.IsConnectedFirst && !Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsNoteCategoryWithoutSe(musicScoreNoteBase.category))
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase2 = musicScoreNoteBase.FindEndNote(noteIdCacheOrRebuild);
					if (musicScoreNoteBase2 != null && musicScoreNoteBase2.ticks > currentTicks)
					{
						StartLongNoteSe(musicScoreNoteBase.type);
					}
				}
				model = _model;
				num++;
			}
		}

		/// <summary>
		/// SekaiSL: only one id is kept per type, so the hold sound that is still on ends first. The game leaves that to the cue's
		/// own limit of one; where that does not act (macOS up to 2.5.2), holds that overlap left a sound nobody could stop.
		/// </summary>
		private void StartLongNoteSe(global::Sekai.Live.NoteType type)
		{
			StopLongNoteSe(type);
			string cueName = ((type != global::Sekai.Live.NoteType.Critical) ? global::Sekai.Live.LiveSoundDefine.SE_LIVE_LONG : global::Sekai.Live.LiveSoundDefine.SE_LIVE_LONG_CRITICAL);
			_longPlaybackIds[type] = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayIngameSE(cueName);
		}

		private void StopLongNoteSe(global::Sekai.Live.NoteType? type = null)
		{
			if (type.HasValue)
			{
				global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteType, uint> longPlaybackIds = _longPlaybackIds;
				global::Sekai.Live.NoteType? noteType = type;
				bool flag = longPlaybackIds.TryGetValue(noteType.Value, out var value);
				if (value != 0 && flag)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopSE(value);
					_longPlaybackIds[noteType.Value] = 0u;
				}
				return;
			}
			_workStopLongNoteTypes.Clear();
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.Live.NoteType, uint> longPlaybackId in _longPlaybackIds)
			{
				if ((long)longPlaybackId.Value != 0L)
				{
					_workStopLongNoteTypes.Add(longPlaybackId.Key);
				}
			}
			global::System.Collections.Generic.List<global::Sekai.Live.NoteType> workStopLongNoteTypes = _workStopLongNoteTypes;
			for (int num = 0; num < workStopLongNoteTypes.Count; num++)
			{
				global::Sekai.Live.NoteType key = workStopLongNoteTypes[num];
				bool flag2 = _longPlaybackIds.TryGetValue(key, out var value2);
				if (value2 != 0 && flag2)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopSE(value2);
					_longPlaybackIds[key] = 0u;
				}
				workStopLongNoteTypes = _workStopLongNoteTypes;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> WaitForValidPlaybackTime(global::System.Threading.CancellationTokenSource cancellationTokenSource)
		{
			int i = 0;
			bool result;
			while (true)
			{
				if (!cancellationTokenSource.IsCancellationRequested)
				{
					try
					{
						await global::Cysharp.Threading.Tasks.UniTask.Yield(cancellationTokenSource.Token);
					}
					catch (global::System.Exception ex)
					{
						if (ex is global::System.OperationCanceledException)
						{
							goto IL_0253;
						}
						throw ex;
					}
					long audioSyncedUnityTimer = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetAudioSyncedUnityTimer();
					if (audioSyncedUnityTimer >= 1L && audioSyncedUnityTimer <= _model.MusicLength)
					{
						result = true;
						break;
					}
					int num = i;
					i = num + 1;
					if (num + 1 < 30)
					{
						continue;
					}
				}
				IL_0253:
				result = false;
				break;
			}
			return result;
		}

		private bool UpdateMusicTime()
		{
			long audioSyncedUnityTimer = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetAudioSyncedUnityTimer();
			if (audioSyncedUnityTimer > 0L)
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
				if (audioSyncedUnityTimer <= model.MusicLength)
				{
					_isPlaybackStarting = false;
					float fillerSec = model.FillerSec;
					model.CurrentMusicTime = (float)audioSyncedUnityTimer / 1000f - fillerSec;
					return false;
				}
				return false;
			}
			if (_isPlaybackStarting)
			{
				return false;
			}
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model2 = _model;
			if (!(model2.CurrentMusicTime > 0f))
			{
				return false;
			}
			long musicLength = model2.MusicLength;
			float fillerSec2 = model2.FillerSec;
			model2.CurrentMusicTime = (float)musicLength / 1000f - fillerSec2;
			return true;
		}

		private void OpenMusicSelectorDialog()
		{
			global::Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerMusicSelectorDialog dialog = null;
			dialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerMusicSelectorDialog>(global::Sekai.DialogType.MusicScoreMakerMusicSelectorDialog, null, "WORD_APPLY", "WORD_CANCEL", () =>
			{
				ApplyMusicSelectorDialog(dialog).Forget();
			}, null);
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			global::Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerMusicSelectorDialog musicScoreMakerMusicSelectorDialog = dialog;
			int musicId = model.MusicId;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model2 = _model;
			musicScoreMakerMusicSelectorDialog.Setup(modelVocalId: model2.VocalId, modelMusicId: musicId, modelDifficulty: model2.Difficulty);
		}

		private async global::Cysharp.Threading.Tasks.UniTask ApplyMusicSelectorDialog(global::Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerMusicSelectorDialog dialog)
		{
			if (dialog == null)
			{
				global::CP.LogUtility.LogError("MusicSelectorDialogがnullです。");
				return;
			}
			int selectedMusicId = dialog.GetSelectedMusicId();
			int musicId = selectedMusicId;
			string selectedDifficulty = dialog.GetSelectedDifficulty();
			int selectedVocalId = dialog.GetSelectedVocalId();
			int num = musicId;
			int vocalId = selectedVocalId;
			if (num >= 1 && !string.IsNullOrEmpty(selectedDifficulty))
			{
				int num2 = vocalId;
				if (num2 > 0)
				{
					await CreateMusicScore(musicId, selectedDifficulty, num2, _view.GetCancellationTokenOnDestroy());
					await MusicReady(musicId, vocalId);
					return;
				}
			}
			global::CP.LogUtility.LogError("無効な音楽スコアの選択です。");
		}

		public async global::Cysharp.Threading.Tasks.UniTask CreateMusicScore(int musicId, string musicDifficulty, int vocalId, global::System.Threading.CancellationToken token)
		{
			_model.Difficulty = musicDifficulty;
			_model.VocalId = vocalId;
			bool flag = musicDifficulty == "none";
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = LoadMusicScoreMakerData(musicId, (!flag) ? musicDifficulty : "master", musicDifficulty == "none");
			if (musicScoreMakerData != null)
			{
				_model.MusicScoreMakerData = musicScoreMakerData;
				_model.MusicId = musicId;
				_model.MasterMusicSec = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(musicId).music.secForMusicScoreMaker;
				_model.LiveBundleBuildData = global::UnityEngine.Resources.Load<global::Sekai.Live.LiveBundleBuildData>(global::Sekai.Live.LiveConfig.ConfigBundleNamePath);
				_model.FocusTicks = 0L;
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.ClearUndoRedoStack();
				_model.UpdateSavedDataHash();
				_model.UpdateAutoSavedDataHash();
				await UpdateBackground2DJacketAsync(musicId, token);
			}
			else
			{
				global::CP.LogUtility.LogError($"譜面の読み込みに失敗しました. musicId:{musicId} loadDifficulty:{musicDifficulty}");
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask CreateMusicScore(int musicId, string musicDifficulty, int vocalId, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScore, long focusTicks, global::System.Threading.CancellationToken token)
		{
			_model.Difficulty = musicDifficulty;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			model.VocalId = vocalId;
			model.MusicScoreMakerData = musicScore;
			_model.MusicScoreMakerData.InitializeIdCount();
			string text = musicScore?.FullComboDataHash;
			_model.SetFullComboDataHash(text, text != null);
			_model.MusicId = musicId;
			_model.MasterMusicSec = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(musicId).music.secForMusicScoreMaker;
			_model.LiveBundleBuildData = global::UnityEngine.Resources.Load<global::Sekai.Live.LiveBundleBuildData>(global::Sekai.Live.LiveConfig.ConfigBundleNamePath);
			_model.FocusTicks = ClampTicksToValidRange(focusTicks);
			await UpdateBackground2DJacketAsync(musicId, token);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateTimelineSliderValueWithoutNotifyEvent());
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model2 = _model;
			if (!model2.IsMusicPlaying)
			{
				global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
				global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicPlayTimePreviewEvent updateMusicPlayTimePreviewEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicPlayTimePreviewEvent();
				updateMusicPlayTimePreviewEvent.Ticks = _model.FocusTicks;
				instance.Publish(updateMusicPlayTimePreviewEvent);
				UpdateMusicTimeTextEventFromFocusTicks();
				model2 = _model;
			}
			model2.UpdateSavedDataHash();
			_model.UpdateAutoSavedDataHash();
		}

		private async global::Cysharp.Threading.Tasks.UniTask MusicReady(int musicId, int vocalId)
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _musicReadyCts);
			global::System.Threading.CancellationTokenSource cancellationTokenSource = _musicReadyCts;
			if (!_model.IsMusicPlaying)
			{
				if (!_isFirstMusicReady)
				{
					PauseMusic();
				}
				_isFirstMusicReady = false;
			}
			global::Sekai.MasterMusicAll masterMusicAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(musicId);
			global::Sekai.MasterMusicVocal vocal = masterMusicAll.musicVocals.FirstOrDefault((global::Sekai.MasterMusicVocal x) => x.id == vocalId);
			_model.LiveSettings = global::Sekai.LiveSettingData.LoadFromStorage();
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			model.TimingAdjust = model.LiveSettings.TimingAdjustData * (1f / 60f);
			model.FillerSec = masterMusicAll.music.fillerSec;
			model.AssetbundleName = vocal.assetbundleName;
			string bundleName = global::Sekai.AssetBundleNames.GetLiveMusicName(vocal.assetbundleName);
			bool own = global::Sekai.SLPlayer.SLSongs.IsOwn(musicId); // SekaiSL: an own song has no bundle
			global::Sekai.AssetManager.BundleElement bundleElement = own ? null : await global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DownloadAssetBundleAsync(bundleName, showDLIndicator: true, cancellationTokenSource.Token);
			if (own || (bundleElement != null && bundleElement.LoadStatus == global::Sekai.AssetManager.BundleElementLoadStatus.Success))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle(bundleName);
				global::Sekai.SoundManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
				global::Sekai.MasterMusicVocal masterMusicVocal = vocal;
				uint playBackId = instance.PrepareIngameBGM(masterMusicVocal.assetbundleName, _model.FillerSec);
				global::CriWare.CriAtomExPlayback? playback = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetPlayback(playBackId);
				global::CriWare.CriAtomExPlayback? playback2 = playback;
				for (bool hasValue = playback.HasValue; hasValue && playback2.Value.status != global::CriWare.CriAtomExPlayback.Status.Playing; hasValue = ((global::CriWare.CriAtomExPlayback?)playback2).HasValue)
				{
					global::System.Threading.CancellationTokenSource cancellationTokenSource2 = cancellationTokenSource;
					if (cancellationTokenSource2 == null || cancellationTokenSource2.IsCancellationRequested)
					{
						break;
					}
					await global::Cysharp.Threading.Tasks.UniTask.Yield();
				}
				global::System.Threading.CancellationTokenSource cancellationTokenSource3 = cancellationTokenSource;
				if (cancellationTokenSource3 != null && !cancellationTokenSource3.IsCancellationRequested)
				{
					global::CriWare.CriAtomEx.CueInfo cueInfo = own ? default(global::CriWare.CriAtomEx.CueInfo) : global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetCueInfos(vocal.assetbundleName).FirstOrDefault((global::CriWare.CriAtomEx.CueInfo x) =>
					{
						string assetbundleName = vocal.assetbundleName;
						return x.name.Equals(assetbundleName);
					});
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model2 = _model;
					int masterMusicSec = model2.MasterMusicSec;
					model2.MusicLength = global::Sekai.SLPlayer.SLSongAudio.LengthMs(vocal.assetbundleName) ?? cueInfo.length;
					model2.UpdateComboCountMinimum(masterMusicSec);
					long focusTicks = _model.FocusTicks;
					SetFocusTicks(focusTicks);
					if (_model.FocusTicks != focusTicks)
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
						global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateTimelineSliderValueWithoutNotifyEvent());
						if (!_model.IsMusicPlaying)
						{
							global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance2 = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
							global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicPlayTimePreviewEvent updateMusicPlayTimePreviewEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicPlayTimePreviewEvent();
							updateMusicPlayTimePreviewEvent.Ticks = _model.FocusTicks;
							instance2.Publish(updateMusicPlayTimePreviewEvent);
							UpdateMusicTimeTextEventFromFocusTicks();
						}
					}
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent());
					global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref cancellationTokenSource);
				}
				else
				{
					global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref cancellationTokenSource);
				}
				return;
			}
			throw new global::System.Exception("楽曲アセットのダウンロードに失敗しました: " + bundleName);
		}

		private global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData LoadMusicScoreMakerData(int musicId, string loadDifficulty, bool clearNotes)
		{
			if (global::Sekai.SLPlayer.SLSongs.IsOwn(musicId))
			{
				return global::Sekai.SLPlayer.SLSongs.BlankChart(musicId); // SekaiSL: an own song has no official chart
			}
			bool? flag = null;
			global::Sekai.Live.MusicScore musicScore = global::Sekai.Live.MusicScoreFactory.CreateDifficultyOnly(musicId, loadDifficulty, isNeedComboNote: false, false);
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData;
			if (musicScore != null)
			{
				musicScoreMakerData = new global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData(musicScore);
				bool? flag2 = null;
				global::Sekai.Live.MusicScore infoScore = global::Sekai.Live.MusicScoreFactory.CreateDifficultyOnly(musicId, "master", isNeedComboNote: true, false);
				int num;
				string bundleName;
				if (global::Sekai.Core.EntryPoint.PlayMode == Sekai.Core.PlayMode.TutorialLive)
				{
					num = musicId;
					bundleName = "tutorial";
				}
				else
				{
					num = musicId;
					bundleName = num.ToString("0000") + "_01";
				}
				string infoSusText = global::Sekai.Live.MusicScoreFactory.GetInfoSusText(global::Sekai.AssetBundleNames.GetLiveMusicScoreName(bundleName), loadDifficulty);
				if (string.IsNullOrEmpty(infoSusText))
				{
					global::CP.LogUtility.LogError($"info譜面の取得に失敗しました。master譜面で代替します. musicId:{num}");
				}
				else
				{
					global::Sekai.SUS.Converter converter = new global::Sekai.SUS.Converter();
					bool? flag3 = null;
					infoScore = converter.Convert(infoSusText, isNeedCombo: false, false);
				}
				musicScoreMakerData.DiscardDifficultyScoreInfo();
				musicScoreMakerData.ApplyInfoOverlay(infoScore);
				if (clearNotes)
				{
					musicScoreMakerData.ClearSpeedChangeEvents();
					musicScoreMakerData.ClearNotes();
				}
				else
				{
					musicScoreMakerData.RemoveOverlappingTraceGuideSingleNotes();
					musicScoreMakerData.ClearSpeedChangeEvents();
				}
				musicScoreMakerData.MusicId = num;
			}
			else
			{
				musicScoreMakerData = null;
			}
			return musicScoreMakerData;
		}

		private static void ApplyInfoScoreOverlay(int musicId, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData data)
		{
			if (data == null || musicId < 1)
			{
				return;
			}
			string infoSusText = global::Sekai.Live.MusicScoreFactory.GetInfoSusText(global::Sekai.AssetBundleNames.GetLiveMusicScoreName((global::Sekai.Core.EntryPoint.PlayMode != Sekai.Core.PlayMode.TutorialLive) ? (((int)musicId).ToString("0000") + "_01") : "tutorial"), "master");
			if (!string.IsNullOrEmpty(infoSusText))
			{
				global::Sekai.Live.MusicScore musicScore = new global::Sekai.SUS.Converter().Convert(infoSusText, isNeedCombo: false);
				if (musicScore != null)
				{
					data.DiscardDifficultyScoreInfo();
					data.ApplyInfoOverlay(musicScore);
				}
			}
		}

		private void ResetMusicScoreToCleanState()
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = LoadMusicScoreMakerData(_model.MusicId, "master", clearNotes: true);
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			if (musicScoreMakerData != null)
			{
				model.MusicScoreMakerData = musicScoreMakerData;
				_model.FocusTicks = 0L;
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.ClearUndoRedoStack();
				_model.UpdateSavedDataHash();
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent());
			}
			else
			{
				global::CP.LogUtility.LogError($"譜面のリセットに失敗しました. musicId:{model.MusicId}");
			}
		}

		private global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData ConvertToMusicScoreMakerMusicScoreData(global::Sekai.Live.MusicScore musicScore)
		{
			return new global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData(musicScore);
		}

		private static bool IsGuideChainConversion(global::Sekai.Live.NoteCategory beforeCategory, global::Sekai.Live.NoteCategory afterCategory)
		{
			return ((uint)(beforeCategory + -9) < 2u) | ((uint)(afterCategory + -9) < 2u);
		}

		private static global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType GetNoteBaseTypeForSingleCategoryChange(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase note, global::Sekai.Live.NoteCategory afterCategory)
		{
			if (note != null)
			{
				if (note.previousConnectionId != -1)
				{
					if (note.nextConnectionId != -1)
					{
						return FindNoteBaseType(afterCategory);
					}
					if ((uint)(afterCategory + -1) >= 10u)
					{
						return FindNoteBaseType(afterCategory);
					}
					if (((633u >> (int)(afterCategory + -1)) & 1) == 0)
					{
						return FindNoteBaseType(afterCategory);
					}
					return (afterCategory + -1 == global::Sekai.Live.NoteCategory.Normal) ? global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.Normal : ((afterCategory + -1 == global::Sekai.Live.NoteCategory.Long) ? global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.Normal : ((afterCategory + -1 == global::Sekai.Live.NoteCategory.Connection) ? global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.Normal : ((afterCategory + -1 == global::Sekai.Live.NoteCategory.Flick) ? global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.Friction : ((afterCategory + -1 == global::Sekai.Live.NoteCategory.Friction) ? global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.FrictionHide : ((afterCategory + -1 == global::Sekai.Live.NoteCategory.FrictionHide) ? global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.Friction : ((afterCategory + -1 == global::Sekai.Live.NoteCategory.FrictionLong) ? global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.FrictionHide : ((afterCategory + -1 == global::Sekai.Live.NoteCategory.FrictionHideLong) ? global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.Normal : ((afterCategory + -1 == global::Sekai.Live.NoteCategory.FrictionFlick) ? global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.Normal : global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.GuideEnd))))))));
				}
				return FindNoteBaseType(afterCategory);
			}
			return global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.Base;
		}

		private static void GetLongGuideConvertedCategories(global::Sekai.Live.NoteCategory afterStartNoteCategory, out global::Sekai.Live.NoteCategory afterEndNoteCategory, out global::Sekai.Live.NoteCategory connectedNoteCategory)
		{
			global::Sekai.Live.NoteCategory noteCategory;
			global::Sekai.Live.NoteCategory noteCategory2;
			if ((uint)(afterStartNoteCategory + -1) <= 8u)
			{
				if (((481u >> (int)(afterStartNoteCategory + -1)) & 1) == 0)
				{
					noteCategory = afterStartNoteCategory;
					noteCategory2 = afterStartNoteCategory;
				}
				else
				{
					int num = ((afterStartNoteCategory + -1 == global::Sekai.Live.NoteCategory.Normal) ? 1 : ((afterStartNoteCategory + -1 == global::Sekai.Live.NoteCategory.Long) ? 1 : ((afterStartNoteCategory + -1 == global::Sekai.Live.NoteCategory.Connection) ? 1 : ((afterStartNoteCategory + -1 == global::Sekai.Live.NoteCategory.Flick) ? 1 : ((afterStartNoteCategory + -1 == global::Sekai.Live.NoteCategory.Friction) ? 1 : ((afterStartNoteCategory + -1 == global::Sekai.Live.NoteCategory.FrictionHide) ? 4 : ((afterStartNoteCategory + -1 == global::Sekai.Live.NoteCategory.FrictionLong) ? 5 : ((afterStartNoteCategory + -1 != global::Sekai.Live.NoteCategory.FrictionHideLong) ? 10 : 8))))))));
					noteCategory2 = ((afterStartNoteCategory + -1 == global::Sekai.Live.NoteCategory.Normal) ? global::Sekai.Live.NoteCategory.Connection : ((afterStartNoteCategory + -1 == global::Sekai.Live.NoteCategory.Long) ? global::Sekai.Live.NoteCategory.Connection : ((afterStartNoteCategory + -1 == global::Sekai.Live.NoteCategory.Connection) ? global::Sekai.Live.NoteCategory.Connection : ((afterStartNoteCategory + -1 == global::Sekai.Live.NoteCategory.Flick) ? global::Sekai.Live.NoteCategory.Connection : ((afterStartNoteCategory + -1 == global::Sekai.Live.NoteCategory.Friction) ? global::Sekai.Live.NoteCategory.Connection : ((afterStartNoteCategory + -1 == global::Sekai.Live.NoteCategory.FrictionHide) ? global::Sekai.Live.NoteCategory.Connection : ((afterStartNoteCategory + -1 == global::Sekai.Live.NoteCategory.FrictionLong) ? global::Sekai.Live.NoteCategory.Connection : ((afterStartNoteCategory + -1 != global::Sekai.Live.NoteCategory.FrictionHideLong) ? global::Sekai.Live.NoteCategory.GuideHidden : global::Sekai.Live.NoteCategory.FrictionFlick))))))));
					noteCategory = (global::Sekai.Live.NoteCategory)num;
				}
			}
			else
			{
				noteCategory = afterStartNoteCategory;
				noteCategory2 = afterStartNoteCategory;
			}
			afterEndNoteCategory = noteCategory;
			connectedNoteCategory = noteCategory2;
		}

		private void SetupNoteEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.SetSelectedNoteTypeEvent>(SetSelectedNoteType);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.SetSelectedNoteDirectionEvent>(SetSelectedNoteDirection);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.SetSelectedNoteLineTypeEvent>(SetSelectedNoteLineType);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteSkipEvent>(ChangeNoteSkip);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.RemoveNoteEvent>(RemoveNote);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteTypeEvent>(ChangeNoteType);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.AddNoteListEvent>(AddNoteList);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteLineTypeEvent>(ChangeNoteLineType);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteCategoryEvent>(ChangeNoteCategory);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.SelectCategoryAndAddNoteEvent>(SelectCategoryAndAddNote);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.FlipSelectedNotesHorizontallyEvent>(FlipSelectedNotesHorizontally);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.FlipSelectedNotesVerticallyEvent>(FlipSelectedNotesVertically);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.SetSelectedNoteDataEvent>(SetSelectedNoteData);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteDataEvent>(ChangeNoteData);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.SelectedChangeButtonEvent>(SelectedChangeButton);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedNoteCategoryEvent, global::Sekai.Live.NoteCategory>(GetSelectedNoteCategory);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.GetIsNoteDataSelectedEvent, bool>(GetIsNoteDataSelected);
		}

		private void SelectedChangeButton(global::Sekai.MusicScoreMaker.Ingame.Events.SelectedChangeButtonEvent obj)
		{
			global::System.Collections.Generic.HashSet<int> selectedNoteTargetIdSet = _model.MusicScoreMakerData.SelectedNoteTargetIdSet;
			int count = selectedNoteTargetIdSet.Count;
			if (count == 0)
			{
				return;
			}
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase[] array = new global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase[count];
			global::System.Collections.Generic.HashSet<int>.Enumerator enumerator = selectedNoteTargetIdSet.GetEnumerator();
			long num = 0L;
			int num2 = 0;
			try
			{
				while (enumerator.MoveNext())
				{
					int current = enumerator.Current;
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = _model.MusicScoreMakerData.FindNote(current);
					if (musicScoreNoteBase != null)
					{
						if (array == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (!(musicScoreNoteBase is global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[(nint)num] = musicScoreNoteBase;
						num = (uint)(num2 + 1);
						num2++;
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			// SekaiSL: the rest of the method was lost in the import (game: MusicScoreMakerPresenter.SelectedChangeButton).
			if (num2 == 0)
			{
				return;
			}
			if (num2 != array.Length)
			{
				global::System.Array.Resize(ref array, num2);
			}
			if (!global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsSameNoteGroup(array, _model.MusicScoreMakerData.GetNoteIdCacheOrRebuild(), out global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType groupType))
			{
				return;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.ShowNoteChangeSubWindowEvent());
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.ShowNoteChangeButtonsEvent
			{
				GroupType = groupType,
				SelectedNotes = array
			});
		}

		private void DisposeNoteEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.SetSelectedNoteTypeEvent>(SetSelectedNoteType);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.SetSelectedNoteDirectionEvent>(SetSelectedNoteDirection);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.SetSelectedNoteLineTypeEvent>(SetSelectedNoteLineType);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteSkipEvent>(ChangeNoteSkip);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.RemoveNoteEvent>(RemoveNote);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteTypeEvent>(ChangeNoteType);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.AddNoteListEvent>(AddNoteList);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteLineTypeEvent>(ChangeNoteLineType);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteCategoryEvent>(ChangeNoteCategory);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.SelectCategoryAndAddNoteEvent>(SelectCategoryAndAddNote);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.FlipSelectedNotesHorizontallyEvent>(FlipSelectedNotesHorizontally);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.FlipSelectedNotesVerticallyEvent>(FlipSelectedNotesVertically);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.SetSelectedNoteDataEvent>(SetSelectedNoteData);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteDataEvent>(ChangeNoteData);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.SelectedChangeButtonEvent>(SelectedChangeButton);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedNoteCategoryEvent, global::Sekai.Live.NoteCategory>(GetSelectedNoteCategory);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.GetIsNoteDataSelectedEvent, bool>(GetIsNoteDataSelected);
		}

		private void AddNote(float lane, long ticks)
		{
			if (lane < 0f || (float)global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.LaneCountMinus1 < lane)
			{
				return;
			}
			long num = ticks & ~((long)((ulong)ticks >> 63 << 63) >> 63);
			long maxFocusableTicks = GetMaxFocusableTicks();
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase[] notes = GenerateNote(lane, (num <= maxFocusableTicks) ? num : maxFocusableTicks);
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase[] array = notes;
			if (array != null)
			{
				if (array.Length >= 2 && !Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ValidateLongNoteTicks(new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>(array)))
				{
					return;
				}
				long num2 = ticks & ~((long)((ulong)ticks >> 63 << 63) >> 63);
				global::System.Action redoAction = () =>
				{
					_model.MusicScoreMakerData.AddNoteRange(notes);
					MusicScoreMakerPresenter musicScoreMakerPresenter = this;
					if (musicScoreMakerPresenter == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = notes[0];
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = musicScoreMakerPresenter._model;
					int laneStart = musicScoreNoteBase.laneStart;
					int laneEnd = musicScoreNoteBase.laneEnd;
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = model.MusicScoreMakerData;
					model.LastNoteWidth = laneEnd - laneStart;
					global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCacheOrRebuild = musicScoreMakerData.GetNoteIdCacheOrRebuild();
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase[] array2 = notes;
					if (array2.Length >= 1)
					{
						global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache = musicScoreMakerData._noteIdCache;
						long num3 = 0L;
						int num4 = 0;
						while (true)
						{
							array2[(nint)num3].UpdateConnectedNotes(noteIdCache);
							if (num4 + 1 >= array2.Length)
							{
								break;
							}
							num3 = (uint)(num4 + 1);
							num4++;
						}
					}
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
					Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTicks(notes.Select((global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase n) => n.ticks));
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent());
				};
				global::System.Action undoAction = () =>
				{
					_model.MusicScoreMakerData.RemoveNoteRange(notes);
					Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTicks(notes.Select((global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase n) => n.ticks));
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent());
					bool flag = ShouldCleanupAndCleanupSelectionState();
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent());
				};
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PushUndoableActionAndDoAction(undoAction, redoAction, (num2 <= maxFocusableTicks) ? num2 : maxFocusableTicks, (num2 <= maxFocusableTicks) ? num2 : maxFocusableTicks);
			}
			else
			{
				global::CP.LogUtility.LogError($"ノーツの生成に失敗しました。lane:{lane}, ticks:{((num <= maxFocusableTicks) ? num : maxFocusableTicks)}");
			}
		}

		private static (int laneStart, int laneEnd) GetLaneRangeFromCenterLane(int centerLane, int width = 2)
		{
			int laneCountMinus = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.LaneCountMinus1;
			int num;
			int item;
			if (((centerLane - ((int)((uint)((width < 0) ? (width + 1) : width) >> 1 << 1) >> 1)) & ~((int)((uint)(centerLane - ((int)((uint)((width < 0) ? (width + 1) : width) >> 1 << 1) >> 1)) >> 31 << 31) >> 31)) + width > laneCountMinus)
			{
				num = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.LaneCountMinus1;
				item = (num - width) & ~((int)((uint)(num - width) >> 31 << 31) >> 31);
			}
			else
			{
				int num2 = (centerLane - ((int)((uint)((width < 0) ? (width + 1) : width) >> 1 << 1) >> 1)) & ~((int)((uint)(centerLane - ((int)((uint)((width < 0) ? (width + 1) : width) >> 1 << 1) >> 1)) >> 31 << 31) >> 31);
				num = ((centerLane - ((int)((uint)((width < 0) ? (width + 1) : width) >> 1 << 1) >> 1)) & ~((int)((uint)(centerLane - ((int)((uint)((width < 0) ? (width + 1) : width) >> 1 << 1) >> 1)) >> 31 << 31) >> 31)) + width;
				item = num2;
			}
			(int, int) tuple = default;
			return (laneStart: item, laneEnd: num);
		}

		private global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase[] GenerateNote(float lane, long ticks)
		{
			int newId = _model.MusicScoreMakerData.GetNewId();
			int lastNoteWidth = _model.LastNoteWidth;
			int centerLane;
			if (lane == float.PositiveInfinity)
			{
				centerLane = int.MinValue;
			}
			else
			{
				centerLane = ((lane == lane) ? ((!(lane < 2.1474836E+09f)) ? int.MaxValue : ((lane > -2.1474836E+09f) ? ((int)lane) : int.MinValue)) : 0);
			}
			(int, int) laneRangeFromCenterLane = GetLaneRangeFromCenterLane(centerLane, lastNoteWidth);
			global::Sekai.Live.NoteCategory selectedNoteCategory = _model.SelectedNoteCategory;
			if ((uint)selectedNoteCategory <= 9u)
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase2;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase[] array;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType noteBaseType;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase3;
				switch (selectedNoteCategory)
				{
				case global::Sekai.Live.NoteCategory.Guide:
				{
					long ticks7 = ticks;
					AdjustLongNoteStartTicksToFit(ref ticks7, 240L);
					int newId2 = _model.MusicScoreMakerData.GetNewId();
					musicScoreNoteBase = CreateMusicScoreNoteBase(ticks7, newId, laneRangeFromCenterLane.Item1, laneRangeFromCenterLane.Item2, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.Guide, -1, newId2);
					long maxFocusableTicks7 = GetMaxFocusableTicks();
					long ticks3;
					if (((((ticks7 + 240L) & ~((long)((ulong)(ticks7 + 240L) >> 63 << 63) >> 63)) <= maxFocusableTicks7) ? ((ticks7 + 240L) & ~((long)((ulong)(ticks7 + 240L) >> 63 << 63) >> 63)) : maxFocusableTicks7) > ticks7)
					{
						ticks3 = ((((ticks7 + 240L) & ~((long)((ulong)(ticks7 + 240L) >> 63 << 63) >> 63)) <= maxFocusableTicks7) ? ((ticks7 + 240L) & ~((long)((ulong)(ticks7 + 240L) >> 63 << 63) >> 63)) : maxFocusableTicks7);
					}
					else
					{
						long maxFocusableTicks8 = GetMaxFocusableTicks();
						ticks3 = ((((ticks7 + 1L) & ~((long)((ulong)(ticks7 + 1L) >> 63 << 63) >> 63)) <= maxFocusableTicks8) ? ((ticks7 + 1L) & ~((long)((ulong)(ticks7 + 1L) >> 63 << 63) >> 63)) : maxFocusableTicks8);
					}
					musicScoreNoteBase2 = CreateMusicScoreNoteBase(ticks3, newId2, laneRangeFromCenterLane.Item1, laneRangeFromCenterLane.Item2, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.GuideEnd, newId);
					goto IL_0f38;
				}
				case global::Sekai.Live.NoteCategory.FrictionFlick:
					array = new global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase[1];
					noteBaseType = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.FrictionFlick;
					goto IL_102e;
				case global::Sekai.Live.NoteCategory.FrictionHideLong:
				{
					long ticks4 = ticks;
					AdjustLongNoteStartTicksToFit(ref ticks4, 240L);
					int newId3 = _model.MusicScoreMakerData.GetNewId();
					musicScoreNoteBase = CreateMusicScoreNoteBase(ticks4, newId, laneRangeFromCenterLane.Item1, laneRangeFromCenterLane.Item2, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.FrictionHideLong, -1, newId3);
					long maxFocusableTicks3 = GetMaxFocusableTicks();
					long ticks5;
					if (((((ticks4 + 240L) & ~((long)((ulong)(ticks4 + 240L) >> 63 << 63) >> 63)) <= maxFocusableTicks3) ? ((ticks4 + 240L) & ~((long)((ulong)(ticks4 + 240L) >> 63 << 63) >> 63)) : maxFocusableTicks3) > ticks4)
					{
						ticks5 = ((((ticks4 + 240L) & ~((long)((ulong)(ticks4 + 240L) >> 63 << 63) >> 63)) <= maxFocusableTicks3) ? ((ticks4 + 240L) & ~((long)((ulong)(ticks4 + 240L) >> 63 << 63) >> 63)) : maxFocusableTicks3);
					}
					else
					{
						long maxFocusableTicks4 = GetMaxFocusableTicks();
						ticks5 = ((((ticks4 + 1L) & ~((long)((ulong)(ticks4 + 1L) >> 63 << 63) >> 63)) <= maxFocusableTicks4) ? ((ticks4 + 1L) & ~((long)((ulong)(ticks4 + 1L) >> 63 << 63) >> 63)) : maxFocusableTicks4);
					}
					musicScoreNoteBase2 = CreateMusicScoreNoteBaseWithCategory(ticks5, newId3, laneRangeFromCenterLane.Item1, laneRangeFromCenterLane.Item2, global::Sekai.Live.NoteCategory.FrictionHide, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.FrictionHide, newId);
					goto IL_0f38;
				}
				case global::Sekai.Live.NoteCategory.FrictionLong:
				{
					long ticks6 = ticks;
					AdjustLongNoteStartTicksToFit(ref ticks6, 240L);
					int newId3 = _model.MusicScoreMakerData.GetNewId();
					musicScoreNoteBase = CreateMusicScoreNoteBase(ticks6, newId, laneRangeFromCenterLane.Item1, laneRangeFromCenterLane.Item2, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.FrictionLong, -1, newId3);
					long maxFocusableTicks5 = GetMaxFocusableTicks();
					long ticks5;
					if (((((ticks6 + 240L) & ~((long)((ulong)(ticks6 + 240L) >> 63 << 63) >> 63)) <= maxFocusableTicks5) ? ((ticks6 + 240L) & ~((long)((ulong)(ticks6 + 240L) >> 63 << 63) >> 63)) : maxFocusableTicks5) > ticks6)
					{
						ticks5 = ((((ticks6 + 240L) & ~((long)((ulong)(ticks6 + 240L) >> 63 << 63) >> 63)) <= maxFocusableTicks5) ? ((ticks6 + 240L) & ~((long)((ulong)(ticks6 + 240L) >> 63 << 63) >> 63)) : maxFocusableTicks5);
					}
					else
					{
						long maxFocusableTicks6 = GetMaxFocusableTicks();
						ticks5 = ((((ticks6 + 1L) & ~((long)((ulong)(ticks6 + 1L) >> 63 << 63) >> 63)) <= maxFocusableTicks6) ? ((ticks6 + 1L) & ~((long)((ulong)(ticks6 + 1L) >> 63 << 63) >> 63)) : maxFocusableTicks6);
					}
					musicScoreNoteBase2 = CreateMusicScoreNoteBaseWithCategory(ticks5, newId3, laneRangeFromCenterLane.Item1, laneRangeFromCenterLane.Item2, global::Sekai.Live.NoteCategory.Friction, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.Friction, newId);
					goto IL_0f38;
				}
				case global::Sekai.Live.NoteCategory.FrictionHide:
					array = new global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase[1];
					noteBaseType = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.FrictionHide;
					goto IL_102e;
				case global::Sekai.Live.NoteCategory.Friction:
					array = new global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase[1];
					noteBaseType = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.Friction;
					goto IL_102e;
				case global::Sekai.Live.NoteCategory.Flick:
					array = new global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase[1];
					noteBaseType = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.Flick;
					goto IL_102e;
				case global::Sekai.Live.NoteCategory.Long:
				{
					long ticks2 = ticks;
					AdjustLongNoteStartTicksToFit(ref ticks2, 240L);
					int newId2 = _model.MusicScoreMakerData.GetNewId();
					musicScoreNoteBase = CreateMusicScoreNoteBase(ticks2, newId, laneRangeFromCenterLane.Item1, laneRangeFromCenterLane.Item2, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.Long, -1, newId2);
					long maxFocusableTicks = GetMaxFocusableTicks();
					long ticks3;
					if (((((ticks2 + 240L) & ~((long)((ulong)(ticks2 + 240L) >> 63 << 63) >> 63)) <= maxFocusableTicks) ? ((ticks2 + 240L) & ~((long)((ulong)(ticks2 + 240L) >> 63 << 63) >> 63)) : maxFocusableTicks) > ticks2)
					{
						ticks3 = ((((ticks2 + 240L) & ~((long)((ulong)(ticks2 + 240L) >> 63 << 63) >> 63)) <= maxFocusableTicks) ? ((ticks2 + 240L) & ~((long)((ulong)(ticks2 + 240L) >> 63 << 63) >> 63)) : maxFocusableTicks);
					}
					else
					{
						long maxFocusableTicks2 = GetMaxFocusableTicks();
						ticks3 = ((((ticks2 + 1L) & ~((long)((ulong)(ticks2 + 1L) >> 63 << 63) >> 63)) <= maxFocusableTicks2) ? ((ticks2 + 1L) & ~((long)((ulong)(ticks2 + 1L) >> 63 << 63) >> 63)) : maxFocusableTicks2);
					}
					musicScoreNoteBase2 = CreateMusicScoreNoteBase(ticks3, newId2, laneRangeFromCenterLane.Item1, laneRangeFromCenterLane.Item2, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.Normal, newId);
					goto IL_0f38;
				}
				default:
					array = new global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase[1];
					noteBaseType = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.Normal;
					goto IL_102e;
				case global::Sekai.Live.NoteCategory.Connection:
					break;
					IL_102e:
					musicScoreNoteBase3 = CreateMusicScoreNoteBase(ticks, newId, laneRangeFromCenterLane.Item1, laneRangeFromCenterLane.Item2, noteBaseType);
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (musicScoreNoteBase3 != null)
					{
						object obj = musicScoreNoteBase3;
						if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[0] = musicScoreNoteBase3;
					}
					else
					{
						array[0] = musicScoreNoteBase3;
					}
					goto IL_113d;
					IL_113d:
					return array;
					IL_0f38:
					array = new global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase[2];
					if (musicScoreNoteBase == null || musicScoreNoteBase is global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase)
					{
						array[0] = musicScoreNoteBase;
						if (musicScoreNoteBase2 != null)
						{
							if (!(musicScoreNoteBase2 is global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase))
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							array[1] = musicScoreNoteBase2;
						}
						else
						{
							array[1] = musicScoreNoteBase2;
						}
						goto IL_113d;
					}
					throw new global::System.ArrayTypeMismatchException();
				}
			}
			throw new global::System.ArgumentOutOfRangeException();
		}

		private void AdjustLongNoteStartTicksToFit(ref long ticks, long lengthTicks)
		{
			long maxFocusableTicks = GetMaxFocusableTicks();
			long num = maxFocusableTicks - lengthTicks;
			num &= ~((long)((ulong)num >> 63 << 63) >> 63);
			long num2 = ticks;
			long num3 = num2 & ~((long)((ulong)num2 >> 63 << 63) >> 63);
			long maxFocusableTicks2 = GetMaxFocusableTicks();
			ticks = ((((num3 <= maxFocusableTicks2) ? num3 : maxFocusableTicks2) + lengthTicks > maxFocusableTicks) ? num : ((num3 <= maxFocusableTicks2) ? num3 : maxFocusableTicks2));
			if (((((num3 <= maxFocusableTicks2) ? num3 : maxFocusableTicks2) + lengthTicks > maxFocusableTicks) ? num : ((num3 <= maxFocusableTicks2) ? num3 : maxFocusableTicks2)) + lengthTicks <= ((((num3 <= maxFocusableTicks2) ? num3 : maxFocusableTicks2) + lengthTicks > maxFocusableTicks) ? num : ((num3 <= maxFocusableTicks2) ? num3 : maxFocusableTicks2)))
			{
				long num4 = maxFocusableTicks + -1L;
				long num5 = maxFocusableTicks + -1L;
				long num6 = (long)((ulong)num5 >> 63 << 63) >> 63;
				num5 &= ~num6;
				long maxFocusableTicks3 = GetMaxFocusableTicks();
				if (((num5 <= maxFocusableTicks3) ? ((uint)((((ulong)num4 >> 63 != 0L && (ulong)num6 >> 63 == 0L) ? 1 : 0) & 1)) : ((ulong)maxFocusableTicks3 >> 63)) << 63 == 0L)
				{
					ticks = ((num5 <= maxFocusableTicks3) ? num5 : maxFocusableTicks3);
				}
			}
		}

		private global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase CreateMusicScoreNoteBase(long ticks, int noteId, int laneStart, int laneEnd, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType noteBaseType, int previousConnectionId = -1, int nextConnectionId = -1)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			return new global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase(category: model.SelectedNoteCategory, type: model.SelectedNoteType, direction: model.SelectedNoteDirection, id: noteId, ticks: ticks, laneStart: laneStart, laneEnd: laneEnd, speedRatio: 1f, noteLineType: model.SelectedNoteLineType, noteBaseType: noteBaseType, isSkip: model.SelectedIsSkip, previousConnectionId: previousConnectionId, nextConnectionId: nextConnectionId);
		}

		private global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase CreateMusicScoreNoteBaseWithCategory(long ticks, int noteId, int laneStart, int laneEnd, global::Sekai.Live.NoteCategory category, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType noteBaseType, int previousConnectionId = -1, int nextConnectionId = -1)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			return new global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase(direction: model.SelectedNoteDirection, noteLineType: model.SelectedNoteLineType, id: noteId, ticks: ticks, laneStart: laneStart, laneEnd: laneEnd, category: category, type: model.SelectedNoteType, speedRatio: 1f, noteBaseType: noteBaseType, isSkip: model.SelectedIsSkip, previousConnectionId: previousConnectionId, nextConnectionId: nextConnectionId);
		}

		private void RemoveNote(global::Sekai.MusicScoreMaker.Ingame.Events.OnNotePreviewClickEvent obj)
		{
			RemoveNote(obj.NoteId);
		}

		private void RemoveNote(global::Sekai.MusicScoreMaker.Ingame.Events.RemoveNoteEvent obj)
		{
			int noteId = obj.NoteId;
			if (noteId >= 1)
			{
				RemoveNote(noteId);
			}
			else
			{
				RemoveSelectedAndTemporaryNotesAndEventList();
			}
		}

		private void RemoveNote(int noteId)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> removeNoteList = FindRemoveNoteList(noteId);
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = removeNoteList;
			if (list != null && list.Count != 0)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_SCORE_NOTES_DELETE");
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> removeNoteListCopy = removeNoteList.Select((global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase note) => note).ToList();
				global::System.Collections.Generic.HashSet<long> removeTicks = new global::System.Collections.Generic.HashSet<long>(removeNoteListCopy.Select((global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase n) => n.ticks));
				global::System.Collections.Generic.List<int> selectedNoteIdListCopy = new global::System.Collections.Generic.List<int>(_model.MusicScoreMakerData.SelectedNoteIdList);
				global::System.Action redoAction = () =>
				{
					global::System.Collections.Generic.List<int> list3 = new global::System.Collections.Generic.List<int>(removeNoteList.Count);
					global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list4 = removeNoteList;
					int num3 = 0;
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData;
					while (true)
					{
						musicScoreMakerData = _model.MusicScoreMakerData;
						if (num3 >= list4.Count)
						{
							break;
						}
						if (musicScoreMakerData.SelectedNoteIdList.Contains(list4[num3].id))
						{
							global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = removeNoteList[num3];
							if (list3 == null)
							{
								throw new global::System.NullReferenceException();
							}
							list3.Add(musicScoreNoteBase.id);
						}
						list4 = removeNoteList;
						if (list4 == null)
						{
							throw new global::System.NullReferenceException();
						}
						num3++;
					}
					musicScoreMakerData.RemoveSelectedNoteRange(list3);
					RemoveNoteList(removeNoteList);
					Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTicks(removeTicks);
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent());
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent());
				};
				global::System.Action undoAction = () =>
				{
					_model.MusicScoreMakerData.ClearSelectedNotes();
					_model.MusicScoreMakerData.AddSelectedNoteRange(selectedNoteIdListCopy);
					RestoreRemovedNoteList(removeNoteListCopy);
					Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTicks(removeTicks);
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent());
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent());
				};
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list2 = removeNoteListCopy;
				int num = 0;
				long num2 = long.MaxValue;
				while (num < list2.Count)
				{
					if (list2[num].ticks < num2)
					{
						num2 = removeNoteListCopy[num].ticks;
					}
					list2 = removeNoteListCopy;
					num++;
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PushUndoableActionAndDoAction(undoAction, redoAction, (num2 == long.MaxValue) ? (-1L) : num2, (num2 == long.MaxValue) ? (-1L) : num2);
			}
			else
			{
				global::CP.LogUtility.LogError($"削除対象のノーツが見つかりませんでした。noteId:{noteId}");
			}
		}

		private void RestoreRemovedNoteList(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> removeNoteListCopy)
		{
			_model.MusicScoreMakerData.AddNoteRange(removeNoteListCopy);
			foreach (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase item in removeNoteListCopy)
			{
				int previousConnectionId = item.previousConnectionId;
				if (previousConnectionId != -1)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = _model.MusicScoreMakerData.FindNote(previousConnectionId);
					if (musicScoreNoteBase != null)
					{
						musicScoreNoteBase.nextConnectionId = item.id;
					}
				}
				int nextConnectionId = item.nextConnectionId;
				if (nextConnectionId != -1)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase2 = _model.MusicScoreMakerData.FindNote(nextConnectionId);
					if (musicScoreNoteBase2 != null)
					{
						musicScoreNoteBase2.previousConnectionId = item.id;
					}
				}
			}
		}

		private void RemoveNoteList(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> removeNoteList)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCacheOrRebuild = _model.MusicScoreMakerData.GetNoteIdCacheOrRebuild();
			global::System.Collections.Generic.HashSet<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> hashSet = new global::System.Collections.Generic.HashSet<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();
			foreach (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase removeNote in removeNoteList)
			{
				if (!removeNote.IsSingle)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = removeNote.FindStartNote(noteIdCacheOrRebuild);
					if (musicScoreNoteBase != null)
					{
						bool flag = hashSet.Add(musicScoreNoteBase);
					}
				}
			}
			foreach (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase removeNote2 in removeNoteList)
			{
				int previousConnectionId = removeNote2.previousConnectionId;
				if (previousConnectionId != -1)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase2 = _model.MusicScoreMakerData.FindNote(previousConnectionId);
					if (musicScoreNoteBase2 != null)
					{
						musicScoreNoteBase2.nextConnectionId = removeNote2.nextConnectionId;
					}
				}
				int nextConnectionId = removeNote2.nextConnectionId;
				if (nextConnectionId != -1)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase3 = _model.MusicScoreMakerData.FindNote(nextConnectionId);
					if (musicScoreNoteBase3 != null)
					{
						musicScoreNoteBase3.previousConnectionId = removeNote2.previousConnectionId;
					}
				}
			}
			_model.MusicScoreMakerData.RemoveNoteRange(removeNoteList);
			if (hashSet.Count <= 0)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCacheOrRebuild2 = _model.MusicScoreMakerData.GetNoteIdCacheOrRebuild();
			foreach (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase item in hashSet)
			{
				if (_model.MusicScoreMakerData.NoteList.Contains(item))
				{
					item.UpdateConnectedNotes(noteIdCacheOrRebuild2);
				}
			}
		}

		private global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> FindRemoveNoteList(int noteId)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = _model.MusicScoreMakerData.FindNote(noteId);
			if (musicScoreNoteBase != null)
			{
				return FindRemoveNoteListForSingleNote(musicScoreNoteBase);
			}
			global::CP.LogUtility.LogError($"ノーツが見つかりませんでした。{noteId}");
			return null;
		}

		private global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> FindRemoveNoteListForSingleNote(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase targetNote)
		{
			int previousConnectionId = targetNote.previousConnectionId;
			int nextConnectionId = targetNote.nextConnectionId;
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();
			if (previousConnectionId == -1 != (nextConnectionId == -1))
			{
				targetNote.FindConnectedNotes(_model.MusicScoreMakerData.GetNoteIdCacheOrRebuild(), list);
			}
			else
			{
				list.Add(targetNote);
			}
			return list;
		}

		private global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> BuildRemoveNoteListFromSelectedNotes(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> selectedNotes)
		{
			global::System.Collections.Generic.HashSet<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> hashSet = new global::System.Collections.Generic.HashSet<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();
			foreach (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase selectedNote in selectedNotes)
			{
				foreach (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase item in FindRemoveNoteListForSingleNote(selectedNote))
				{
					bool flag = hashSet.Add(item);
				}
			}
			return hashSet.ToList();
		}

		private void ChangeNoteType(global::Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteTypeEvent obj)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = _model.MusicScoreMakerData.NoteList.FirstOrDefault((global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase n) =>
			{
				global::Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteTypeEvent changeNoteTypeEvent = obj;
				return n.id == changeNoteTypeEvent.NoteId;
			});
			if (musicScoreNoteBase != null)
			{
				if (musicScoreNoteBase.previousConnectionId == -1 && musicScoreNoteBase.nextConnectionId == -1)
				{
					ChangeNoteType(obj, musicScoreNoteBase);
					return;
				}
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();
				musicScoreNoteBase.FindConnectedNotes(_model.MusicScoreMakerData.GetNoteIdCacheOrRebuild(), list);
				ChangeNotesType(obj, list);
			}
			else
			{
				global::CP.LogUtility.LogError($"ノーツが見つかりませんでした。id:{obj.NoteId}");
			}
		}

		private void ChangeNotesType(global::Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteTypeEvent obj, [global::JetBrains.Annotations.ItemCanBeNullAttribute] global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteList)
		{
			global::Sekai.Live.NoteType beforeNoteType = noteList.First().type;
			global::Sekai.Live.NoteType noteType = obj.NoteType;
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = noteList;
			global::Sekai.Live.NoteType afterNoteType = noteType;
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType> beforeNoteBaseTypes = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType>(list.Count);
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list2 = noteList;
			for (int num = 0; num < list2.Count; num++)
			{
				beforeNoteBaseTypes.Add(list2[num].noteBaseType);
				list2 = noteList;
			}
			global::System.Action redoAction = () =>
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list4 = noteList;
				for (int num4 = 0; num4 < list4.Count; num4++)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = list4[num4];
					musicScoreNoteBase.type = afterNoteType;
					musicScoreNoteBase.noteBaseType = GetNoteBaseTypeForSingleCategoryChange(musicScoreNoteBase, musicScoreNoteBase.category);
					list4 = noteList;
					if (list4 == null)
					{
						throw new global::System.NullReferenceException();
					}
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
				Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTicks(noteList.Select((global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase n) => n.ticks));
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent());
			};
			global::System.Action undoAction = () =>
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list4 = noteList;
				for (int num4 = 0; num4 < list4.Count; num4++)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = list4[num4];
					musicScoreNoteBase.type = beforeNoteType;
					musicScoreNoteBase.noteBaseType = beforeNoteBaseTypes[num4];
					list4 = noteList;
					if (list4 == null)
					{
						throw new global::System.NullReferenceException();
					}
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
				Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTicks(noteList.Select((global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase n) => n.ticks));
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent());
			};
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list3 = noteList;
			int num2 = 0;
			long num3 = long.MaxValue;
			while (num2 < list3.Count)
			{
				if (list3[num2].ticks < num3)
				{
					num3 = noteList[num2].ticks;
				}
				list3 = noteList;
				num2++;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PushUndoableActionAndDoAction(undoAction, redoAction, (num3 == long.MaxValue) ? (-1L) : num3, (num3 == long.MaxValue) ? (-1L) : num3);
		}

		private static void ChangeNoteType(global::Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteTypeEvent obj, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase targetNote)
		{
			global::Sekai.Live.NoteType noteType = obj.NoteType;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = targetNote;
			global::Sekai.Live.NoteType afterNoteType = noteType;
			global::Sekai.Live.NoteType beforeNoteType = musicScoreNoteBase.type;
			global::System.Action redoAction = () =>
			{
				targetNote.type = afterNoteType;
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
				Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTick(targetNote.ticks);
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent());
			};
			global::System.Action undoAction = () =>
			{
				targetNote.type = beforeNoteType;
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
				Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTick(targetNote.ticks);
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent());
			};
			global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
			long ticks = targetNote.ticks;
			instance.PushUndoableActionAndDoAction(undoAction, redoAction, ticks, ticks);
		}

		private void AddNoteList(global::Sekai.MusicScoreMaker.Ingame.Events.AddNoteListEvent obj)
		{
			TryAddNoteList(obj);
		}

		private bool TryAddNoteList(global::Sekai.MusicScoreMaker.Ingame.Events.AddNoteListEvent obj)
		{
			int lane = obj.Lane;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase;
			int newId;
			long ticks;
			long maxFocusableTicks;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCacheOrRebuild;
			if ((uint)lane >> 31 << 31 == 0 && lane <= global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.LaneCountMinus1)
			{
				musicScoreNoteBase = _model.MusicScoreMakerData.NoteList.FirstOrDefault((global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase n) =>
				{
					global::Sekai.MusicScoreMaker.Ingame.Events.AddNoteListEvent addNoteListEvent5 = obj;
					return n.id == addNoteListEvent5.NoteId;
				});
				if (musicScoreNoteBase != null)
				{
					newId = _model.MusicScoreMakerData.GetNewId();
					ticks = obj.Ticks;
					maxFocusableTicks = GetMaxFocusableTicks();
					noteIdCacheOrRebuild = _model.MusicScoreMakerData.GetNoteIdCacheOrRebuild();
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase2 = musicScoreNoteBase.FindStartNote(noteIdCacheOrRebuild);
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase3 = musicScoreNoteBase.FindEndNote(noteIdCacheOrRebuild);
					if (musicScoreNoteBase2 == null || musicScoreNoteBase3 == null)
					{
						goto IL_0290;
					}
					long num = ticks & ~((long)((ulong)ticks >> 63 << 63) >> 63);
					long ticks2 = musicScoreNoteBase2.ticks;
					if (((num <= maxFocusableTicks) ? num : maxFocusableTicks) > ticks2)
					{
						long ticks3 = musicScoreNoteBase3.ticks;
						if (((num <= maxFocusableTicks) ? num : maxFocusableTicks) < ticks3)
						{
							goto IL_0290;
						}
					}
				}
				else
				{
					global::CP.LogUtility.LogError($"ノーツが見つかりませんでした。id:{obj.NoteId}");
				}
			}
			return false;
			IL_0290:
			long num2 = ticks & ~((long)((ulong)ticks >> 63 << 63) >> 63);
			if (!Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CanPlaceNoteAtTicks(_model.MusicScoreMakerData, parentNoteId: musicScoreNoteBase.id, ticks: (num2 <= maxFocusableTicks) ? num2 : maxFocusableTicks))
			{
				return false;
			}
			global::Sekai.MusicScoreMaker.Ingame.Events.AddNoteListEvent addNoteListEvent = obj;
			bool isSkip = addNoteListEvent.IsSkip;
			global::Sekai.Live.NoteCategory noteCategory = addNoteListEvent.NoteCategory;
			if (isSkip)
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase4 = musicScoreNoteBase.FindStartNote(noteIdCacheOrRebuild);
				if (musicScoreNoteBase4 != null)
				{
					global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();
					musicScoreNoteBase4.FindConnectedNotes(noteIdCacheOrRebuild, list);
					if (list.Count >= 1)
					{
						int num3 = 0;
						while (true)
						{
							global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase5 = list[num3];
							if (musicScoreNoteBase5.isSkip)
							{
								long num4 = ticks & ~((long)((ulong)ticks >> 63 << 63) >> 63);
								if (musicScoreNoteBase5.ticks == ((num4 <= maxFocusableTicks) ? num4 : maxFocusableTicks))
								{
									break;
								}
							}
							if (num3 + 1 >= list.Count)
							{
								goto IL_0511;
							}
							num3++;
						}
						return false;
					}
				}
			}
			IL_0511:
			long num5 = ticks & ~((long)((ulong)ticks >> 63 << 63) >> 63);
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			global::Sekai.MusicScoreMaker.Ingame.Events.AddNoteListEvent addNoteListEvent2 = obj;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = model.MusicScoreMakerData;
			int lane2 = addNoteListEvent2.Lane;
			if (!Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CanPlaceConnectionNoteAtTicks(musicScoreMakerData, (num5 <= maxFocusableTicks) ? num5 : maxFocusableTicks, lane2, musicScoreNoteBase.id))
			{
				return false;
			}
			global::Sekai.MusicScoreMaker.Ingame.Events.AddNoteListEvent addNoteListEvent3 = obj;
			(int, int) tuple = GetLaneRangeFromCenterLane(addNoteListEvent3.Lane, _model.LastNoteWidth);
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase6 = musicScoreNoteBase.FindStartNote(noteIdCacheOrRebuild);
			global::Sekai.MusicScoreMaker.Ingame.Events.AddNoteListEvent addNoteListEvent4 = obj;
			if (addNoteListEvent4 == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase newNote = new global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase(type: musicScoreNoteBase6?.type ?? musicScoreNoteBase.type, noteBaseType: FindNoteBaseType(noteCategory), noteLineType: addNoteListEvent4.NoteLineType, id: newId, ticks: (num5 <= maxFocusableTicks) ? num5 : maxFocusableTicks, laneStart: tuple.Item1, laneEnd: tuple.Item2, category: noteCategory, speedRatio: 1f, isSkip: isSkip);
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase previousNote = null;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase nextNote = null;
			musicScoreNoteBase.UpdateConnectedNotes(noteIdCacheOrRebuild);
			switch (noteCategory)
			{
			case global::Sekai.Live.NoteCategory.GuideHidden:
			{
				global::Sekai.Live.NoteCategory category = musicScoreNoteBase.FindStartNote(noteIdCacheOrRebuild).category;
				if ((uint)category <= 7u && (((((uint)(1 << (int)category) >> 1) & 1) << 1) | ((((uint)(1 << (int)category) >> 6) & 3) << 6)) != 0)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase9 = newNote;
					musicScoreNoteBase9.category = global::Sekai.Live.NoteCategory.Hidden;
					musicScoreNoteBase9.noteBaseType = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.HiddenConnection;
					musicScoreNoteBase9.isSkip = false;
				}
				break;
			}
			case global::Sekai.Live.NoteCategory.Connection:
			case global::Sekai.Live.NoteCategory.Hidden:
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase7 = musicScoreNoteBase.FindStartNote(noteIdCacheOrRebuild);
				if (musicScoreNoteBase7 != null && musicScoreNoteBase7.category == global::Sekai.Live.NoteCategory.Guide)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase8 = newNote;
					musicScoreNoteBase8.category = global::Sekai.Live.NoteCategory.GuideHidden;
					musicScoreNoteBase8.noteBaseType = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.GuideHiddenConnection;
					musicScoreNoteBase8.isSkip = false;
				}
				break;
			}
			}
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase[] parentNoteConnectedNotes = musicScoreNoteBase.ConnectedNotes.ToArray();
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase[] array = parentNoteConnectedNotes;
			if (array.Length >= 1)
			{
				long num6 = 0L;
				int num7 = 0;
				while (true)
				{
					long num8 = ticks & ~((long)((ulong)ticks >> 63 << 63) >> 63);
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase10 = array[(nint)num6];
					if (musicScoreNoteBase10.ticks <= ((num8 <= maxFocusableTicks) ? num8 : maxFocusableTicks))
					{
						previousNote = musicScoreNoteBase10;
						if (num7 + 1 >= array.Length)
						{
							break;
						}
						num6 = (uint)(num7 + 1);
						num7++;
						continue;
					}
					nextNote = musicScoreNoteBase10;
					break;
				}
			}
			global::System.Action redoAction = () =>
			{
				_model.MusicScoreMakerData.AddNote(newNote);
				MusicScoreMakerPresenter musicScoreMakerPresenter = this;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase11 = newNote;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model2 = musicScoreMakerPresenter._model;
				int laneStart = musicScoreNoteBase11.laneStart;
				model2.LastNoteWidth = musicScoreNoteBase11.laneEnd - laneStart;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase12 = previousNote;
				if (musicScoreNoteBase12 != null)
				{
					int id = musicScoreNoteBase12.id;
					int id2 = musicScoreNoteBase11.id;
					musicScoreNoteBase11.previousConnectionId = id;
					musicScoreNoteBase12.nextConnectionId = id2;
				}
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase13 = nextNote;
				if (musicScoreNoteBase13 != null)
				{
					int id3 = musicScoreNoteBase13.id;
					int id4 = musicScoreNoteBase11.id;
					musicScoreNoteBase11.nextConnectionId = id3;
					musicScoreNoteBase13.previousConnectionId = id4;
				}
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCacheOrRebuild2 = model2.MusicScoreMakerData.GetNoteIdCacheOrRebuild();
				newNote.UpdateConnectedNotes(noteIdCacheOrRebuild2);
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase[] array2 = parentNoteConnectedNotes;
				if (array2.Length >= 1)
				{
					long num9 = 0L;
					int num10 = 0;
					while (true)
					{
						array2[(nint)num9].UpdateConnectedNotes(noteIdCacheOrRebuild2);
						if (num10 + 1 >= array2.Length)
						{
							break;
						}
						num9 = (uint)(num10 + 1);
						num10++;
					}
				}
				Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTick(newNote.ticks);
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent());
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent());
			};
			global::System.Action undoAction = () =>
			{
				bool flag = _model.MusicScoreMakerData.RemoveNote(newNote);
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase11 = previousNote;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase12 = nextNote;
				if (musicScoreNoteBase11 != null)
				{
					if (musicScoreNoteBase12 != null)
					{
						int id = musicScoreNoteBase12.id;
						int id2 = musicScoreNoteBase11.id;
						musicScoreNoteBase11.nextConnectionId = id;
						musicScoreNoteBase12.previousConnectionId = id2;
					}
					else
					{
						musicScoreNoteBase11.nextConnectionId = -1;
					}
				}
				else if (musicScoreNoteBase12 != null)
				{
					musicScoreNoteBase12.previousConnectionId = -1;
				}
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData2 = _model.MusicScoreMakerData;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCacheOrRebuild2 = musicScoreMakerData2.GetNoteIdCacheOrRebuild();
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase[] array2 = parentNoteConnectedNotes;
				if (array2.Length >= 1)
				{
					global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache = musicScoreMakerData2._noteIdCache;
					long num9 = 0L;
					int num10 = 0;
					while (true)
					{
						array2[(nint)num9].UpdateConnectedNotes(noteIdCache);
						if (num10 + 1 >= array2.Length)
						{
							break;
						}
						num9 = (uint)(num10 + 1);
						num10++;
					}
				}
				Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTick(newNote.ticks);
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent());
				bool flag2 = ShouldCleanupAndCleanupSelectionState();
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent());
			};
			global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
			long ticks4 = newNote.ticks;
			instance.PushUndoableActionAndDoAction(undoAction, redoAction, ticks4, ticks4);
			return true;
		}

		private void ChangeNoteLineType(global::Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteLineTypeEvent obj)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase targetNote = _model.MusicScoreMakerData.NoteList.FirstOrDefault((global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase n) =>
			{
				global::Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteLineTypeEvent changeNoteLineTypeEvent2 = obj;
				return n.id == changeNoteLineTypeEvent2.NoteId;
			});
			global::Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteLineTypeEvent changeNoteLineTypeEvent = obj;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = targetNote;
			if (musicScoreNoteBase != null)
			{
				global::Sekai.Live.NoteLineType afterNoteLineType = changeNoteLineTypeEvent.noteLineType;
				global::Sekai.Live.NoteLineType beforeNoteLineType = musicScoreNoteBase.noteLineType;
				global::System.Action redoAction = () =>
				{
					targetNote.noteLineType = afterNoteLineType;
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
					Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTick(targetNote.ticks);
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent());
				};
				global::System.Action undoAction = () =>
				{
					targetNote.noteLineType = beforeNoteLineType;
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
					Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTick(targetNote.ticks);
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent());
				};
				global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
				long ticks = targetNote.ticks;
				instance.PushUndoableActionAndDoAction(undoAction, redoAction, ticks, ticks);
			}
			else
			{
				global::CP.LogUtility.LogError($"ノーツが見つかりませんでした。id:{changeNoteLineTypeEvent.NoteId}");
			}
		}

		private void ChangeNoteCategory(global::Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteCategoryEvent obj)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase targetNote = _model.MusicScoreMakerData.NoteList.FirstOrDefault((global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase n) =>
			{
				global::Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteCategoryEvent changeNoteCategoryEvent2 = obj;
				return n.id == changeNoteCategoryEvent2.NoteId;
			});
			global::Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteCategoryEvent changeNoteCategoryEvent = obj;
			if (changeNoteCategoryEvent == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = targetNote;
			if (musicScoreNoteBase != null)
			{
				global::Sekai.Live.NoteCategory beforeNoteCategory;
				global::Sekai.Live.NoteCategory noteCategory = (beforeNoteCategory = musicScoreNoteBase.category);
				global::Sekai.Live.NoteCategory noteCategory2 = changeNoteCategoryEvent.NoteCategory;
				global::Sekai.Live.NoteDirection noteDirection = changeNoteCategoryEvent.NoteDirection;
				global::Sekai.Live.NoteCategory afterNoteCategory = noteCategory2;
				global::Sekai.Live.NoteDirection afterNoteDirection = noteDirection;
				global::Sekai.Live.NoteDirection beforeNoteDirection = musicScoreNoteBase.direction;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType beforeNoteBaseType = musicScoreNoteBase.noteBaseType;
				long ticks = musicScoreNoteBase.ticks;
				global::System.Action redoAction;
				global::System.Action undoAction;
				if ((uint)(noteCategory2 + -9) >= 2u && (uint)(noteCategory + -9) > 1u)
				{
					redoAction = () =>
					{
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase3 = targetNote;
						global::Sekai.Live.NoteCategory afterCategory = (musicScoreNoteBase3.category = afterNoteCategory);
						musicScoreNoteBase3.direction = afterNoteDirection;
						musicScoreNoteBase3.noteBaseType = GetNoteBaseTypeForSingleCategoryChange(musicScoreNoteBase3, afterCategory);
						global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
						Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTick(targetNote.ticks);
						global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent());
					};
					undoAction = () =>
					{
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase3 = targetNote;
						musicScoreNoteBase3.category = beforeNoteCategory;
						musicScoreNoteBase3.direction = beforeNoteDirection;
						musicScoreNoteBase3.noteBaseType = beforeNoteBaseType;
						global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
						Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTick(targetNote.ticks);
						global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent());
					};
				}
				else
				{
					global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCacheOrRebuild = _model.MusicScoreMakerData.GetNoteIdCacheOrRebuild();
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase2 = targetNote.FindStartNote(noteIdCacheOrRebuild);
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase endNote = targetNote.FindEndNote(noteIdCacheOrRebuild);
					global::Sekai.Live.NoteCategory noteCategory3 = afterNoteCategory;
					global::Sekai.Live.NoteCategory connectedNoteCategory;
					if ((uint)(noteCategory3 + -1) <= 8u)
					{
						if (((481u >> (int)(noteCategory3 + -1)) & 1) == 0)
						{
							connectedNoteCategory = noteCategory3;
						}
						else
						{
							int num = ((noteCategory3 + -1 == global::Sekai.Live.NoteCategory.Normal) ? 1 : ((noteCategory3 + -1 == global::Sekai.Live.NoteCategory.Long) ? 1 : ((noteCategory3 + -1 == global::Sekai.Live.NoteCategory.Connection) ? 1 : ((noteCategory3 + -1 == global::Sekai.Live.NoteCategory.Flick) ? 1 : ((noteCategory3 + -1 == global::Sekai.Live.NoteCategory.Friction) ? 1 : ((noteCategory3 + -1 == global::Sekai.Live.NoteCategory.FrictionHide) ? 4 : ((noteCategory3 + -1 == global::Sekai.Live.NoteCategory.FrictionLong) ? 5 : ((noteCategory3 + -1 != global::Sekai.Live.NoteCategory.FrictionHideLong) ? 10 : 8))))))));
							connectedNoteCategory = ((noteCategory3 + -1 == global::Sekai.Live.NoteCategory.Normal) ? global::Sekai.Live.NoteCategory.Connection : ((noteCategory3 + -1 == global::Sekai.Live.NoteCategory.Long) ? global::Sekai.Live.NoteCategory.Connection : ((noteCategory3 + -1 == global::Sekai.Live.NoteCategory.Connection) ? global::Sekai.Live.NoteCategory.Connection : ((noteCategory3 + -1 == global::Sekai.Live.NoteCategory.Flick) ? global::Sekai.Live.NoteCategory.Connection : ((noteCategory3 + -1 == global::Sekai.Live.NoteCategory.Friction) ? global::Sekai.Live.NoteCategory.Connection : ((noteCategory3 + -1 == global::Sekai.Live.NoteCategory.FrictionHide) ? global::Sekai.Live.NoteCategory.Connection : ((noteCategory3 + -1 == global::Sekai.Live.NoteCategory.FrictionLong) ? global::Sekai.Live.NoteCategory.Connection : ((noteCategory3 + -1 != global::Sekai.Live.NoteCategory.FrictionHideLong) ? global::Sekai.Live.NoteCategory.GuideHidden : global::Sekai.Live.NoteCategory.FrictionFlick))))))));
							noteCategory3 = (global::Sekai.Live.NoteCategory)num;
						}
					}
					else
					{
						connectedNoteCategory = noteCategory3;
					}
					(global::System.Action, global::System.Action) tuple = ChangeLongNoteCategory(obj, musicScoreNoteBase2, endNote, targetNote, afterNoteCategory, noteCategory3, connectedNoteCategory);
					ticks = musicScoreNoteBase2.ticks;
					global::System.Action item = tuple.Item2;
					redoAction = tuple.Item1;
					undoAction = item;
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PushUndoableActionAndDoAction(undoAction, redoAction, ticks, ticks);
			}
			else
			{
				global::CP.LogUtility.LogError($"ノーツが見つかりませんでした。id:{changeNoteCategoryEvent.NoteId}");
			}
		}

		private (global::System.Action doAction, global::System.Action undoAction) ChangeLongNoteCategory(global::Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteCategoryEvent obj, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase startNote, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase endNote, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase targetNote, global::Sekai.Live.NoteCategory afterStartNoteCategory, global::Sekai.Live.NoteCategory afterEndNoteCategory, global::Sekai.Live.NoteCategory connectedNoteCategory)
		{
			global::Sekai.Live.NoteCategory noteCategory = afterStartNoteCategory;
			global::Sekai.Live.NoteDirection afterStartNoteDirection;
			global::Sekai.Live.NoteDirection afterEndNoteDirection = (afterStartNoteDirection = obj.NoteDirection);
			int num = (((uint)(noteCategory + -1) <= 9u) ? ((noteCategory + -1 == global::Sekai.Live.NoteCategory.Normal) ? 2 : ((noteCategory + -1 != global::Sekai.Live.NoteCategory.Long) ? ((noteCategory + -1 != global::Sekai.Live.NoteCategory.Connection) ? ((noteCategory + -1 != global::Sekai.Live.NoteCategory.Flick) ? ((noteCategory + -1 != global::Sekai.Live.NoteCategory.Friction) ? ((noteCategory + -1 == global::Sekai.Live.NoteCategory.FrictionHide) ? 8 : ((noteCategory + -1 == global::Sekai.Live.NoteCategory.FrictionLong) ? 9 : ((noteCategory + -1 != global::Sekai.Live.NoteCategory.FrictionHideLong) ? ((noteCategory + -1 != global::Sekai.Live.NoteCategory.FrictionFlick) ? 13 : 10) : 0))) : 0) : 0) : 0) : 0)) : 0);
			global::Sekai.Live.NoteCategory noteCategory2 = afterEndNoteCategory;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType afterStartNoteBaseType = (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType)num;
			int num2 = (((uint)(noteCategory2 + -1) <= 9u) ? ((noteCategory2 + -1 == global::Sekai.Live.NoteCategory.Normal) ? 1 : ((noteCategory2 + -1 != global::Sekai.Live.NoteCategory.Long) ? ((noteCategory2 + -1 != global::Sekai.Live.NoteCategory.Connection) ? ((noteCategory2 + -1 == global::Sekai.Live.NoteCategory.Flick) ? 11 : ((noteCategory2 + -1 == global::Sekai.Live.NoteCategory.Friction) ? 12 : ((noteCategory2 + -1 != global::Sekai.Live.NoteCategory.FrictionHide) ? ((noteCategory2 + -1 != global::Sekai.Live.NoteCategory.FrictionLong) ? ((noteCategory2 + -1 != global::Sekai.Live.NoteCategory.FrictionHideLong) ? ((noteCategory2 + -1 != global::Sekai.Live.NoteCategory.FrictionFlick) ? 13 : 0) : 0) : 0) : 0))) : 0) : 0)) : 0);
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = startNote;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType afterEndNoteBaseType = (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType)num2;
			global::Sekai.Live.NoteCategory beforeStartNoteCategory = musicScoreNoteBase.category;
			global::Sekai.Live.NoteDirection beforeStartNoteDirection = musicScoreNoteBase.direction;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType noteBaseType = musicScoreNoteBase.noteBaseType;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase2 = endNote;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType beforeStartNoteBaseType = noteBaseType;
			global::Sekai.Live.NoteCategory beforeEndNoteCategory = musicScoreNoteBase2.category;
			global::Sekai.Live.NoteDirection beforeEndNoteDirection = musicScoreNoteBase2.direction;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType beforeEndNoteBaseType = musicScoreNoteBase2.noteBaseType;
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();
			targetNote.FindConnectedNotes(_model.MusicScoreMakerData.GetNoteIdCacheOrRebuild(), list);
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> connectedNotes = list.OrderBy((global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase note) => note.ticks).ToList();
			bool flag = connectedNotes.Remove(startNote);
			bool flag2 = connectedNotes.Remove(endNote);
			global::System.Collections.Generic.List<global::Sekai.Live.NoteCategory> beforeNotesCategory = connectedNotes.Select((global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase note) => note.category).ToList();
			global::System.Action item = () =>
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase3 = startNote;
				musicScoreNoteBase3.category = afterStartNoteCategory;
				musicScoreNoteBase3.direction = afterStartNoteDirection;
				musicScoreNoteBase3.noteBaseType = afterStartNoteBaseType;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase4 = endNote;
				musicScoreNoteBase4.category = afterEndNoteCategory;
				musicScoreNoteBase4.direction = afterEndNoteDirection;
				musicScoreNoteBase4.noteBaseType = afterEndNoteBaseType;
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list2 = connectedNotes;
				for (int num3 = 0; num3 < list2.Count; num3++)
				{
					list2[num3].category = connectedNoteCategory;
					list2 = connectedNotes;
					if (list2 == null)
					{
						throw new global::System.NullReferenceException();
					}
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
				global::System.Collections.Generic.List<long> workTicksForLongNoteCategoryRecheck = _workTicksForLongNoteCategoryRecheck;
				workTicksForLongNoteCategoryRecheck.Clear();
				workTicksForLongNoteCategoryRecheck.Add(startNote.ticks);
				MusicScoreMakerPresenter musicScoreMakerPresenter = this;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase5 = endNote;
				global::System.Collections.Generic.List<long> workTicksForLongNoteCategoryRecheck2 = musicScoreMakerPresenter._workTicksForLongNoteCategoryRecheck;
				if (workTicksForLongNoteCategoryRecheck2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				workTicksForLongNoteCategoryRecheck2.Add(musicScoreNoteBase5.ticks);
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list3 = connectedNotes;
				int num4 = 0;
				MusicScoreMakerPresenter musicScoreMakerPresenter2;
				while (true)
				{
					musicScoreMakerPresenter2 = this;
					if (num4 >= list3.Count)
					{
						break;
					}
					global::System.Collections.Generic.List<long> workTicksForLongNoteCategoryRecheck3 = musicScoreMakerPresenter2._workTicksForLongNoteCategoryRecheck;
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase6 = list3[num4];
					if (workTicksForLongNoteCategoryRecheck3 == null)
					{
						throw new global::System.NullReferenceException();
					}
					workTicksForLongNoteCategoryRecheck3.Add(musicScoreNoteBase6.ticks);
					list3 = connectedNotes;
					if (list3 == null)
					{
						throw new global::System.NullReferenceException();
					}
					num4++;
				}
				Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTicks(musicScoreMakerPresenter2._workTicksForLongNoteCategoryRecheck);
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent());
			};
			global::System.Action item2 = () =>
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase3 = startNote;
				musicScoreNoteBase3.category = beforeStartNoteCategory;
				musicScoreNoteBase3.direction = beforeStartNoteDirection;
				musicScoreNoteBase3.noteBaseType = beforeStartNoteBaseType;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase4 = endNote;
				musicScoreNoteBase4.category = beforeEndNoteCategory;
				musicScoreNoteBase4.direction = beforeEndNoteDirection;
				musicScoreNoteBase4.noteBaseType = beforeEndNoteBaseType;
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list2 = connectedNotes;
				for (int num3 = 0; num3 < list2.Count; num3++)
				{
					list2[num3].category = beforeNotesCategory[num3];
					list2 = connectedNotes;
					if (list2 == null)
					{
						throw new global::System.NullReferenceException();
					}
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
				global::System.Collections.Generic.List<long> workTicksForLongNoteCategoryRecheck = _workTicksForLongNoteCategoryRecheck;
				workTicksForLongNoteCategoryRecheck.Clear();
				workTicksForLongNoteCategoryRecheck.Add(startNote.ticks);
				MusicScoreMakerPresenter musicScoreMakerPresenter = this;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase5 = endNote;
				global::System.Collections.Generic.List<long> workTicksForLongNoteCategoryRecheck2 = musicScoreMakerPresenter._workTicksForLongNoteCategoryRecheck;
				if (workTicksForLongNoteCategoryRecheck2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				workTicksForLongNoteCategoryRecheck2.Add(musicScoreNoteBase5.ticks);
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list3 = connectedNotes;
				int num4 = 0;
				MusicScoreMakerPresenter musicScoreMakerPresenter2;
				while (true)
				{
					musicScoreMakerPresenter2 = this;
					if (num4 >= list3.Count)
					{
						break;
					}
					global::System.Collections.Generic.List<long> workTicksForLongNoteCategoryRecheck3 = musicScoreMakerPresenter2._workTicksForLongNoteCategoryRecheck;
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase6 = list3[num4];
					if (workTicksForLongNoteCategoryRecheck3 == null)
					{
						throw new global::System.NullReferenceException();
					}
					workTicksForLongNoteCategoryRecheck3.Add(musicScoreNoteBase6.ticks);
					list3 = connectedNotes;
					if (list3 == null)
					{
						throw new global::System.NullReferenceException();
					}
					num4++;
				}
				Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTicks(musicScoreMakerPresenter2._workTicksForLongNoteCategoryRecheck);
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent());
			};
			(global::System.Action, global::System.Action) tuple = default;
			return (doAction: item, undoAction: item2);
		}

		private void SelectCategoryAndAddNote(global::Sekai.MusicScoreMaker.Ingame.Events.SelectCategoryAndAddNoteEvent obj)
		{
			int lane = obj.Lane;
			if ((uint)lane >> 31 << 31 == 0 && lane <= global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.LaneCountMinus1)
			{
				_model.SelectedToolType = obj.NoteCategory;
				AddNote(obj.Lane, obj.Ticks);
				PlayToolTypeToNoteSe();
			}
		}

		private void ClearSelectedList()
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = _model.MusicScoreMakerData;
			global::System.Collections.Generic.List<int> selectedNoteIdList = musicScoreMakerData.SelectedNoteIdList;
			global::System.Collections.Generic.List<int> selectedEventIdList = musicScoreMakerData.SelectedEventIdList;
			if (selectedEventIdList == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (selectedNoteIdList.Count != 0 || selectedEventIdList.Count != 0)
			{
				global::System.Collections.Generic.List<int> selectedTemporaryNoteIdList = selectedNoteIdList.ToList();
				global::System.Collections.Generic.List<int> selectedTemporaryEventIdList = _model.MusicScoreMakerData.SelectedEventIdList.ToList();
				global::System.Action redoAction = () =>
				{
					_model.MusicScoreMakerData.ClearSelectedNotes();
					_model.MusicScoreMakerData.ClearSelectedEvents();
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
				};
				global::System.Action undoAction = () =>
				{
					_model.MusicScoreMakerData.ClearSelectedNotes();
					_model.MusicScoreMakerData.ClearSelectedEvents();
					_model.MusicScoreMakerData.AddSelectedNoteRange(selectedTemporaryNoteIdList);
					_model.MusicScoreMakerData.AddSelectedEventRange(selectedTemporaryEventIdList);
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
				};
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PushUndoableActionAndDoAction(undoAction, redoAction, -1L, -1L, skipEditGuard: true);
			}
		}

		private static global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType FindNoteBaseType(global::Sekai.Live.NoteCategory category)
		{
			if ((uint)category <= 15u)
			{
				return category switch
				{
					global::Sekai.Live.NoteCategory.Normal => global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.Normal, 
					global::Sekai.Live.NoteCategory.Long => global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.Long, 
					global::Sekai.Live.NoteCategory.Connection => global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.Connection, 
					global::Sekai.Live.NoteCategory.Flick => global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.Flick, 
					global::Sekai.Live.NoteCategory.Friction => global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.Friction, 
					global::Sekai.Live.NoteCategory.FrictionHide => global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.FrictionHide, 
					global::Sekai.Live.NoteCategory.FrictionLong => global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.FrictionLong, 
					global::Sekai.Live.NoteCategory.FrictionHideLong => global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.FrictionHideLong, 
					global::Sekai.Live.NoteCategory.FrictionFlick => global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.FrictionFlick, 
					global::Sekai.Live.NoteCategory.Guide => global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.Guide, 
					global::Sekai.Live.NoteCategory.GuideEnd => global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.GuideEnd, 
					global::Sekai.Live.NoteCategory.GuideHidden => global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.GuideHiddenConnection, 
					global::Sekai.Live.NoteCategory.Combo => global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.LongHoldCombo, 
					global::Sekai.Live.NoteCategory.Hidden => global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.HiddenConnection, 
					global::Sekai.Live.NoteCategory.Skip => global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.Connection, 
					_ => global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.Base, 
				};
			}
			return global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.Base;
		}

		private void SetSelectedNoteType(global::Sekai.MusicScoreMaker.Ingame.Events.SetSelectedNoteTypeEvent obj)
		{
			global::Sekai.Live.NoteType beforeNoteType;
			global::Sekai.Live.NoteType afterNoteType;
			if ((beforeNoteType = _model.SelectedNoteType) != (afterNoteType = obj.NoteType))
			{
				global::System.Action undoAction = () =>
				{
					_model.SelectedNoteType = beforeNoteType;
				};
				global::System.Action redoAction = () =>
				{
					_model.SelectedNoteType = afterNoteType;
				};
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PushUndoableActionAndDoAction(undoAction, redoAction);
			}
		}

		private void SetSelectedNoteDirection(global::Sekai.MusicScoreMaker.Ingame.Events.SetSelectedNoteDirectionEvent obj)
		{
			global::Sekai.Live.NoteDirection beforeNoteDirection;
			global::Sekai.Live.NoteDirection afterNoteDirection;
			if ((beforeNoteDirection = _model.SelectedNoteDirection) != (afterNoteDirection = obj.NoteDirection))
			{
				global::System.Action undoAction = () =>
				{
					_model.SelectedNoteDirection = beforeNoteDirection;
				};
				global::System.Action redoAction = () =>
				{
					_model.SelectedNoteDirection = afterNoteDirection;
				};
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PushUndoableActionAndDoAction(undoAction, redoAction);
			}
		}

		private void SetSelectedNoteLineType(global::Sekai.MusicScoreMaker.Ingame.Events.SetSelectedNoteLineTypeEvent obj)
		{
			global::Sekai.Live.NoteLineType beforeNoteLineType;
			global::Sekai.Live.NoteLineType afterNoteLineType;
			if ((beforeNoteLineType = _model.SelectedNoteLineType) != (afterNoteLineType = obj.NoteLineType))
			{
				global::System.Action undoAction = () =>
				{
					_model.SelectedNoteLineType = beforeNoteLineType;
				};
				global::System.Action redoAction = () =>
				{
					_model.SelectedNoteLineType = afterNoteLineType;
				};
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PushUndoableActionAndDoAction(undoAction, redoAction);
			}
		}

		private void ChangeNoteSkip(global::Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteSkipEvent obj)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase targetNote = _model.MusicScoreMakerData.NoteList.FirstOrDefault((global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase n) =>
			{
				global::Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteSkipEvent changeNoteSkipEvent2 = obj;
				return n.id == changeNoteSkipEvent2.NoteId;
			});
			global::Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteSkipEvent changeNoteSkipEvent = obj;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = targetNote;
			if (musicScoreNoteBase != null)
			{
				bool afterIsSkip = changeNoteSkipEvent.IsSkip;
				bool beforeIsSkip = musicScoreNoteBase.isSkip;
				global::System.Action redoAction = () =>
				{
					targetNote.isSkip = afterIsSkip;
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
				};
				global::System.Action undoAction = () =>
				{
					targetNote.isSkip = beforeIsSkip;
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
				};
				global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
				long ticks = targetNote.ticks;
				instance.PushUndoableActionAndDoAction(undoAction, redoAction, ticks, ticks);
			}
			else
			{
				global::CP.LogUtility.LogError($"ノーツが見つかりませんでした。id:{changeNoteSkipEvent.NoteId}");
			}
		}

		private void FlipSelectedNotesHorizontally(global::Sekai.MusicScoreMaker.Ingame.Events.FlipSelectedNotesHorizontallyEvent obj)
		{
			global::System.Collections.Generic.HashSet<int> selectedNoteTargetIdSet = _model.MusicScoreMakerData.SelectedNoteTargetIdSet;
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();
			foreach (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase note in _model.MusicScoreMakerData.NoteList)
			{
				if (selectedNoteTargetIdSet.Contains(note.id))
				{
					list.Add(note);
				}
			}
			if (list.Count != 0)
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> selectedNormalNoteList = FindSelectedNoteList(list);
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> allSelectedLongNoteList = FindSelectedLongNoteList(list, selectedNoteTargetIdSet, isOnlyStartNote: true);
				global::System.Action action = () =>
				{
					global::System.Collections.Generic.HashSet<long> hashSet = new global::System.Collections.Generic.HashSet<long>();
					foreach (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase item in selectedNormalNoteList)
					{
						bool flag = hashSet.Add(item.ticks);
						FlipNoteLanePosition(item);
						FlipNoteDirection(item);
					}
					foreach (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase item2 in allSelectedLongNoteList)
					{
						foreach (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase connectedNote in item2.ConnectedNotes)
						{
							bool flag2 = hashSet.Add(connectedNote.ticks);
							FlipNoteLanePosition(connectedNote);
							FlipNoteDirection(connectedNote);
						}
					}
					_model.MusicScoreMakerData.MarkDrawingOrderDirty();
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
					Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTicks(hashSet);
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent());
				};
				long num4;
				if (list.Count >= 1)
				{
					int num = 0;
					long num2 = long.MaxValue;
					long ticks;
					while (true)
					{
						ticks = list[num].ticks;
						if (num + 1 >= list.Count)
						{
							break;
						}
						int num3 = num + 1;
						num2 = ((ticks >= num2) ? num2 : ticks);
						num = num3;
					}
					num4 = ((((ticks >= num2) ? num2 : ticks) == long.MaxValue) ? (-1L) : ((ticks >= num2) ? num2 : ticks));
				}
				else
				{
					num4 = -1L;
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PushUndoableActionAndDoAction(action, action, num4, num4);
			}
			else
			{
				global::CP.LogUtility.LogError("選択中のノーツがありません。");
			}
		}

		private void FlipNoteDirection(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase note)
		{
			switch (note.direction)
			{
			case global::Sekai.Live.NoteDirection.Right:
				note.direction = global::Sekai.Live.NoteDirection.Left;
				break;
			case global::Sekai.Live.NoteDirection.Left:
				note.direction = global::Sekai.Live.NoteDirection.Right;
				break;
			}
		}

		private static void FlipNoteLanePosition(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase note)
		{
			int laneStart = note.laneStart;
			int laneEnd = note.laneEnd;
			int laneCount = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.LaneCount;
			note.laneStart = laneCount + -1 - laneEnd;
			note.laneEnd = laneCount + -1 - laneStart;
		}

		private void FlipSelectedNotesVertically(global::Sekai.MusicScoreMaker.Ingame.Events.FlipSelectedNotesVerticallyEvent obj)
		{
			global::System.Collections.Generic.HashSet<int> selectedNoteTargetIdSet = _model.MusicScoreMakerData.SelectedNoteTargetIdSet;
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();
			foreach (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase note in _model.MusicScoreMakerData.NoteList)
			{
				if (selectedNoteTargetIdSet.Contains(note.id))
				{
					list.Add(note);
				}
			}
			if (list.Count != 0)
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> selectedNormalNoteList = FindSelectedNoteList(list);
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> allSelectedLongNoteList = FindSelectedLongNoteList(list, selectedNoteTargetIdSet, isOnlyStartNote: true);
				long minTicks = long.MaxValue;
				long maxTicks = long.MinValue;
				foreach (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase item in list)
				{
					long ticks = item.ticks;
					if (ticks < minTicks)
					{
						minTicks = ticks;
					}
					if (ticks > maxTicks)
					{
						maxTicks = ticks;
					}
				}
				global::System.Action action = () =>
				{
					global::System.Collections.Generic.HashSet<long> hashSet = new global::System.Collections.Generic.HashSet<long>();
					foreach (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase item2 in selectedNormalNoteList)
					{
						bool flag = hashSet.Add(item2.ticks);
						MusicScoreMakerPresenter musicScoreMakerPresenter = this;
						long ticks3 = item2.ticks;
						long num5 = minTicks;
						item2.ticks = musicScoreMakerPresenter.ClampTicksToValidRange(maxTicks - ticks3 + num5);
					}
					foreach (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase item3 in allSelectedLongNoteList)
					{
						foreach (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase connectedNote in item3.ConnectedNotes)
						{
							bool flag2 = hashSet.Add(connectedNote.ticks);
							MusicScoreMakerPresenter musicScoreMakerPresenter2 = this;
							long ticks4 = connectedNote.ticks;
							long num6 = minTicks;
							long ticks5 = musicScoreMakerPresenter2.ClampTicksToValidRange(maxTicks - ticks4 + num6);
							int previousConnectionId = connectedNote.previousConnectionId;
							int nextConnectionId = connectedNote.nextConnectionId;
							connectedNote.ticks = ticks5;
							connectedNote.previousConnectionId = nextConnectionId;
							connectedNote.nextConnectionId = previousConnectionId;
						}
						global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCacheOrRebuild = _model.MusicScoreMakerData.GetNoteIdCacheOrRebuild();
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = item3.FindStartNote(noteIdCacheOrRebuild);
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase2 = item3.FindEndNote(noteIdCacheOrRebuild);
						if (musicScoreNoteBase2 == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (musicScoreNoteBase == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType noteBaseType = musicScoreNoteBase2.noteBaseType;
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType noteBaseType2 = musicScoreNoteBase.noteBaseType;
						musicScoreNoteBase.noteBaseType = noteBaseType;
						musicScoreNoteBase2.noteBaseType = noteBaseType2;
						global::Sekai.Live.NoteDirection direction = musicScoreNoteBase2.direction;
						global::Sekai.Live.NoteDirection direction2 = musicScoreNoteBase.direction;
						musicScoreNoteBase.direction = direction;
						musicScoreNoteBase2.direction = direction2;
						global::Sekai.Live.NoteCategory category = musicScoreNoteBase2.category;
						global::Sekai.Live.NoteCategory category2 = musicScoreNoteBase.category;
						musicScoreNoteBase.category = category;
						musicScoreNoteBase2.category = category2;
					}
					_model.MusicScoreMakerData.EnsureTicksOrder();
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
					global::System.Collections.Generic.HashSet<long> hashSet2 = new global::System.Collections.Generic.HashSet<long>();
					foreach (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase item4 in selectedNormalNoteList)
					{
						bool flag3 = hashSet2.Add(item4.ticks);
					}
					foreach (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase item5 in allSelectedLongNoteList)
					{
						foreach (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase connectedNote2 in item5.ConnectedNotes)
						{
							bool flag4 = hashSet2.Add(connectedNote2.ticks);
						}
					}
					hashSet.UnionWith(hashSet2);
					Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTicks(hashSet);
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent());
				};
				long num4;
				if (list.Count >= 1)
				{
					int num = 0;
					long num2 = long.MaxValue;
					long ticks2;
					while (true)
					{
						ticks2 = list[num].ticks;
						if (num + 1 >= list.Count)
						{
							break;
						}
						int num3 = num + 1;
						num2 = ((ticks2 >= num2) ? num2 : ticks2);
						num = num3;
					}
					num4 = ((((ticks2 >= num2) ? num2 : ticks2) == long.MaxValue) ? (-1L) : ((ticks2 >= num2) ? num2 : ticks2));
				}
				else
				{
					num4 = -1L;
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PushUndoableActionAndDoAction(action, action, num4, num4);
			}
			else
			{
				global::CP.LogUtility.LogError("選択中のノーツがありません。");
			}
		}

		private static global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> FindSelectedNoteList(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> selectedNoteList)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();
			if (selectedNoteList.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = selectedNoteList[num];
					if (musicScoreNoteBase.IsSingle)
					{
						list.Add(musicScoreNoteBase);
					}
					if (num + 1 >= selectedNoteList.Count)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return list;
		}

		private global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> FindSelectedLongNoteList(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> selectedNoteList, global::System.Collections.Generic.HashSet<int> allSelectedIds, bool isOnlyStartNote = false)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCacheOrRebuild = _model.MusicScoreMakerData.GetNoteIdCacheOrRebuild();
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list2 = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();
			if (selectedNoteList.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = selectedNoteList[num];
					if (musicScoreNoteBase.IsConnectedFirst)
					{
						musicScoreNoteBase.FindConnectedNotes(noteIdCacheOrRebuild, list2);
						if (list2.Count < 1)
						{
							goto IL_017b;
						}
						int num2 = 0;
						while (allSelectedIds.Contains(list2[num2].id))
						{
							if (num2 + 1 >= list2.Count)
							{
								goto IL_017b;
							}
							num2++;
						}
					}
					IL_0215:
					if (num + 1 >= selectedNoteList.Count)
					{
						break;
					}
					num++;
					continue;
					IL_017b:
					global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> connectedNotes = musicScoreNoteBase.ConnectedNotes;
					int count = connectedNotes.Count;
					connectedNotes.Clear();
					if (count > 0)
					{
						connectedNotes = musicScoreNoteBase.ConnectedNotes;
					}
					connectedNotes.AddRange(list2);
					if (isOnlyStartNote)
					{
						list.Add(musicScoreNoteBase);
					}
					else
					{
						list.AddRange(list2);
					}
					goto IL_0215;
				}
				return list;
			}
			return list;
		}

		private void SetSelectedNoteData(global::Sekai.MusicScoreMaker.Ingame.Events.SetSelectedNoteDataEvent obj)
		{
			if (_model.IsEventSettingMode)
			{
				DisableEventSettingModeInternal();
			}
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			global::Sekai.Live.NoteCategory noteCategory = obj.NoteCategory;
			global::Sekai.Live.NoteDirection noteDirection = obj.NoteDirection;
			global::Sekai.Live.NoteType noteType = obj.NoteType;
			global::Sekai.Live.NoteLineType noteLineType = obj.NoteLineType;
			bool isNoteDataSelected = model.IsNoteDataSelected;
			bool isSkip = obj.IsSkip;
			bool flag = !isNoteDataSelected || model.SelectedNoteCategory != noteCategory || model.SelectedNoteDirection != noteDirection || model.SelectedNoteType != noteType || model.SelectedNoteLineType != noteLineType || model.SelectedIsSkip != isSkip;
			model.SelectedEventSettingModeType = null;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model2 = _model;
			if (flag)
			{
				model2.SelectedNoteDirection = noteDirection;
				model2.SelectedNoteLineType = noteLineType;
				model2.SelectedNoteCategory = noteCategory;
				model2.SelectedNoteType = noteType;
				model2.SelectedIsSkip = isSkip;
				model2.IsNoteDataSelected = true;
				if ((uint)noteCategory <= 7u && (((((uint)(1 << (int)noteCategory) >> 1) & 1) << 1) | ((((uint)(1 << (int)noteCategory) >> 6) & 3) << 6)) != 0)
				{
					bool flag2 = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerRuleSlideTutorialUtility.TryShowTutorialSlideIfFirstTime("long");
				}
			}
			else
			{
				model2.IsNoteDataSelected = false;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateButtonSelectionStateEvent());
		}

		private void ChangeNoteData(global::Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteDataEvent obj)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = _model.MusicScoreMakerData;
			global::System.Collections.Generic.List<int> selectedNoteIdList = musicScoreMakerData.SelectedNoteIdList;
			if (selectedNoteIdList.Count != 0)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCacheOrRebuild = musicScoreMakerData.GetNoteIdCacheOrRebuild();
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.NoteDataSnapshot> snapshots = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.NoteDataSnapshot>(selectedNoteIdList.Count);
				global::System.Collections.Generic.HashSet<int> addedNoteIdSet = new global::System.Collections.Generic.HashSet<int>(selectedNoteIdList.Count);
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> connectedNotesBuffer = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>(16);
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ConnectedNoteTypeChangeInfo> connectedNotesForTypeChange = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ConnectedNoteTypeChangeInfo>();
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ConnectedNoteGuideConversionInfo> connectedNotesForGuideConversion = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ConnectedNoteGuideConversionInfo>();
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> connectedNotesToDeleteForGuideConversion = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();
				CollectSnapshotsForChangeNoteData(selectedNoteIdList, obj, noteIdCacheOrRebuild, snapshots, addedNoteIdSet, connectedNotesBuffer, connectedNotesForTypeChange, connectedNotesForGuideConversion, connectedNotesToDeleteForGuideConversion);
				global::System.Action undoAction = CreateUndoActionForChangeNoteData(snapshots, connectedNotesForTypeChange, connectedNotesForGuideConversion, connectedNotesToDeleteForGuideConversion);
				global::System.Action redoAction = CreateDoActionForChangeNoteData(obj, snapshots, connectedNotesForTypeChange, connectedNotesForGuideConversion, connectedNotesToDeleteForGuideConversion, noteIdCacheOrRebuild, connectedNotesBuffer);
				long num2;
				if (selectedNoteIdList.Count >= 1)
				{
					int num = 0;
					num2 = long.MaxValue;
					while (true)
					{
						if (noteIdCacheOrRebuild.TryGetValue(selectedNoteIdList[num], out var value))
						{
							long ticks = value.ticks;
							num2 = ((ticks >= num2) ? num2 : ticks);
						}
						if (num + 1 >= selectedNoteIdList.Count)
						{
							break;
						}
						num++;
					}
					if (num2 == long.MaxValue)
					{
						num2 = -1L;
					}
				}
				else
				{
					num2 = -1L;
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PushUndoableActionAndDoAction(undoAction, redoAction, num2, num2);
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.HideNoteChangeSubWindowEvent());
			}
			else
			{
				global::CP.LogUtility.LogError("選択中のノーツがありません。");
			}
		}

		private void CollectSnapshotsForChangeNoteData(global::System.Collections.Generic.List<int> selectedNoteIdList, global::Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteDataEvent obj, global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.NoteDataSnapshot> snapshots, global::System.Collections.Generic.HashSet<int> addedNoteIdSet, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> connectedNotesBuffer, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ConnectedNoteTypeChangeInfo> connectedNotesForTypeChange, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ConnectedNoteGuideConversionInfo> connectedNotesForGuideConversion, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> connectedNotesToDeleteForGuideConversion)
		{
			if (selectedNoteIdList.Count < 1)
			{
				return;
			}
			int num = 0;
			int num2;
			while (true)
			{
				num2 = selectedNoteIdList[num];
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = _model.MusicScoreMakerData.FindNote(num2);
				if (musicScoreNoteBase == null)
				{
					break;
				}
				global::Sekai.Live.NoteCategory category = musicScoreNoteBase.category;
				global::Sekai.Live.NoteCategory noteCategory = obj.NoteCategory;
				if (((uint)(category + -9) >= 2u && (uint)(noteCategory + -9) > 1u) || obj.NoteCategory == global::Sekai.Live.NoteCategory.GuideEnd)
				{
					if (musicScoreNoteBase.previousConnectionId != -1)
					{
						global::Sekai.Live.NoteType type = musicScoreNoteBase.type;
						global::Sekai.Live.NoteType noteType = obj.NoteType;
						if (type != noteType)
						{
							if (noteType != global::Sekai.Live.NoteType.Critical || musicScoreNoteBase.nextConnectionId != -1)
							{
								CollectSnapshotsForTypeChange(musicScoreNoteBase, AddSnapshot, noteIdCache, connectedNotesBuffer, connectedNotesForTypeChange);
								goto IL_0380;
							}
							goto IL_0322;
						}
					}
					else if (musicScoreNoteBase.nextConnectionId != -1 && musicScoreNoteBase.type != obj.NoteType)
					{
						CollectSnapshotsForTypeChange(musicScoreNoteBase, AddSnapshot, noteIdCache, connectedNotesBuffer, connectedNotesForTypeChange);
						goto IL_0380;
					}
					global::Sekai.Live.NoteCategory noteCategory2 = obj.NoteCategory;
					if (noteCategory2 != global::Sekai.Live.NoteCategory.GuideHidden)
					{
						if (noteCategory2 != global::Sekai.Live.NoteCategory.GuideEnd || musicScoreNoteBase.category == global::Sekai.Live.NoteCategory.GuideEnd)
						{
							goto IL_0322;
						}
					}
					else if (musicScoreNoteBase.category == global::Sekai.Live.NoteCategory.GuideHidden)
					{
						goto IL_0322;
					}
				}
				else
				{
					CollectSnapshotsForGuideConversion(musicScoreNoteBase, num2, noteIdCache, AddSnapshot, connectedNotesBuffer, connectedNotesForGuideConversion, connectedNotesToDeleteForGuideConversion, obj.NoteCategory);
				}
				IL_0380:
				if (num + 1 >= selectedNoteIdList.Count)
				{
					return;
				}
				num++;
				continue;
				IL_0322:
				AddSnapshot(musicScoreNoteBase);
				goto IL_0380;
			}
			global::CP.LogUtility.LogError($"ノーツが見つかりませんでした。id:{num2}");
			void AddSnapshot(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase note)
			{
				if (note != null && addedNoteIdSet.Add(note.id))
				{
					global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.NoteDataSnapshot> list = snapshots;
					global::Sekai.Live.NoteCategory category2 = note.category;
					global::Sekai.Live.NoteDirection direction = note.direction;
					global::Sekai.Live.NoteType type2 = note.type;
					global::Sekai.Live.NoteLineType noteLineType = note.noteLineType;
					bool isSkip = note.isSkip;
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType noteBaseType = note.noteBaseType;
					list.Add(new NoteDataSnapshot
					{
						Note = note,
						Category = category2,
						Direction = direction,
						Type = type2,
						LineType = noteLineType,
						IsSkip = isSkip,
						BaseType = noteBaseType
					});
				}
			}
		}

		private static void CollectSnapshotsForGuideConversion(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase targetNote, int noteId, global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache, global::System.Action<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> addSnapshot, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> connectedNotesBuffer, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ConnectedNoteGuideConversionInfo> connectedNotesForGuideConversion, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> connectedNotesToDeleteForGuideConversion, global::Sekai.Live.NoteCategory afterCategory)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = targetNote.FindStartNote(noteIdCache);
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase2 = targetNote.FindEndNote(noteIdCache);
			if (musicScoreNoteBase != null && musicScoreNoteBase2 != null)
			{
				addSnapshot(musicScoreNoteBase);
				addSnapshot(musicScoreNoteBase2);
				targetNote.FindConnectedNotes(noteIdCache, connectedNotesBuffer);
				if (connectedNotesBuffer.Count < 1)
				{
					return;
				}
				int num = 0;
				while (true)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase3 = connectedNotesBuffer[num];
					int id = musicScoreNoteBase3.id;
					if (id != musicScoreNoteBase.id && id != musicScoreNoteBase2.id)
					{
						if ((uint)(afterCategory + -9) <= 1u && musicScoreNoteBase3.isSkip)
						{
							if (!connectedNotesToDeleteForGuideConversion.Contains(musicScoreNoteBase3))
							{
								connectedNotesToDeleteForGuideConversion.Add(musicScoreNoteBase3);
							}
						}
						else
						{
							global::Sekai.Live.NoteCategory category = musicScoreNoteBase3.category;
							global::Sekai.Live.NoteType type = musicScoreNoteBase3.type;
							global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType noteBaseType = musicScoreNoteBase3.noteBaseType;
							connectedNotesForGuideConversion.Add(new ConnectedNoteGuideConversionInfo
							{
								Note = musicScoreNoteBase3,
								BeforeCategory = category,
								BeforeType = type,
								BeforeBaseType = noteBaseType
							});
						}
					}
					if (num + 1 >= connectedNotesBuffer.Count)
					{
						break;
					}
					num++;
				}
			}
			else
			{
				global::CP.LogUtility.LogError($"ロングノーツの始点/終点が取得できませんでした。id:{noteId}");
			}
		}

		private static void CollectSnapshotsForTypeChange(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase targetNote, global::System.Action<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> addSnapshot, global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> connectedNotesBuffer, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ConnectedNoteTypeChangeInfo> connectedNotesForTypeChange)
		{
			addSnapshot(targetNote);
			targetNote.FindConnectedNotes(noteIdCache, connectedNotesBuffer);
			if (connectedNotesBuffer.Count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = connectedNotesBuffer[num];
				if (musicScoreNoteBase.id != targetNote.id)
				{
					global::Sekai.Live.NoteType type = musicScoreNoteBase.type;
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType noteBaseType = musicScoreNoteBase.noteBaseType;
					connectedNotesForTypeChange.Add(new ConnectedNoteTypeChangeInfo
					{
						Note = musicScoreNoteBase,
						BeforeType = type,
						BeforeBaseType = noteBaseType
					});
				}
				if (num + 1 >= connectedNotesBuffer.Count)
				{
					break;
				}
				num++;
			}
		}

		private static global::System.Action CreateUndoActionForChangeNoteData(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.NoteDataSnapshot> snapshots, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ConnectedNoteTypeChangeInfo> connectedNotesForTypeChange, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ConnectedNoteGuideConversionInfo> connectedNotesForGuideConversion, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> connectedNotesToDeleteForGuideConversion)
		{
			return () =>
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.NoteDataSnapshot> list = snapshots;
				for (int num = 0; num < list.Count; num++)
				{
					NoteDataSnapshot noteDataSnapshot = list[num];
					noteDataSnapshot.Note.direction = noteDataSnapshot.Direction;
					noteDataSnapshot.Note.category = noteDataSnapshot.Category;
					noteDataSnapshot.Note.type = noteDataSnapshot.Type;
					noteDataSnapshot.Note.isSkip = noteDataSnapshot.IsSkip;
					noteDataSnapshot.Note.noteLineType = noteDataSnapshot.LineType;
					noteDataSnapshot.Note.noteBaseType = noteDataSnapshot.BaseType;
					list = snapshots;
					if (list == null)
					{
						throw new global::System.NullReferenceException();
					}
				}
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ConnectedNoteTypeChangeInfo> list2 = connectedNotesForTypeChange;
				for (int num2 = 0; num2 < list2.Count; num2++)
				{
					ConnectedNoteTypeChangeInfo connectedNoteTypeChangeInfo = list2[num2];
					connectedNoteTypeChangeInfo.Note.type = connectedNoteTypeChangeInfo.BeforeType;
					connectedNoteTypeChangeInfo.Note.noteBaseType = connectedNoteTypeChangeInfo.BeforeBaseType;
					list2 = connectedNotesForTypeChange;
					if (list2 == null)
					{
						throw new global::System.NullReferenceException();
					}
				}
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ConnectedNoteGuideConversionInfo> list3 = connectedNotesForGuideConversion;
				for (int num3 = 0; num3 < list3.Count; num3++)
				{
					ConnectedNoteGuideConversionInfo connectedNoteGuideConversionInfo = list3[num3];
					connectedNoteGuideConversionInfo.Note.category = connectedNoteGuideConversionInfo.BeforeCategory;
					connectedNoteGuideConversionInfo.Note.type = connectedNoteGuideConversionInfo.BeforeType;
					connectedNoteGuideConversionInfo.Note.noteBaseType = connectedNoteGuideConversionInfo.BeforeBaseType;
					list3 = connectedNotesForGuideConversion;
					if (list3 == null)
					{
						throw new global::System.NullReferenceException();
					}
				}
				if (connectedNotesToDeleteForGuideConversion.Count >= 1)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreMakerData();
					if (musicScoreMakerData != null)
					{
						global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> dictionary = connectedNotesToDeleteForGuideConversion.ToDictionary((global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase n) => n.id);
						global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list4 = connectedNotesToDeleteForGuideConversion;
						int num4 = 0;
						while (num4 < list4.Count)
						{
							global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = list4[num4];
							global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase2 = musicScoreMakerData.FindNote(musicScoreNoteBase.previousConnectionId);
							if (musicScoreNoteBase2 == null)
							{
								musicScoreNoteBase2 = ((!dictionary.TryGetValue(musicScoreNoteBase.previousConnectionId, out var value)) ? null : value);
							}
							global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase3 = musicScoreMakerData.FindNote(musicScoreNoteBase.nextConnectionId);
							if (musicScoreNoteBase3 != null)
							{
								if (musicScoreNoteBase2 != null)
								{
									goto IL_04f1;
								}
							}
							else
							{
								bool flag = dictionary.TryGetValue(musicScoreNoteBase.nextConnectionId, out var value2);
								if (musicScoreNoteBase2 != null)
								{
									musicScoreNoteBase3 = ((!flag) ? null : value2);
									goto IL_04f1;
								}
								musicScoreNoteBase3 = ((!flag) ? null : value2);
							}
							IL_0511:
							if (musicScoreNoteBase3 != null)
							{
								musicScoreNoteBase3.previousConnectionId = musicScoreNoteBase.id;
							}
							list4 = connectedNotesToDeleteForGuideConversion;
							if (list4 == null)
							{
								throw new global::System.NullReferenceException();
							}
							num4++;
							continue;
							IL_04f1:
							musicScoreNoteBase2.nextConnectionId = musicScoreNoteBase.id;
							goto IL_0511;
						}
						musicScoreMakerData.AddNoteRange(list4);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCacheOrRebuild = musicScoreMakerData.GetNoteIdCacheOrRebuild();
						global::System.Collections.Generic.HashSet<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> hashSet = new global::System.Collections.Generic.HashSet<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();
						global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list5 = connectedNotesToDeleteForGuideConversion;
						for (int num5 = 0; num5 < list5.Count; num5++)
						{
							global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase4 = list5[num5].FindStartNote(noteIdCacheOrRebuild);
							if (musicScoreNoteBase4 != null)
							{
								bool flag2 = hashSet.Add(musicScoreNoteBase4);
							}
							list5 = connectedNotesToDeleteForGuideConversion;
							if (list5 == null)
							{
								throw new global::System.NullReferenceException();
							}
						}
						foreach (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase item in hashSet)
						{
							if (musicScoreMakerData.NoteList.Contains(item))
							{
								item.UpdateConnectedNotes(noteIdCacheOrRebuild);
							}
						}
						Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTicks(connectedNotesToDeleteForGuideConversion.Select((global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase n) => n.ticks));
						global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent());
						global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent());
					}
				}
				AddEditedTicksForNoteDataChange(snapshots, connectedNotesForTypeChange, connectedNotesForGuideConversion);
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
			};
		}

		private static global::System.Action CreateDoActionForChangeNoteData(global::Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteDataEvent obj, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.NoteDataSnapshot> snapshots, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ConnectedNoteTypeChangeInfo> connectedNotesForTypeChange, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ConnectedNoteGuideConversionInfo> connectedNotesForGuideConversion, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> connectedNotesToDeleteForGuideConversion, global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> connectedNotesBuffer)
		{
			return () =>
			{
				global::Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteDataEvent changeNoteDataEvent = obj;
				global::Sekai.Live.NoteCategory noteCategory = changeNoteDataEvent.NoteCategory;
				global::Sekai.Live.NoteDirection noteDirection = changeNoteDataEvent.NoteDirection;
				global::Sekai.Live.NoteType noteType = changeNoteDataEvent.NoteType;
				ApplyNoteChanges(snapshots, noteCategory, noteDirection, noteType, changeNoteDataEvent.NoteLineType, changeNoteDataEvent.IsSkip, noteIdCache, connectedNotesBuffer);
				UpdateConnectedNotesForGuideConversion(connectedNotesForGuideConversion, noteCategory, noteType);
				UpdateConnectedNotesForTypeChange(connectedNotesForTypeChange, noteType);
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = connectedNotesToDeleteForGuideConversion;
				if (list == null)
				{
					throw new global::System.NullReferenceException();
				}
				if ((uint)(noteCategory + -9) <= 1u && list.Count >= 1)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreMakerData();
					if (musicScoreMakerData != null)
					{
						global::System.Collections.Generic.HashSet<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> hashSet = new global::System.Collections.Generic.HashSet<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();
						global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list2 = connectedNotesToDeleteForGuideConversion;
						int num = 0;
						int count;
						while (true)
						{
							count = list2.Count;
							if (num >= count)
							{
								break;
							}
							global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = list2[num].FindStartNote(noteIdCache);
							if (musicScoreNoteBase != null)
							{
								bool flag = hashSet.Add(musicScoreNoteBase);
							}
							list2 = connectedNotesToDeleteForGuideConversion;
							if (list2 == null)
							{
								throw new global::System.NullReferenceException();
							}
							num++;
						}
						global::System.Collections.Generic.HashSet<int> hashSet2 = new global::System.Collections.Generic.HashSet<int>(count);
						global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list3 = connectedNotesToDeleteForGuideConversion;
						int num2 = 0;
						int count2;
						while (true)
						{
							count2 = list3.Count;
							if (num2 >= count2)
							{
								break;
							}
							bool flag2 = hashSet2.Add(list3[num2].id);
							list3 = connectedNotesToDeleteForGuideConversion;
							if (list3 == null)
							{
								throw new global::System.NullReferenceException();
							}
							num2++;
						}
						global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCacheOrRebuild;
						global::System.Collections.Generic.HashSet<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>.Enumerator enumerator;
						if (count2 >= 1)
						{
							int num3 = 0;
							while (true)
							{
								global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase2 = list3[num3];
								int previousConnectionId = musicScoreNoteBase2.previousConnectionId;
								if (previousConnectionId != -1)
								{
									global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase3 = musicScoreMakerData.FindNote(previousConnectionId);
									if (musicScoreNoteBase3 != null)
									{
										int num4 = musicScoreNoteBase2.nextConnectionId;
										if (num4 != -1)
										{
											while (hashSet2.Contains(num4))
											{
												global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase4 = musicScoreMakerData.FindNote(num4);
												if (musicScoreNoteBase4 == null)
												{
													num4 = -1;
													break;
												}
												num4 = musicScoreNoteBase4.nextConnectionId;
												if (num4 == -1)
												{
													break;
												}
											}
										}
										musicScoreNoteBase3.nextConnectionId = num4;
									}
								}
								int nextConnectionId = musicScoreNoteBase2.nextConnectionId;
								if (nextConnectionId != -1)
								{
									global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase5 = musicScoreMakerData.FindNote(nextConnectionId);
									if (musicScoreNoteBase5 != null)
									{
										int num5 = musicScoreNoteBase2.previousConnectionId;
										if (num5 != -1)
										{
											while (hashSet2.Contains(num5))
											{
												global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase6 = musicScoreMakerData.FindNote(num5);
												if (musicScoreNoteBase6 == null)
												{
													num5 = -1;
													break;
												}
												num5 = musicScoreNoteBase6.previousConnectionId;
												if (num5 == -1)
												{
													break;
												}
											}
										}
										musicScoreNoteBase5.previousConnectionId = num5;
									}
								}
								list3 = connectedNotesToDeleteForGuideConversion;
								if (num3 + 1 >= list3.Count)
								{
									break;
								}
								num3++;
							}
							musicScoreMakerData.RemoveNoteRange(list3);
							noteIdCacheOrRebuild = musicScoreMakerData.GetNoteIdCacheOrRebuild();
							enumerator = hashSet.GetEnumerator();
						}
						else
						{
							musicScoreMakerData.RemoveNoteRange(list3);
							noteIdCacheOrRebuild = musicScoreMakerData.GetNoteIdCacheOrRebuild();
							enumerator = hashSet.GetEnumerator();
						}
						try
						{
							while (enumerator.MoveNext())
							{
								global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase current = enumerator.Current;
								if (musicScoreMakerData.NoteList.Contains(current))
								{
									current.UpdateConnectedNotes(noteIdCacheOrRebuild);
								}
							}
						}
						finally
						{
							enumerator.Dispose();
						}
						Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTicks(connectedNotesToDeleteForGuideConversion.Select((global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase n) => n.ticks));
						global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent());
						global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent());
					}
				}
				AddEditedTicksForNoteDataChange(snapshots, connectedNotesForTypeChange, connectedNotesForGuideConversion);
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
			};
		}

		private static void AddEditedTicksForNoteDataChange(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.NoteDataSnapshot> snapshots, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ConnectedNoteTypeChangeInfo> connectedNotesForTypeChange, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ConnectedNoteGuideConversionInfo> connectedNotesForGuideConversion)
		{
			if (snapshots.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTick(snapshots[num].Note.ticks);
					if (num + 1 >= snapshots.Count)
					{
						break;
					}
					num++;
				}
			}
			if (connectedNotesForTypeChange.Count >= 1)
			{
				int num2 = 0;
				while (true)
				{
					Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTick(connectedNotesForTypeChange[num2].Note.ticks);
					if (num2 + 1 >= connectedNotesForTypeChange.Count)
					{
						break;
					}
					num2++;
				}
			}
			if (connectedNotesForGuideConversion.Count < 1)
			{
				return;
			}
			int num3 = 0;
			while (true)
			{
				Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTick(connectedNotesForGuideConversion[num3].Note.ticks);
				if (num3 + 1 >= connectedNotesForGuideConversion.Count)
				{
					break;
				}
				num3++;
			}
		}

		private static void ApplyNoteChanges(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.NoteDataSnapshot> snapshots, global::Sekai.Live.NoteCategory afterCategory, global::Sekai.Live.NoteDirection afterDirection, global::Sekai.Live.NoteType afterType, global::Sekai.Live.NoteLineType afterLineType, bool afterIsSkip, global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> connectedNotesBuffer)
		{
			if (snapshots.Count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				NoteDataSnapshot noteDataSnapshot = snapshots[num];
				if (afterCategory != global::Sekai.Live.NoteCategory.GuideEnd && ((uint)(afterCategory + -9) <= 1u || (uint)(noteDataSnapshot.Category + -9) <= 1u))
				{
					ApplyGuideConversion(noteDataSnapshot.Note, afterCategory, afterDirection, afterType, afterLineType, afterIsSkip, noteIdCache);
				}
				else
				{
					ApplyNormalChange(noteDataSnapshot.Note, afterCategory, afterDirection, afterType, afterLineType, afterIsSkip, noteIdCache, connectedNotesBuffer);
				}
				if (num + 1 >= snapshots.Count)
				{
					break;
				}
				num++;
			}
		}

		private static void ApplyGuideConversion(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase note, global::Sekai.Live.NoteCategory afterCategory, global::Sekai.Live.NoteDirection afterDirection, global::Sekai.Live.NoteType afterType, global::Sekai.Live.NoteLineType afterLineType, bool afterIsSkip, global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = note.FindStartNote(noteIdCache);
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase2 = note.FindEndNote(noteIdCache);
			if (musicScoreNoteBase == null || musicScoreNoteBase2 == null)
			{
				return;
			}
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType noteBaseType;
			global::Sekai.Live.NoteCategory category;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType noteBaseType2;
			if (!((uint)(afterCategory + -1) > 9u))
			{
				switch (afterCategory + -1)
				{
				case global::Sekai.Live.NoteCategory.FrictionHide:
					break;
				case global::Sekai.Live.NoteCategory.FrictionLong:
					noteBaseType = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.FrictionHideLong;
					category = global::Sekai.Live.NoteCategory.FrictionHide;
					noteBaseType2 = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.FrictionHide;
					goto IL_020e;
				case global::Sekai.Live.NoteCategory.FrictionFlick:
					noteBaseType = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.Guide;
					goto IL_0131;
				case global::Sekai.Live.NoteCategory.Guide:
					noteBaseType = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.GuideEnd;
					goto IL_0131;
				default:
					noteBaseType = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.Long;
					category = global::Sekai.Live.NoteCategory.Long;
					noteBaseType2 = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.Normal;
					goto IL_020e;
				case global::Sekai.Live.NoteCategory.Long:
				case global::Sekai.Live.NoteCategory.Connection:
				case global::Sekai.Live.NoteCategory.Flick:
				case global::Sekai.Live.NoteCategory.Friction:
				case global::Sekai.Live.NoteCategory.FrictionHideLong:
					goto IL_016a;
					IL_0131:
					category = global::Sekai.Live.NoteCategory.GuideEnd;
					noteBaseType2 = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.GuideEnd;
					goto IL_020e;
				}
				noteBaseType = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.FrictionLong;
				category = global::Sekai.Live.NoteCategory.Friction;
				noteBaseType2 = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.Friction;
				goto IL_020e;
			}
			IL_016a:
			noteBaseType = musicScoreNoteBase.noteBaseType;
			if (afterCategory != global::Sekai.Live.NoteCategory.Friction)
			{
				if (afterCategory == global::Sekai.Live.NoteCategory.FrictionHide)
				{
					category = global::Sekai.Live.NoteCategory.FrictionHide;
					noteBaseType2 = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.FrictionHide;
					goto IL_020e;
				}
				noteBaseType2 = musicScoreNoteBase2.noteBaseType;
				category = afterCategory;
			}
			else
			{
				noteBaseType2 = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType.Friction;
				category = afterCategory;
			}
			IL_020e:
			musicScoreNoteBase.direction = afterDirection;
			musicScoreNoteBase.category = afterCategory;
			musicScoreNoteBase.type = afterType;
			musicScoreNoteBase.isSkip = afterIsSkip;
			musicScoreNoteBase.noteLineType = afterLineType;
			musicScoreNoteBase.noteBaseType = noteBaseType;
			musicScoreNoteBase2.direction = afterDirection;
			musicScoreNoteBase2.category = category;
			musicScoreNoteBase2.type = afterType;
			musicScoreNoteBase2.isSkip = afterIsSkip;
			musicScoreNoteBase2.noteLineType = afterLineType;
			musicScoreNoteBase2.noteBaseType = noteBaseType2;
		}

		private static void ApplyNormalChange(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase note, global::Sekai.Live.NoteCategory afterCategory, global::Sekai.Live.NoteDirection afterDirection, global::Sekai.Live.NoteType afterType, global::Sekai.Live.NoteLineType afterLineType, bool afterIsSkip, global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> connectedNotesBuffer)
		{
			bool isSkip = note.isSkip;
			note.direction = afterDirection;
			note.category = afterCategory;
			note.type = afterType;
			note.noteLineType = afterLineType;
			note.isSkip = afterIsSkip;
			note.noteBaseType = GetNoteBaseTypeForSingleCategoryChange(note, afterCategory);
			CalcSkipNoteLaneStartEndPosition(isSkip, afterIsSkip, note, noteIdCache, connectedNotesBuffer);
		}

		private static void UpdateConnectedNotesForGuideConversion(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ConnectedNoteGuideConversionInfo> connectedNotesForGuideConversion, global::Sekai.Live.NoteCategory afterCategory, global::Sekai.Live.NoteType afterType)
		{
			if (connectedNotesForGuideConversion.Count == 0)
			{
				return;
			}
			global::Sekai.Live.NoteCategory noteCategory = (((uint)(afterCategory + -1) <= 8u) ? ((((481u >> (int)(afterCategory + -1)) & 1) != 0) ? ((afterCategory + -1 == global::Sekai.Live.NoteCategory.Normal) ? global::Sekai.Live.NoteCategory.Connection : ((afterCategory + -1 == global::Sekai.Live.NoteCategory.Long) ? global::Sekai.Live.NoteCategory.Connection : ((afterCategory + -1 == global::Sekai.Live.NoteCategory.Connection) ? global::Sekai.Live.NoteCategory.Connection : ((afterCategory + -1 == global::Sekai.Live.NoteCategory.Flick) ? global::Sekai.Live.NoteCategory.Connection : ((afterCategory + -1 == global::Sekai.Live.NoteCategory.Friction) ? global::Sekai.Live.NoteCategory.Connection : ((afterCategory + -1 == global::Sekai.Live.NoteCategory.FrictionHide) ? global::Sekai.Live.NoteCategory.Connection : ((afterCategory + -1 == global::Sekai.Live.NoteCategory.FrictionLong) ? global::Sekai.Live.NoteCategory.Connection : ((afterCategory + -1 != global::Sekai.Live.NoteCategory.FrictionHideLong) ? global::Sekai.Live.NoteCategory.GuideHidden : global::Sekai.Live.NoteCategory.FrictionFlick)))))))) : afterCategory) : afterCategory);
			if (connectedNotesForGuideConversion.Count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				ConnectedNoteGuideConversionInfo connectedNoteGuideConversionInfo = connectedNotesForGuideConversion[num];
				connectedNoteGuideConversionInfo.Note.category = noteCategory;
				connectedNoteGuideConversionInfo.Note.type = afterType;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType noteBaseTypeForSingleCategoryChange = GetNoteBaseTypeForSingleCategoryChange(connectedNoteGuideConversionInfo.Note, noteCategory);
				connectedNoteGuideConversionInfo.Note.noteBaseType = noteBaseTypeForSingleCategoryChange;
				if (num + 1 >= connectedNotesForGuideConversion.Count)
				{
					break;
				}
				num++;
			}
		}

		private static void UpdateConnectedNotesForTypeChange(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ConnectedNoteTypeChangeInfo> connectedNotesForTypeChange, global::Sekai.Live.NoteType afterType)
		{
			if (connectedNotesForTypeChange.Count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				ConnectedNoteTypeChangeInfo connectedNoteTypeChangeInfo = connectedNotesForTypeChange[num];
				connectedNoteTypeChangeInfo.Note.type = afterType;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.NoteBaseType noteBaseType = GetNoteBaseTypeForSingleCategoryChange(connectedNoteTypeChangeInfo.Note, connectedNoteTypeChangeInfo.Note.category);
				connectedNoteTypeChangeInfo.Note.noteBaseType = noteBaseType;
				if (num + 1 >= connectedNotesForTypeChange.Count)
				{
					break;
				}
				num++;
			}
		}

		private static void CalcSkipNoteLaneStartEndPosition(bool wasSkip, bool afterIsSkip, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase note, global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> connectedNotesBuffer)
		{
			if (!afterIsSkip && wasSkip)
			{
				(note.laneStart, note.laneEnd) = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcSkipNoteLaneForMusicScoreNoteBase(note, noteIdCache, connectedNotesBuffer);
			}
		}

		private global::Sekai.Live.NoteCategory GetSelectedNoteCategory(global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedNoteCategoryEvent obj)
		{
			return _model.SelectedNoteCategory;
		}

		private bool GetIsNoteDataSelected(global::Sekai.MusicScoreMaker.Ingame.Events.GetIsNoteDataSelectedEvent obj)
		{
			return _model.IsNoteDataSelected;
		}

		private void SetupOperationEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.UndoEvent>(Undo);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.RedoEvent>(Redo);
		}

		private void DisposeOperationEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.UndoEvent>(Undo);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.RedoEvent>(Redo);
		}

		private void Undo(global::Sekai.MusicScoreMaker.Ingame.Events.UndoEvent evt)
		{
			_scrollVelocityTicksPerSecond = 0f;
			_smoothedScrollVelocity = 0f;
			global::System.Func<global::System.Action, bool> editGuard = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.EditGuard;
			if (editGuard != null)
			{
				if (!editGuard(() =>
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Undo();
				}))
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Undo();
				}
			}
			else
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Undo();
			}
		}

		private void Redo(global::Sekai.MusicScoreMaker.Ingame.Events.RedoEvent evt)
		{
			_scrollVelocityTicksPerSecond = 0f;
			_smoothedScrollVelocity = 0f;
			global::System.Func<global::System.Action, bool> editGuard = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.EditGuard;
			if (editGuard != null)
			{
				if (!editGuard(() =>
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Redo();
				}))
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Redo();
				}
			}
			else
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Redo();
			}
		}

		private bool ShouldCleanupAndCleanupSelectionState()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCacheOrRebuild = _model.MusicScoreMakerData.GetNoteIdCacheOrRebuild();
			global::System.Collections.Generic.List<int> selectedNoteIdList = _model.MusicScoreMakerData.SelectedNoteIdList;
			int count = selectedNoteIdList.Count;
			bool flag;
			if (count >= 1)
			{
				global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>(count);
				int num = 0;
				flag = false;
				while (true)
				{
					int num2 = selectedNoteIdList[num];
					if (!noteIdCacheOrRebuild.ContainsKey(num2))
					{
						list.Add(num2);
						flag = true;
					}
					if (count == num + 1)
					{
						break;
					}
					num++;
				}
				if (list.Count >= 1)
				{
					_model.MusicScoreMakerData.RemoveSelectedNoteRange(list);
				}
			}
			else
			{
				flag = false;
			}
			global::System.Collections.Generic.List<int> selectedTemporaryNoteIdList = _model.MusicScoreMakerData.SelectedTemporaryNoteIdList;
			int count2 = selectedTemporaryNoteIdList.Count;
			if (count2 >= 1)
			{
				global::System.Collections.Generic.List<int> list2 = new global::System.Collections.Generic.List<int>(count2);
				int num3 = 0;
				while (true)
				{
					int num4 = selectedTemporaryNoteIdList[num3];
					if (!noteIdCacheOrRebuild.ContainsKey(num4))
					{
						list2.Add(num4);
						flag = true;
					}
					if (count2 == num3 + 1)
					{
						break;
					}
					num3++;
				}
				if (list2.Count >= 1)
				{
					_model.MusicScoreMakerData.RemoveSelectedTemporaryNoteRange(list2);
					if (!flag)
					{
						return false;
					}
					goto IL_02f1;
				}
			}
			if (!flag)
			{
				return false;
			}
			IL_02f1:
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = _model.MusicScoreMakerData;
			if (musicScoreMakerData.SelectedNoteIdList.Count == 0)
			{
				if (musicScoreMakerData.SelectedTemporaryNoteIdList.Count != 0)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
					return true;
				}
				musicScoreMakerData.SelectedTargetOperation = null;
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
				return true;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
			return true;
		}

		private void RegisterAndExecuteOperationAction(global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation operation)
		{
			global::System.Collections.Generic.Dictionary<int, (global::Sekai.MusicScoreMaker.Ingame.Models.NoteOperation before, global::Sekai.MusicScoreMaker.Ingame.Models.NoteOperation after)> operationBeforeAfterNoteData = CalcBeforeAfterNotesData(operation);
			global::System.Collections.Generic.Dictionary<int, (global::Sekai.MusicScoreMaker.Ingame.Models.EventOperation before, global::Sekai.MusicScoreMaker.Ingame.Models.EventOperation after)> operationBeforeAfterEventData = CalcBeforeAfterEventData(operation.deltaTicks);
			long focusTicks = _model.FocusTicks;
			global::System.Collections.Generic.Dictionary<int, (global::Sekai.MusicScoreMaker.Ingame.Models.NoteOperation, global::Sekai.MusicScoreMaker.Ingame.Models.NoteOperation)> dictionary = operationBeforeAfterNoteData;
			long focusTicks2 = focusTicks;
			if (dictionary.Count == 0 && operationBeforeAfterEventData.Count == 0)
			{
				bool flag = ShouldCleanupAndCleanupSelectionState();
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
				return;
			}
			global::System.Action undoAction = () =>
			{
				ApplyOperationData(operationBeforeAfterNoteData, operationBeforeAfterEventData, false, focusTicks2);
			};
			global::System.Action redoAction = () =>
			{
				ApplyOperationData(operationBeforeAfterNoteData, operationBeforeAfterEventData, true, focusTicks2);
			};
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PushUndoableActionAndDoAction(undoAction, redoAction);
			if ((uint)operation.noteTapPosition >> 1 << 1 != 2)
			{
				return;
			}
			using global::System.Collections.Generic.Dictionary<int, (global::Sekai.MusicScoreMaker.Ingame.Models.NoteOperation, global::Sekai.MusicScoreMaker.Ingame.Models.NoteOperation)>.Enumerator enumerator = operationBeforeAfterNoteData.GetEnumerator();
			if (enumerator.MoveNext())
			{
				global::System.Collections.Generic.KeyValuePair<int, (global::Sekai.MusicScoreMaker.Ingame.Models.NoteOperation, global::Sekai.MusicScoreMaker.Ingame.Models.NoteOperation)> current = enumerator.Current;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
				if (model == null)
				{
					throw new global::System.NullReferenceException();
				}
				model.LastNoteWidth = current.Value.Item2.EndLane - current.Value.Item2.StartLane;
			}
		}

		private global::System.Collections.Generic.Dictionary<int, (global::Sekai.MusicScoreMaker.Ingame.Models.NoteOperation before, global::Sekai.MusicScoreMaker.Ingame.Models.NoteOperation after)> CalcBeforeAfterNotesData(global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation selectedTargetOperation)
		{
			global::System.Collections.Generic.Dictionary<int, (global::Sekai.MusicScoreMaker.Ingame.Models.NoteOperation, global::Sekai.MusicScoreMaker.Ingame.Models.NoteOperation)> result = new global::System.Collections.Generic.Dictionary<int, (global::Sekai.MusicScoreMaker.Ingame.Models.NoteOperation, global::Sekai.MusicScoreMaker.Ingame.Models.NoteOperation)>();
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = _model.MusicScoreMakerData;
			global::System.Collections.Generic.List<int> selectedNoteIdList = musicScoreMakerData.SelectedNoteIdList;
			global::System.Collections.Generic.List<int> selectedTemporaryNoteIdList = musicScoreMakerData.SelectedTemporaryNoteIdList;
			int count = selectedNoteIdList.Count;
			if (selectedTemporaryNoteIdList.Count + count != 0)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCacheOrRebuild = musicScoreMakerData.GetNoteIdCacheOrRebuild();
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase;
				if (selectedNoteIdList.Count < 1)
				{
					musicScoreNoteBase = null;
				}
				else
				{
					int num = 0;
					musicScoreNoteBase = null;
					while (true)
					{
						if (noteIdCacheOrRebuild.TryGetValue(selectedNoteIdList[num], out var value))
						{
							while (true)
							{
								if (musicScoreNoteBase != null)
								{
									if (value.ticks < musicScoreNoteBase.ticks)
									{
										musicScoreNoteBase = null;
										continue;
									}
									break;
								}
								musicScoreNoteBase = value;
								break;
							}
						}
						if (num + 1 >= selectedNoteIdList.Count)
						{
							break;
						}
						num++;
					}
				}
				if (selectedTemporaryNoteIdList.Count >= 1)
				{
					int num2 = 0;
					while (true)
					{
						if (noteIdCacheOrRebuild.TryGetValue(selectedTemporaryNoteIdList[num2], out var value2))
						{
							while (true)
							{
								if (musicScoreNoteBase != null)
								{
									if (value2.ticks < musicScoreNoteBase.ticks)
									{
										musicScoreNoteBase = null;
										continue;
									}
									break;
								}
								musicScoreNoteBase = value2;
								break;
							}
						}
						if (num2 + 1 >= selectedTemporaryNoteIdList.Count)
						{
							break;
						}
						num2++;
					}
				}
				long num3 = selectedTargetOperation.deltaTicks;
				if (musicScoreNoteBase != null)
				{
					num3 = ((num3 != 0L) ? (Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateSnapQuantizedTicks(num3, musicScoreNoteBase.ticks) - musicScoreNoteBase.ticks) : 0L);
				}
				global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation selectedTargetOperation2 = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CreateSelectedOperation(selectedTargetOperation.noteTapPosition, selectedTargetOperation.deltaLane, num3);
				if (selectedNoteIdList.Count >= 1)
				{
					int num4 = 0;
					while (true)
					{
						CalcBeforeAfterNoteData(selectedTargetOperation2, selectedNoteIdList[num4], result);
						if (num4 + 1 >= selectedNoteIdList.Count)
						{
							break;
						}
						num4++;
					}
				}
				if (selectedTemporaryNoteIdList.Count < 1)
				{
					return result;
				}
				int num5 = 0;
				while (true)
				{
					CalcBeforeAfterNoteData(selectedTargetOperation2, selectedTemporaryNoteIdList[num5], result);
					if (num5 + 1 >= selectedTemporaryNoteIdList.Count)
					{
						break;
					}
					num5++;
				}
				return result;
			}
			return result;
		}

		private void CalcBeforeAfterNoteData(global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation selectedTargetOperation, int noteId, global::System.Collections.Generic.Dictionary<int, (global::Sekai.MusicScoreMaker.Ingame.Models.NoteOperation before, global::Sekai.MusicScoreMaker.Ingame.Models.NoteOperation after)> result)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = _model.MusicScoreMakerData.FindNote(noteId);
			if (musicScoreNoteBase != null)
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.NoteOperation currentNoteOperation = musicScoreNoteBase.GetCurrentNoteOperation();
				global::Sekai.MusicScoreMaker.Ingame.Models.NoteOperation noteOperation = musicScoreNoteBase.CalcMoveOperation(selectedTargetOperation, _model.MusicScoreMakerData);
				long maxFocusableTicks = GetMaxFocusableTicks();
				noteOperation = new global::Sekai.MusicScoreMaker.Ingame.Models.NoteOperation(noteOperation.Id, noteOperation.StartLane, noteOperation.EndLane, ((noteOperation.Ticks & ~((long)((ulong)noteOperation.Ticks >> 63 << 63) >> 63)) <= maxFocusableTicks) ? (noteOperation.Ticks & ~((long)((ulong)noteOperation.Ticks >> 63 << 63) >> 63)) : maxFocusableTicks);
				if (!(currentNoteOperation == noteOperation))
				{
					(global::Sekai.MusicScoreMaker.Ingame.Models.NoteOperation, global::Sekai.MusicScoreMaker.Ingame.Models.NoteOperation) tuple = default;
					result[noteId] = (currentNoteOperation, noteOperation);
				}
			}
		}

		private global::System.Collections.Generic.Dictionary<int, (global::Sekai.MusicScoreMaker.Ingame.Models.EventOperation before, global::Sekai.MusicScoreMaker.Ingame.Models.EventOperation after)> CalcBeforeAfterEventData(long deltaTicks)
		{
			global::System.Collections.Generic.Dictionary<int, (global::Sekai.MusicScoreMaker.Ingame.Models.EventOperation, global::Sekai.MusicScoreMaker.Ingame.Models.EventOperation)> dictionary = new global::System.Collections.Generic.Dictionary<int, (global::Sekai.MusicScoreMaker.Ingame.Models.EventOperation, global::Sekai.MusicScoreMaker.Ingame.Models.EventOperation)>();
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> eventIdCacheOrRebuild = _model.MusicScoreMakerData.GetEventIdCacheOrRebuild();
			foreach (int item2 in _model.MusicScoreMakerData.SelectedEventTargetIdSet)
			{
				if (eventIdCacheOrRebuild.TryGetValue(item2, out var value))
				{
					long num = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateSnapQuantizedTicks(deltaTicks, value.ticks);
					long num2 = num & ~((long)((ulong)num >> 63 << 63) >> 63);
					long maxFocusableTicks = GetMaxFocusableTicks();
					global::Sekai.MusicScoreMaker.Ingame.Models.EventOperation data = value.GetData();
					int id = value.id;
					global::Sekai.MusicScoreMaker.Ingame.Models.EventOperation item = default;
					item = new global::Sekai.MusicScoreMaker.Ingame.Models.EventOperation(id, (num2 <= maxFocusableTicks) ? num2 : maxFocusableTicks);
					(global::Sekai.MusicScoreMaker.Ingame.Models.EventOperation, global::Sekai.MusicScoreMaker.Ingame.Models.EventOperation) tuple = default;
					dictionary[item2] = (data, item);
				}
			}
			return dictionary;
		}

		private void ApplyOperationData(global::System.Collections.Generic.Dictionary<int, (global::Sekai.MusicScoreMaker.Ingame.Models.NoteOperation before, global::Sekai.MusicScoreMaker.Ingame.Models.NoteOperation after)> noteDataDict, global::System.Collections.Generic.Dictionary<int, (global::Sekai.MusicScoreMaker.Ingame.Models.EventOperation before, global::Sekai.MusicScoreMaker.Ingame.Models.EventOperation after)> eventDataDict, bool useAfter, long focusTicks)
		{
			foreach (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase note in _model.MusicScoreMakerData.NoteList)
			{
				if (noteDataDict.TryGetValue(note.id, out (global::Sekai.MusicScoreMaker.Ingame.Models.NoteOperation, global::Sekai.MusicScoreMaker.Ingame.Models.NoteOperation) value))
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.NoteOperation data = default;
					if (!useAfter)
					{
						(data, _) = value;
					}
					else
					{
						data = value.Item2;
					}
					note.SetData(data);
				}
			}
			foreach (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData in _model.MusicScoreMakerData.MusicScoreEventDataList)
			{
				if (eventDataDict.TryGetValue(musicScoreEventData.id, out (global::Sekai.MusicScoreMaker.Ingame.Models.EventOperation, global::Sekai.MusicScoreMaker.Ingame.Models.EventOperation) value2))
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.EventOperation data2 = default;
					if (!useAfter)
					{
						(data2, _) = value2;
					}
					else
					{
						data2 = value2.Item2;
					}
					musicScoreEventData.SetData(data2);
				}
			}
			_model.MusicScoreMakerData.EnsureTicksOrder();
			SetFocusTicks(focusTicks);
			if (!ShouldCleanupAndCleanupSelectionState())
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
			}
			if (!_model.IsMusicPlaying)
			{
				global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
				global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicPlayTimePreviewEvent updateMusicPlayTimePreviewEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicPlayTimePreviewEvent();
				updateMusicPlayTimePreviewEvent.Ticks = _model.FocusTicks;
				instance.Publish(updateMusicPlayTimePreviewEvent);
				UpdateMusicTimeTextEventFromFocusTicks();
			}
			if (noteDataDict.Count < 1)
			{
				return;
			}
			global::System.Collections.Generic.HashSet<long> hashSet = new global::System.Collections.Generic.HashSet<long>();
			foreach (global::System.Collections.Generic.KeyValuePair<int, (global::Sekai.MusicScoreMaker.Ingame.Models.NoteOperation, global::Sekai.MusicScoreMaker.Ingame.Models.NoteOperation)> item in noteDataDict)
			{
				bool flag = hashSet.Add(item.Value.Item1.Ticks);
				bool flag2 = hashSet.Add(item.Value.Item2.Ticks);
			}
			Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTicks(hashSet);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent());
		}

		private void SetupPreviewEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.OnNotePreviewClickEvent>(OnNotePreviewClick);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.OnNotePreviewDragEvent>(OnNotePreviewDrag);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.OnNotePreviewPointerUpEvent>(OnNotePreviewPointerUp);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicScorePreviewClickEvent>(OnMusicScorePreviewClick);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicScorePreviewDragEvent>(OnMusicScorePreviewDrag);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicScorePreviewPointerUpEvent>(OnMusicScorePreviewPointerUp);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicScorePreviewPointerDownEvent>(OnMusicScorePreviewPointerDown);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.CopySelectedNotesAndEventsEvent>(CopySelectedNotesAndEvents);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.ShowClipboardCacheListEvent>(ShowClipboardCacheList);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.PasteFromClipboardCacheEvent>(PasteFromClipboardCache);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.OnExpandInputDragEvent>(OnExpandInputDrag);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.OnExpandInputPointerUpEvent>(OnExpandInputPointerUp);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.SelectAllConnectedNotesEvent>(SelectAllConnectedNotes);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.SetFocusTicksEvent>(OnSetFocusTicksForAreaSelect);
		}

		private void DisposePreviewEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.OnNotePreviewClickEvent>(OnNotePreviewClick);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.OnNotePreviewDragEvent>(OnNotePreviewDrag);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.OnNotePreviewPointerUpEvent>(OnNotePreviewPointerUp);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicScorePreviewClickEvent>(OnMusicScorePreviewClick);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicScorePreviewDragEvent>(OnMusicScorePreviewDrag);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicScorePreviewPointerUpEvent>(OnMusicScorePreviewPointerUp);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicScorePreviewPointerDownEvent>(OnMusicScorePreviewPointerDown);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.CopySelectedNotesAndEventsEvent>(CopySelectedNotesAndEvents);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.ShowClipboardCacheListEvent>(ShowClipboardCacheList);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.PasteFromClipboardCacheEvent>(PasteFromClipboardCache);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.OnExpandInputDragEvent>(OnExpandInputDrag);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.OnExpandInputPointerUpEvent>(OnExpandInputPointerUp);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.SelectAllConnectedNotesEvent>(SelectAllConnectedNotes);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.SetFocusTicksEvent>(OnSetFocusTicksForAreaSelect);
		}

		private void OnNotePreviewClick(global::Sekai.MusicScoreMaker.Ingame.Events.OnNotePreviewClickEvent obj)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			if (model.IsEditRestricted || model.IsEventSettingMode)
			{
				return;
			}
			if (model.RemoveMode)
			{
				RemoveNote(obj.NoteId);
				return;
			}
			if (model.MusicScoreMakerData.SelectedNoteIdList.Contains(obj.NoteId))
			{
				global::UnityEngine.EventSystems.PointerEventData pointerEventData = obj.PointerEventData;
				if (pointerEventData != null)
				{
					FindNotesAtScreenPosition(pointerEventData.position, _overlappingNotesCache);
				}
				else
				{
					FindOverlappingNotesByTicks(_model.MusicScoreMakerData.FindNote(obj.NoteId), _overlappingNotesCache);
				}
				global::System.Collections.Generic.List<int> overlappingNotesCache = _overlappingNotesCache;
				if (overlappingNotesCache.Count < 2)
				{
					bool flag = _model.MusicScoreMakerData.RemoveSelectedNote(obj.NoteId);
					ResetCycleSelection();
				}
				else
				{
					if (!AreListsEqual(_cycleSelectionNoteIds, overlappingNotesCache))
					{
						global::System.Collections.Generic.List<int> cycleSelectionNoteIds = _cycleSelectionNoteIds;
						cycleSelectionNoteIds.Clear();
						cycleSelectionNoteIds.AddRange(_overlappingNotesCache);
						_cycleSelectionIndex = _cycleSelectionNoteIds.IndexOf(obj.NoteId);
					}
					global::System.Collections.Generic.List<int> cycleSelectionNoteIds2 = _cycleSelectionNoteIds;
					int cycleSelectionIndex = _cycleSelectionIndex;
					int count = cycleSelectionNoteIds2.Count;
					int num = cycleSelectionIndex + 1;
					int num2 = cycleSelectionIndex + 1;
					int num3 = count;
					int num4 = num2;
					_cycleSelectionIndex = num - num3 switch
					{
						0 => 0, 
						-1 => -num4, 
						_ => num4 / num3, 
					} * count;
					int num5 = cycleSelectionIndex + 1;
					int num6 = cycleSelectionIndex + 1;
					int num7 = count;
					int num8 = num6;
					int noteId = cycleSelectionNoteIds2[num5 - num7 switch
					{
						0 => 0, 
						-1 => -num8, 
						_ => num8 / num7, 
					} * count];
					_model.MusicScoreMakerData.ClearSelectedNotes();
					_model.MusicScoreMakerData.ClearSelectedEvents();
					_model.MusicScoreMakerData.AddSelectedNote(noteId);
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_SCORE_NOTES_CHOICE");
				}
			}
			else
			{
				_model.MusicScoreMakerData.ClearSelectedNotes();
				_model.MusicScoreMakerData.ClearSelectedEvents();
				_model.MusicScoreMakerData.AddSelectedNote(obj.NoteId);
				ResetCycleSelection();
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_SCORE_NOTES_CHOICE");
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
		}

		private void FindNotesAtScreenPosition(global::UnityEngine.Vector2 screenPosition, global::System.Collections.Generic.List<int> result)
		{
			result.Clear();
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MusicScoreMaker.Ingame.Views.NotePreview> item in _view.NoteDict)
			{
				if (!(item.Value == null) && item.Value.IsUsing && item.Value.ContainsScreenPoint(screenPosition))
				{
					result.Add(item.Key);
				}
			}
			result.Sort();
		}

		private void FindOverlappingNotesByTicks(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase targetNote, global::System.Collections.Generic.List<int> result)
		{
			result.Clear();
			if (targetNote == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteList = _model.MusicScoreMakerData.NoteList;
			if (noteList.Count >= 1)
			{
				long ticks = targetNote.ticks;
				int num = 0;
				while (true)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = noteList[num];
					long ticks2 = musicScoreNoteBase.ticks;
					if (ticks2 == ticks)
					{
						result.Add(musicScoreNoteBase.id);
					}
					else if (ticks2 > ticks)
					{
						break;
					}
					if (num + 1 < noteList.Count)
					{
						num++;
						continue;
					}
					result.Sort();
					return;
				}
			}
			result.Sort();
		}

		private void ResetCycleSelection()
		{
			global::System.Collections.Generic.List<int> cycleSelectionNoteIds = _cycleSelectionNoteIds;
			_cycleSelectionIndex = 0;
			cycleSelectionNoteIds.Clear();
		}

		private static bool AreListsEqual(global::System.Collections.Generic.List<int> a, global::System.Collections.Generic.List<int> b)
		{
			int count = a.Count;
			if (count == b.Count)
			{
				if (count >= 1)
				{
					int num = 0;
					int num2;
					int num3;
					while (true)
					{
						num2 = a[num];
						num3 = b[num];
						if (num2 != num3)
						{
							return num2 == num3;
						}
						if (num + 1 >= a.Count)
						{
							break;
						}
						num++;
					}
					return num2 == num3;
				}
				return true;
			}
			return false;
		}

		private void OnNotePreviewDrag(global::Sekai.MusicScoreMaker.Ingame.Events.OnNotePreviewDragEvent obj)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			_scrollVelocityTicksPerSecond = 0f;
			_smoothedScrollVelocity = 0f;
			if (model.IsEditRestricted || model.IsEventSettingMode)
			{
				return;
			}
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = model.MusicScoreMakerData;
			if (musicScoreMakerData.SelectedTemporaryNoteIdList.Count == 0)
			{
				if (!musicScoreMakerData.SelectedNoteIdList.Contains(obj.NoteId))
				{
					_model.MusicScoreMakerData.ClearSelectedNotes();
					_model.MusicScoreMakerData.ClearSelectedEvents();
				}
				model = _model;
				_prevDragDeltaTicks = 0L;
				_prevDragDeltaLane = 0;
				_prevDragQuantizedTicks = long.MinValue;
				_dragStartFocusTicks = model.FocusTicks;
			}
			if (!model.MusicScoreMakerData.SelectedTemporaryNoteIdList.Contains(obj.NoteId))
			{
				_model.MusicScoreMakerData.AddSelectedTemporaryNote(obj.NoteId);
			}
			global::UnityEngine.EventSystems.PointerEventData pointerEventData = obj.PointerEventData;
			(int, long) tuple = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CreateNotePreviewDragEventWithTicks(pointerEventData.pressPosition, pointerEventData.position, obj.NoteTapPosition, _view.NotesViewRectTransform, Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewStartTicks(), Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewEndTicks(), pointerEventData);
			global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition noteTapPosition = obj.NoteTapPosition;
			long deltaTicks;
			if (noteTapPosition != global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition.center)
			{
				deltaTicks = tuple.Item2;
			}
			else
			{
				long focusTicks = _model.FocusTicks;
				long dragStartFocusTicks = _dragStartFocusTicks;
				deltaTicks = focusTicks + tuple.Item2 - dragStartFocusTicks;
			}
			int num = ClampDeltaLaneForSelectedNotes(tuple.Item1, noteTapPosition);
			long num2 = ClampDeltaTicksForSelectedNotes(deltaTicks);
			long minTicksFromSelectedNotes = GetMinTicksFromSelectedNotes();
			long num3 = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateSnapQuantizedTicks(num2, minTicksFromSelectedNotes);
			if (num3 != _prevDragQuantizedTicks || num != _prevDragDeltaLane)
			{
				if (num != 0 || num3 != minTicksFromSelectedNotes)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_SCORE_NOTES_MOVE");
				}
				_prevDragQuantizedTicks = num3;
				_prevDragDeltaLane = num;
			}
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model2 = _model;
			_prevDragDeltaTicks = num2;
			model2.MusicScoreMakerData.SelectedTargetOperation = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CreateSelectedOperation(obj.NoteTapPosition, num, num2);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
		}

		private void OnNotePreviewPointerUp(global::Sekai.MusicScoreMaker.Ingame.Events.OnNotePreviewPointerUpEvent obj)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			if (model.IsEditRestricted || model.IsEventSettingMode || obj.IsLongPress)
			{
				return;
			}
			if (obj.IsDragging)
			{
				global::UnityEngine.EventSystems.PointerEventData pointerEventData = obj.PointerEventData;
				(int, long) tuple = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CreateNotePreviewDragEventWithTicks(pointerEventData.pressPosition, pointerEventData.position, obj.NoteTapPosition, _view.NotesViewRectTransform, Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewStartTicks(), Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewEndTicks(), pointerEventData);
				global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition noteTapPosition = obj.NoteTapPosition;
				long deltaTicks;
				if (noteTapPosition != global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition.center)
				{
					deltaTicks = tuple.Item2;
				}
				else
				{
					long focusTicks = _model.FocusTicks;
					long dragStartFocusTicks = _dragStartFocusTicks;
					deltaTicks = focusTicks + tuple.Item2 - dragStartFocusTicks;
				}
				RegisterAndExecuteOperationAction(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CreateSelectedOperation(deltaLane: ClampDeltaLaneForSelectedNotes(tuple.Item1, noteTapPosition), deltaTicks: ClampDeltaTicksForSelectedNotes(deltaTicks), noteTapPosition: obj.NoteTapPosition));
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model2 = _model;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = model2.MusicScoreMakerData;
				if (musicScoreMakerData.SelectedTemporaryNoteIdList.Count >= 1)
				{
					musicScoreMakerData.ClearSelectedTemporaryNotes();
					model2 = _model;
				}
				model2.MusicScoreMakerData.SelectedTargetOperation = null;
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
				_prevDragDeltaTicks = 0L;
				_prevDragDeltaLane = 0;
				_prevDragQuantizedTicks = long.MinValue;
			}
			else
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData2 = model.MusicScoreMakerData;
				if (musicScoreMakerData2.SelectedTemporaryNoteIdList.Count >= 1)
				{
					musicScoreMakerData2.ClearSelectedTemporaryNotes();
					model = _model;
				}
				model.MusicScoreMakerData.SelectedTargetOperation = null;
			}
		}

		private long ClampDeltaTicksForSelectedNotes(long deltaTicks)
		{
			if (deltaTicks != 0L)
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = _model.MusicScoreMakerData;
				if (musicScoreMakerData == null)
				{
					return 0L;
				}
				global::System.Collections.Generic.List<int> selectedNoteIdList = musicScoreMakerData.SelectedNoteIdList;
				int num = 0;
				long num2 = long.MaxValue;
				long num3 = long.MinValue;
				while (num < selectedNoteIdList.Count)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = musicScoreMakerData.FindNote(selectedNoteIdList[num]);
					if (musicScoreNoteBase != null)
					{
						long ticks = musicScoreNoteBase.ticks;
						long num4 = ((ticks >= num2) ? num2 : ticks);
						num3 = ((ticks <= num3) ? num3 : ticks);
						num2 = num4;
					}
					selectedNoteIdList = musicScoreMakerData.SelectedNoteIdList;
					num++;
				}
				global::System.Collections.Generic.List<int> selectedTemporaryNoteIdList = musicScoreMakerData.SelectedTemporaryNoteIdList;
				for (int num5 = 0; num5 < selectedTemporaryNoteIdList.Count; num5++)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase2 = musicScoreMakerData.FindNote(selectedTemporaryNoteIdList[num5]);
					if (musicScoreNoteBase2 != null)
					{
						long ticks2 = musicScoreNoteBase2.ticks;
						long num6 = ((ticks2 >= num2) ? num2 : ticks2);
						num3 = ((ticks2 <= num3) ? num3 : ticks2);
						num2 = num6;
					}
					selectedTemporaryNoteIdList = musicScoreMakerData.SelectedTemporaryNoteIdList;
				}
				if (num2 == long.MaxValue)
				{
					return deltaTicks;
				}
				long maxFocusableTicks = GetMaxFocusableTicks();
				if (0L - num2 > deltaTicks)
				{
					return 0L - num2;
				}
				return (maxFocusableTicks - num3 >= deltaTicks) ? deltaTicks : (maxFocusableTicks - num3);
			}
			return 0L;
		}

		private long GetMinTicksFromSelectedNotes()
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = _model.MusicScoreMakerData;
			if (musicScoreMakerData != null)
			{
				global::System.Collections.Generic.List<int> selectedNoteIdList = musicScoreMakerData.SelectedNoteIdList;
				int num = 0;
				long num2 = long.MaxValue;
				while (num < selectedNoteIdList.Count)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = musicScoreMakerData.FindNote(selectedNoteIdList[num]);
					if (musicScoreNoteBase != null)
					{
						long ticks = musicScoreNoteBase.ticks;
						num2 = ((ticks >= num2) ? num2 : ticks);
					}
					selectedNoteIdList = musicScoreMakerData.SelectedNoteIdList;
					num++;
				}
				global::System.Collections.Generic.List<int> selectedTemporaryNoteIdList = musicScoreMakerData.SelectedTemporaryNoteIdList;
				for (int num3 = 0; num3 < selectedTemporaryNoteIdList.Count; num3++)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase2 = musicScoreMakerData.FindNote(selectedTemporaryNoteIdList[num3]);
					if (musicScoreNoteBase2 != null)
					{
						long ticks2 = musicScoreNoteBase2.ticks;
						num2 = ((ticks2 >= num2) ? num2 : ticks2);
					}
					selectedTemporaryNoteIdList = musicScoreMakerData.SelectedTemporaryNoteIdList;
				}
				return (num2 != long.MaxValue) ? num2 : 0L;
			}
			return 0L;
		}

		private void OnMusicScorePreviewPointerDown(global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicScorePreviewPointerDownEvent obj)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			_scrollVelocityTicksPerSecond = 0f;
			_smoothedScrollVelocity = 0f;
			if (model.AreaSelectMode)
			{
				ClearTemporaryAreaSelection();
			}
			_areaSelectDragMode = AreaSelectDragMode.Undecided;
		}

		private void OnMusicScorePreviewClick(global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicScorePreviewClickEvent obj)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			if (model.IsEditRestricted || model.IsEventSettingMode)
			{
				return;
			}
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = model.MusicScoreMakerData;
			if (musicScoreMakerData.SelectedNoteIdList.Count <= 0)
			{
				if (musicScoreMakerData.SelectedTemporaryNoteIdList.Count >= 1)
				{
					ClearSelectedList();
					return;
				}
				if (model.AreaSelectMode)
				{
					ClearSelectedList();
				}
				SelectedToolTypeAction(obj);
			}
			else
			{
				ClearSelectedList();
			}
		}

		private bool TryGetMusicScoreEventTypeById(int id, out global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType eventType)
		{
			eventType = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.BPM;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = _model.MusicScoreMakerData;
			if (musicScoreMakerData != null)
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> musicScoreEventDataList = musicScoreMakerData.MusicScoreEventDataList;
				if (musicScoreEventDataList == null)
				{
					return false;
				}
				if (musicScoreEventDataList.Count < 1)
				{
					return false;
				}
				int num = 0;
				while (true)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData = musicScoreEventDataList[num];
					if (musicScoreEventData != null && musicScoreEventData.id == id)
					{
						eventType = musicScoreEventData.eventType;
						return true;
					}
					if (num + 1 >= musicScoreEventDataList.Count)
					{
						break;
					}
					num++;
				}
				return false;
			}
			return false;
		}

		private global::System.Action GenerateSelectCategoryAndAddNoteEventAction(global::UnityEngine.EventSystems.PointerEventData pointerEventData, Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ToolType noteCategory)
		{
			(long, int) tuple = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcPressTicksAndLane(pointerEventData, _view.NotesViewRectTransform);
			var (ticks, lane) = tuple;
			if ((uint)tuple.Item2 >> 31 << 31 == 0)
			{
				if (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.LaneCountMinus1 < tuple.Item2)
				{
					return null;
				}
				return () =>
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.SelectCategoryAndAddNoteEvent
					{
						Lane = lane,
						Ticks = ticks,
						NoteCategory = noteCategory
					});
				};
			}
			return null;
		}

		private void OnMusicScorePreviewDrag(global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicScorePreviewDragEvent obj)
		{
			global::UnityEngine.EventSystems.PointerEventData eventData = obj.EventData;
			if (eventData != null)
			{
				_musicScorePreviewDragPointerEventData = eventData;
				if (_model.IsEventSettingMode)
				{
					if (_musicScorePreviewDragPointerEventData != null)
					{
						DragScroll();
					}
					return;
				}
			}
			global::UnityEngine.EventSystems.PointerEventData musicScorePreviewDragPointerEventData = _musicScorePreviewDragPointerEventData;
			if (musicScorePreviewDragPointerEventData == null)
			{
				return;
			}
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			if (model.IsEventSettingMode)
			{
				DragScroll();
				return;
			}
			if (!model.AreaSelectMode)
			{
				DragScroll();
				return;
			}
			if (model.IsMusicPlaying)
			{
				DragScroll();
				return;
			}
			AreaSelectDragMode areaSelectDragMode = _areaSelectDragMode;
			if (areaSelectDragMode == AreaSelectDragMode.Undecided)
			{
				float x = musicScorePreviewDragPointerEventData.position.x;
				float y = musicScorePreviewDragPointerEventData.position.y;
				float x2 = musicScorePreviewDragPointerEventData.pressPosition.x;
				float y2 = musicScorePreviewDragPointerEventData.pressPosition.y;
				if ((x - x2) * (x - x2) + (y - y2) * (y - y2) < 225f)
				{
					return;
				}
				float x3 = global::UnityEngine.Vector2.up.x;
				float y3 = global::UnityEngine.Vector2.up.y;
				float value;
				if ((float)global::System.Math.Sqrt(((x - x2) * (x - x2) + (y - y2) * (y - y2)) * (x3 * x3 + y3 * y3)) < 1E-15f)
				{
					value = 0f;
				}
				else
				{
					float num6;
					if (!(((x - x2) * x3 + (y - y2) * y3) / (float)global::System.Math.Sqrt(((x - x2) * (x - x2) + (y - y2) * (y - y2)) * (x3 * x3 + y3 * y3)) < -1f))
					{
						float num = ((x - x2) * x3 + (y - y2) * y3) / (float)global::System.Math.Sqrt(((x - x2) * (x - x2) + (y - y2) * (y - y2)) * (x3 * x3 + y3 * y3));
						float num2 = 1f;
						float num3 = num;
						uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
						uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
						num6 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
					}
					else
					{
						num6 = -1f;
					}
					value = (float)global::ReSekai.Decompiler.NativeImports.acos(num6) * 57.29578f;
				}
				_areaSelectDragMode = ((global::System.Math.Abs(value) < 30f || global::System.Math.Abs(value) > 150f) ? AreaSelectDragMode.Scroll : AreaSelectDragMode.AreaSelect);
				if (!(global::System.Math.Abs(value) < 30f) && !(global::System.Math.Abs(value) > 150f))
				{
					_model.MusicScoreMakerData.ClearSelectedNotes();
					_model.MusicScoreMakerData.ClearSelectedEvents();
				}
				else
				{
					ClearTemporaryAreaSelection();
				}
				areaSelectDragMode = _areaSelectDragMode;
			}
			switch (areaSelectDragMode)
			{
			case AreaSelectDragMode.Scroll:
				DragScroll();
				break;
			case AreaSelectDragMode.AreaSelect:
				_scrollVelocityTicksPerSecond = 0f;
				_smoothedScrollVelocity = 0f;
				SelectedTemporaryInArea();
				break;
			}
		}

		private void ClearTemporaryAreaSelection()
		{
			if (_isTemporaryAreaSelectionActive)
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = _model.MusicScoreMakerData;
				if (musicScoreMakerData.SelectedTemporaryNoteIdList.Count >= 1)
				{
					musicScoreMakerData.ClearSelectedTemporaryNotes();
				}
				_view.SetActiveSelectArea(value: false);
				_isTemporaryAreaSelectionActive = false;
			}
		}

		private void OnSetFocusTicksForAreaSelect(global::Sekai.MusicScoreMaker.Ingame.Events.SetFocusTicksEvent obj)
		{
			if (_model.AreaSelectMode && _musicScorePreviewDragPointerEventData != null)
			{
				if (_areaSelectDragMode != AreaSelectDragMode.Scroll)
				{
					_areaSelectDragMode = AreaSelectDragMode.Scroll;
				}
				ClearTemporaryAreaSelection();
			}
		}

		private bool IsPressPositionOutsideNotesViewHorizontal()
		{
			global::UnityEngine.RectTransform notesViewRectTransform = _view.NotesViewRectTransform;
			global::UnityEngine.EventSystems.PointerEventData musicScorePreviewDragPointerEventData = _musicScorePreviewDragPointerEventData;
			global::UnityEngine.Vector2 vector = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcLocalPoint(musicScorePreviewDragPointerEventData, musicScorePreviewDragPointerEventData.pressPosition, notesViewRectTransform);
			global::UnityEngine.Rect rect = notesViewRectTransform.rect;
			return (vector.x < rect.x) | (vector.x > rect.width + rect.x);
		}

		private void SelectedTemporaryInArea()
		{
			if (!_model.IsEditRestricted && !IsPressPositionOutsideNotesViewHorizontal())
			{
				_view.SetSelectAreaRect(_musicScorePreviewDragPointerEventData);
				global::Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerView view = _view;
				_isTemporaryAreaSelectionActive = true;
				(long, int, long, int) tuple = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcAreaTicksLane(view.NotesViewRectTransform, _musicScorePreviewDragPointerEventData, quantize: false);
				SelectedTemporaryNotesInArea(tuple.Item1, tuple.Item3, tuple.Item2, tuple.Item4);
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
			}
		}

		private void SelectedTemporaryNotesInArea(long startTicks, long endTicks, int startLane, int endLane)
		{
			_model.MusicScoreMakerData.ClearSelectedTemporaryNotes();
			bool areaSelectPartialOverlap = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.AreaSelectPartialOverlap;
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			foreach (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase note in _model.MusicScoreMakerData.NoteList)
			{
				long ticks = note.ticks;
				if (ticks < startTicks || ticks > endTicks)
				{
					continue;
				}
				int num;
				if (areaSelectPartialOverlap)
				{
					if (note.laneEnd < startLane)
					{
						continue;
					}
					num = note.laneStart;
				}
				else
				{
					if (note.laneStart < startLane)
					{
						continue;
					}
					num = note.laneEnd;
				}
				if (num <= endLane)
				{
					list.Add(note.id);
				}
			}
			_model.MusicScoreMakerData.AddSelectedTemporaryNoteRange(list);
		}

		private void SelectedTemporaryEventsInArea(global::UnityEngine.EventSystems.PointerEventData pointerEventData, long startTicks, long endTicks)
		{
			_model.MusicScoreMakerData.ClearSelectedTemporaryEvents();
			global::UnityEngine.Vector2 anchoredPosition = _view.NotesViewRectTransform.anchoredPosition;
			if (pointerEventData == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			foreach (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData in _model.MusicScoreMakerData.MusicScoreEventDataList)
			{
				long ticks = musicScoreEventData.ticks;
				if (ticks >= startTicks && ticks <= endTicks)
				{
					list.Add(musicScoreEventData.id);
				}
			}
			_model.MusicScoreMakerData.AddSelectedTemporaryEventRange(list);
		}

		private void DragScroll()
		{
			if (_model.IsMusicPlaying || !global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.EnableSwipeScroll)
			{
				return;
			}
			long previewStartTicks = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewStartTicks();
			long previewEndTicks = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewEndTicks();
			global::UnityEngine.EventSystems.PointerEventData musicScorePreviewDragPointerEventData = _musicScorePreviewDragPointerEventData;
			global::Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerView view = _view;
			float y = musicScorePreviewDragPointerEventData.delta.y;
			global::UnityEngine.Rect rect = view.RectTransform.rect;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			if (deltaTime >= 1E-06f)
			{
				float smoothedScrollVelocity = _smoothedScrollVelocity;
				_smoothedScrollVelocity = smoothedScrollVelocity + (y / rect.height * (float)(previewEndTicks - previewStartTicks) / deltaTime - smoothedScrollVelocity) * 0.4f;
			}
			float accumulatedScrollDeltaTicks = _accumulatedScrollDeltaTicks;
			_accumulatedScrollDeltaTicks = y / rect.height * (float)(previewEndTicks - previewStartTicks) + accumulatedScrollDeltaTicks;
			if (global::System.Math.Abs(y / rect.height * (float)(previewEndTicks - previewStartTicks) + accumulatedScrollDeltaTicks) >= 1f)
			{
				long num = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetFocusTicksEvent, long>(_getFocusTicksEvent);
				float accumulatedScrollDeltaTicks2 = _accumulatedScrollDeltaTicks;
				long num2;
				if (accumulatedScrollDeltaTicks2 == float.PositiveInfinity)
				{
					num2 = long.MinValue;
				}
				else
				{
					float num3 = accumulatedScrollDeltaTicks2;
					num2 = ((num3 != num3) ? 0L : ((!(num3 < 9.223372E+18f)) ? long.MaxValue : ((num3 > -9.223372E+18f) ? ((long)num3) : long.MinValue)));
				}
				_accumulatedScrollDeltaTicks = accumulatedScrollDeltaTicks2 - (float)num2;
				long num4 = num;
				long num5;
				if (accumulatedScrollDeltaTicks2 == float.PositiveInfinity)
				{
					num5 = long.MinValue;
				}
				else
				{
					float num6 = accumulatedScrollDeltaTicks2;
					num5 = ((num6 != num6) ? 0L : ((!(num6 < 9.223372E+18f)) ? long.MaxValue : ((num6 > -9.223372E+18f) ? ((long)num6) : long.MinValue)));
				}
				SetFocusTicks(num4 - num5);
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateTimelineSliderValueWithoutNotifyEvent());
				if (!_model.IsMusicPlaying)
				{
					global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
					global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicPlayTimePreviewEvent updateMusicPlayTimePreviewEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicPlayTimePreviewEvent();
					updateMusicPlayTimePreviewEvent.Ticks = _model.FocusTicks;
					instance.Publish(updateMusicPlayTimePreviewEvent);
					UpdateMusicTimeTextEventFromFocusTicks();
				}
			}
		}

		private void TryStartScrollInertiaFromLastDrag()
		{
			if (!global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.EnableSwipeScroll || _musicScorePreviewDragPointerEventData == null)
			{
				return;
			}
			float num = _smoothedScrollVelocity;
			if ((byte)(~(byte)(((uint)global::System.BitConverter.SingleToInt32Bits(num) >> 23) & 0xFF)) << 23 != 0)
			{
				if (num > 200000f)
				{
					num = 200000f;
				}
				else if (num < -200000f)
				{
					num = -200000f;
				}
				_scrollVelocityTicksPerSecond = num;
			}
		}

		private void CancelScrollInertia()
		{
			_scrollVelocityTicksPerSecond = 0f;
			_smoothedScrollVelocity = 0f;
		}

		private void UpdateScrollInertia()
		{
			if (_scrollVelocityTicksPerSecond == 0f)
			{
				return;
			}
			if (_model.IsMusicPlaying)
			{
				_scrollVelocityTicksPerSecond = 0f;
				_smoothedScrollVelocity = 0f;
				return;
			}
			float deltaTime = global::UnityEngine.Time.deltaTime;
			long num = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetFocusTicksEvent, long>(_getFocusTicksEvent);
			global::Sekai.MusicScoreMaker.Ingame.Events.SetFocusTicksEvent setFocusTicksEventForInertia = _setFocusTicksEventForInertia;
			float scrollVelocityTicksPerSecond = _scrollVelocityTicksPerSecond;
			long num2 = num;
			long num3;
			if (deltaTime * scrollVelocityTicksPerSecond == float.PositiveInfinity)
			{
				num3 = long.MinValue;
			}
			else
			{
				float num4 = deltaTime * scrollVelocityTicksPerSecond;
				num3 = ((num4 != num4) ? 0L : ((!(num4 < 9.223372E+18f)) ? long.MaxValue : ((num4 > -9.223372E+18f) ? ((long)num4) : long.MinValue)));
			}
			setFocusTicksEventForInertia.Ticks = num2 - num3;
			_isApplyingInertiaScroll = true;
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(_setFocusTicksEventForInertia);
			_isApplyingInertiaScroll = false;
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(_updateTimelineSliderEventForInertia);
			float scrollVelocityTicksPerSecond2 = _scrollVelocityTicksPerSecond;
			float num5 = global::ReSekai.Decompiler.NativeImports.powf(0.04f, deltaTime);
			_scrollVelocityTicksPerSecond = ((!(global::System.Math.Abs(num5 * scrollVelocityTicksPerSecond2) < 10f)) ? (num5 * scrollVelocityTicksPerSecond2) : 0f);
		}

		private bool TryFindRayHitLongNote(global::UnityEngine.EventSystems.PointerEventData pointerEventData, out global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase longNote)
		{
			int num = _view.FindRayHitNoteLine(pointerEventData);
			if (num != int.MinValue)
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreMakerData();
				if (musicScoreMakerData == null)
				{
					longNote = null;
					return false;
				}
				longNote = musicScoreMakerData.FindNote(num);
				return true;
			}
			longNote = null;
			return false;
		}

		private global::System.Action GenerateAddNoteListEventAction(global::UnityEngine.EventSystems.PointerEventData pointerEventData, int noteId, global::Sekai.Live.NoteCategory noteCategory, global::Sekai.Live.NoteLineType noteLineType, bool isSkip)
		{
			global::UnityEngine.RectTransform notesViewRectTransform = _view.NotesViewRectTransform;
			global::UnityEngine.Vector2 tapPosition = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcLocalPoint(pointerEventData, pointerEventData.pressPosition, notesViewRectTransform);
			long previewStartTicks = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewStartTicks();
			long previewEndTicks = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewEndTicks();
			global::UnityEngine.Rect rect = notesViewRectTransform.rect;
			long ticks = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcTapPositionToTicks(tapPosition, previewStartTicks, previewEndTicks, new global::UnityEngine.Vector2
			{
				x = rect.width,
				y = rect.height
			});
			global::UnityEngine.Rect rect2 = notesViewRectTransform.rect;
			int lane;
			int num = (lane = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcTapPositionToLane(tapPosition, new global::UnityEngine.Vector2
			{
				x = rect2.width,
				y = rect2.height
			}));
			if ((uint)num >> 31 << 31 == 0)
			{
				if (num > global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.LaneCountMinus1)
				{
					return null;
				}
				return () =>
				{
					global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
					global::Sekai.MusicScoreMaker.Ingame.Events.AddNoteListEvent addNoteListEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.AddNoteListEvent
					{
						NoteId = noteId,
						Lane = lane,
						Ticks = ticks
					};
					global::Sekai.Live.NoteCategory noteCategory2 = noteCategory;
					addNoteListEvent.NoteLineType = noteLineType;
					addNoteListEvent.NoteCategory = noteCategory2;
					addNoteListEvent.IsSkip = isSkip;
					instance.Publish(addNoteListEvent);
				};
			}
			return null;
		}

		private void ApplyAreaSelection()
		{
			global::System.Collections.Generic.List<int> selectedTemporaryNoteIdList = _model.MusicScoreMakerData.SelectedTemporaryNoteIdList.ToList();
			global::System.Collections.Generic.List<int> list = selectedTemporaryNoteIdList;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = _model.MusicScoreMakerData;
			int count = list.Count;
			musicScoreMakerData.ClearSelectedTemporaryNotes();
			_view.SetActiveSelectArea(value: false);
			if (count >= 1)
			{
				global::System.Action redoAction = () =>
				{
					_model.MusicScoreMakerData.AddSelectedNoteRange(selectedTemporaryNoteIdList);
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
				};
				global::System.Action undoAction = () =>
				{
					_model.MusicScoreMakerData.RemoveSelectedNoteRange(selectedTemporaryNoteIdList);
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
				};
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PushUndoableActionAndDoAction(undoAction, redoAction, -1L, -1L, skipEditGuard: true);
			}
		}

		private void OnMusicScorePreviewPointerUp(global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicScorePreviewPointerUpEvent obj)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			if (model.IsEditRestricted)
			{
				if (obj.IsDragging)
				{
					TryStartScrollInertiaFromLastDrag();
				}
				else
				{
					_scrollVelocityTicksPerSecond = 0f;
					_smoothedScrollVelocity = 0f;
				}
				_musicScorePreviewDragPointerEventData = null;
				_accumulatedScrollDeltaTicks = 0f;
				return;
			}
			if (!obj.IsLongPress)
			{
				if (!obj.IsDragging)
				{
					_scrollVelocityTicksPerSecond = 0f;
					_smoothedScrollVelocity = 0f;
				}
				else if (model.AreaSelectMode)
				{
					if (model.IsEventSettingMode)
					{
						TryStartScrollInertiaFromLastDrag();
					}
					else if (model.IsMusicPlaying)
					{
						TryStartScrollInertiaFromLastDrag();
					}
					else
					{
						switch (_areaSelectDragMode)
						{
						case AreaSelectDragMode.Scroll:
							TryStartScrollInertiaFromLastDrag();
							break;
						case AreaSelectDragMode.AreaSelect:
							if (model.RemoveMode)
							{
								RemoveNotesInSelectedArea(obj);
							}
							else
							{
								ApplyAreaSelection();
							}
							break;
						}
					}
				}
				else
				{
					TryStartScrollInertiaFromLastDrag();
				}
			}
			else
			{
				_scrollVelocityTicksPerSecond = 0f;
				_smoothedScrollVelocity = 0f;
			}
			_musicScorePreviewDragPointerEventData = null;
			_accumulatedScrollDeltaTicks = 0f;
			_areaSelectDragMode = AreaSelectDragMode.Undecided;
		}

		private void RemoveNotesInSelectedArea(global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicScorePreviewPointerUpEvent onMusicScorePreviewPointerUpEvent)
		{
			if (!_model.IsEditRestricted)
			{
				_view.SetActiveSelectArea(value: false);
				RemoveSelectedAndTemporaryNotesAndEventList();
			}
		}

		private void RemoveSelectedAndTemporaryNotesAndEventList(int deleteNoteId = -1)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			if (model.IsEditRestricted)
			{
				return;
			}
			global::System.Collections.Generic.HashSet<int> hashSet = new global::System.Collections.Generic.HashSet<int>(model.MusicScoreMakerData.SelectedNoteTargetIdSet);
			if (deleteNoteId != -1)
			{
				bool flag = hashSet.Add(deleteNoteId);
			}
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();
			foreach (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase note in _model.MusicScoreMakerData.NoteList)
			{
				if (hashSet.Contains(note.id))
				{
					list.Add(note);
				}
			}
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> removeNoteList = BuildRemoveNoteListFromSelectedNotes(list);
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> eventIdCacheOrRebuild = _model.MusicScoreMakerData.GetEventIdCacheOrRebuild();
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> removeEventList = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>(_model.MusicScoreMakerData.SelectedEventTargetIdSet.Count);
			foreach (int item in _model.MusicScoreMakerData.SelectedEventTargetIdSet)
			{
				if (eventIdCacheOrRebuild.TryGetValue(item, out var value))
				{
					removeEventList.Add(value);
				}
			}
			global::System.Collections.Generic.List<int> selectedNoteList = _model.MusicScoreMakerData.SelectedNoteIdList.ToList();
			global::System.Collections.Generic.List<int> selectedTemporaryNoteList = _model.MusicScoreMakerData.SelectedTemporaryNoteIdList.ToList();
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> removeNoteListCopy = removeNoteList.ToList();
			global::System.Collections.Generic.HashSet<long> removeTicks = new global::System.Collections.Generic.HashSet<long>();
			foreach (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase item2 in removeNoteList)
			{
				bool flag2 = removeTicks.Add(item2.ticks);
			}
			global::System.Collections.Generic.List<int> selectedEventIdList = _model.MusicScoreMakerData.SelectedEventIdList.ToList();
			global::System.Collections.Generic.List<int> selectedTemporaryEventIdList = _model.MusicScoreMakerData.SelectedTemporaryEventIdList.ToList();
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> removeEventListCopy = removeEventList.ToList();
			global::System.Action redoAction = () =>
			{
				global::System.Collections.Generic.List<int> list4 = new global::System.Collections.Generic.List<int>(removeNoteList.Count);
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list5 = removeNoteList;
				int num4 = 0;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData;
				while (true)
				{
					musicScoreMakerData = _model.MusicScoreMakerData;
					if (num4 >= list5.Count)
					{
						break;
					}
					if (musicScoreMakerData.SelectedNoteIdList.Contains(list5[num4].id))
					{
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = removeNoteList[num4];
						if (list4 == null)
						{
							throw new global::System.NullReferenceException();
						}
						list4.Add(musicScoreNoteBase.id);
					}
					list5 = removeNoteList;
					if (list5 == null)
					{
						throw new global::System.NullReferenceException();
					}
					num4++;
				}
				musicScoreMakerData.RemoveSelectedNoteRange(list4);
				global::System.Collections.Generic.List<int> list6 = new global::System.Collections.Generic.List<int>(removeNoteList.Count);
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list7 = removeNoteList;
				int num5 = 0;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData2;
				while (true)
				{
					musicScoreMakerData2 = _model.MusicScoreMakerData;
					if (num5 >= list7.Count)
					{
						break;
					}
					if (musicScoreMakerData2.SelectedTemporaryNoteIdList.Contains(list7[num5].id))
					{
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase2 = removeNoteList[num5];
						if (list6 == null)
						{
							throw new global::System.NullReferenceException();
						}
						list6.Add(musicScoreNoteBase2.id);
					}
					list7 = removeNoteList;
					if (list7 == null)
					{
						throw new global::System.NullReferenceException();
					}
					num5++;
				}
				musicScoreMakerData2.RemoveSelectedTemporaryNoteRange(list6);
				RemoveNoteList(removeNoteList);
				global::System.Collections.Generic.List<int> list8 = new global::System.Collections.Generic.List<int>(removeEventList.Count);
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> list9 = removeEventList;
				int num6 = 0;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData3;
				while (true)
				{
					musicScoreMakerData3 = _model.MusicScoreMakerData;
					if (num6 >= list9.Count)
					{
						break;
					}
					if (musicScoreMakerData3.SelectedEventIdList.Contains(list9[num6].id))
					{
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData = removeEventList[num6];
						if (list8 == null)
						{
							throw new global::System.NullReferenceException();
						}
						list8.Add(musicScoreEventData.id);
					}
					list9 = removeEventList;
					if (list9 == null)
					{
						throw new global::System.NullReferenceException();
					}
					num6++;
				}
				musicScoreMakerData3.RemoveSelectedEventRange(list8);
				global::System.Collections.Generic.List<int> list10 = new global::System.Collections.Generic.List<int>(removeEventList.Count);
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> list11 = removeEventList;
				int num7 = 0;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData4;
				while (true)
				{
					musicScoreMakerData4 = _model.MusicScoreMakerData;
					if (num7 >= list11.Count)
					{
						break;
					}
					if (musicScoreMakerData4.SelectedTemporaryEventIdList.Contains(list11[num7].id))
					{
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData2 = removeEventList[num7];
						if (list10 == null)
						{
							throw new global::System.NullReferenceException();
						}
						list10.Add(musicScoreEventData2.id);
					}
					list11 = removeEventList;
					if (list11 == null)
					{
						throw new global::System.NullReferenceException();
					}
					num7++;
				}
				musicScoreMakerData4.RemoveSelectedTemporaryEventRange(list10);
				_model.MusicScoreMakerData.RemoveEventRange(removeEventList);
				global::System.Collections.Generic.HashSet<long> hashSet2 = removeTicks;
				if (hashSet2.Count >= 1)
				{
					Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTicks(hashSet2);
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent());
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent());
			};
			global::System.Action undoAction = () =>
			{
				_model.MusicScoreMakerData.ClearSelectedNotes();
				_model.MusicScoreMakerData.AddSelectedNoteRange(selectedNoteList);
				_model.MusicScoreMakerData.ClearSelectedTemporaryNotes();
				_model.MusicScoreMakerData.AddSelectedTemporaryNoteRange(selectedTemporaryNoteList);
				RestoreRemovedNoteList(removeNoteListCopy);
				_model.MusicScoreMakerData.ClearSelectedEvents();
				_model.MusicScoreMakerData.AddSelectedEventRange(selectedEventIdList);
				_model.MusicScoreMakerData.ClearSelectedTemporaryEvents();
				_model.MusicScoreMakerData.AddSelectedTemporaryEventRange(selectedTemporaryEventIdList);
				_model.MusicScoreMakerData.AddEventRange(removeEventListCopy);
				global::System.Collections.Generic.HashSet<long> hashSet2 = removeTicks;
				if (hashSet2.Count >= 1)
				{
					Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTicks(hashSet2);
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent());
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent());
			};
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list2 = removeNoteListCopy;
			int num = 0;
			long num2 = long.MaxValue;
			while (num < list2.Count)
			{
				if (list2[num].ticks < num2)
				{
					num2 = removeNoteListCopy[num].ticks;
				}
				list2 = removeNoteListCopy;
				num++;
			}
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> list3 = removeEventListCopy;
			for (int num3 = 0; num3 < list3.Count; num3++)
			{
				if (list3[num3].ticks < num2)
				{
					num2 = removeEventListCopy[num3].ticks;
				}
				list3 = removeEventListCopy;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PushUndoableActionAndDoAction(undoAction, redoAction, (num2 == long.MaxValue) ? (-1L) : num2, (num2 == long.MaxValue) ? (-1L) : num2);
		}

		private void CopySelectedNotesAndEvents(global::Sekai.MusicScoreMaker.Ingame.Events.CopySelectedNotesAndEventsEvent evt)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			if (model.IsEditRestricted)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> copiedNoteList = model.MusicScoreMakerData.CopiedNoteList;
			int count = copiedNoteList.Count;
			copiedNoteList.Clear();
			if (count > 0)
			{
				model = _model;
			}
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> copiedEventDataList = model.MusicScoreMakerData.CopiedEventDataList;
			int count2 = copiedEventDataList.Count;
			copiedEventDataList.Clear();
			if (count2 > 0)
			{
				model = _model;
			}
			global::System.Collections.Generic.List<int> selectedNoteIdList = model.MusicScoreMakerData.SelectedNoteIdList;
			int num = 0;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData;
			while (true)
			{
				int count3 = selectedNoteIdList.Count;
				musicScoreMakerData = model.MusicScoreMakerData;
				if (num >= count3)
				{
					break;
				}
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = musicScoreMakerData.FindNote(selectedNoteIdList[num]);
				if (musicScoreNoteBase != null)
				{
					int previousConnectionId = musicScoreNoteBase.previousConnectionId;
					int nextConnectionId;
					int num2;
					int num3;
					if (previousConnectionId != -1)
					{
						bool flag = selectedNoteIdList.Contains(previousConnectionId);
						nextConnectionId = musicScoreNoteBase.nextConnectionId;
						if (nextConnectionId == -1)
						{
							num2 = 1;
							num3 = (flag ? 1 : 0);
							goto IL_0267;
						}
						num3 = (flag ? 1 : 0);
					}
					else
					{
						nextConnectionId = musicScoreNoteBase.nextConnectionId;
						if (nextConnectionId == -1)
						{
							_model.MusicScoreMakerData.CopiedNoteList.Add(musicScoreNoteBase.Clone());
							goto IL_02cf;
						}
						num3 = 1;
					}
					num2 = (selectedNoteIdList.Contains(nextConnectionId) ? 1 : 0);
					IL_0267:
					if ((num2 & num3) != 0)
					{
						_model.MusicScoreMakerData.CopiedNoteList.Add(musicScoreNoteBase.Clone());
					}
				}
				IL_02cf:
				model = _model;
				if (model == null)
				{
					throw new global::System.NullReferenceException();
				}
				num++;
			}
			global::System.Collections.Generic.List<int> selectedEventIdList = musicScoreMakerData.SelectedEventIdList;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> eventIdCacheOrRebuild = musicScoreMakerData.GetEventIdCacheOrRebuild();
			if (selectedEventIdList.Count >= 1)
			{
				int num4 = 0;
				while (true)
				{
					if (eventIdCacheOrRebuild.TryGetValue(selectedEventIdList[num4], out var value))
					{
						_model.MusicScoreMakerData.CopiedEventDataList.Add(value.Clone());
					}
					if (num4 + 1 >= selectedEventIdList.Count)
					{
						break;
					}
					num4++;
				}
			}
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData2 = _model.MusicScoreMakerData;
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> copiedNoteList2 = musicScoreMakerData2.CopiedNoteList;
			int count4 = copiedNoteList2.Count;
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> copiedEventDataList2 = musicScoreMakerData2.CopiedEventDataList;
			if (count4 > 0 || copiedEventDataList2.Count >= 1)
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData cache = new global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData(copiedNoteList2, copiedEventDataList2);
				global::Sekai.MusicScoreMaker.Ingame.Utilities.ClipboardCacheManager.Instance.AddCache(cache);
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateClipboardButtonEvent());
				bool flag2 = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerRuleSlideTutorialUtility.TryShowTutorialSlideIfFirstTime("copy");
			}
		}

		private void ShowClipboardCacheList(global::Sekai.MusicScoreMaker.Ingame.Events.ShowClipboardCacheListEvent evt)
		{
			_scrollVelocityTicksPerSecond = 0f;
			_smoothedScrollVelocity = 0f;
			Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.SetFocusTicks(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateSnapQuantizedTicks(0L, Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetFocusTicks()));
			global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
			global::Sekai.MusicScoreMaker.Ingame.Events.ShowNoteChangeButtonsEvent showNoteChangeButtonsEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.ShowNoteChangeButtonsEvent();
			showNoteChangeButtonsEvent.GroupType = global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType.Unknown;
			instance.Publish(showNoteChangeButtonsEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.ShowClipboardCacheSubWindowEvent());
		}

		private void PasteFromClipboardCache(global::Sekai.MusicScoreMaker.Ingame.Events.PasteFromClipboardCacheEvent evt)
		{
			if (_model.IsEditRestricted)
			{
				return;
			}
			global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData cache = global::Sekai.MusicScoreMaker.Ingame.Utilities.ClipboardCacheManager.Instance.GetCache(evt.CacheId);
			if (cache != null)
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = model.MusicScoreMakerData;
				long num = model.FocusTicks;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData scoreToolData = musicScoreMakerData;
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> copiedNoteList = cache.CopiedNoteList;
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> copiedEventDataList = cache.CopiedEventDataList;
				long num2 = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.FindMinTick(copiedNoteList, copiedEventDataList);
				long num3 = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.FindMaxTick(copiedNoteList, copiedEventDataList);
				long maxFocusableTicks = GetMaxFocusableTicks();
				if (maxFocusableTicks - num < num3 - num2)
				{
					long num4 = maxFocusableTicks - num - (num3 - num2) + num;
					num4 &= ~((long)((ulong)num4 >> 63 << 63) >> 63);
					long maxFocusableTicks2 = GetMaxFocusableTicks();
					num = ((num4 <= maxFocusableTicks2) ? num4 : maxFocusableTicks2);
				}
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> pasteNoteListCache = _pasteNoteListCache;
				int count = pasteNoteListCache.Count;
				pasteNoteListCache.Clear();
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> pasteNoteListCache2;
				int num7;
				if (copiedNoteList.Count >= 1)
				{
					int num5 = 0;
					while (true)
					{
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = copiedNoteList[num5].Clone();
						long num6 = copiedNoteList[num5].ticks - num2 + num;
						num6 &= ~((long)((ulong)num6 >> 63 << 63) >> 63);
						long maxFocusableTicks3 = GetMaxFocusableTicks();
						musicScoreNoteBase.ticks = ((num6 <= maxFocusableTicks3) ? num6 : maxFocusableTicks3);
						_pasteNoteListCache.Add(musicScoreNoteBase);
						if (num5 + 1 >= copiedNoteList.Count)
						{
							break;
						}
						num5++;
					}
					_pasteIdMappingCache.Clear();
					pasteNoteListCache2 = _pasteNoteListCache;
					num7 = 0;
				}
				else
				{
					_pasteIdMappingCache.Clear();
					pasteNoteListCache2 = _pasteNoteListCache;
					num7 = 0;
				}
				int count2;
				while (true)
				{
					count2 = pasteNoteListCache2.Count;
					if (num7 >= count2)
					{
						break;
					}
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase2 = pasteNoteListCache2[num7];
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData2 = scoreToolData;
					int id = musicScoreNoteBase2.id;
					int newId = musicScoreMakerData2.GetNewId();
					_pasteIdMappingCache[id] = newId;
					_pasteNoteListCache[num7].id = newId;
					pasteNoteListCache2 = _pasteNoteListCache;
					num7++;
				}
				int num8;
				if (evt.IsFlipHorizontal)
				{
					if (count2 < 1)
					{
						num8 = 0;
					}
					else
					{
						int num9 = 0;
						while (true)
						{
							FlipNoteLanePosition(pasteNoteListCache2[num9]);
							global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase3 = _pasteNoteListCache[num9];
							global::Sekai.Live.NoteDirection direction = musicScoreNoteBase3.direction;
							global::Sekai.Live.NoteDirection direction2;
							if (direction != global::Sekai.Live.NoteDirection.Left)
							{
								if (direction != global::Sekai.Live.NoteDirection.Right)
								{
									goto IL_0590;
								}
								direction2 = global::Sekai.Live.NoteDirection.Left;
							}
							else
							{
								direction2 = global::Sekai.Live.NoteDirection.Right;
							}
							musicScoreNoteBase3.direction = direction2;
							IL_0590:
							pasteNoteListCache2 = _pasteNoteListCache;
							if (num9 + 1 >= pasteNoteListCache2.Count)
							{
								break;
							}
							num9++;
						}
						num8 = 0;
					}
				}
				else
				{
					num8 = 0;
				}
				while (num8 < pasteNoteListCache2.Count)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase4 = pasteNoteListCache2[num8];
					int previousConnectionId = musicScoreNoteBase4.previousConnectionId;
					if (previousConnectionId != -1)
					{
						musicScoreNoteBase4.previousConnectionId = ((!_pasteIdMappingCache.ContainsKey(previousConnectionId)) ? (-1) : _pasteIdMappingCache[musicScoreNoteBase4.previousConnectionId]);
					}
					int nextConnectionId = musicScoreNoteBase4.nextConnectionId;
					if (nextConnectionId != -1)
					{
						musicScoreNoteBase4.nextConnectionId = ((!_pasteIdMappingCache.ContainsKey(nextConnectionId)) ? (-1) : _pasteIdMappingCache[musicScoreNoteBase4.nextConnectionId]);
					}
					pasteNoteListCache2 = _pasteNoteListCache;
					num8++;
				}
				global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>> list = new global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>>();
				global::System.Collections.Generic.HashSet<int> hashSet = new global::System.Collections.Generic.HashSet<int>();
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> pasteNoteListCache3 = _pasteNoteListCache;
				for (int num10 = 0; num10 < pasteNoteListCache3.Count; num10++)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase5 = pasteNoteListCache3[num10];
					if (!hashSet.Contains(musicScoreNoteBase5.id) && musicScoreNoteBase5.IsConnectedFirst)
					{
						global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list2 = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();
						global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> dictionary = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();
						global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> pasteNoteListCache4 = _pasteNoteListCache;
						for (int num11 = 0; num11 < pasteNoteListCache4.Count; num11++)
						{
							global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase6 = pasteNoteListCache4[num11];
							global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> pasteNoteListCache5 = _pasteNoteListCache;
							dictionary[musicScoreNoteBase6.id] = pasteNoteListCache5[num11];
							pasteNoteListCache4 = _pasteNoteListCache;
						}
						global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list3 = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();
						musicScoreNoteBase5.FindConnectedNotes(dictionary, list3);
						if (list3.Count >= 1)
						{
							int num12 = 0;
							while (true)
							{
								list2.Add(list3[num12]);
								bool flag = hashSet.Add(list3[num12].id);
								if (num12 + 1 >= list3.Count)
								{
									break;
								}
								num12++;
							}
						}
						if (list2.Count >= 2)
						{
							list.Add(list2);
						}
					}
					pasteNoteListCache3 = _pasteNoteListCache;
				}
				if (list.Count >= 1)
				{
					int num13 = 0;
					while (true)
					{
						global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list4 = list[num13];
						list4.Sort(_noteTicksComparer);
						if (list4.Count >= 2)
						{
							int num14 = 1;
							while (true)
							{
								if (list4[num14].ticks <= list4[num14 + -1].ticks)
								{
									global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase7 = list4[num14];
									long num15 = list4[num14 + -1].ticks + 1L;
									num15 &= ~((long)((ulong)num15 >> 63 << 63) >> 63);
									long maxFocusableTicks4 = GetMaxFocusableTicks();
									musicScoreNoteBase7.ticks = ((num15 <= maxFocusableTicks4) ? num15 : maxFocusableTicks4);
								}
								if (num14 + 1 >= list4.Count)
								{
									break;
								}
								num14++;
							}
						}
						if (num13 + 1 >= list.Count)
						{
							break;
						}
						num13++;
					}
				}
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> pasteEventListCache = _pasteEventListCache;
				int count3 = pasteEventListCache.Count;
				pasteEventListCache.Clear();
				if (copiedEventDataList.Count >= 1)
				{
					int num16 = 0;
					while (true)
					{
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData = copiedEventDataList[num16].Clone();
						musicScoreEventData.id = scoreToolData.GetNewId();
						long num17 = copiedEventDataList[num16].ticks - num2 + num;
						num17 &= ~((long)((ulong)num17 >> 63 << 63) >> 63);
						long maxFocusableTicks5 = GetMaxFocusableTicks();
						musicScoreEventData.ticks = ((num17 <= maxFocusableTicks5) ? num17 : maxFocusableTicks5);
						_pasteEventListCache.Add(musicScoreEventData);
						if (num16 + 1 >= copiedEventDataList.Count)
						{
							break;
						}
						num16++;
					}
				}
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase[] pastedNotes = new global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase[_pasteNoteListCache.Count];
				int[] pastedNoteIds = new int[pastedNotes.Length];
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase[] array = pastedNotes;
				long num18 = 8L;
				int num19 = 8;
				long num20 = 0L;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData[] pastedEvents;
				int[] pastedEventIds;
				while (true)
				{
					if (num18 + -8L < array.Length)
					{
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase8 = _pasteNoteListCache[num19 + -8];
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase[] array2 = pastedNotes;
						if (array2 == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (musicScoreNoteBase8 != null)
						{
							object obj = musicScoreNoteBase8;
							if (((!array2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
							{
								break;
							}
						}
						if ((uint)(num18 + -8L) >= (uint)array2.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array2[(nint)num20] = musicScoreNoteBase8;
						pastedNoteIds[(nint)(num18 + -8L)] = musicScoreNoteBase8.id;
						array = pastedNotes;
						num18++;
						num19++;
						num20++;
						continue;
					}
					pastedEvents = new global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData[_pasteEventListCache.Count];
					pastedEventIds = new int[pastedEvents.Length];
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData[] array3 = pastedEvents;
					long num21 = 8L;
					int num22 = 8;
					long num23 = 0L;
					while (num21 + -8L < array3.Length)
					{
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData2 = _pasteEventListCache[num22 + -8];
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData[] array4 = pastedEvents;
						if (array4 == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (musicScoreEventData2 != null)
						{
							object obj2 = musicScoreEventData2;
							if (((!array4.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
							{
								throw new global::System.ArrayTypeMismatchException();
							}
						}
						if ((uint)(num21 + -8L) >= (uint)array4.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array4[(nint)num23] = musicScoreEventData2;
						pastedEventIds[(nint)(num21 + -8L)] = musicScoreEventData2.id;
						array3 = pastedEvents;
						num21++;
						num22++;
						num23++;
					}
					global::System.Action redoAction = () =>
					{
						scoreToolData.AddNoteRange(pastedNotes);
						scoreToolData.AddEventRange(pastedEvents);
						global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCacheOrRebuild = scoreToolData.GetNoteIdCacheOrRebuild();
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase[] array7 = pastedNotes;
						int num36 = 0;
						long num37 = 0L;
						int num38;
						while (true)
						{
							num38 = array7.Length;
							if (num36 >= num38)
							{
								break;
							}
							array7[(nint)num37].UpdateConnectedNotes(noteIdCacheOrRebuild);
							array7 = pastedNotes;
							if (array7 == null)
							{
								throw new global::System.NullReferenceException();
							}
							num36++;
							num37++;
						}
						if (num38 != 0)
						{
							_pasteEditedTicksCache.Clear();
							global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase[] array8 = pastedNotes;
							int num39 = 0;
							long num40 = 0L;
							MusicScoreMakerPresenter musicScoreMakerPresenter;
							while (true)
							{
								musicScoreMakerPresenter = this;
								if (musicScoreMakerPresenter == null)
								{
									throw new global::System.NullReferenceException();
								}
								if (num39 >= array8.Length)
								{
									break;
								}
								global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase9 = array8[(nint)num40];
								bool flag2 = musicScoreMakerPresenter._pasteEditedTicksCache.Add(musicScoreNoteBase9.ticks);
								array8 = pastedNotes;
								if (array8 == null)
								{
									throw new global::System.NullReferenceException();
								}
								num39++;
								num40++;
							}
							Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTicks(musicScoreMakerPresenter._pasteEditedTicksCache);
							global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent());
						}
						scoreToolData.ClearSelectedNotes();
						scoreToolData.ClearSelectedTemporaryNotes();
						int[] array9 = pastedNoteIds;
						if (array9.Length != 0)
						{
							scoreToolData.AddSelectedNoteRange(array9);
						}
						scoreToolData.ClearSelectedEvents();
						scoreToolData.ClearSelectedTemporaryEvents();
						int[] array10 = pastedEventIds;
						if (array10.Length != 0)
						{
							scoreToolData.AddSelectedEventRange(array10);
						}
						scoreToolData.SelectedTargetOperation = null;
						global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
					};
					global::System.Action undoAction = () =>
					{
						scoreToolData.RemoveNoteRange(pastedNotes);
						scoreToolData.RemoveEventRange(pastedEvents);
						if (pastedNotes.Length != 0)
						{
							_pasteEditedTicksCache.Clear();
							global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase[] array7 = pastedNotes;
							int num36 = 0;
							long num37 = 0L;
							MusicScoreMakerPresenter musicScoreMakerPresenter;
							while (true)
							{
								musicScoreMakerPresenter = this;
								if (musicScoreMakerPresenter == null)
								{
									throw new global::System.NullReferenceException();
								}
								if (num36 >= array7.Length)
								{
									break;
								}
								global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase9 = array7[(nint)num37];
								bool flag2 = musicScoreMakerPresenter._pasteEditedTicksCache.Add(musicScoreNoteBase9.ticks);
								array7 = pastedNotes;
								if (array7 == null)
								{
									throw new global::System.NullReferenceException();
								}
								num36++;
								num37++;
							}
							Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTicks(musicScoreMakerPresenter._pasteEditedTicksCache);
							global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent());
						}
						scoreToolData.ClearSelectedNotes();
						scoreToolData.ClearSelectedTemporaryNotes();
						scoreToolData.ClearSelectedEvents();
						scoreToolData.ClearSelectedTemporaryEvents();
						scoreToolData.SelectedTargetOperation = null;
						global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent());
					};
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase[] array5 = pastedNotes;
					int num24 = array5.Length;
					long num30;
					if (num24 >= 1)
					{
						long num25 = 0L;
						int num26 = 0;
						long num27 = long.MaxValue;
						long ticks;
						while (true)
						{
							ticks = array5[(nint)num25].ticks;
							if (num26 + 1 >= num24)
							{
								break;
							}
							ulong num28 = (uint)(num26 + 1);
							int num29 = num26 + 1;
							num27 = ((ticks >= num27) ? num27 : ticks);
							num26 = num29;
							num25 = (long)num28;
						}
						num30 = ((ticks >= num27) ? num27 : ticks);
					}
					else
					{
						num30 = long.MaxValue;
					}
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData[] array6 = pastedEvents;
					int num31 = array6.Length;
					if (num31 >= 1)
					{
						long num32 = 0L;
						int num33 = 0;
						long ticks2;
						while (true)
						{
							ticks2 = array6[(nint)num32].ticks;
							if (num33 + 1 >= num31)
							{
								break;
							}
							ulong num34 = (uint)(num33 + 1);
							int num35 = num33 + 1;
							num30 = ((ticks2 >= num30) ? num30 : ticks2);
							num33 = num35;
							num32 = (long)num34;
						}
						num30 = ((ticks2 >= num30) ? num30 : ticks2);
						global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PushUndoableActionAndDoAction(undoAction, redoAction, (num30 == long.MaxValue) ? (-1L) : num30, (num30 == long.MaxValue) ? (-1L) : num30);
					}
					else
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PushUndoableActionAndDoAction(undoAction, redoAction, (num30 == long.MaxValue) ? (-1L) : num30, (num30 == long.MaxValue) ? (-1L) : num30);
					}
					return;
				}
				throw new global::System.ArrayTypeMismatchException();
			}
			global::CP.LogUtility.LogError("クリップボードキャッシュが見つかりませんでした。ID: " + evt.CacheId);
		}

		private void OnExpandInputDrag(global::Sekai.MusicScoreMaker.Ingame.Events.OnExpandInputDragEvent obj)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			_scrollVelocityTicksPerSecond = 0f;
			_smoothedScrollVelocity = 0f;
			if (model.IsEditRestricted)
			{
				return;
			}
			global::UnityEngine.EventSystems.PointerEventData pointerEventData = obj.PointerEventData;
			(int, long) tuple = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CreateNotePreviewDragEventWithTicks(pointerEventData.pressPosition, pointerEventData.position, obj.NoteTapPosition, _view.NotesViewRectTransform, Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewStartTicks(), Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewEndTicks(), pointerEventData);
			int num = ClampDeltaLaneForSelectedNotes(noteTapPosition: obj.NoteTapPosition, deltaLane: tuple.Item1);
			switch (obj.NoteTapPosition)
			{
			case global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition.left:
				if (num != _prevExpandLeftDeltaLane)
				{
					if (num != 0)
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot((num >= _prevExpandLeftDeltaLane) ? "SE_SCORE_NOTES_SHRINK" : "SE_SCORE_NOTES_EXTEND");
					}
					_prevExpandLeftDeltaLane = num;
				}
				break;
			case global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition.right:
				if (num != _prevExpandRightDeltaLane)
				{
					if (num != 0)
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot((num <= _prevExpandRightDeltaLane) ? "SE_SCORE_NOTES_SHRINK" : "SE_SCORE_NOTES_EXTEND");
					}
					_prevExpandRightDeltaLane = num;
				}
				break;
			}
			global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation selectedTargetOperation = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CreateSelectedOperation(obj.NoteTapPosition, num, tuple.Item2);
			switch (obj.NoteTapPosition)
			{
			case global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition.left:
				_model.MusicScoreMakerData.LeftExpandOperation = selectedTargetOperation;
				break;
			case global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition.right:
				_model.MusicScoreMakerData.RightExpandOperation = selectedTargetOperation;
				break;
			}
			UpdateSelectedTargetOperationFromExpandOperations();
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
		}

		private void UpdateSelectedTargetOperationFromExpandOperations()
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = _model.MusicScoreMakerData;
			global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation leftExpandOperation = musicScoreMakerData.LeftExpandOperation;
			global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation rightExpandOperation = musicScoreMakerData.RightExpandOperation;
			if ((leftExpandOperation != null && rightExpandOperation != null) || leftExpandOperation != null)
			{
				musicScoreMakerData.SelectedTargetOperation = leftExpandOperation;
			}
			else if (rightExpandOperation != null)
			{
				musicScoreMakerData.SelectedTargetOperation = rightExpandOperation;
			}
			else
			{
				musicScoreMakerData.SelectedTargetOperation = null;
			}
		}

		private void OnExpandInputPointerUp(global::Sekai.MusicScoreMaker.Ingame.Events.OnExpandInputPointerUpEvent obj)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			if (model.IsEditRestricted || obj.IsLongPress)
			{
				return;
			}
			if (obj.IsDragging)
			{
				global::UnityEngine.EventSystems.PointerEventData pointerEventData = obj.PointerEventData;
				(int, long) tuple = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CreateNotePreviewDragEventWithTicks(obj.PressPosition, pointerEventData.position, obj.NoteTapPosition, _view.NotesViewRectTransform, Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewStartTicks(), Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewEndTicks(), pointerEventData);
				global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation operation = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CreateSelectedOperation(deltaLane: ClampDeltaLaneForSelectedNotes(noteTapPosition: obj.NoteTapPosition, deltaLane: tuple.Item1), noteTapPosition: obj.NoteTapPosition, deltaTicks: tuple.Item2);
				switch (obj.NoteTapPosition)
				{
				case global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition.left:
					_model.MusicScoreMakerData.LeftExpandOperation = null;
					_prevExpandLeftDeltaLane = 0;
					break;
				case global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition.right:
					_model.MusicScoreMakerData.RightExpandOperation = null;
					_prevExpandRightDeltaLane = 0;
					break;
				}
				UpdateSelectedTargetOperationFromExpandOperations();
				RegisterAndExecuteOperationAction(operation);
			}
			else
			{
				switch (obj.NoteTapPosition)
				{
				case global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition.left:
					model.MusicScoreMakerData.LeftExpandOperation = null;
					break;
				case global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition.right:
					model.MusicScoreMakerData.RightExpandOperation = null;
					break;
				}
				UpdateSelectedTargetOperationFromExpandOperations();
			}
		}

		private void SelectAllConnectedNotes(global::Sekai.MusicScoreMaker.Ingame.Events.SelectAllConnectedNotesEvent obj)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			if (model.IsEditRestricted)
			{
				return;
			}
			global::System.Collections.Generic.List<int> selectedNoteIdList = model.MusicScoreMakerData.SelectedNoteIdList;
			if (selectedNoteIdList.Count == 0)
			{
				return;
			}
			global::System.Collections.Generic.List<int> tempSelectedNoteIds = _tempSelectedNoteIds;
			tempSelectedNoteIds.Clear();
			tempSelectedNoteIds.AddRange(selectedNoteIdList);
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCacheOrRebuild = _model.MusicScoreMakerData.GetNoteIdCacheOrRebuild();
			if (selectedNoteIdList.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					if (noteIdCacheOrRebuild.TryGetValue(selectedNoteIdList[num], out var value) && (value.previousConnectionId != -1 || value.nextConnectionId != -1))
					{
						global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();
						value.FindConnectedNotes(noteIdCacheOrRebuild, list);
						if (list.Count >= 1)
						{
							int num2 = 0;
							while (true)
							{
								global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = list[num2];
								global::System.Collections.Generic.List<int> tempSelectedNoteIds2 = _tempSelectedNoteIds;
								int id = musicScoreNoteBase.id;
								if (!tempSelectedNoteIds2.Contains(id))
								{
									_tempSelectedNoteIds.Add(id);
								}
								if (num2 + 1 >= list.Count)
								{
									break;
								}
								num2++;
							}
						}
					}
					if (num + 1 >= selectedNoteIdList.Count)
					{
						break;
					}
					num++;
				}
			}
			_model.MusicScoreMakerData.ClearSelectedNotes();
			_model.MusicScoreMakerData.AddSelectedNoteRange(_tempSelectedNoteIds);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
		}

		private int ClampDeltaLaneForSelectedNotes(int deltaLane, global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition noteTapPosition)
		{
			global::System.Collections.Generic.List<int>.Enumerator enumerator = _model.MusicScoreMakerData.SelectedNoteIdList.GetEnumerator();
			int num = int.MaxValue;
			int num2 = int.MinValue;
			int num3 = int.MaxValue;
			try
			{
				while (enumerator.MoveNext())
				{
					int current = enumerator.Current;
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = _model.MusicScoreMakerData.FindNote(current);
					if (musicScoreNoteBase != null && !musicScoreNoteBase.isSkip)
					{
						num = global::System.Math.Min(num, musicScoreNoteBase.laneStart);
						num2 = global::System.Math.Max(num2, musicScoreNoteBase.laneEnd);
						int laneStart = musicScoreNoteBase.laneStart;
						num3 = global::System.Math.Min(num3, musicScoreNoteBase.laneEnd - laneStart);
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			foreach (int selectedTemporaryNoteId in _model.MusicScoreMakerData.SelectedTemporaryNoteIdList)
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase2 = _model.MusicScoreMakerData.FindNote(selectedTemporaryNoteId);
				if (musicScoreNoteBase2 != null && !musicScoreNoteBase2.isSkip)
				{
					num = global::System.Math.Min(num, musicScoreNoteBase2.laneStart);
					num2 = global::System.Math.Max(num2, musicScoreNoteBase2.laneEnd);
					int laneStart2 = musicScoreNoteBase2.laneStart;
					num3 = global::System.Math.Min(num3, musicScoreNoteBase2.laneEnd - laneStart2);
				}
			}
			int num4;
			if (num == int.MaxValue)
			{
				num4 = deltaLane;
			}
			else if ((uint)noteTapPosition >= 2u)
			{
				switch (noteTapPosition)
				{
				default:
					num4 = deltaLane;
					break;
				case global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition.right:
					num4 = ((num2 + deltaLane > global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.LaneCountMinus1) ? (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.LaneCountMinus1 - num2) : deltaLane);
					if (num3 != int.MaxValue)
					{
						num4 = ((num4 < 0 - num3) ? (-num3) : num4);
					}
					break;
				case global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition.left:
					num4 = ((num3 != int.MaxValue) ? ((((num + deltaLane < 0) ? (-num) : deltaLane) > num3) ? num3 : ((num + deltaLane < 0) ? (-num) : deltaLane)) : ((num + deltaLane < 0) ? (-num) : deltaLane));
					break;
				}
			}
			else
			{
				int laneCountMinus = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.LaneCountMinus1;
				num4 = ((((num + deltaLane < 0) ? (-num) : deltaLane) + num2 > laneCountMinus) ? (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.LaneCountMinus1 - num2) : ((num + deltaLane < 0) ? (-num) : deltaLane));
			}
			return num4;
		}

		private void InvalidateMaxFocusableTicksCache()
		{
			_maxFocusableTicksCacheValid = false;
		}

		private void SetupTimelineEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedMusicScoreBarIndexEvent, float>(GetSelectedMusicScoreBarIndex);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.SetSelectedMusicScoreBarIndexEvent>(SetSelectedMusicScoreBarIndex);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreScaleEvent, float>(GetCurrentMusicScoreScale);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreStartTicksEvent, long>(GetCurrentMusicScoreStartTicks);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.SetFocusTicksEvent>(SetFocusTicks);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.GetFocusTicksEvent, long>(GetFocusTicks);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.GetQuantizeTicksEvent, long>(GetQuantizeTicks);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.GetQuantizeDivisionEvent, int>(GetQuantizeDivision);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.SetQuantizeDivisionEvent>(SetQuantizeDivision);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.GetQuantizeTypeEvent, global::Sekai.MusicScoreMaker.Ingame.Models.QuantizeSettings.QuantizeType>(GetQuantizeType);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.SetQuantizeTypeEvent>(SetQuantizeType);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.GetQuantizeStrengthEvent, float>(GetQuantizeStrength);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.SetQuantizeStrengthEvent>(SetQuantizeStrength);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.ZoomInTimelineEvent>(ZoomInTimeline);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.ZoomOutTimelineEvent>(ZoomOutTimeline);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.UpdateBarLinePreviewEvent>(UpdateBarLinePreview);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.GetMusicScoreTicksMaxEvent, long>(GetMusicScoreTicksMax);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.GetTimelineFocusDiffEvent, long>(GetTimelineFocusDiff);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.InvalidateMaxFocusableTicksCacheEvent>(OnInvalidateMaxTicksCache);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.AddMusicScoreTimeSliderValue>(AddSliderValue);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.SubtractMusicScoreTimeSliderValue>(SubtractSliderValue);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.SetZoomTimelineScaleEvent>(SetZoomTimelineScale);
		}

		private void DisposeTimelineEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedMusicScoreBarIndexEvent, float>(GetSelectedMusicScoreBarIndex);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.SetSelectedMusicScoreBarIndexEvent>(SetSelectedMusicScoreBarIndex);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreScaleEvent, float>(GetCurrentMusicScoreScale);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreStartTicksEvent, long>(GetCurrentMusicScoreStartTicks);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.SetFocusTicksEvent>(SetFocusTicks);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.GetFocusTicksEvent, long>(GetFocusTicks);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.GetQuantizeTicksEvent, long>(GetQuantizeTicks);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.GetQuantizeDivisionEvent, int>(GetQuantizeDivision);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.SetQuantizeDivisionEvent>(SetQuantizeDivision);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.GetQuantizeTypeEvent, global::Sekai.MusicScoreMaker.Ingame.Models.QuantizeSettings.QuantizeType>(GetQuantizeType);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.SetQuantizeTypeEvent>(SetQuantizeType);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.GetQuantizeStrengthEvent, float>(GetQuantizeStrength);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.SetQuantizeStrengthEvent>(SetQuantizeStrength);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.ZoomInTimelineEvent>(ZoomInTimeline);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.ZoomOutTimelineEvent>(ZoomOutTimeline);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.UpdateBarLinePreviewEvent>(UpdateBarLinePreview);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.GetMusicScoreTicksMaxEvent, long>(GetMusicScoreTicksMax);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.GetTimelineFocusDiffEvent, long>(GetTimelineFocusDiff);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.InvalidateMaxFocusableTicksCacheEvent>(OnInvalidateMaxTicksCache);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.AddMusicScoreTimeSliderValue>(AddSliderValue);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.SubtractMusicScoreTimeSliderValue>(SubtractSliderValue);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.SetZoomTimelineScaleEvent>(SetZoomTimelineScale);
		}

		private void ZoomInTimeline(global::Sekai.MusicScoreMaker.Ingame.Events.ZoomInTimelineEvent evt)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			_scrollVelocityTicksPerSecond = 0f;
			_smoothedScrollVelocity = 0f;
			float currentMusicScoreScale = model.CurrentMusicScoreScale;
			float zoomTimelineStep = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineStep;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model2 = _model;
			model2.CurrentMusicScoreScale = ((!(currentMusicScoreScale < zoomTimelineStep)) ? (model2.CurrentMusicScoreScale + global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineStep) : global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineStep);
			if (_model.CurrentMusicScoreScale > global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineScaleMax)
			{
				_model.CurrentMusicScoreScale = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineScaleMax;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreSelectAreaEvent());
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicScorePreviewDragEvent());
			if (!_model.IsMusicPlaying)
			{
				global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
				global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicPlayTimePreviewEvent updateMusicPlayTimePreviewEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicPlayTimePreviewEvent();
				updateMusicPlayTimePreviewEvent.Ticks = _model.FocusTicks;
				instance.Publish(updateMusicPlayTimePreviewEvent);
				UpdateMusicTimeTextEventFromFocusTicks();
			}
			global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance2 = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
			global::Sekai.MusicScoreMaker.Ingame.Events.ZoomTimelineScaleChangedEvent zoomTimelineScaleChangedEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.ZoomTimelineScaleChangedEvent();
			zoomTimelineScaleChangedEvent.Scale = _model.CurrentMusicScoreScale;
			instance2.Publish(zoomTimelineScaleChangedEvent);
		}

		private void ZoomOutTimeline(global::Sekai.MusicScoreMaker.Ingame.Events.ZoomOutTimelineEvent evt)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			_scrollVelocityTicksPerSecond = 0f;
			_smoothedScrollVelocity = 0f;
			model.CurrentMusicScoreScale -= global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineStep;
			if (_model.CurrentMusicScoreScale < global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineStep)
			{
				_model.CurrentMusicScoreScale = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineScaleMin;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreSelectAreaEvent());
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicScorePreviewDragEvent());
			if (!_model.IsMusicPlaying)
			{
				global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
				global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicPlayTimePreviewEvent updateMusicPlayTimePreviewEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicPlayTimePreviewEvent();
				updateMusicPlayTimePreviewEvent.Ticks = _model.FocusTicks;
				instance.Publish(updateMusicPlayTimePreviewEvent);
				UpdateMusicTimeTextEventFromFocusTicks();
			}
			global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance2 = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
			global::Sekai.MusicScoreMaker.Ingame.Events.ZoomTimelineScaleChangedEvent zoomTimelineScaleChangedEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.ZoomTimelineScaleChangedEvent();
			zoomTimelineScaleChangedEvent.Scale = _model.CurrentMusicScoreScale;
			instance2.Publish(zoomTimelineScaleChangedEvent);
		}

		private void SetZoomTimelineScale(global::Sekai.MusicScoreMaker.Ingame.Events.SetZoomTimelineScaleEvent evt)
		{
			_scrollVelocityTicksPerSecond = 0f;
			_smoothedScrollVelocity = 0f;
			float num = evt.Scale;
			if (num > global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineScaleMax)
			{
				num = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineScaleMax;
			}
			if (num < global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineScaleMin)
			{
				num = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineScaleMin;
			}
			_model.CurrentMusicScoreScale = num;
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreSelectAreaEvent());
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicScorePreviewDragEvent());
			if (!_model.IsMusicPlaying)
			{
				global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
				global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicPlayTimePreviewEvent updateMusicPlayTimePreviewEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicPlayTimePreviewEvent();
				updateMusicPlayTimePreviewEvent.Ticks = _model.FocusTicks;
				instance.Publish(updateMusicPlayTimePreviewEvent);
				UpdateMusicTimeTextEventFromFocusTicks();
			}
			global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance2 = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
			global::Sekai.MusicScoreMaker.Ingame.Events.ZoomTimelineScaleChangedEvent zoomTimelineScaleChangedEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.ZoomTimelineScaleChangedEvent();
			zoomTimelineScaleChangedEvent.Scale = _model.CurrentMusicScoreScale;
			instance2.Publish(zoomTimelineScaleChangedEvent);
		}

		private float GetSelectedMusicScoreBarIndex(global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedMusicScoreBarIndexEvent arg)
		{
			return _model.SelectedMusicScoreBarIndex;
		}

		private void SetSelectedMusicScoreBarIndex(global::Sekai.MusicScoreMaker.Ingame.Events.SetSelectedMusicScoreBarIndexEvent obj)
		{
			_model.SelectedMusicScoreBarIndex = obj.SelectedBarIndex;
		}

		private float GetCurrentMusicScoreScale(global::Sekai.MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreScaleEvent arg)
		{
			return _model.CurrentMusicScoreScale;
		}

		private void SetFocusTicks(global::Sekai.MusicScoreMaker.Ingame.Events.SetFocusTicksEvent obj)
		{
			if (!_isApplyingInertiaScroll)
			{
				_scrollVelocityTicksPerSecond = 0f;
				_smoothedScrollVelocity = 0f;
			}
			SetFocusTicks(obj.Ticks);
			long focusTicks = _model.FocusTicks;
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreSelectAreaEvent());
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicScorePreviewDragEvent());
			if (!_model.IsMusicPlaying)
			{
				global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
				global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicPlayTimePreviewEvent updateMusicPlayTimePreviewEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicPlayTimePreviewEvent();
				updateMusicPlayTimePreviewEvent.Ticks = focusTicks;
				instance.Publish(updateMusicPlayTimePreviewEvent);
				UpdateMusicTimeTextEventFromFocusTicks();
			}
		}

		private void SetFocusTicks(long value)
		{
			long num = value & ~((long)((ulong)value >> 63 << 63) >> 63);
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			long maxFocusableTicks = GetMaxFocusableTicks();
			model.FocusTicks = ((num <= maxFocusableTicks) ? num : maxFocusableTicks);
		}

		private long ClampFocusTicks(long value)
		{
			long num = value & ~((long)((ulong)value >> 63 << 63) >> 63);
			long maxFocusableTicks = GetMaxFocusableTicks();
			return (num <= maxFocusableTicks) ? num : maxFocusableTicks;
		}

		private long ClampTicksToValidRange(long value)
		{
			long num = value & ~((long)((ulong)value >> 63 << 63) >> 63);
			long maxFocusableTicks = GetMaxFocusableTicks();
			return (num <= maxFocusableTicks) ? num : maxFocusableTicks;
		}

		private long GetMaxFocusableTicks()
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = model.MusicScoreMakerData;
			long num;
			if (musicScoreMakerData != null)
			{
				if (model.MasterMusicSec <= 0)
				{
					return model.MusicScoreTicksMax;
				}
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> musicScoreEventDataList = musicScoreMakerData.MusicScoreEventDataList;
				if (musicScoreEventDataList == null)
				{
					num = 0L;
				}
				else
				{
					int num2 = CalculateBpmAndTimeSignatureEventHash(musicScoreEventDataList);
					if (ShouldUseMaxFocusableTicksCache(num2))
					{
						num = _maxFocusableTicksCache;
					}
					else
					{
						float num3 = _model.MasterMusicSec;
						float num4 = 0f;
						float num5 = num3;
						uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
						uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
						num = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTicksFromTime((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 & num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 > num4)) ? num4 : num5))))), musicScoreEventDataList);
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model2 = _model;
						_maxFocusableTicksCacheValid = true;
						_maxFocusableTicksEventHashCache = num2;
						_maxFocusableTicksMasterMusicSecCache = model2.MasterMusicSec;
						float fillerSec = model2.FillerSec;
						_maxFocusableTicksCache = num;
						_maxFocusableTicksFillerSecCache = fillerSec;
					}
				}
			}
			else
			{
				num = 0L;
			}
			return num;
		}

		private long ComputeMaxTicksForEventList(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> eventList)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			if (model == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (eventList != null)
			{
				if (model.MusicScoreMakerData == null)
				{
					return 0L;
				}
				int masterMusicSec = model.MasterMusicSec;
				if (masterMusicSec > 0)
				{
					float num = masterMusicSec;
					float num2 = 0f;
					float num3 = num;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					return Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTicksFromTime((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 > num2)) ? num2 : num3))))), eventList);
				}
				return model.MusicScoreTicksMax;
			}
			return 0L;
		}

		private static int CalculateBpmAndTimeSignatureEventHash(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> eventList)
		{
			int num2;
			if (eventList.Count >= 1)
			{
				int num = 0;
				num2 = 17;
				long num3 = 17L;
				while (true)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData musicScoreEventData = eventList[num];
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType eventType = musicScoreEventData.eventType;
					if (eventType == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature || eventType == global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.BPM)
					{
						object changeValue = musicScoreEventData.changeValue;
						int num4 = (int)musicScoreEventData.ticks;
						int num5 = (int)((ulong)musicScoreEventData.ticks >> 32);
						int num6 = changeValue?.GetHashCode() ?? 0;
						int num7 = (int)(((eventType & (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType)0x7FFFFFF) + ((((int)(num3 & 0x3FFFFFL) << 5) - (int)(num3 & 0x7FFFFFFL)) & 0x7FFFFFF)) & (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType)0x7FFFFFF);
						int num8 = (int)(((eventType & (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType)0x3FFFFF) + ((((int)(num3 & 0x1FFFFL) << 5) - (int)(num3 & 0x3FFFFFL)) & 0x3FFFFF)) & (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType)0x3FFFFF);
						int num9 = ((((num8 << 5) - num7) & 0x7FFFFFF) + (num4 & 0x7FFFFFF)) & 0x7FFFFFF;
						int num10 = (int)(num6 + (((((((((((((int)(((eventType & (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType)0x1FFFF) + ((((int)(num3 & 0xFFFL) << 5) - (int)(num3 & 0x1FFFFL)) & 0x1FFFF)) & (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType)0x1FFFF) << 5) - num8) & 0x3FFFFF) + (num4 & 0x3FFFFF)) & 0x3FFFFF) << 5) - num9) & 0x7FFFFFF) + (num5 & 0x7FFFFFF)) & 0x7FFFFFF) << 5) - ((num9 << 5) - ((num7 << 5) - (eventType + (((int)(num3 & 0x7FFFFFFL) << 5) - num2)) + num4) + num5)));
						num2 = num10;
						num3 = (uint)num10;
					}
					if (num + 1 >= eventList.Count)
					{
						break;
					}
					num++;
				}
			}
			else
			{
				num2 = 17;
			}
			return num2;
		}

		private bool ShouldUseMaxFocusableTicksCache(int eventHash)
		{
			if (_maxFocusableTicksCacheValid)
			{
				if (_maxFocusableTicksEventHashCache != eventHash)
				{
					return false;
				}
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
				if (_maxFocusableTicksMasterMusicSecCache != model.MasterMusicSec)
				{
					return false;
				}
				return global::System.Math.Abs(_maxFocusableTicksFillerSecCache - model.FillerSec) < 0.0001f;
			}
			return false;
		}

		private long GetFocusTicks(global::Sekai.MusicScoreMaker.Ingame.Events.GetFocusTicksEvent arg)
		{
			return _model.FocusTicks;
		}

		private long GetCurrentMusicScoreStartTicks(global::Sekai.MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreStartTicksEvent arg)
		{
			long showTicksRange = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetShowTicksRange();
			float showFocusTicksRate = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowFocusTicksRate;
			double num3;
			if (!((double)showTicksRange * (double)showFocusTicksRate >= 0.0))
			{
				if ((((double)showTicksRange * (double)showFocusTicksRate != global::System.Math.Truncate((double)showTicksRange * (double)showFocusTicksRate)) ? ((double)showTicksRange * (double)showFocusTicksRate - global::System.Math.Truncate((double)showTicksRange * (double)showFocusTicksRate)) : (((double)showTicksRange * (double)showFocusTicksRate == 0.0) ? ((double)showTicksRange * (double)showFocusTicksRate) : ((!((double)showTicksRange * (double)showFocusTicksRate < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num = -1.0;
					double num2 = global::System.Math.Truncate((double)showTicksRange * (double)showFocusTicksRate);
					num3 = (((((num2 != num2) ? 0L : ((!(num2 < 9.223372036854776E+18)) ? long.MaxValue : ((num2 > -9.223372036854776E+18) ? ((long)num2) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((double)showTicksRange * (double)showFocusTicksRate) + num) : global::System.Math.Truncate((double)showTicksRange * (double)showFocusTicksRate));
				}
				else
				{
					num3 = global::System.Math.Ceiling((double)showTicksRange * (double)showFocusTicksRate + -0.5);
				}
			}
			else if ((((double)showTicksRange * (double)showFocusTicksRate != global::System.Math.Truncate((double)showTicksRange * (double)showFocusTicksRate)) ? ((double)showTicksRange * (double)showFocusTicksRate - global::System.Math.Truncate((double)showTicksRange * (double)showFocusTicksRate)) : (((double)showTicksRange * (double)showFocusTicksRate == 0.0) ? ((double)showTicksRange * (double)showFocusTicksRate) : ((!((double)showTicksRange * (double)showFocusTicksRate < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				double num = 1.0;
				double num4 = global::System.Math.Truncate((double)showTicksRange * (double)showFocusTicksRate);
				num3 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate((double)showTicksRange * (double)showFocusTicksRate) + num) : global::System.Math.Truncate((double)showTicksRange * (double)showFocusTicksRate));
			}
			else
			{
				num3 = global::System.Math.Floor((double)showTicksRange * (double)showFocusTicksRate + 0.5);
			}
			long num5 = _model.FocusTicks;
			long num6;
			if (num3 == double.PositiveInfinity)
			{
				num6 = long.MinValue;
			}
			else
			{
				double num7 = num3;
				num6 = ((num7 != num7) ? 0L : ((!(num7 < 9.223372036854776E+18)) ? long.MaxValue : ((num7 > -9.223372036854776E+18) ? ((long)num7) : long.MinValue)));
			}
			return num5 - num6;
		}

		private long GetMusicScoreTicksMax(global::Sekai.MusicScoreMaker.Ingame.Events.GetMusicScoreTicksMaxEvent arg)
		{
			return GetMaxFocusableTicks();
		}

		private void OnInvalidateMaxTicksCache(global::Sekai.MusicScoreMaker.Ingame.Events.InvalidateMaxFocusableTicksCacheEvent arg)
		{
			_maxFocusableTicksCacheValid = false;
		}

		private void UpdateBarLinePreview(global::Sekai.MusicScoreMaker.Ingame.Events.UpdateBarLinePreviewEvent arg)
		{
		}

		private long GetQuantizeTicks(global::Sekai.MusicScoreMaker.Ingame.Events.GetQuantizeTicksEvent arg)
		{
			return _model.QuantizeTicks;
		}

		private int GetQuantizeDivision(global::Sekai.MusicScoreMaker.Ingame.Events.GetQuantizeDivisionEvent arg)
		{
			return _model.QuantizeDivision;
		}

		private void SetQuantizeDivision(global::Sekai.MusicScoreMaker.Ingame.Events.SetQuantizeDivisionEvent obj)
		{
			_model.SetQuantizeDivision(obj.Division);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
		}

		private global::Sekai.MusicScoreMaker.Ingame.Models.QuantizeSettings.QuantizeType GetQuantizeType(global::Sekai.MusicScoreMaker.Ingame.Events.GetQuantizeTypeEvent arg)
		{
			return _model.QuantizeType;
		}

		private void SetQuantizeType(global::Sekai.MusicScoreMaker.Ingame.Events.SetQuantizeTypeEvent obj)
		{
			_model.QuantizeType = obj.QuantizeType;
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
		}

		private float GetQuantizeStrength(global::Sekai.MusicScoreMaker.Ingame.Events.GetQuantizeStrengthEvent arg)
		{
			return _model.QuantizeStrength;
		}

		private void SetQuantizeStrength(global::Sekai.MusicScoreMaker.Ingame.Events.SetQuantizeStrengthEvent obj)
		{
			_model.QuantizeStrength = obj.Strength;
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
		}

		private long GetTimelineFocusDiff(global::Sekai.MusicScoreMaker.Ingame.Events.GetTimelineFocusDiffEvent arg)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			long inputStartTicks = model.InputStartTicks;
			if (inputStartTicks == long.MinValue)
			{
				return 0L;
			}
			return model.FocusTicks - inputStartTicks;
		}

		private void UpdateInputStartTicks()
		{
			if (global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerInputUtility.IsInputStarted())
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
				if (model.InputStartTicks == long.MinValue)
				{
					model.InputStartTicks = model.FocusTicks;
				}
			}
			else if (global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerInputUtility.IsInputEnded())
			{
				_model.InputStartTicks = long.MinValue;
			}
		}

		private void SetInputStartTicks()
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			if (model.InputStartTicks == long.MinValue)
			{
				model.InputStartTicks = model.FocusTicks;
			}
		}

		private void ClearInputStartTicks()
		{
			_model.InputStartTicks = long.MinValue;
		}

		private void AddSliderValue(global::Sekai.MusicScoreMaker.Ingame.Events.AddMusicScoreTimeSliderValue value)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			_scrollVelocityTicksPerSecond = 0f;
			_smoothedScrollVelocity = 0f;
			if (!model.IsMusicPlaying)
			{
				MoveSliderValueByQuantizeUnit(isAdd: true);
			}
		}

		private void SubtractSliderValue(global::Sekai.MusicScoreMaker.Ingame.Events.SubtractMusicScoreTimeSliderValue value)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			_scrollVelocityTicksPerSecond = 0f;
			_smoothedScrollVelocity = 0f;
			if (!model.IsMusicPlaying)
			{
				MoveSliderValueByQuantizeUnit(isAdd: false);
			}
		}

		private void MoveSliderValueByQuantizeUnit(bool isAdd)
		{
			long focusTicks = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetFocusTicks();
			long quantizeTicks = GetQuantizeTicks();
			long num = ((!isAdd) ? (-quantizeTicks) : quantizeTicks);
			long num2;
			if (global::System.Math.Floor((double)focusTicks / (double)quantizeTicks + 0.5) == double.PositiveInfinity)
			{
				num2 = long.MinValue;
			}
			else
			{
				double num3 = global::System.Math.Floor((double)focusTicks / (double)quantizeTicks + 0.5);
				num2 = ((num3 != num3) ? 0L : ((!(num3 < 9.223372036854776E+18)) ? long.MaxValue : ((num3 > -9.223372036854776E+18) ? ((long)num3) : long.MinValue)));
			}
			long num4 = num + num2 * quantizeTicks;
			long num5 = ((!isAdd) ? (-quantizeTicks) : quantizeTicks);
			long num6;
			if (global::System.Math.Floor((double)focusTicks / (double)quantizeTicks + 0.5) == double.PositiveInfinity)
			{
				num6 = long.MinValue;
			}
			else
			{
				double num7 = global::System.Math.Floor((double)focusTicks / (double)quantizeTicks + 0.5);
				num6 = ((num7 != num7) ? 0L : ((!(num7 < 9.223372036854776E+18)) ? long.MaxValue : ((num7 > -9.223372036854776E+18) ? ((long)num7) : long.MinValue)));
			}
			Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.SetFocusTicks(num4 & ~((long)((ulong)(num5 + num6 * quantizeTicks) >> 63 << 63) >> 63));
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateTimelineSliderValueWithoutNotifyEvent());
			UpdateMusicTimeTextEventFromFocusTicks();
		}

		private static long GetQuantizeTicks()
		{
			int num = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetQuantizeDivisionEvent, int>(new global::Sekai.MusicScoreMaker.Ingame.Events.GetQuantizeDivisionEvent());
			int num2 = 1920;
			int num3 = num;
			int num4 = num2;
			long result;
			if (num3 switch
			{
				0 => 0, 
				-1 => -num4, 
				_ => num4 / num3, 
			} > 1)
			{
				int num5 = 1920;
				int num6 = num;
				int num7 = num5;
				result = (uint)(num6 switch
				{
					0 => 0, 
					-1 => -num7, 
					_ => num7 / num6, 
				});
			}
			else
			{
				result = 1L;
			}
			return result;
		}

		private void SetupToolEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.GetMusicScoreMakerDataEvent, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData>(GetMusicScoreMakerData);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.OnToolIconClickEvent>(OnToolIconClick);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.IsAreaSelectModeEvent, bool>(IsAreaSelectMode);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.IsRemoveModeEvent, bool>(IsRemoveMode);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.OnTestPlayEvent>(OnTestPlay);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicSelectorEvent>(OnMusicSelector);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.OpenMusicScoreSaveDataManagerDialogEvent>(OpenMusicScoreSaveDataManagerDialog);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.AutoSaveMusicScoreEvent>(AutoSaveMusicScore);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.SaveMusicScoreEvent>(SaveMusicScore);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.QuickSaveMusicScoreEvent>(QuickSaveMusicScore);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.SaveDraftScreenMusicScoreEvent>(SaveDraftScreenMusicScore);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.LoadMusicScoreEvent>(LoadMusicScore);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.DeleteMusicScoreEvent>(DeleteMusicScore);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.LoadMusicScoreNamesEvent, (string, global::System.DateTime)[]>(LoadMusicScoreNames);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedToolTypeEvent, Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ToolType>(GetSelectedToolType);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedNoteCategoryEvent, global::Sekai.Live.NoteCategory>(GetSelectedNoteCategory);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedNoteTypeEvent, global::Sekai.Live.NoteType>(GetSelectedNoteType);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedNoteDirectionEvent, global::Sekai.Live.NoteDirection>(GetSelectedNoteDirection);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedNoteLineTypeEvent, global::Sekai.Live.NoteLineType>(GetSelectedNoteLineType);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedIsSkipEvent, bool>(GetSelectedIsSkip);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.IsEditRestrictedEvent, bool>(IsEditRestricted);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.ToggleEditRestrictedEvent>(ToggleEditRestricted);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.OpenToolOptionDialogEvent>(OpenToolOptionDialog);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.ShowRightSubWindowEvent>(OnShowRightSubWindow);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.JumpToNextInvalidPlacementEvent>(OnJumpToNextInvalidPlacement);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.EnableInvalidPlacementCheckChangedEvent>(OnEnableInvalidPlacementCheckChanged);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.SwitchAreaSelectModeEvent>(SwitchAreaSelectMode);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.SwitchCriticalFilterEvent>(SwitchCriticalFilter);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.IsCriticalFilterEnabledEvent, bool>(IsCriticalFilterEnabled);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.ClearNotesAndSpeedEventsEvent>(ClearNotesAndSpeedEvents);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.ShowClearNotesAndSpeedEventsDialogEvent>(ShowClearNotesAndSpeedEventsDialog);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent>(OnRecheckJudgmentNoteGap);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.CallTutorialEvent>(CallTutorial);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.ShowNoteAndComboCountDialogEvent>(ShowNoteAndComboCountDialog);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.EditGuard = OnEditGuardForFullCombo;
		}

		private void DisposeToolEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.GetMusicScoreMakerDataEvent, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData>(GetMusicScoreMakerData);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.OnToolIconClickEvent>(OnToolIconClick);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.IsAreaSelectModeEvent, bool>(IsAreaSelectMode);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.IsRemoveModeEvent, bool>(IsRemoveMode);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.OnTestPlayEvent>(OnTestPlay);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicSelectorEvent>(OnMusicSelector);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.OpenMusicScoreSaveDataManagerDialogEvent>(OpenMusicScoreSaveDataManagerDialog);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.AutoSaveMusicScoreEvent>(AutoSaveMusicScore);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.SaveMusicScoreEvent>(SaveMusicScore);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.QuickSaveMusicScoreEvent>(QuickSaveMusicScore);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.SaveDraftScreenMusicScoreEvent>(SaveDraftScreenMusicScore);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.LoadMusicScoreEvent>(LoadMusicScore);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.DeleteMusicScoreEvent>(DeleteMusicScore);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.LoadMusicScoreNamesEvent, (string, global::System.DateTime)[]>(LoadMusicScoreNames);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedToolTypeEvent, Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ToolType>(GetSelectedToolType);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedNoteCategoryEvent, global::Sekai.Live.NoteCategory>(GetSelectedNoteCategory);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedNoteTypeEvent, global::Sekai.Live.NoteType>(GetSelectedNoteType);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedNoteDirectionEvent, global::Sekai.Live.NoteDirection>(GetSelectedNoteDirection);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedNoteLineTypeEvent, global::Sekai.Live.NoteLineType>(GetSelectedNoteLineType);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedIsSkipEvent, bool>(GetSelectedIsSkip);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.IsEditRestrictedEvent, bool>(IsEditRestricted);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.ToggleEditRestrictedEvent>(ToggleEditRestricted);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.OpenToolOptionDialogEvent>(OpenToolOptionDialog);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.ShowRightSubWindowEvent>(OnShowRightSubWindow);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.JumpToNextInvalidPlacementEvent>(OnJumpToNextInvalidPlacement);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.EnableInvalidPlacementCheckChangedEvent>(OnEnableInvalidPlacementCheckChanged);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.SwitchAreaSelectModeEvent>(SwitchAreaSelectMode);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.SwitchCriticalFilterEvent>(SwitchCriticalFilter);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.IsCriticalFilterEnabledEvent, bool>(IsCriticalFilterEnabled);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.ClearNotesAndSpeedEventsEvent>(ClearNotesAndSpeedEvents);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.ShowClearNotesAndSpeedEventsDialogEvent>(ShowClearNotesAndSpeedEventsDialog);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent>(OnRecheckJudgmentNoteGap);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.CallTutorialEvent>(CallTutorial);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.ShowNoteAndComboCountDialogEvent>(ShowNoteAndComboCountDialog);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.EditGuard = null;
		}

		private global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData GetMusicScoreMakerData(global::Sekai.MusicScoreMaker.Ingame.Events.GetMusicScoreMakerDataEvent dataEvent)
		{
			return _model.MusicScoreMakerData;
		}

		private void OnToolIconClick(global::Sekai.MusicScoreMaker.Ingame.Events.OnToolIconClickEvent obj)
		{
			if (global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerInputUtility.IsMultipleInputActive())
			{
				return;
			}
			Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ToolType toolType = obj.ToolType;
			if ((uint)(toolType + -15) <= 7u)
			{
				switch (toolType + -15)
				{
				case (Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ToolType)7:
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model3 = _model;
					model3.IsEditRestricted = (byte)(sbyte)((model3.IsEditRestricted ? 1u : 0u) ^ 1u) != 0;
					return;
				}
				case (Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ToolType)6:
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicSelectorEvent());
					return;
				case (Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ToolType)5:
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.OnTestPlayEvent());
					return;
				case (Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ToolType)4:
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model2 = _model;
					if (!model2.IsMusicPlaying)
					{
						model2.AreaSelectMode = (byte)(sbyte)((model2.AreaSelectMode ? 1u : 0u) ^ 1u) != 0;
					}
					return;
				}
				case (Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ToolType)2:
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
					model.RemoveMode = (byte)(sbyte)((model.RemoveMode ? 1u : 0u) ^ 1u) != 0;
					return;
				}
				case (Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ToolType)1:
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RedoEvent());
					return;
				default:
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UndoEvent());
					return;
				case (Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ToolType)3:
					break;
				}
			}
			else if (toolType == Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ToolType.None)
			{
				return;
			}
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model4 = _model;
			model4.RemoveMode = false;
			model4.SelectedToolType = toolType;
		}

		private void SwitchAreaSelectMode(global::Sekai.MusicScoreMaker.Ingame.Events.SwitchAreaSelectModeEvent e)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			if (!model.IsMusicPlaying)
			{
				model.AreaSelectMode = (byte)(sbyte)((model.AreaSelectMode ? 1u : 0u) ^ 1u) != 0;
			}
		}

		private void TryToggleAreaSelectMode()
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			if (!model.IsMusicPlaying)
			{
				model.AreaSelectMode = (byte)(sbyte)((model.AreaSelectMode ? 1u : 0u) ^ 1u) != 0;
			}
		}

		private void SwitchCriticalFilter(global::Sekai.MusicScoreMaker.Ingame.Events.SwitchCriticalFilterEvent e)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			model.CriticalFilterEnabled = (byte)(sbyte)((model.CriticalFilterEnabled ? 1u : 0u) ^ 1u) != 0;
		}

		private bool IsCriticalFilterEnabled(global::Sekai.MusicScoreMaker.Ingame.Events.IsCriticalFilterEnabledEvent obj)
		{
			return _model.CriticalFilterEnabled;
		}

		private void SelectedToolTypeAction(global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicScorePreviewClickEvent obj)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			if (model.IsEditRestricted || model.IsEventSettingMode || !model.IsNoteDataSelected)
			{
				return;
			}
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = model.MusicScoreMakerData;
			if (musicScoreMakerData.SelectedNoteIdList.Count <= 0 && musicScoreMakerData.SelectedTemporaryNoteIdList.Count < 1)
			{
				global::Sekai.Live.NoteCategory selectedNoteCategory = model.SelectedNoteCategory;
				if ((uint)selectedNoteCategory <= 13u)
				{
					if ((((1 << (int)selectedNoteCategory) & 3) | (int)((((uint)(1 << (int)selectedNoteCategory) >> 3) & 0xFF) << 3)) != 0)
					{
						AddToolTypeNote(obj);
					}
					else
					{
						AddToolTypeConnectionNote(obj);
					}
				}
			}
			else
			{
				musicScoreMakerData.ClearSelectedNotes();
				_model.MusicScoreMakerData.ClearSelectedTemporaryNotes();
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
			}
		}

		private void AddToolTypeConnectionNote(global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicScorePreviewClickEvent onMusicScorePreviewClickEvent)
		{
			global::UnityEngine.EventSystems.PointerEventData eventData = onMusicScorePreviewClickEvent.EventData;
			global::UnityEngine.Vector2 tapPosition = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcLocalPoint(eventData, eventData.pressPosition, _view.NotesViewRectTransform);
			long previewStartTicks = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewStartTicks();
			long previewEndTicks = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewEndTicks();
			global::UnityEngine.Rect rect = _view.NotesViewRectTransform.rect;
			long ticks = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcTapPositionToTicks(tapPosition, previewStartTicks, previewEndTicks, new global::UnityEngine.Vector2
			{
				x = rect.width,
				y = rect.height
			});
			int num = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcTapPositionToLane(tapPosition, new global::UnityEngine.Vector2
			{
				x = rect.width,
				y = rect.height
			});
			if ((uint)num >> 31 << 31 != 0 || num > global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.LaneCountMinus1)
			{
				return;
			}
			global::UnityEngine.RectTransform notesViewRectTransform = _view.NotesViewRectTransform;
			if (TryFindRayHitLongNote(eventData, out var longNote))
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
				int id = longNote.id;
				global::Sekai.Live.NoteCategory selectedNoteCategory = model.SelectedNoteCategory;
				global::Sekai.Live.NoteLineType selectedNoteLineType = model.SelectedNoteLineType;
				bool selectedIsSkip = model.SelectedIsSkip;
				global::Sekai.MusicScoreMaker.Ingame.Events.AddNoteListEvent addNoteListEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.AddNoteListEvent();
				addNoteListEvent.NoteId = id;
				addNoteListEvent.Ticks = ticks;
				addNoteListEvent.NoteLineType = selectedNoteLineType;
				addNoteListEvent.NoteCategory = selectedNoteCategory;
				addNoteListEvent.Lane = num;
				addNoteListEvent.IsSkip = selectedIsSkip;
				if (TryAddNoteList(addNoteListEvent))
				{
					PlayToolTypeToNoteSe();
				}
				else
				{
					PlayNotePlacementFailSe();
				}
			}
		}

		private void AddToolTypeNote(global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicScorePreviewClickEvent obj)
		{
			global::UnityEngine.EventSystems.PointerEventData eventData = obj.EventData;
			global::UnityEngine.Vector2 tapPosition = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcLocalPoint(eventData, eventData.pressPosition, _view.NotesViewRectTransform);
			long previewStartTicks = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewStartTicks();
			long previewEndTicks = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewEndTicks();
			global::UnityEngine.Rect rect = _view.NotesViewRectTransform.rect;
			long ticks = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcTapPositionToTicks(tapPosition, previewStartTicks, previewEndTicks, new global::UnityEngine.Vector2
			{
				x = rect.width,
				y = rect.height
			});
			int num = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcTapPositionToLane(tapPosition, new global::UnityEngine.Vector2
			{
				x = rect.width,
				y = rect.height
			});
			if ((uint)num >> 31 << 31 == 0 && !((float)num > (float)global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.LaneCountMinus1))
			{
				AddNote(num, ticks);
				PlayToolTypeToNoteSe();
			}
		}

		private bool IsAreaSelectMode(global::Sekai.MusicScoreMaker.Ingame.Events.IsAreaSelectModeEvent obj)
		{
			return _model.AreaSelectMode;
		}

		private bool IsRemoveMode(global::Sekai.MusicScoreMaker.Ingame.Events.IsRemoveModeEvent obj)
		{
			return _model.RemoveMode;
		}

		private void OnMusicSelector(global::Sekai.MusicScoreMaker.Ingame.Events.OnMusicSelectorEvent obj)
		{
			OpenMusicSelectorDialog();
		}

		private void OnTestPlay(global::Sekai.MusicScoreMaker.Ingame.Events.OnTestPlayEvent evt)
		{
			RecalculateInvalidPlacementsForTestPlay();
			if (HasBlockingInvalidPlacementsForTestPlay())
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.JumpToNextInvalidPlacementEvent());
				global::Sekai.DialogUtility.ShowCommonSubWindowDialog(global::Sekai.WordingManager.Get("MSG_MUSIC_SCORE_MAKER_INVALID_PLACEMENT"));
				return;
			}
			if (evt.IsFromFullComboCheck)
			{
				PlayTestLive(null, isFromFullComboCheck: true).Forget();
				return;
			}
			global::Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerTestPlayDialog dialog = null;
			dialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerTestPlayDialog>(global::Sekai.DialogType.MusicScoreMakerTestPlayDialog, () =>
			{
				PlayTestLive(dialog).Forget();
			}, null);
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			dialog.Setup(model.MusicId);
		}

		private async global::Cysharp.Threading.Tasks.UniTask PlayTestLive(global::Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerTestPlayDialog dialog, bool isFromFullComboCheck = false)
		{
			ScreenLayerMusicScoreMaker screenLayer = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMusicScoreMaker>(global::Sekai.MenuScreenType.MusicScoreMaker);
			if (screenLayer != null)
			{
				await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => screenLayer.IsSetupComplete);
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.SaveUndoRedoStack();
			global::Sekai.MusicCategory musicCategory = ((!(dialog != null)) ? GetSavedTestPlayMusicCategory() : dialog.GetSelectedMusicCategory());
			bool isAutoPlay;
			if (isFromFullComboCheck)
			{
				isAutoPlay = false;
			}
			else
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager).TypeHandle);
				isAutoPlay = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.AutoPlayEnabled;
			}
			int musicId = _model.MusicId;
			string difficultyStr = _model.Difficulty.ToLower();
			if (difficultyStr == "none")
			{
				difficultyStr = "master";
			}
			int deck = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.deck;
			global::Sekai.MasterMusicAll masterMusicAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(musicId);
			if (masterMusicAll != null && masterMusicAll.musicDifficulties != null)
			{
				global::Sekai.MasterMusicAllModel musicAll = new global::Sekai.MasterMusicAllModel(masterMusicAll);
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.MusicUtility).TypeHandle);
				int currentVocalId = global::Sekai.MusicUtility.GetCurrentVocalId(musicAll);
				global::Sekai.MasterMusicDifficulty difficulty = masterMusicAll.musicDifficulties.FirstOrDefault((global::Sekai.MasterMusicDifficulty x) => x.musicDifficulty == difficultyStr);
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager).TypeHandle);
				bool setStartMusicTimeMsEnabled = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.SetStartMusicTimeMsEnabled;
				if (isFromFullComboCheck)
				{
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager).TypeHandle);
					global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.SetStartMusicTimeMsEnabled = false;
				}
				long focusTicksForTestPlay = GetFocusTicksForTestPlay();
				if (HasNotesCheck(focusTicksForTestPlay))
				{
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager).TypeHandle);
					global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.SetStartMusicTimeMsEnabled = setStartMusicTimeMsEnabled;
					return;
				}
				SetFreeLiveBootData(musicId, currentVocalId, deck, focusTicksForTestPlay, difficulty, musicCategory, isAutoPlay);
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager).TypeHandle);
				global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.SetStartMusicTimeMsEnabled = setStartMusicTimeMsEnabled;
				ExecuteAutoSaveMusicScore();
				global::Sekai.Core.EntryPoint.PlayMode = Sekai.Core.PlayMode.SoloLive;
				SetScreenLayerMusicScoreMakerBootArg(isFromFullComboCheck, focusTicksForTestPlay == 0L);
				global::Sekai.LiveTransitioner.SafeForceFinish();
				_view.DeactivatePreviewForTransition();
				global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.LiveLoading);
				global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerLiveLoading>(global::Sekai.MenuScreenType.LiveLoading);
			}
			else
			{
				global::CP.LogUtility.LogError($"MasterMusicAll not found for musicId: {musicId}");
			}
		}

		private global::Sekai.MusicCategory GetSavedTestPlayMusicCategory()
		{
			global::Sekai.MusicCategory musicCategory;
			if (global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.TryGetTestPlayLiveModeType(out var liveModeType))
			{
				musicCategory = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ConvertLiveModeTypeToMusicCategory(liveModeType);
				if (musicCategory != global::Sekai.MusicCategory.none)
				{
					global::Sekai.MasterMusicAll masterMusicAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(_model.MusicId);
					musicCategory = ((masterMusicAll != null) ? ((!masterMusicAll.music.Categories.Contains(musicCategory)) ? global::Sekai.MusicCategory.none : musicCategory) : global::Sekai.MusicCategory.none);
				}
			}
			else
			{
				musicCategory = global::Sekai.MusicCategory.none;
			}
			return musicCategory;
		}

		private void SetScreenLayerMusicScoreMakerBootArg(bool isFromFullComboCheck = false, bool isAllNotesIncluded = false)
		{
			ScreenLayerMusicScoreMaker.BootArg bootArg = new ScreenLayerMusicScoreMaker.BootArg();
			bootArg.difficulty = _model.Difficulty;
			bootArg.musicId = _model.MusicId;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			bootArg.vocalId = model.VocalId;
			bootArg.FocusTicks = model.FocusTicks;
			bootArg.MusicScoreMakerData = model.MusicScoreMakerData;
			bootArg.baseMusicScoreId = _model.BaseMusicScoreId;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model2 = _model;
			bootArg.baseMusicDifficultyId = model2.BaseMusicDifficultyId;
			bootArg.LastSavedDataHash = model2.GetSavedDataHash();
			bootArg.LastAutoSavedDataHash = _model.GetAutoSavedDataHash();
			bootArg.IsReturnFromTestPlay = true;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model3 = _model;
			bootArg.QuantizeDivision = model3.QuantizeDivision;
			bootArg.LastSavedDraftSlotNo = model3.LastSavedDraftSlotNo;
			bootArg.LastSavedDraft = model3.LastSavedDraft;
			bootArg.FullComboDataHash = _model.GetFullComboDataHash();
			bootArg.MusicScoreDataHashAtTestPlay = _model.ComputeFullComboHash();
			bootArg.IsFromFullComboCheck = isFromFullComboCheck;
			bootArg.IsAllNotesIncludedInTestPlay = isAllNotesIncluded;
			bootArg.CurrentMusicScoreScale = _model.CurrentMusicScoreScale;
			MusicScoreMakerEntryPoint.MusicScoreMakerBootData musicScoreMakerBootData = new MusicScoreMakerEntryPoint.MusicScoreMakerBootData();
			musicScoreMakerBootData.bootData = bootArg;
			MusicScoreMakerEntryPoint.BootData = musicScoreMakerBootData;
		}

		private void SetFreeLiveBootData(int musicId, int vocalId, int deckId, long focusTicks, global::Sekai.MasterMusicDifficulty difficulty, global::Sekai.MusicCategory musicCategory, bool isAutoPlay)
		{
			int num = ((musicCategory == global::Sekai.MusicCategory.mv && global::Sekai.ApplicationLocalSettings.LoadFromStorage().IsOriginalMember) ? 1 : 0);
			global::Sekai.FreeLiveBootData freeLiveBootData = new global::Sekai.FreeLiveBootData(musicId, _model.Difficulty, vocalId, deckId, global::Sekai.LivePlayMode.Free, global::Sekai.LiveMusicData.CollaborationModeState.Off);
			freeLiveBootData.LiveEventData = CreateTestPlayLiveEventData(deckId, isAutoPlay);
			freeLiveBootData.MusicCategory = musicCategory;
			freeLiveBootData.MVQualityType = global::Sekai.LiveSettingData.LoadFromStorage()?.QualityType ?? global::Sekai.MVQualityType.Default;
			freeLiveBootData.IsAuto = isAutoPlay;
			if (num != 0)
			{
				freeLiveBootData.LiveModelData = new global::Sekai.LiveModelData(isOriginalMember: true);
			}
			global::Sekai.LiveMusicData musicData = freeLiveBootData.MusicData;
			musicData.IsTestPlay = true;
			freeLiveBootData.IsCustomMusicScore = true;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			long? num2 = null;
			musicData.MusicScore = model.ToMusicScore(focusTicks);
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model2 = _model;
			global::Sekai.LiveMusicData musicData2 = freeLiveBootData.MusicData;
			float fillerSec = model2.FillerSec;
			long fillerSec2;
			if (fillerSec == float.PositiveInfinity)
			{
				fillerSec2 = long.MinValue;
			}
			else
			{
				float num3 = fillerSec;
				fillerSec2 = ((num3 != num3) ? 0L : ((!(num3 < 9.223372E+18f)) ? long.MaxValue : ((num3 > -9.223372E+18f) ? ((long)num3) : long.MinValue)));
			}
			musicData2.StartMusicTimeMs = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.CalcStartMusicTimeMs(freeLiveBootData, fillerSec2);
			freeLiveBootData.MusicData.PlayStartEffectEnabled = false;
			global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.FreeLiveBootData = freeLiveBootData;
		}

		private global::Sekai.LiveEventData CreateTestPlayLiveEventData(int deckId, bool isAutoPlay)
		{
			// SekaiSL: lottery skills and combo cut-ins are cropped; with the empty arrays the editor passes, the result is the empty LiveEventData.
			return new global::Sekai.LiveEventData();
		}

		private bool HasNotesCheck(long focusTicks)
		{
			bool flag = HasNotesAfterFocusTicks(focusTicks);
			if (!flag)
			{
				global::Sekai.Common1ButtonDialog common1ButtonDialog = global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.Common1ButtonDialog>(global::Sekai.DialogType.Common1ButtonDialog, null, "MSG_MUSIC_SCORE_MAKER_NO_NOTES_FOR_TEST_PLAY", "WORD_OK", null);
			}
			return !flag;
		}

		private bool OnEditGuardForFullCombo(global::System.Action proceedAction)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			if (!model.HasConfirmedEditAfterFullCombo)
			{
				if (string.IsNullOrEmpty(model.GetFullComboDataHash()))
				{
					return false;
				}
				if (!_model.IsFullComboCleared)
				{
					return false;
				}
				global::Sekai.Common2ButtonDialog common2ButtonDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.Common2ButtonDialog>(global::Sekai.DialogType.Common2ButtonDialog, "MSG_MUSIC_SCORE_MAKER_EDIT_AFTER_FULL_COMBO", "WORD_OK", "WORD_CANCEL", () =>
				{
					_model.ConfirmEditAfterFullCombo();
					proceedAction?.Invoke();
				}, null);
				return true;
			}
			return false;
		}

		private long GetFocusTicksForTestPlay()
		{
			if (!global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.SetStartMusicTimeMsEnabled)
			{
				return 0L;
			}
			return _model.FocusTicks;
		}

		private bool HasNotesAfterFocusTicks(long focusTicks)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = _model.MusicScoreMakerData;
			if (musicScoreMakerData != null)
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteList = musicScoreMakerData.NoteList;
				if (noteList == null)
				{
					return false;
				}
				if (noteList.Count < 1)
				{
					return false;
				}
				int num = 0;
				long ticks;
				while (true)
				{
					ticks = noteList[num].ticks;
					if (ticks >= focusTicks)
					{
						break;
					}
					if (num + 1 < noteList.Count)
					{
						num++;
						continue;
					}
					return ticks >= focusTicks;
				}
				return ticks >= focusTicks;
			}
			return false;
		}

		private void OpenMusicScoreSaveDataManagerDialog(global::Sekai.MusicScoreMaker.Ingame.Events.OpenMusicScoreSaveDataManagerDialogEvent obj)
		{
			global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.MusicScoreMaker.Ingame.Views.MusicScoreSaveDataManagerDialog>(global::Sekai.DialogType.MusicScoreSaveDataManagerDialog, null, null, "WORD_CLOSE", null).Setup(_model.LastSelectFile);
		}

		private void AutoSaveMusicScore(global::Sekai.MusicScoreMaker.Ingame.Events.AutoSaveMusicScoreEvent e)
		{
			SaveMusicScore(global::Sekai.MusicScoreMaker.Common.MusicScoreMakerRepository.GenerateAutoSaveFileName());
			_model.UpdateAutoSavedDataHash();
		}

		private void QuickSaveMusicScore(global::Sekai.MusicScoreMaker.Ingame.Events.QuickSaveMusicScoreEvent e)
		{
			SaveToSekaiSL(e.IsExitOnSave);
		}

		private void SaveDraftScreenMusicScore(global::Sekai.MusicScoreMaker.Ingame.Events.SaveDraftScreenMusicScoreEvent e)
		{
			SaveToSekaiSL(e.IsExitOnSave);
		}

		/// <summary>SekaiSL: there are no server drafts. Saving writes the chart to SekaiSL's chart library (the entry the editor
		/// was opened with, or a new one), then goes on as the game does after a saved draft.</summary>
		private void SaveToSekaiSL(bool isExitOnSave)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			string error = global::Sekai.SLPlayer.SLCharts.SaveEditing(model.MusicScoreMakerData, model.MusicId, model.Difficulty, model.VocalId);
			if (error != null)
			{
				global::Sekai.DialogUtility.ShowCommonSubWindowDialog(error);
				return;
			}
			model.UpdateSavedDataHash();
			if (isExitOnSave)
			{
				global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.RequestTransitionToOutGame();
			}
			else
			{
				// The editor's font is the game's (Japanese): simplified Chinese glyphs are missing there.
				global::Sekai.DialogUtility.ShowCommonSubWindowDialog("SekaiSL の譜面に保存しました");
			}
		}








		private void SaveMusicScore(global::Sekai.MusicScoreMaker.Ingame.Events.SaveMusicScoreEvent e)
		{
			string fileName = e.FileName;
			if (!string.IsNullOrEmpty(fileName))
			{
				SaveMusicScore(fileName);
			}
		}

		private void SaveMusicScore(string fileName)
		{
			string formatMessage;
			object[] args;
			if (_model.MusicScoreMakerData != null)
			{
				try
				{
					global::Sekai.MusicScoreMaker.Common.MusicScoreMakerRepository musicScoreMakerRepository = new global::Sekai.MusicScoreMaker.Common.MusicScoreMakerRepository();
					musicScoreMakerRepository.MusicScoreMakerData = _model.MusicScoreMakerData;
					musicScoreMakerRepository.BaseMusicScoreId = _model.BaseMusicScoreId;
					musicScoreMakerRepository.BaseMusicDifficultyId = _model.BaseMusicDifficultyId;
					global::Sekai.MusicScoreMaker.Common.MusicScoreMakerRepository.SaveToStorage(musicScoreMakerRepository, fileName);
					if (!fileName.StartsWith("autosave_"))
					{
						_model.LastSelectFile = fileName;
						_model.UpdateSavedDataHash();
					}
					return;
				}
				catch (global::System.Exception ex)
				{
					formatMessage = "Failed to save music score: " + ex.Message;
					args = global::System.Array.Empty<object>();
				}
			}
			else
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "譜面データが空です。保存できません。";
			}
			global::CP.LogUtility.LogError(formatMessage, args);
		}

		private void LoadMusicScore(global::Sekai.MusicScoreMaker.Ingame.Events.LoadMusicScoreEvent e)
		{
			string fileName = e.FileName;
			try
			{
				global::Sekai.MusicScoreMaker.Common.MusicScoreMakerRepository musicScoreMakerRepository = global::Sekai.MusicScoreMaker.Common.MusicScoreMakerRepository.LoadFromStorage(fileName);
				if (musicScoreMakerRepository != null)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = musicScoreMakerRepository.MusicScoreMakerData;
					if (musicScoreMakerData != null)
					{
						_model.BaseMusicScoreId = musicScoreMakerRepository.BaseMusicScoreId;
						_model.BaseMusicDifficultyId = musicScoreMakerRepository.BaseMusicDifficultyId;
						musicScoreMakerData.MigrateToCurrentVersion();
						if (e.ClearNotesAndSpeedEvents)
						{
							musicScoreMakerData.ClearNotesAndSpeedEvents();
						}
						else if (e.DiscardSpeedChanges)
						{
							musicScoreMakerData.ClearSpeedChangeEvents();
						}
						_model.MusicScoreMakerData = musicScoreMakerData;
						_model.MusicScoreMakerData.InitializeIdCount();
						_model.MusicScoreMakerData.UpdateConnectionNotes();
						_model.LastSelectFile = fileName;
						_model.UpdateSavedDataHash();
						_model.SetFullComboDataHash(musicScoreMakerData.FullComboDataHash, enableEditConfirmation: false);
						global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent());
						global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.ClearUndoRedoStack();
						global::Sekai.DialogUtility.ShowCommonSubWindowDialog(global::Sekai.WordingManager.Get("MSG_MUSIC_SCORE_MAKER_LOAD_COMPLETED"));
						return;
					}
				}
				global::CP.LogUtility.LogError("譜面データが見つかりません: " + fileName);
			}
			catch (global::System.Exception ex)
			{
				global::CP.LogUtility.LogError("譜面データの読み込みに失敗しました: " + ex.Message + "\n" + ex.StackTrace + "\n");
			}
		}

		private void ClearNotesAndSpeedEvents(global::Sekai.MusicScoreMaker.Ingame.Events.ClearNotesAndSpeedEventsEvent e)
		{
			if (_model.MusicScoreMakerData != null)
			{
				ResetMusicScoreToCleanState();
			}
		}

		private void ShowClearNotesAndSpeedEventsDialog(global::Sekai.MusicScoreMaker.Ingame.Events.ShowClearNotesAndSpeedEventsDialogEvent e)
		{
			global::Sekai.Common2ButtonDialog common2ButtonDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.Common2ButtonDialog>(global::Sekai.DialogType.Common2ButtonDialog, null, "MSG_SCORE_RESET_CONFIRM", "WORD_DECIDE", "WORD_CANCEL", () =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.ClearNotesAndSpeedEventsEvent());
			}, null);
		}





		private global::Sekai.Live.EventBase[] GetSkillFeverEventsForPreviewDialog()
		{
			int musicId = _model.MusicId;
			global::Sekai.Live.EventBase[] array;
			if (musicId <= 0 || global::Sekai.SLPlayer.SLSongs.IsOwn(musicId))
			{
				array = null;
			}
			else
			{
				string infoSusText = global::Sekai.Live.MusicScoreFactory.GetInfoSusText(global::Sekai.AssetBundleNames.GetLiveMusicScoreName(musicId.ToString("0000") + "_01"), "master");
				array = ((!string.IsNullOrEmpty(infoSusText)) ? new global::Sekai.SUS.Converter().Convert(infoSusText, isNeedCombo: false)?.EventArray : null);
			}
			if (array == null)
			{
				array = global::System.Array.Empty<global::Sekai.Live.EventBase>();
			}
			return array;
		}

		private float GetScoreLengthSec()
		{
			return _model.MasterMusicSec;
		}

		private bool HasInvalidPlacements()
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = _model.MusicScoreMakerData;
			if (musicScoreMakerData != null)
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo> invalidPlacements = musicScoreMakerData.InvalidPlacements;
				if (invalidPlacements == null)
				{
					return false;
				}
				if (invalidPlacements.Count <= 0)
				{
					return false;
				}
				return true;
			}
			return false;
		}

		private bool HasNonSkippedInvalidPlacements()
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = _model.MusicScoreMakerData;
			if (musicScoreMakerData != null)
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo> invalidPlacements = musicScoreMakerData.InvalidPlacements;
				if (invalidPlacements == null)
				{
					return false;
				}
				return invalidPlacements.Count != 0;
			}
			return false;
		}

		private void RecalculateInvalidPlacementsForTestPlay()
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = model.MusicScoreMakerData;
			if (musicScoreMakerData != null)
			{
				int masterMusicSec = model.MasterMusicSec;
				musicScoreMakerData.RecalculateInvalidPlacements();
				musicScoreMakerData.RecalculateNoteDensityPlacements(masterMusicSec);
				musicScoreMakerData.RecalculateComboCountValidation(_model.ComboCountMinimum);
				musicScoreMakerData.RecalculateInvalidTimeSignaturePlacements();
				musicScoreMakerData.RecalculateLongNoteMeshOverflowPlacements(masterMusicSec);
				musicScoreMakerData.RecalculateGuideMeshOverflowPlacements(masterMusicSec);
				musicScoreMakerData.RecalculateTapNotesMinimumValidation();
			}
		}

		private bool HasBlockingInvalidPlacementsForTestPlay()
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = _model.MusicScoreMakerData;
			if (musicScoreMakerData != null)
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo> invalidPlacements = musicScoreMakerData.InvalidPlacements;
				if (invalidPlacements == null)
				{
					return false;
				}
				if (invalidPlacements.Count < 1)
				{
					return false;
				}
				int num = 0;
				while (true)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementType type = invalidPlacements[num].Type;
					if ((uint)type > 8u)
					{
						return true;
					}
					if ((((((uint)(1 << (int)type) >> 1) & 1) << 1) | ((((uint)(1 << (int)type) >> 3) & 1) << 3) | ((((uint)(1 << (int)type) >> 8) & 1) << 8)) == 0)
					{
						return true;
					}
					if (num + 1 >= invalidPlacements.Count)
					{
						break;
					}
					num++;
				}
				return false;
			}
			return false;
		}

		private void OnRecheckJudgmentNoteGap(global::Sekai.MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent evt)
		{
			RecheckJudgmentNoteGapIfEditedInGapRange();
		}

		private void RecheckJudgmentNoteGapIfEditedInGapRange()
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = _model.MusicScoreMakerData;
			if (musicScoreMakerData == null)
			{
				return;
			}
			global::System.Collections.Generic.IEnumerable<long> recentlyEditedTicksSnapshot = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetRecentlyEditedTicksSnapshot();
			if (recentlyEditedTicksSnapshot == null || !recentlyEditedTicksSnapshot.Any())
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo> invalidPlacements = musicScoreMakerData.InvalidPlacements;
			if (invalidPlacements == null)
			{
				return;
			}
			int num = 0;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			bool flag5 = false;
			for (; num < invalidPlacements.Count; invalidPlacements = musicScoreMakerData.InvalidPlacements, num++)
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementType type = invalidPlacements[num].Type;
				if ((uint)(type + -1) <= 6u)
				{
					switch (type + -1)
					{
					default:
						flag = true;
						continue;
					case global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementType.LaneOverlap:
						flag = true;
						continue;
					case global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementType.JudgmentNoteGap:
						flag = true;
						continue;
					case global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementType.LongNoteMeshOverflow:
						flag4 = true;
						continue;
					case global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementType.TimeSignatureOffset:
						flag5 = true;
						continue;
					case global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementType.NoteDensityOverflow:
					case global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementType.ComboCountUnderflow:
						flag3 = true;
						continue;
					case global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementType.ComboCountOverflow:
						break;
					}
				}
				flag2 = type == global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementType.TapNotesUnderflow || flag2;
			}
			bool flag6;
			int num2;
			if (flag)
			{
				using (global::System.Collections.Generic.IEnumerator<long> enumerator = recentlyEditedTicksSnapshot.GetEnumerator())
				{
					while (true)
					{
						if (!enumerator.MoveNext())
						{
							flag6 = false;
							num2 = 0;
							break;
						}
						long current = enumerator.Current;
						global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo> invalidPlacements2 = musicScoreMakerData.InvalidPlacements;
						for (int num3 = 0; num3 < invalidPlacements2.Count; num3++)
						{
							global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo invalidPlacementInfo = invalidPlacements2[num3];
							if ((uint)(invalidPlacementInfo.Type + -1) < 2u && current >= invalidPlacementInfo.Ticks && current <= invalidPlacementInfo.EndTicks)
							{
								flag6 = true;
								num2 = 1;
								goto end_IL_0287;
							}
							invalidPlacements2 = musicScoreMakerData.InvalidPlacements;
						}
						continue;
						end_IL_0287:
						break;
					}
				}
			}
			else
			{
				flag6 = false;
				num2 = 0;
			}
			if (!flag2 && !flag3 && !flag4 && !flag5 && !flag6)
			{
				return;
			}
			int masterMusicSec = _model.MasterMusicSec;
			if (num2 != 0)
			{
				musicScoreMakerData.RecalculateJudgmentNoteGapPlacements(masterMusicSec);
				musicScoreMakerData.RecalculateNoteDensityPlacements(masterMusicSec);
				if (!flag5)
				{
					goto IL_0528;
				}
			}
			else if (!flag5)
			{
				goto IL_0528;
			}
			musicScoreMakerData.RecalculateLongNoteMeshOverflowPlacements(masterMusicSec);
			if (flag4)
			{
				goto IL_0564;
			}
			goto IL_058b;
			IL_05f1:
			musicScoreMakerData.RecalculateTapNotesMinimumValidation();
			return;
			IL_05b5:
			musicScoreMakerData.RecalculateComboCountValidation(_model.ComboCountMinimum);
			if (flag2)
			{
				goto IL_05f1;
			}
			return;
			IL_0564:
			musicScoreMakerData.RecalculateGuideMeshOverflowPlacements(masterMusicSec);
			if (flag3)
			{
				goto IL_05b5;
			}
			goto IL_05a0;
			IL_0528:
			if (!flag4)
			{
				goto IL_058b;
			}
			goto IL_0564;
			IL_05a0:
			if (!flag2)
			{
				return;
			}
			goto IL_05f1;
			IL_058b:
			if (!flag3)
			{
				goto IL_05a0;
			}
			goto IL_05b5;
		}



		private void CallTutorial(global::Sekai.MusicScoreMaker.Ingame.Events.CallTutorialEvent e)
		{
			global::Sekai.MusicScoreMakerTutorialSlideDialog.Show();
		}

		private void ShowNoteAndComboCountDialog(global::Sekai.MusicScoreMaker.Ingame.Events.ShowNoteAndComboCountDialogEvent e)
		{
			ShowNoteAndComboCountDialogAsync().Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid ShowNoteAndComboCountDialogAsync()
		{
			try
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.NoteAndComboCountInfo countInfo = global::Sekai.MusicScoreMaker.Ingame.Models.NoteAndComboCountInfo.Calculate(_model.MusicScoreMakerData);
				string format;
				if (global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData.HasThreeOrMoreJudgmentNotesAtSameTicks(_model.MusicScoreMakerData))
				{
					object[] array = new object[1];
					string text;
					if ("APPEND" != null)
					{
						if (!("APPEND" is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text = "APPEND";
					}
					else
					{
						text = null;
					}
					array[0] = text;
					format = global::Sekai.WordingManager.GetFormat("WORD_CURRENT_LEVEL", array);
				}
				else
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
					global::Sekai.MusicDifficulty musicDifficulty = global::Sekai.MusicScoreMaker.Common.MusicScoreDifficultyEstimator.Estimate(model.MusicScoreMakerData, model.MasterMusicSec);
					format = global::Sekai.WordingManager.GetFormat("WORD_CURRENT_LEVEL", musicDifficulty.ToString().ToUpper());
				}
				global::Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerNoteAndComboCountDialog dialog = global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerNoteAndComboCountDialog>(global::Sekai.DialogType.MusicScoreMakerNoteAndComboCountDialog, null, null, "WORD_CLOSE", null);
				global::Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerNoteAndComboCountDialog musicScoreMakerNoteAndComboCountDialog = dialog;
				int musicId = _model.MusicId;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model2 = _model;
				if (musicScoreMakerNoteAndComboCountDialog is null)
				{
					throw new global::System.NullReferenceException();
				}
				musicScoreMakerNoteAndComboCountDialog.Setup(countInfo, musicId, format, model2.MasterMusicSec);
				dialog.SetChangeRateSectionVisible(visible: false);
				if (!_model.HasBaseScore)
				{
					return;
				}
				global::System.Threading.CancellationToken ct = dialog.GetCancellationTokenOnDestroy();
				bool isBasedOnCustomScore = _model.IsBasedOnCustomScore;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model3 = _model;
				float? changeRate = ((!isBasedOnCustomScore) ? (await model3.CalculateMinNoteChangeRateAsync(ct)) : (await CalculateBaseCustomScoreChangeRateAsync(model3.BaseMusicScoreId, ct)));
				ct.ThrowIfCancellationRequested();
				float noteChangeRateThresholdValue = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.GetNoteChangeRateThresholdValue();
				if (dialog != null)
				{
					dialog.SetupChangeRate(changeRate, noteChangeRateThresholdValue);
					dialog.SetChangeRateSectionVisible(_model.HasBaseScore);
				}
			}
			catch (global::System.Exception ex)
			{
				if (((!(ex is global::System.OperationCanceledException)) ? 16 : 15) != 15)
				{
					global::CP.LogUtility.LogError($"ノーツ・コンボ数ダイアログの表示に失敗しました: {ex}");
				}
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask<float?> CalculateBaseCustomScoreChangeRateAsync(string baseMusicScoreId, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			float? result;
			try
			{
				global::Sekai.ApiData.UserCustomMusicScorePublishedResponse userCustomMusicScorePublishedResponse = await new global::Sekai.Service.CustomMusicScorePublishedSearchByIdService(baseMusicScoreId).ExecuteAsync();
				if (userCustomMusicScorePublishedResponse == null)
				{
					result = null;
				}
				else
				{
					if (userCustomMusicScorePublishedResponse.userCustomMusicScoreInfoJson == null)
					{
						result = null;
						return result;
					}
					ct.ThrowIfCancellationRequested();
					string userCustomMusicScorePath = userCustomMusicScorePublishedResponse.userCustomMusicScoreInfoJson.userCustomMusicScorePath;
					if (string.IsNullOrEmpty(userCustomMusicScorePath))
					{
						result = null;
						return result;
					}
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = await global::Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory.CreateMusicScoreMakerDataAsync(userCustomMusicScorePath, userCustomMusicScorePublishedResponse.isOfficialScore, ct);
					if (musicScoreMakerData == null)
					{
						result = null;
						return result;
					}
					global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteList = musicScoreMakerData.NoteList;
					if (noteList == null || noteList.Count == 0)
					{
						result = null;
						return result;
					}
					result = await _model.CalculateMinNoteChangeRateFromBaseAsync(noteList, ct);
				}
			}
			catch (global::System.Exception ex)
			{
				if (((!(ex is global::System.OperationCanceledException)) ? 20 : 19) != 20)
				{
					throw;
				}
				global::CP.LogUtility.LogError($"ベースカスタム譜面の変更率計算に失敗しました: {ex}");
				result = null;
			}
			return result;
		}

		private void DeleteMusicScore(global::Sekai.MusicScoreMaker.Ingame.Events.DeleteMusicScoreEvent e)
		{
			string fileName = e.FileName;
			try
			{
				global::Sekai.MusicScoreMaker.Common.MusicScoreMakerRepository.Delete(fileName);
			}
			catch (global::System.Exception ex)
			{
				global::CP.LogUtility.LogError("譜面データの削除に失敗しました: " + ex.Message);
			}
		}

		private (string name, global::System.DateTime lastWriteTime)[] LoadMusicScoreNames(global::Sekai.MusicScoreMaker.Ingame.Events.LoadMusicScoreNamesEvent e)
		{
			return global::Sekai.MusicScoreMaker.Common.MusicScoreMakerRepository.GetFileInfos();
		}

		private Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ToolType GetSelectedToolType(global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedToolTypeEvent obj)
		{
			return _model.SelectedToolType;
		}

		private global::Sekai.Live.NoteType GetSelectedNoteType(global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedNoteTypeEvent obj)
		{
			return _model.SelectedNoteType;
		}

		private global::Sekai.Live.NoteDirection GetSelectedNoteDirection(global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedNoteDirectionEvent obj)
		{
			return _model.SelectedNoteDirection;
		}

		private global::Sekai.Live.NoteLineType GetSelectedNoteLineType(global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedNoteLineTypeEvent obj)
		{
			return _model.SelectedNoteLineType;
		}

		private bool GetSelectedIsSkip(global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedIsSkipEvent obj)
		{
			return _model.SelectedIsSkip;
		}

		private bool IsEditRestricted(global::Sekai.MusicScoreMaker.Ingame.Events.IsEditRestrictedEvent e)
		{
			return _model.IsEditRestricted;
		}

		private void ToggleEditRestricted(global::Sekai.MusicScoreMaker.Ingame.Events.ToggleEditRestrictedEvent e)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = _model;
			if (model.IsEditRestricted = e.IsRestricted)
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = model.MusicScoreMakerData;
				if (musicScoreMakerData != null)
				{
					musicScoreMakerData.ClearSelectedNotes();
					musicScoreMakerData.ClearSelectedTemporaryNotes();
					musicScoreMakerData.ClearSelectedEvents();
					musicScoreMakerData.ClearSelectedTemporaryEvents();
					musicScoreMakerData.SelectedTargetOperation = null;
				}
				_view.SetActiveSelectArea(value: false);
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
		}

		private void StopMusicIfPlaying()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.IsMusicPlayingEvent, bool>(new global::Sekai.MusicScoreMaker.Ingame.Events.IsMusicPlayingEvent()))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.CallMusicPlayButtonEvent());
			}
		}

		private void OnShowRightSubWindow(global::Sekai.MusicScoreMaker.Ingame.Events.ShowRightSubWindowEvent e)
		{
			StopMusicIfPlaying();
		}

		private void OpenToolOptionDialog(global::Sekai.MusicScoreMaker.Ingame.Events.OpenToolOptionDialogEvent e)
		{
			StopMusicIfPlaying();
			global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.OptionDialog>(global::Sekai.DialogType.OptionDialog, null).Setup(0, canAssetSetting: true, canBlockListSetting: true, showCustomScoreTab: true, showCommunicationTab: false);
		}

		private void OnEnableInvalidPlacementCheckChanged(global::Sekai.MusicScoreMaker.Ingame.Events.EnableInvalidPlacementCheckChangedEvent evt)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = _model.MusicScoreMakerData;
			if (musicScoreMakerData != null)
			{
				_lastJumpedTicks = -1L;
				_sameTicksCount = 0;
				_sameTicksSubIndex = 0;
				if (evt.IsEnabled)
				{
					musicScoreMakerData.RecalculateInvalidPlacements();
				}
				else
				{
					musicScoreMakerData.ClearAllInvalidPlacements();
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
			}
		}

		private void OnJumpToNextInvalidPlacement(global::Sekai.MusicScoreMaker.Ingame.Events.JumpToNextInvalidPlacementEvent evt)
		{
			if (!global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.EnableInvalidPlacementCheck)
			{
				return;
			}
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = _model.MusicScoreMakerData;
			if (musicScoreMakerData == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo> invalidPlacements = musicScoreMakerData.InvalidPlacements;
			if (invalidPlacements != null)
			{
				if (invalidPlacements.Count == 0)
				{
					_lastJumpedTicks = -1L;
					_sameTicksCount = 0;
					_sameTicksSubIndex = 0;
					return;
				}
				long focusTicks = Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetFocusTicks();
				if (!TryShowNextErrorAtSameTicks(invalidPlacements, focusTicks))
				{
					JumpToInvalidPlacement(invalidPlacements, FindJumpTargetTicks(invalidPlacements, focusTicks));
				}
			}
			else
			{
				_lastJumpedTicks = -1L;
				_sameTicksCount = 0;
				_sameTicksSubIndex = 0;
			}
		}

		private bool TryShowNextErrorAtSameTicks(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo> invalidPlacements, long currentFocus)
		{
			long lastJumpedTicks = _lastJumpedTicks;
			if ((ulong)lastJumpedTicks >> 63 << 63 != 0L)
			{
				return false;
			}
			if (lastJumpedTicks != currentFocus)
			{
				return false;
			}
			int sameTicksCount = _sameTicksCount;
			if (sameTicksCount >= 2)
			{
				int sameTicksSubIndex = _sameTicksSubIndex;
				_sameTicksSubIndex = sameTicksSubIndex + 1;
				if (sameTicksSubIndex + 1 >= sameTicksCount)
				{
					return false;
				}
				global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo invalidPlacementInfo = FindInvalidPlacementAtTicksWithSubIndex(invalidPlacements, currentFocus, sameTicksSubIndex + 1);
				if (invalidPlacementInfo == null)
				{
					return false;
				}
				global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
				global::Sekai.MusicScoreMaker.Ingame.Events.ShowInvalidPlacementMessageEvent showInvalidPlacementMessageEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.ShowInvalidPlacementMessageEvent();
				showInvalidPlacementMessageEvent.Info = invalidPlacementInfo;
				instance.Publish(showInvalidPlacementMessageEvent);
				return true;
			}
			return false;
		}

		private long FindJumpTargetTicks(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo> invalidPlacements, long currentFocus)
		{
			global::System.Collections.Generic.List<long> workInvalidTicks = _workInvalidTicks;
			workInvalidTicks.Clear();
			if (invalidPlacements.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo invalidPlacementInfo = invalidPlacements[num];
					if (workInvalidTicks == null)
					{
						throw new global::System.NullReferenceException();
					}
					workInvalidTicks.Add(invalidPlacementInfo.Ticks);
					int count = invalidPlacements.Count;
					workInvalidTicks = _workInvalidTicks;
					if (num + 1 >= count)
					{
						break;
					}
					num++;
				}
			}
			Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.SortAndUniqueInPlace(workInvalidTicks);
			if (_workInvalidTicks.Count != 0)
			{
				long lastJumpedTicks = _lastJumpedTicks;
				if ((ulong)lastJumpedTicks >> 63 << 63 == 0L && lastJumpedTicks == currentFocus)
				{
					return FindNextTicks(currentFocus);
				}
				return FindClosestTicks(currentFocus);
			}
			return currentFocus;
		}

		private long FindClosestTicks(long currentFocus)
		{
			long num = _workInvalidTicks[0];
			global::System.Collections.Generic.List<long> workInvalidTicks = _workInvalidTicks;
			long num2 = ((currentFocus - num < 0L) ? (-(currentFocus - num)) : (currentFocus - num));
			for (int num3 = 1; num3 < workInvalidTicks.Count; num3++)
			{
				long num4 = workInvalidTicks[num3];
				if (((currentFocus - num4 < 0L) ? (-(currentFocus - num4)) : (currentFocus - num4)) < num2)
				{
					num = _workInvalidTicks[num3];
					num2 = ((currentFocus - num4 < 0L) ? (-(currentFocus - num4)) : (currentFocus - num4));
				}
				workInvalidTicks = _workInvalidTicks;
			}
			return num;
		}

		private long FindNextTicks(long currentFocus)
		{
			global::System.Collections.Generic.List<long> workInvalidTicks = _workInvalidTicks;
			int num = 0;
			while (true)
			{
				if (num < workInvalidTicks.Count)
				{
					if (workInvalidTicks[num] <= currentFocus)
					{
						workInvalidTicks = _workInvalidTicks;
						num++;
						continue;
					}
					workInvalidTicks = _workInvalidTicks;
					break;
				}
				num = 0;
				break;
			}
			return workInvalidTicks[num];
		}

		private void JumpToInvalidPlacement(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo> invalidPlacements, long targetTicks)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo invalidPlacementInfo = FindInvalidPlacementAtTicks(targetTicks);
			_lastJumpedTicks = targetTicks;
			_sameTicksCount = CountInvalidPlacementsAtTicks(invalidPlacements, targetTicks);
			_sameTicksSubIndex = 0;
			Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.SetFocusTicks(targetTicks);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent());
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.UpdateTimelineSliderValueWithoutNotifyEvent());
			if (invalidPlacementInfo != null)
			{
				global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
				global::Sekai.MusicScoreMaker.Ingame.Events.ShowInvalidPlacementMessageEvent showInvalidPlacementMessageEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.ShowInvalidPlacementMessageEvent();
				showInvalidPlacementMessageEvent.Info = invalidPlacementInfo;
				instance.Publish(showInvalidPlacementMessageEvent);
			}
		}

		private void ResetSameTicksState()
		{
			_lastJumpedTicks = -1L;
			_sameTicksCount = 0;
			_sameTicksSubIndex = 0;
		}

		private global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo FindInvalidPlacementAtTicks(long ticks)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = _model.MusicScoreMakerData;
			if (musicScoreMakerData != null)
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo> invalidPlacements = musicScoreMakerData.InvalidPlacements;
				if (invalidPlacements == null)
				{
					return null;
				}
				int num = 0;
				while (true)
				{
					if (num >= invalidPlacements.Count)
					{
						return null;
					}
					if (invalidPlacements[num].Ticks == ticks)
					{
						break;
					}
					invalidPlacements = musicScoreMakerData.InvalidPlacements;
					num++;
				}
				return musicScoreMakerData.InvalidPlacements[num];
			}
			return null;
		}

		private int CountInvalidPlacementsAtTicks(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo> invalidPlacements, long ticks)
		{
			if (invalidPlacements.Count >= 1)
			{
				int num = 0;
				int num2 = 0;
				long ticks2;
				while (true)
				{
					ticks2 = invalidPlacements[num].Ticks;
					if (num + 1 >= invalidPlacements.Count)
					{
						break;
					}
					int num3 = num + 1;
					num2 = ((ticks2 == ticks) ? (num2 + 1) : num2);
					num = num3;
				}
				return (ticks2 == ticks) ? (num2 + 1) : num2;
			}
			return 0;
		}

		private global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo FindInvalidPlacementAtTicksWithSubIndex(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo> invalidPlacements, long ticks, int subIndex)
		{
			if (invalidPlacements.Count >= 1)
			{
				int num = 0;
				int num2 = 0;
				while (true)
				{
					if (invalidPlacements[num].Ticks == ticks)
					{
						if (num2 == subIndex)
						{
							return invalidPlacements[num];
						}
						num2++;
					}
					if (num + 1 >= invalidPlacements.Count)
					{
						break;
					}
					num++;
				}
				return null;
			}
			return null;
		}
	}
}
