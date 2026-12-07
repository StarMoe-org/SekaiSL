using System;
using System.Collections.Generic;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.MusicScoreMaker.Ingame.Events;
using Sekai.MusicScoreMaker.Ingame.Utilities;
using Sekai.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class MusicScoreMakerView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private MusicScorePreview _musicScorePreview;

		[global::UnityEngine.SerializeField]
		private MusicScoreSelectArea _musicScoreSelectArea;

		[global::UnityEngine.SerializeField]
		private MusicPlayTimeView _musicPlayTimeView;

		[global::UnityEngine.SerializeField]
		private MusicScoreMakerBackground2DView _background2DView;

		[global::UnityEngine.SerializeField]
		private ClipboardButtonView _clipboardButtonView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _backButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _scrollLowerLimitButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _scrollUpperLimitButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _undoButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _redoButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsLeftTabList _leftTabList;

		private static readonly global::Sekai.MusicScoreMaker.Ingame.Events.IsEditRestrictedEvent IsEditRestrictedEventCache = new global::Sekai.MusicScoreMaker.Ingame.Events.IsEditRestrictedEvent();

		private static readonly global::Sekai.MusicScoreMaker.Ingame.Events.IsMusicPlayingEvent IsMusicPlayingEventCache = new global::Sekai.MusicScoreMaker.Ingame.Events.IsMusicPlayingEvent();

		[global::UnityEngine.SerializeField]
		private InvalidPlacementMessageView _invalidPlacementMessageView;

		private global::System.Action _presenterUpdateAction;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _toolWindowObject;

		private SubWindowSlideAnimationController[] _subWindowSlideAnimationControllers;

		[global::UnityEngine.SerializeField]
		private QuantizeSettingsView _quantizeSettingsView;

		[global::UnityEngine.SerializeField]
		private ZoomScaleInputView _zoomScaleInputView;

		private global::UnityEngine.Vector2 _originalSize = global::UnityEngine.Vector2.zero;

		public global::UnityEngine.RectTransform NotesViewRectTransform => _musicScorePreview.NotesViewRectTransform;

		public global::UnityEngine.RectTransform EventsViewRectTransform => _musicScorePreview.EventsViewRectTransform;

		public global::UnityEngine.RectTransform RectTransform => _musicScorePreview.RectTransform;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Views.NotePreview> NoteDict => _musicScorePreview.NotesPreview.NoteDict;

		public global::System.Collections.Generic.Dictionary<long, global::Sekai.MusicScoreMaker.Ingame.Views.MusicEventBalloonPreview> BalloonDict => _musicScorePreview.MusicScoreEventsPreview.BalloonDict;

		public MusicScorePreview MusicScorePreview => _musicScorePreview;

		public MusicPlayTimeView MusicPlayTimeView => _musicPlayTimeView;

		public async global::Cysharp.Threading.Tasks.UniTask Setup(global::System.Threading.CancellationToken cancellationToken, int musicId = 0)
		{
			SetupToolWindow();
			SetToolWindowChildScale();
			SetScoreDisplayScale();
			int longNoteLinePoolCount = global::Sekai.ClientConfig.MusicScoreMaker.LongNoteLinePoolCount;
			_musicScorePreview.Setup(600, (longNoteLinePoolCount <= 0) ? 100 : longNoteLinePoolCount);
			_musicPlayTimeView.Setup();
			_musicScoreSelectArea.Setup(_musicScorePreview);
			_clipboardButtonView.Setup();
			_invalidPlacementMessageView.Setup();
			if (_background2DView != null)
			{
				await _background2DView.SetupAsync(musicId, cancellationToken);
			}
			UpdateUndoRedoButtonsState();
			UpdateScrollLimitButtonsState();
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.ScoreDisplayScaleChangedEvent>(OnScoreDisplayScaleChanged);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.ToolWindowChildScaleChangedEvent>(OnToolWindowChildScaleChanged);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(OnUpdateMusicScore);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.PlayMusicEvent>(OnPlayMusic);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.PauseMusicEvent>(OnPauseMusic);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.ToggleEditRestrictedEvent>(OnToggleEditRestricted);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.UndoRedoStackChangedEvent>(OnUndoRedoStackChanged);
			if (_backButton != null)
			{
				_backButton.onClick.AddListener(OnBackButtonClicked);
			}
			_leftTabList.SetScrollRect();
		}

		private void SetToolWindowChildScale()
		{
			if (_toolWindowObject == null)
			{
				return;
			}
			float toolWindowChildScale = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ToolWindowChildScale;
			foreach (global::UnityEngine.Transform item in _toolWindowObject.transform)
			{
				item.localScale = new global::UnityEngine.Vector3
				{
					x = toolWindowChildScale,
					y = toolWindowChildScale,
					z = 1f
				};
			}
		}

		private void OnToolWindowChildScaleChanged(global::Sekai.MusicScoreMaker.Ingame.Events.ToolWindowChildScaleChangedEvent evt)
		{
			SetToolWindowChildScale();
		}

		private void OnScoreDisplayScaleChanged(global::Sekai.MusicScoreMaker.Ingame.Events.ScoreDisplayScaleChangedEvent evt)
		{
			SetScoreDisplayScale();
		}

		private void SetScoreDisplayScale()
		{
			global::UnityEngine.Rect rect = _musicScorePreview.RectTransform.rect;
			global::UnityEngine.Vector2 originalSize = _originalSize;
			global::UnityEngine.Vector2 zero = global::UnityEngine.Vector2.zero;
			if ((originalSize.x - zero.x) * (originalSize.x - zero.x) + (originalSize.y - zero.y) * (originalSize.y - zero.y) < 9.9999994E-11f)
			{
				_originalSize = new global::UnityEngine.Vector2
				{
					x = rect.width,
					y = rect.height
				};
			}
			float scoreDisplayScaleHorizontal = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ScoreDisplayScaleHorizontal;
			float scoreDisplayScaleVertical = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ScoreDisplayScaleVertical;
			global::UnityEngine.RectTransform rectTransform = _musicScorePreview.RectTransform;
			float x = _originalSize.x;
			float y = _originalSize.y;
			rectTransform.SetSizeWithCurrentAnchors(global::UnityEngine.RectTransform.Axis.Horizontal, scoreDisplayScaleHorizontal * x);
			rectTransform.SetSizeWithCurrentAnchors(global::UnityEngine.RectTransform.Axis.Vertical, scoreDisplayScaleVertical * y);
		}

		private void SetupToolWindow()
		{
			InitializeToolWindowViews();
			SetToolWindowChildScale();
		}

		private void InitializeToolWindowViews()
		{
			if (!(_toolWindowObject == null))
			{
				_subWindowSlideAnimationControllers = _toolWindowObject.GetComponentsInChildren<SubWindowSlideAnimationController>(includeInactive: true);
				NoteChangeButtonView componentInChildren = _toolWindowObject.GetComponentInChildren<NoteChangeButtonView>(includeInactive: true);
				if (componentInChildren != null)
				{
					componentInChildren.Initialize();
				}
				ClipboardCacheListView componentInChildren2 = _toolWindowObject.GetComponentInChildren<ClipboardCacheListView>(includeInactive: true);
				if (componentInChildren2 != null)
				{
					componentInChildren2.Initialize();
				}
				if (_quantizeSettingsView != null)
				{
					_quantizeSettingsView.Setup();
				}
				if (_zoomScaleInputView != null)
				{
					_zoomScaleInputView.Setup();
				}
			}
		}

		public bool TryExecuteBackKeyProcessOnOpenedSubWindow()
		{
			SubWindowSlideAnimationController[] subWindowSlideAnimationControllers = _subWindowSlideAnimationControllers;
			if (subWindowSlideAnimationControllers != null)
			{
				int num = subWindowSlideAnimationControllers.Length;
				if (num == 0)
				{
					return false;
				}
				if (num < 1)
				{
					return false;
				}
				long num2 = 0L;
				int num3 = 0;
				SubWindowSlideAnimationController subWindowSlideAnimationController;
				while (true)
				{
					subWindowSlideAnimationController = subWindowSlideAnimationControllers[(nint)num2];
					if (subWindowSlideAnimationController.gameObject.activeSelf)
					{
						break;
					}
					if (num3 + 1 < subWindowSlideAnimationControllers.Length)
					{
						num2++;
						num3++;
						continue;
					}
					return false;
				}
				subWindowSlideAnimationController.ExecuteBackKeyProcess();
				return true;
			}
			return false;
		}

		public async global::Cysharp.Threading.Tasks.UniTask UpdateBackground2DJacketAsync(int musicId, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			if (_background2DView != null)
			{
				if (musicId >= 1)
				{
					await _background2DView.SetJacketAsync(musicId, ct);
				}
			}
		}

		public void DeactivatePreviewForTransition()
		{
			if (_musicScorePreview != null)
			{
				_musicScorePreview.gameObject.SetActive(value: false);
			}
		}

		public void ReactivatePreviewAfterTransition()
		{
			if (_musicScorePreview != null)
			{
				_musicScorePreview.gameObject.SetActive(value: true);
			}
		}

		public void Dispose()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.ScoreDisplayScaleChangedEvent>(OnScoreDisplayScaleChanged);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.ToolWindowChildScaleChangedEvent>(OnToolWindowChildScaleChanged);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(OnUpdateMusicScore);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.PlayMusicEvent>(OnPlayMusic);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.PauseMusicEvent>(OnPauseMusic);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.ToggleEditRestrictedEvent>(OnToggleEditRestricted);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.UndoRedoStackChangedEvent>(OnUndoRedoStackChanged);
			if (_backButton != null)
			{
				_backButton.onClick.RemoveListener(OnBackButtonClicked);
			}
			_subWindowSlideAnimationControllers = null;
			if (_toolWindowObject != null)
			{
				UnityEngine.Object.Destroy(_toolWindowObject.gameObject);
			}
			_musicScorePreview.Dispose();
			_musicPlayTimeView.Dispose();
			_clipboardButtonView.DisposeEventDispatcher();
			if (_background2DView != null)
			{
				_background2DView.Dispose();
			}
			_musicScoreSelectArea.Dispose();
		}

		private void OnBackButtonClicked()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.BackKeyPressedEvent());
		}

		public void SetSelectAreaRect(global::UnityEngine.EventSystems.PointerEventData pointerEventData)
		{
			_musicScoreSelectArea.SetSelectAreaRect(pointerEventData);
		}

		public void SetActiveSelectArea(bool value)
		{
			_musicScoreSelectArea.SetActiveSelectArea(value);
		}

		public int FindRayHitNoteLine(global::UnityEngine.EventSystems.PointerEventData pointerEventData)
		{
			return _musicScorePreview.NotesPreview.LongNoteLinesPreview.FindRayHitNoteLine(pointerEventData);
		}

		public void SetUpdatePresenterAction(global::System.Action action)
		{
			_presenterUpdateAction = action;
		}

		private void OnUpdateMusicScore(global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent obj)
		{
			UpdateScrollLimitButtonsState();
		}

		private void UpdateScrollLimitButtonsState()
		{
			bool flag = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsMusicPlaying();
			long num = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetFocusTicks();
			long musicScoreTicksMax = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreTicksMax();
			bool flag2 = _scrollLowerLimitButton != null;
			if (flag2)
			{
				long num2;
				if (num > 0L && !flag)
				{
					num2 = num;
				}
				else
				{
					if (_scrollLowerLimitButton.enabled)
					{
						_scrollLowerLimitButton.StopHoldRepeat();
					}
					num2 = ((!flag2) ? 0L : num);
				}
				_scrollLowerLimitButton.enabled = num > 0L && !flag;
				num = num2;
			}
			if (!(_scrollUpperLimitButton != null))
			{
				return;
			}
			if (num >= musicScoreTicksMax || flag)
			{
				if (!_scrollUpperLimitButton.enabled)
				{
					_scrollUpperLimitButton.enabled = num < musicScoreTicksMax && !flag;
					return;
				}
				_scrollUpperLimitButton.StopHoldRepeat();
			}
			_scrollUpperLimitButton.enabled = num < musicScoreTicksMax && !flag;
		}

		private void OnPlayMusic(global::Sekai.MusicScoreMaker.Ingame.Events.PlayMusicEvent evt)
		{
			UpdateScrollLimitButtonsState();
			UpdateUndoRedoButtonsState();
		}

		private void OnPauseMusic(global::Sekai.MusicScoreMaker.Ingame.Events.PauseMusicEvent evt)
		{
			UpdateScrollLimitButtonsState();
			UpdateUndoRedoButtonsState();
		}

		private void OnToggleEditRestricted(global::Sekai.MusicScoreMaker.Ingame.Events.ToggleEditRestrictedEvent evt)
		{
			UpdateUndoRedoButtonsState();
		}

		private void OnUndoRedoStackChanged(global::Sekai.MusicScoreMaker.Ingame.Events.UndoRedoStackChangedEvent evt)
		{
			UpdateUndoRedoButtonsState(evt.CanUndo, evt.CanRedo);
		}

		private void UpdateUndoRedoButtonsState()
		{
			global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
			UpdateUndoRedoButtonsState(instance.CanUndo, instance.CanRedo);
		}

		private void UpdateUndoRedoButtonsState(bool canUndo, bool canRedo)
		{
			global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
			bool flag = instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.IsEditRestrictedEvent, bool>(IsEditRestrictedEventCache);
			bool flag2 = instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.IsMusicPlayingEvent, bool>(IsMusicPlayingEventCache);
			if (_undoButton != null)
			{
				global::Sekai.UI.CustomButton undoButton = _undoButton;
				if (undoButton is null)
				{
					throw new global::System.NullReferenceException();
				}
				undoButton.enabled = canUndo && !flag && !flag2;
			}
			if (_redoButton != null)
			{
				global::Sekai.UI.CustomButton redoButton = _redoButton;
				if (redoButton is null)
				{
					throw new global::System.NullReferenceException();
				}
				redoButton.enabled = canRedo && !flag && !flag2;
			}
		}

		private void Update()
		{
			_presenterUpdateAction?.Invoke();
		}
	}
}
