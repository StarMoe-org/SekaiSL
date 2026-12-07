using System;
using System.Collections.Generic;
using CP;
using Sekai.Extensions;
using Sekai.Live;
using Sekai.MusicScoreMaker.Ingame.Events;
using Sekai.MusicScoreMaker.Ingame.Models;
using Sekai.MusicScoreMaker.Ingame.Utilities;
using Sekai.UI;
using UnityEngine;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class SelectedNoteDataButton : global::UnityEngine.MonoBehaviour
	{
		public enum ButtonType
		{
			SetSelected,
			Change
		}

		[global::UnityEngine.SerializeField]
		private ButtonType _buttonType;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Live.NoteCategory _noteCategory;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Live.NoteDirection _noteDirection;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Live.NoteType _noteTypes;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Live.NoteLineType _noteLineType;

		private global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType _noteGroupType;

		[global::UnityEngine.SerializeField]
		private bool _isSkip;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _iconImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _button;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _selectedIndicator;

		public void SetData(ButtonType buttonType, global::Sekai.Live.NoteCategory noteCategory, global::Sekai.Live.NoteDirection noteDirection, global::Sekai.Live.NoteType noteTypes, global::Sekai.Live.NoteLineType noteLineType, bool isSkip, global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType groupType)
		{
			_buttonType = buttonType;
			_noteCategory = noteCategory;
			_noteDirection = noteDirection;
			_noteTypes = noteTypes;
			_noteLineType = noteLineType;
			_noteGroupType = groupType;
			_isSkip = isSkip;
			SetSprite();
		}

		private void Awake()
		{
			Setup();
		}

		private void Setup()
		{
			SetSprite();
			_button.RemoveAllAndAddListener(OnClick);
			SetupEventDispatcher();
			UpdateSelectedState();
		}

		private void SetSprite()
		{
			string text;
			if (_isSkip)
			{
				text = "notes_icon_long_among" + ((_noteTypes != global::Sekai.Live.NoteType.Critical) ? "" : "_crtc");
			}
			else
			{
				global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType noteGroupType = _noteGroupType;
				ButtonType buttonType = _buttonType;
				global::Sekai.Live.NoteCategory noteCategory = _noteCategory;
				if (buttonType == ButtonType.SetSelected && (uint)(noteCategory + -1) <= 8u)
				{
					noteGroupType = ((((353u >> (int)(noteCategory + -1)) & 1) == 0) ? noteGroupType : global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupType.Unknown);
				}
				text = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetNoteTypeIconSpriteName(noteCategory, _noteDirection, _noteTypes, _noteLineType, noteGroupType, buttonType);
			}
			if (_iconImage.SpriteName != text)
			{
				_iconImage.SpriteName = text;
			}
			global::UnityEngine.RectTransform component = _iconImage.GetComponent<global::UnityEngine.RectTransform>();
			if (component != null)
			{
				global::UnityEngine.Vector3 localScale = component.localScale;
				int value = ((!_isSkip) ? ((!global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ShouldFlipNoteIcon(_noteCategory, _noteDirection)) ? 1065353216 : (-1082130432)) : 1065353216);
				component.localScale = new global::UnityEngine.Vector3
				{
					x = global::System.BitConverter.Int32BitsToSingle(value),
					y = localScale.y,
					z = localScale.z
				};
			}
		}

		private void OnDestroy()
		{
			DisposeEventDispatcher();
			_button.RemoveAllListeners();
		}

		private void Dispose()
		{
			DisposeEventDispatcher();
			_button.RemoveAllListeners();
		}

		private void SetupEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.SetSelectedNoteDataEvent>(OnSetSelectedNoteDataEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.UpdateButtonSelectionStateEvent>(OnUpdateButtonSelectionState);
		}

		private void DisposeEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.SetSelectedNoteDataEvent>(OnSetSelectedNoteDataEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.UpdateButtonSelectionStateEvent>(OnUpdateButtonSelectionState);
		}

		private void OnUpdateButtonSelectionState(global::Sekai.MusicScoreMaker.Ingame.Events.UpdateButtonSelectionStateEvent obj)
		{
			UpdateSelectedState();
		}

		private void OnSetSelectedNoteDataEvent(global::Sekai.MusicScoreMaker.Ingame.Events.SetSelectedNoteDataEvent obj)
		{
			if (_buttonType == ButtonType.Change)
			{
				UpdateSelectedState();
			}
		}

		private void UpdateSelectedState()
		{
			if (!(_selectedIndicator == null))
			{
				SetSelected(!global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetIsEventSettingModeEvent, bool>(new global::Sekai.MusicScoreMaker.Ingame.Events.GetIsEventSettingModeEvent()) && ((_buttonType == ButtonType.SetSelected) ? CheckSelectedStateForSetSelected() : CheckSelectedStateForChange()));
			}
		}

		public void SetSelected(bool isSelected)
		{
			if (!(_selectedIndicator == null) && _selectedIndicator.activeSelf != isSelected)
			{
				_selectedIndicator.SetActive(isSelected);
			}
		}

		private bool CheckSelectedStateForSetSelected()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetIsNoteDataSelectedEvent, bool>(new global::Sekai.MusicScoreMaker.Ingame.Events.GetIsNoteDataSelectedEvent()))
			{
				global::Sekai.Live.NoteCategory noteCategory = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedNoteCategoryEvent, global::Sekai.Live.NoteCategory>(new global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedNoteCategoryEvent());
				global::Sekai.Live.NoteDirection noteDirection = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedNoteDirectionEvent, global::Sekai.Live.NoteDirection>(new global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedNoteDirectionEvent());
				global::Sekai.Live.NoteType noteType = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedNoteTypeEvent, global::Sekai.Live.NoteType>(new global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedNoteTypeEvent());
				global::Sekai.Live.NoteLineType noteLineType = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedNoteLineTypeEvent, global::Sekai.Live.NoteLineType>(new global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedNoteLineTypeEvent());
				bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedIsSkipEvent, bool>(new global::Sekai.MusicScoreMaker.Ingame.Events.GetSelectedIsSkipEvent());
				if (_noteCategory != noteCategory)
				{
					return false;
				}
				if (_noteDirection != noteDirection)
				{
					return false;
				}
				if (_noteTypes != noteType)
				{
					return false;
				}
				if (_noteLineType != noteLineType)
				{
					return false;
				}
				return _isSkip == flag;
			}
			return false;
		}

		private bool CheckSelectedStateForChange()
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetMusicScoreMakerDataEvent, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData>(new global::Sekai.MusicScoreMaker.Ingame.Events.GetMusicScoreMakerDataEvent());
			if (musicScoreMakerData == null)
			{
				return false;
			}
			global::System.Collections.Generic.List<int> selectedNoteIdList = musicScoreMakerData.SelectedNoteIdList;
			int count = selectedNoteIdList.Count;
			if (count != 0)
			{
				if (count >= 1)
				{
					int num = 0;
					while (true)
					{
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = musicScoreMakerData.FindNote(selectedNoteIdList[num]);
						if (musicScoreNoteBase == null)
						{
							return false;
						}
						global::Sekai.Live.NoteCategory category = musicScoreNoteBase.category;
						if (_noteCategory != category)
						{
							return false;
						}
						global::Sekai.Live.NoteDirection direction = musicScoreNoteBase.direction;
						if (_noteDirection != direction)
						{
							return false;
						}
						global::Sekai.Live.NoteType type = musicScoreNoteBase.type;
						if (_noteTypes != type)
						{
							return false;
						}
						global::Sekai.Live.NoteLineType noteLineType = musicScoreNoteBase.noteLineType;
						if (_noteLineType != noteLineType)
						{
							return false;
						}
						bool isSkip = musicScoreNoteBase.isSkip;
						if (_isSkip != isSkip)
						{
							return false;
						}
						selectedNoteIdList = musicScoreMakerData.SelectedNoteIdList;
						if (num + 1 >= selectedNoteIdList.Count)
						{
							break;
						}
						num++;
					}
					return true;
				}
				return true;
			}
			return false;
		}

		private bool IsNoteDataMatch(global::Sekai.Live.NoteCategory category, global::Sekai.Live.NoteDirection direction, global::Sekai.Live.NoteType type, global::Sekai.Live.NoteLineType lineType, bool isSkip)
		{
			if (_noteCategory == category)
			{
				if (_noteDirection != direction)
				{
					return false;
				}
				if (_noteTypes != type)
				{
					return false;
				}
				if (_noteLineType != lineType)
				{
					return false;
				}
				return _isSkip == isSkip;
			}
			return false;
		}

		private void OnClick()
		{
			PublishEvent();
		}

		private void PublishEvent()
		{
			switch (_buttonType)
			{
			case ButtonType.SetSelected:
			{
				global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance2 = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
				global::Sekai.MusicScoreMaker.Ingame.Events.SetSelectedNoteDataEvent setSelectedNoteDataEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.SetSelectedNoteDataEvent();
				global::Sekai.Live.NoteCategory noteCategory2 = _noteCategory;
				global::Sekai.Live.NoteDirection noteDirection2 = _noteDirection;
				global::Sekai.Live.NoteType noteTypes2 = _noteTypes;
				global::Sekai.Live.NoteLineType noteLineType2 = _noteLineType;
				setSelectedNoteDataEvent.NoteCategory = noteCategory2;
				setSelectedNoteDataEvent.NoteDirection = noteDirection2;
				setSelectedNoteDataEvent.NoteType = noteTypes2;
				setSelectedNoteDataEvent.NoteLineType = noteLineType2;
				setSelectedNoteDataEvent.IsSkip = _isSkip;
				instance2.Publish(setSelectedNoteDataEvent);
				break;
			}
			default:
				throw new global::System.ArgumentOutOfRangeException();
			case ButtonType.Change:
			{
				global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
				global::Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteDataEvent changeNoteDataEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.ChangeNoteDataEvent();
				global::Sekai.Live.NoteCategory noteCategory = _noteCategory;
				global::Sekai.Live.NoteDirection noteDirection = _noteDirection;
				global::Sekai.Live.NoteType noteTypes = _noteTypes;
				global::Sekai.Live.NoteLineType noteLineType = _noteLineType;
				changeNoteDataEvent.NoteCategory = noteCategory;
				changeNoteDataEvent.NoteDirection = noteDirection;
				changeNoteDataEvent.NoteType = noteTypes;
				changeNoteDataEvent.NoteLineType = noteLineType;
				changeNoteDataEvent.IsSkip = _isSkip;
				instance.Publish(changeNoteDataEvent);
				break;
			}
			}
		}

		public bool IsSameNote(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase selectedNote)
		{
			if (selectedNote != null)
			{
				global::Sekai.Live.NoteCategory category = selectedNote.category;
				if (_noteCategory != category)
				{
					return false;
				}
				global::Sekai.Live.NoteDirection direction = selectedNote.direction;
				if (_noteDirection != direction)
				{
					return false;
				}
				global::Sekai.Live.NoteType type = selectedNote.type;
				if (_noteTypes != type)
				{
					return false;
				}
				global::Sekai.Live.NoteLineType noteLineType = selectedNote.noteLineType;
				if (_noteLineType != noteLineType)
				{
					return false;
				}
				bool isSkip = selectedNote.isSkip;
				return _isSkip == isSkip;
			}
			return false;
		}
	}
}
