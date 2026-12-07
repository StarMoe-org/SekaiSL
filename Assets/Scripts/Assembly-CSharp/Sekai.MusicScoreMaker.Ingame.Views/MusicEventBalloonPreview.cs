using CP;
using Sekai.MusicScoreMaker.Ingame.Events;
using Sekai.MusicScoreMaker.Ingame.Input;
using Sekai.MusicScoreMaker.Ingame.Models;
using Sekai.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class MusicEventBalloonPreview : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _bpmObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _bpmRectTransform;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _bpmText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _highSpeedObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _highSpeedRectTransform;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _highSpeedText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _timeSignatureObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _timeSignatureRectTransform;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _timeSignatureText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _timeSignatureErrorObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _separatorTimeSignatureAndBpm;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _separatorBpmAndHighSpeed;

		[global::UnityEngine.SerializeField]
		private global::Sekai.MusicScoreMaker.Ingame.Input.ToolInputHandler _toolInputHandler;

		private global::UnityEngine.Canvas _canvas;

		private int _bpmId;

		private int _highSpeedId;

		private int _timeSignatureId;

		public void Setup()
		{
			_toolInputHandler?.RemoveAllAndAddListener(OnBalloonClick);
		}

		public void Dispose()
		{
			_toolInputHandler?.RemoveAllListeners();
		}

		private void OnBalloonClick(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			int eventIdByCurrentSettingMode = GetEventIdByCurrentSettingMode();
			if ((uint)eventIdByCurrentSettingMode >> 31 << 31 == 0)
			{
				global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
				global::Sekai.MusicScoreMaker.Ingame.Events.OnClickMusicScoreEventDataEvent onClickMusicScoreEventDataEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.OnClickMusicScoreEventDataEvent();
				onClickMusicScoreEventDataEvent.Id = eventIdByCurrentSettingMode;
				instance.Publish(onClickMusicScoreEventDataEvent);
			}
		}

		private int GetEventIdByCurrentSettingMode()
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType? musicScoreEventType = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedEventSettingModeTypeEvent, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType?>(new global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedEventSettingModeTypeEvent());
			if (musicScoreEventType.HasValue)
			{
				return musicScoreEventType.Value switch
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.BPM => _bpmId, 
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.HighSpeed => _highSpeedId, 
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature => _timeSignatureId, 
					_ => -1, 
				};
			}
			return -1;
		}

		public void SetEventActive(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType eventType, bool active, int id = -1, string showValue = "")
		{
			switch (eventType)
			{
			case global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.BPM:
				if (_bpmObject.activeSelf == active && _bpmId == id && _bpmText.text == showValue)
				{
					return;
				}
				_bpmObject.SetActive(active);
				_bpmText.text = showValue;
				_bpmId = id;
				break;
			case global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.HighSpeed:
				_highSpeedObject.SetActive(value: false);
				break;
			case global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature:
				if (_timeSignatureObject.activeSelf == active && _timeSignatureId == id && _timeSignatureText.text == showValue)
				{
					return;
				}
				_timeSignatureObject.SetActive(active);
				_timeSignatureText.text = showValue + global::Sekai.WordingManager.Get("WORD_BAR");
				_timeSignatureId = id;
				break;
			}
			UpdateSeparatorVisibility();
		}

		private void UpdateSeparatorVisibility()
		{
			if (_separatorTimeSignatureAndBpm != null)
			{
				global::UnityEngine.GameObject timeSignatureObject = _timeSignatureObject;
				_separatorTimeSignatureAndBpm.SetActive(timeSignatureObject.activeSelf && _bpmObject.activeSelf);
			}
			if (_separatorBpmAndHighSpeed != null)
			{
				global::UnityEngine.GameObject bpmObject = _bpmObject;
				_separatorBpmAndHighSpeed.SetActive(bpmObject.activeSelf && _highSpeedObject.activeSelf);
			}
		}

		public void SetTimeSignatureErrorActive(bool hasError)
		{
			if (_timeSignatureErrorObject != null)
			{
				_timeSignatureErrorObject.SetActive(hasError);
			}
			global::Sekai.UI.CustomTextMesh timeSignatureText = _timeSignatureText;
			global::UnityEngine.Color fONT_COLOR_WHITE = global::Sekai.ColorUtility.FONT_COLOR_WHITE;
			global::UnityEngine.Color cOLOR_BASE_DBL = global::Sekai.ColorUtility.COLOR_BASE_DBL;
			timeSignatureText.color = ((!hasError) ? cOLOR_BASE_DBL : fONT_COLOR_WHITE);
		}
	}
}
