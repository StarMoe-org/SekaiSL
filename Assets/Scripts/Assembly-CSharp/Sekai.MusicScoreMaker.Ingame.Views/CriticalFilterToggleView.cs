using CP;
using Sekai.Live;
using Sekai.MusicScoreMaker.Ingame.Events;
using Sekai.MusicScoreMaker.Ingame.Models;
using Sekai.MusicScoreMaker.Ingame.Utilities;
using Sekai.UI;
using UnityEngine;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class CriticalFilterToggleView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomToggle _toggle;

		public void SetActive(bool isActive)
		{
			if (gameObject.activeSelf != isActive)
			{
				gameObject.SetActive(isActive);
			}
		}

		private void Awake()
		{
			Setup();
		}

		private void OnDestroy()
		{
			Dispose();
		}

		public void Setup()
		{
			bool isOnWithoutNotify = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.IsCriticalFilterEnabledEvent, bool>(new global::Sekai.MusicScoreMaker.Ingame.Events.IsCriticalFilterEnabledEvent());
			_toggle.SetIsOnWithoutNotify(isOnWithoutNotify);
			_toggle.onValueChanged.AddListener(OnToggleValueChanged);
			SetupEventDispatcher();
			gameObject.SetActive(value: false);
		}

		public void Dispose()
		{
			if (_toggle != null)
			{
				_toggle.onValueChanged.RemoveListener(OnToggleValueChanged);
			}
			DisposeEventDispatcher();
		}

		private void SetupEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.SwitchCriticalFilterEvent>(OnCriticalFilterChanged);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.ShowNoteChangeButtonsEvent>(OnShowNoteChangeButtons);
		}

		private void DisposeEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.SwitchCriticalFilterEvent>(OnCriticalFilterChanged);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.ShowNoteChangeButtonsEvent>(OnShowNoteChangeButtons);
		}

		private void OnToggleValueChanged(bool isOn)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.IsCriticalFilterEnabledEvent, bool>(new global::Sekai.MusicScoreMaker.Ingame.Events.IsCriticalFilterEnabledEvent()) != isOn)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.SwitchCriticalFilterEvent());
			}
		}

		private void OnCriticalFilterChanged(global::Sekai.MusicScoreMaker.Ingame.Events.SwitchCriticalFilterEvent obj)
		{
			bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.IsCriticalFilterEnabledEvent, bool>(new global::Sekai.MusicScoreMaker.Ingame.Events.IsCriticalFilterEnabledEvent());
			global::Sekai.UI.CustomToggle toggle = _toggle;
			if (flag != toggle.isOn)
			{
				toggle.SetIsOnWithoutNotify(flag);
			}
		}

		private void OnShowNoteChangeButtons(global::Sekai.MusicScoreMaker.Ingame.Events.ShowNoteChangeButtonsEvent eventData)
		{
			global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType groupType = eventData.GroupType;
			if (groupType != global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType.CriticalLongEnd && groupType != global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType.Unknown)
			{
				gameObject.SetActive(value: true);
				bool flag = DetermineInitialCriticalState(eventData.SelectedNotes);
				if (flag != global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.IsCriticalFilterEnabledEvent, bool>(new global::Sekai.MusicScoreMaker.Ingame.Events.IsCriticalFilterEnabledEvent()))
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.SwitchCriticalFilterEvent());
				}
				else
				{
					_toggle.SetIsOnWithoutNotify(flag);
				}
			}
			else
			{
				gameObject.SetActive(value: false);
			}
		}

		private bool DetermineInitialCriticalState(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase[] selectedNotes)
		{
			if (selectedNotes != null)
			{
				int num = selectedNotes.Length;
				if (num == 0)
				{
					return false;
				}
				if (num >= 1)
				{
					long num2 = 0L;
					int num3 = 0;
					global::Sekai.Live.NoteType type;
					while (true)
					{
						type = selectedNotes[(nint)num2].type;
						if (num + -1 == num3)
						{
							return type == global::Sekai.Live.NoteType.Critical;
						}
						if (type != global::Sekai.Live.NoteType.Critical)
						{
							break;
						}
						num2 = (uint)(num3 + 1);
						num3++;
					}
					return type == global::Sekai.Live.NoteType.Critical;
				}
				return true;
			}
			return false;
		}
	}
}
