using System.Collections.Generic;
using CP;
using Sekai.MusicScoreMaker.Ingame.Events;
using Sekai.MusicScoreMaker.Ingame.Models;
using Sekai.MusicScoreMaker.Ingame.Utilities;
using Sekai.UI;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class MusicPlayTimeView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("_lineObject")]
		private global::UnityEngine.RectTransform _focusTickObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _bpmEventSettingModeObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _highSpeedEventSettingModeObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _timeSignatureEventSettingModeObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _eventSettingModeButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _eventSettingModeText;

		private global::UnityEngine.RectTransform _rectTransform;

		private bool _isEventSettingMode;

		private global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType? _currentEventSettingType;

		private static readonly global::Sekai.MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreScaleEvent _getCurrentMusicScoreScaleEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreScaleEvent();

		public void Setup()
		{
			if (_rectTransform is null)
			{
				_rectTransform = GetComponent<global::UnityEngine.RectTransform>();
			}
			HideAllEventSettingModeObjects();
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicPlayTimePreviewEvent>(UpdateMusicPlayTimePreview);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.HideMusicPlayTimePreviewEvent>(HideMusicPlayTimePreview);
		}

		public void Dispose()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicPlayTimePreviewEvent>(UpdateMusicPlayTimePreview);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.HideMusicPlayTimePreviewEvent>(HideMusicPlayTimePreview);
		}

		private void UpdateMusicPlayTimePreview(global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicPlayTimePreviewEvent arg)
		{
			if (_isEventSettingMode)
			{
				UpdateEventSettingModeObjectPosition();
			}
			else
			{
				UpdateMusicPlayTimePreviewInNormalMode(arg);
			}
		}

		private void UpdateMusicPlayTimePreviewInNormalMode(global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicPlayTimePreviewEvent arg)
		{
			float num = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreScaleEvent, float>(_getCurrentMusicScoreScaleEvent);
			long focusTicks = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetFocusTicks();
			float showFocusTicksRate = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowFocusTicksRate;
			long ticks = arg.Ticks;
			bool focusTickActive;
			if (!((double)focusTicks - (double)num * 1920.0 * (double)showFocusTicksRate > (double)ticks) && !((double)num * 1920.0 + ((double)focusTicks - (double)num * 1920.0 * (double)showFocusTicksRate) < (double)ticks))
			{
				global::UnityEngine.Rect rect = _rectTransform.rect;
				global::UnityEngine.RectTransform focusTickObj = _focusTickObj;
				float y = ((!((double)num * 1920.0 <= 0.0)) ? ((float)(((double)ticks - ((double)focusTicks - (double)num * 1920.0 * (double)showFocusTicksRate)) / ((double)num * 1920.0) * (double)rect.height)) : 0f);
				focusTickObj.anchoredPosition = new global::UnityEngine.Vector2
				{
					y = y
				};
				focusTickActive = true;
			}
			else
			{
				focusTickActive = false;
			}
			SetFocusTickActive(focusTickActive);
		}

		private void UpdateMusicPlayTimePreviewInEventSettingMode(global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicPlayTimePreviewEvent arg)
		{
			UpdateEventSettingModeObjectPosition();
		}

		private static float CalculatePositionYFromTicksDouble(long ticks, double startTicksD, double showTicksRangeD, float height)
		{
			if (showTicksRangeD <= 0.0)
			{
				return 0f;
			}
			return (float)(((double)ticks - startTicksD) / showTicksRangeD * (double)height);
		}

		private void HideMusicPlayTimePreview(global::Sekai.MusicScoreMaker.Ingame.Events.HideMusicPlayTimePreviewEvent obj)
		{
			SetFocusTickActive(active: false);
		}

		public void SetFocusTickActive(bool active)
		{
			if (_focusTickObj != null)
			{
				_focusTickObj.gameObject.SetActive(active);
			}
		}

		public void ShowEventSettingModeObject(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType eventType)
		{
			_isEventSettingMode = true;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType? musicScoreEventType = null;
			musicScoreEventType = eventType;
			global::UnityEngine.RectTransform focusTickObj = _focusTickObj;
			_currentEventSettingType = musicScoreEventType;
			if (focusTickObj != null)
			{
				_focusTickObj.gameObject.SetActive(value: false);
			}
			HideAllEventSettingModeObjects();
			global::UnityEngine.RectTransform rectTransform = eventType switch
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.BPM => _bpmEventSettingModeObject, 
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.HighSpeed => _highSpeedEventSettingModeObject, 
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature => _timeSignatureEventSettingModeObject, 
				_ => null, 
			};
			if (rectTransform != null)
			{
				rectTransform.gameObject.SetActive(value: true);
				UpdateEventSettingModeObjectPosition(rectTransform);
			}
			ShowEventSettingModeButton(eventType);
			SetEventSettingModeText(eventType);
		}

		public void HideEventSettingModeObject()
		{
			_isEventSettingMode = false;
			_currentEventSettingType = null;
			HideAllEventSettingModeObjects();
		}

		private void HideAllEventSettingModeObjects()
		{
			if (_bpmEventSettingModeObject != null)
			{
				_bpmEventSettingModeObject.gameObject.SetActive(value: false);
			}
			if (_highSpeedEventSettingModeObject != null)
			{
				_highSpeedEventSettingModeObject.gameObject.SetActive(value: false);
			}
			if (_timeSignatureEventSettingModeObject != null)
			{
				_timeSignatureEventSettingModeObject.gameObject.SetActive(value: false);
			}
			HideAllEventSettingModeButtons();
		}

		private void ShowEventSettingModeButton(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType eventType)
		{
			if (_eventSettingModeButton != null)
			{
				_eventSettingModeButton.gameObject.SetActive(value: true);
			}
		}

		private void HideAllEventSettingModeButtons()
		{
			if (_eventSettingModeButton != null)
			{
				_eventSettingModeButton.gameObject.SetActive(value: false);
			}
		}

		private void SetEventSettingModeText(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType eventType)
		{
			if (!(_eventSettingModeText == null))
			{
				global::Sekai.UI.CustomTextMesh eventSettingModeText;
				string wordingText;
				switch (eventType)
				{
				default:
					return;
				case global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.BPM:
					eventSettingModeText = _eventSettingModeText;
					wordingText = "WORD_CHANGE_BPM";
					break;
				case global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.HighSpeed:
					eventSettingModeText = _eventSettingModeText;
					wordingText = "WORD_CHANGE_HIGH_SPEED";
					break;
				case global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature:
					eventSettingModeText = _eventSettingModeText;
					wordingText = "WORD_CHANGE_TIME_SIGNATURE";
					break;
				}
				eventSettingModeText.SetWordingText(wordingText);
			}
		}

		private global::UnityEngine.RectTransform GetEventSettingModeObject(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType eventType)
		{
			return eventType switch
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.BPM => _bpmEventSettingModeObject, 
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.HighSpeed => _highSpeedEventSettingModeObject, 
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature => _timeSignatureEventSettingModeObject, 
				_ => null, 
			};
		}

		private long GetSnappedTicksForEventSettingMode(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType? eventType, long focusTicks)
		{
			if ((long)(uint)eventType.GetValueOrDefault() == 3L && eventType.HasValue)
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> eventDataList = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreMakerData()?.MusicScoreEventDataList;
				if (focusTicks == 0L)
				{
					return global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateTicksFromBarAndProgress(0, 0f, eventDataList);
				}
				long num = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.SnapToBarStartOrTimeSignature(focusTicks, eventDataList);
				if (num > global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreTicksMax())
				{
					return global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.SnapToBarStart(focusTicks);
				}
				return num;
			}
			return global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateSnapQuantizedTicks(0L, focusTicks);
		}

		private void UpdateEventSettingModeObjectPosition(global::UnityEngine.RectTransform targetObject)
		{
			if (!(targetObject == null) && !(_rectTransform == null))
			{
				long focusTicks = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetFocusTicks();
				long snappedTicksForEventSettingMode = GetSnappedTicksForEventSettingMode(_currentEventSettingType, focusTicks);
				float num = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreScaleEvent, float>(_getCurrentMusicScoreScaleEvent);
				float showFocusTicksRate = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowFocusTicksRate;
				global::UnityEngine.Rect rect = _rectTransform.rect;
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType? currentEventSettingType = _currentEventSettingType;
				float y = (((long)(uint)currentEventSettingType.GetValueOrDefault() == 3L && currentEventSettingType.HasValue) ? ((!((double)focusTicks - (double)num * 1920.0 * (double)showFocusTicksRate > (double)snappedTicksForEventSettingMode)) ? ((!((double)num * 1920.0 + ((double)focusTicks - (double)num * 1920.0 * (double)showFocusTicksRate) < (double)snappedTicksForEventSettingMode)) ? ((!((double)num * 1920.0 <= 0.0)) ? ((float)(((double)snappedTicksForEventSettingMode - ((double)focusTicks - (double)num * 1920.0 * (double)showFocusTicksRate)) / ((double)num * 1920.0) * (double)rect.height)) : 0f) : rect.height) : 0f) : ((!((double)num * 1920.0 <= 0.0)) ? ((float)(((double)snappedTicksForEventSettingMode - ((double)focusTicks - (double)num * 1920.0 * (double)showFocusTicksRate)) / ((double)num * 1920.0) * (double)rect.height)) : 0f));
				targetObject.anchoredPosition = new global::UnityEngine.Vector2
				{
					y = y
				};
			}
		}

		private void UpdateEventSettingModeObjectPosition()
		{
			if (!((global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType?)_currentEventSettingType).HasValue)
			{
				return;
			}
			global::UnityEngine.RectTransform rectTransform = _currentEventSettingType.Value switch
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.BPM => _bpmEventSettingModeObject, 
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.HighSpeed => _highSpeedEventSettingModeObject, 
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature => _timeSignatureEventSettingModeObject, 
				_ => null, 
			};
			if (!(rectTransform != null))
			{
				return;
			}
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType? currentEventSettingType = _currentEventSettingType;
			if ((long)(uint)currentEventSettingType.GetValueOrDefault() != 3L || !currentEventSettingType.HasValue)
			{
				if (rectTransform.gameObject.activeSelf)
				{
					UpdateEventSettingModeObjectPosition(rectTransform);
				}
			}
			else
			{
				UpdateEventSettingModeObjectPosition(rectTransform);
			}
		}

		public long GetEventSettingModeSnappedTicks(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType eventType)
		{
			global::UnityEngine.RectTransform rectTransform = eventType switch
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.BPM => _bpmEventSettingModeObject, 
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.HighSpeed => _highSpeedEventSettingModeObject, 
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature => _timeSignatureEventSettingModeObject, 
				_ => null, 
			};
			if (rectTransform == null)
			{
				return 0L;
			}
			if (!rectTransform.gameObject.activeSelf)
			{
				return 0L;
			}
			long focusTicks = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetFocusTicks();
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType? musicScoreEventType = null;
			return GetSnappedTicksForEventSettingMode(eventType, focusTicks);
		}
	}
}
