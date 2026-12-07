using CP;
using Sekai.MusicScoreMaker.Ingame.Events;
using Sekai.UI;
using UnityEngine;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class EditRestrictedButtonView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _button;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _restrictedObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _unrestrictedObject;

		private bool _isRestricted;

		private void Awake()
		{
			Setup();
		}

		private void Setup()
		{
			if (_button != null)
			{
				_button.onClick.AddListener(OnButtonClicked);
			}
			SetupEventDispatcher();
			_isRestricted = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.IsEditRestrictedEvent, bool>(new global::Sekai.MusicScoreMaker.Ingame.Events.IsEditRestrictedEvent());
			UpdateDisplay();
			UpdateInteractable();
		}

		private void OnDestroy()
		{
			Dispose();
		}

		private void SetupEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.UpdateButtonSelectionStateEvent>(OnUpdateButtonSelectionState);
		}

		private void DisposeEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.UpdateButtonSelectionStateEvent>(OnUpdateButtonSelectionState);
		}

		private void Dispose()
		{
			if (_button != null)
			{
				_button.onClick.RemoveListener(OnButtonClicked);
			}
			DisposeEventDispatcher();
		}

		private void OnUpdateButtonSelectionState(global::Sekai.MusicScoreMaker.Ingame.Events.UpdateButtonSelectionStateEvent obj)
		{
			UpdateInteractable();
		}

		private void UpdateInteractable()
		{
			if (!(_button == null))
			{
				bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetIsEventSettingModeEvent, bool>(new global::Sekai.MusicScoreMaker.Ingame.Events.GetIsEventSettingModeEvent());
				_button.enabled = !flag;
			}
		}

		private void OnButtonClicked()
		{
			_isRestricted = (byte)(sbyte)((_isRestricted ? 1u : 0u) ^ 1u) != 0;
			global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
			global::Sekai.MusicScoreMaker.Ingame.Events.ToggleEditRestrictedEvent toggleEditRestrictedEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.ToggleEditRestrictedEvent();
			toggleEditRestrictedEvent.IsRestricted = _isRestricted;
			instance.Publish(toggleEditRestrictedEvent);
			UpdateDisplay();
		}

		private void UpdateDisplay()
		{
			if (_restrictedObject != null)
			{
				_restrictedObject.SetActive(_isRestricted);
			}
			if (_unrestrictedObject != null)
			{
				_unrestrictedObject.SetActive(!_isRestricted);
			}
		}
	}
}
