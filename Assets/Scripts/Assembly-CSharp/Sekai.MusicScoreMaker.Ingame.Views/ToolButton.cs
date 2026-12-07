using CP;
using Sekai.Extensions;
using Sekai.MusicScoreMaker.Ingame.Events;
using Sekai.MusicScoreMaker.Ingame.Utilities;
using Sekai.UI;
using UnityEngine;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class ToolButton : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ToolType _toolType;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _button;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _selectedIndicator;

		private void Awake()
		{
			Setup(global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetSelectedToolType());
		}

		private void OnDestroy()
		{
			DisposeEventDispatcher();
			_button.RemoveAllListeners();
		}

		private void Setup(global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ToolType selectedToolType)
		{
			if (_selectedIndicator != null)
			{
				_selectedIndicator.SetActive(_toolType == selectedToolType);
			}
			_button.RemoveAllAndAddListener(OnClick);
			SetupEventDispatcher();
		}

		private void Dispose()
		{
			DisposeEventDispatcher();
			_button.RemoveAllListeners();
		}

		private void SetupEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.OnToolIconClickEvent>(OnSetSelectedToolTypeEvent);
		}

		private void DisposeEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.OnToolIconClickEvent>(OnSetSelectedToolTypeEvent);
		}

		private void OnSetSelectedToolTypeEvent(global::Sekai.MusicScoreMaker.Ingame.Events.OnToolIconClickEvent obj)
		{
			if (!(_selectedIndicator == null))
			{
				global::UnityEngine.GameObject selectedIndicator;
				bool active;
				switch (_toolType)
				{
				case global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ToolType.Remove:
					selectedIndicator = _selectedIndicator;
					active = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsRemoveMode();
					break;
				default:
					selectedIndicator = _selectedIndicator;
					active = !global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsRemoveMode() && global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetSelectedToolType() == _toolType;
					break;
				case global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ToolType.AreaSelect:
					selectedIndicator = _selectedIndicator;
					active = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsAreaSelectMode();
					break;
				case global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ToolType.EditRestrict:
					selectedIndicator = _selectedIndicator;
					active = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsEditRestricted();
					break;
				}
				selectedIndicator.SetActive(active);
			}
		}

		private void OnClick()
		{
			PublishEvent();
		}

		private void PublishEvent()
		{
			global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
			global::Sekai.MusicScoreMaker.Ingame.Events.OnToolIconClickEvent onToolIconClickEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.OnToolIconClickEvent();
			onToolIconClickEvent.ToolType = _toolType;
			instance.Publish(onToolIconClickEvent);
		}
	}
}
