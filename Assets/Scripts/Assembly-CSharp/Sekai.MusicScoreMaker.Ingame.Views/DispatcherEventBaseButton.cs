using CP;
using Sekai.Extensions;
using Sekai.MusicScoreMaker.Ingame.Events;
using Sekai.UI;
using UnityEngine;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class DispatcherEventBaseButton : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private string _eventClassName;

		[global::UnityEngine.SerializeField]
		private string _holdRepeatEventClassName;

		[global::UnityEngine.SerializeField]
		private string _dragEventClassName;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _button;

		private void Awake()
		{
			Setup();
		}

		private void OnDestroy()
		{
			_button.RemoveAllListeners();
		}

		private void Setup()
		{
			string eventClassName = _eventClassName;
			global::Sekai.UI.CustomButton button = _button;
			if (eventClassName != null)
			{
				button.RemoveAllAndAddListener(OnClick);
			}
			else
			{
				button.RemoveAllListeners();
			}
			if (_holdRepeatEventClassName != null)
			{
				_button.SetHoldRepeatEvent(PublishHoldRepeatEvent);
			}
		}

		private void Dispose()
		{
			_button.RemoveAllListeners();
		}

		private void OnClick()
		{
			PublishEvent();
		}

		private void PublishEvent()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(_eventClassName);
		}

		private void PublishHoldRepeatEvent()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(_holdRepeatEventClassName);
		}

		public void SetActive(bool value)
		{
			gameObject.SetActive(value);
		}
	}
}
