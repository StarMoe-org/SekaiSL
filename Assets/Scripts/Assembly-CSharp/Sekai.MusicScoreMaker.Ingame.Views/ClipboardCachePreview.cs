using System.Collections.Generic;
using Sekai.Live;
using Sekai.MusicScoreMaker.Ingame.Models;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class ClipboardCachePreview : global::UnityEngine.MonoBehaviour
	{
		private const int PREVIEW_BAR_COUNT = 1;

		[global::UnityEngine.SerializeField]
		private NotesPreview _notesPreview;

		[global::UnityEngine.SerializeField]
		private BarLinePreview _barLinePreview;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _rectTransform;

		private global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData _currentCacheData;

		private global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData _tempMusicScoreMakerData;

		private long _displayStartTicks;

		private long _displayEndTicks;

		private bool _isInitialized;

		private global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> _emptyEventList = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>();

		private readonly global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> _tempNoteListCache = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>(64);

		private void Awake()
		{
			Setup();
		}

		public void Setup()
		{
			if (!_isInitialized)
			{
				if (_notesPreview != null)
				{
					_notesPreview.Setup();
				}
				if (_barLinePreview != null)
				{
					_barLinePreview.Setup();
				}
				DisableRaycastTargets();
				_isInitialized = true;
			}
		}

		private void DisableRaycastTargets()
		{
			global::UnityEngine.UI.Graphic[] componentsInChildren = GetComponentsInChildren<global::UnityEngine.UI.Graphic>(includeInactive: true);
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				componentsInChildren[(nint)num].raycastTarget = false;
				if (num2 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void UpdatePreview(global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData cacheData, bool isFlipHorizontal = false)
		{
			if (!_isInitialized)
			{
				Setup();
			}
			_currentCacheData = cacheData;
			if (cacheData != null)
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> copiedNoteList = cacheData.CopiedNoteList;
				if (copiedNoteList == null)
				{
					ClearPreview();
					return;
				}
				if (copiedNoteList.Count == 0)
				{
					ClearPreview();
					return;
				}
				CreateTempMusicScoreMakerData(cacheData, isFlipHorizontal);
				CalculateDisplayRange(cacheData.CopiedNoteList, null);
				if (_notesPreview != null)
				{
					_notesPreview.UpdateView(_tempMusicScoreMakerData, _displayStartTicks, _displayEndTicks);
				}
				if (_barLinePreview != null)
				{
					global::UnityEngine.Rect rect = _rectTransform.rect;
					long displayStartTicks = _displayStartTicks;
					long displayEndTicks = _displayEndTicks;
					float scale = ((displayEndTicks > displayStartTicks) ? ((float)(displayEndTicks - displayStartTicks) / 1920f) : 1f);
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData tempMusicScoreMakerData = _tempMusicScoreMakerData;
					_barLinePreview.UpdateView(scale, displayStartTicks, displayEndTicks, tempMusicScoreMakerData.MusicScoreEventDataList, showQuantizeLines: false, showBarNumbers: false);
				}
			}
			else
			{
				ClearPreview();
			}
		}

		private void CreateTempMusicScoreMakerData(global::Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData cacheData, bool isFlipHorizontal)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData tempMusicScoreMakerData = _tempMusicScoreMakerData;
			if (tempMusicScoreMakerData == null)
			{
				_tempMusicScoreMakerData = new global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData();
				tempMusicScoreMakerData = _tempMusicScoreMakerData;
			}
			tempMusicScoreMakerData.ClearNotes();
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> tempNoteListCache = _tempNoteListCache;
			int count = tempNoteListCache.Count;
			tempNoteListCache.Clear();
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> copiedNoteList = cacheData.CopiedNoteList;
			for (int num = 0; num < copiedNoteList.Count; num++)
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = copiedNoteList[num].Clone();
				if (isFlipHorizontal)
				{
					FlipNoteLanePosition(musicScoreNoteBase);
					switch (musicScoreNoteBase.direction)
					{
					case global::Sekai.Live.NoteDirection.Left:
						musicScoreNoteBase.direction = global::Sekai.Live.NoteDirection.Right;
						break;
					case global::Sekai.Live.NoteDirection.Right:
						musicScoreNoteBase.direction = global::Sekai.Live.NoteDirection.Left;
						break;
					}
				}
				_tempNoteListCache.Add(musicScoreNoteBase);
				copiedNoteList = cacheData.CopiedNoteList;
			}
			_tempMusicScoreMakerData.AddNoteRange(_tempNoteListCache);
			_tempMusicScoreMakerData.ClearEventList();
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> copiedEventDataList = cacheData.CopiedEventDataList;
			if (copiedEventDataList != null)
			{
				_tempMusicScoreMakerData.AddEventRange(copiedEventDataList);
			}
			_tempMusicScoreMakerData.ClearSelectedNotes();
			_tempMusicScoreMakerData.ClearSelectedTemporaryNotes();
			_tempMusicScoreMakerData.ClearSelectedEvents();
			_tempMusicScoreMakerData.ClearSelectedTemporaryEvents();
			_tempMusicScoreMakerData.SelectedTargetOperation = null;
		}

		private static void FlipNoteLanePosition(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase note)
		{
			int laneStart = note.laneStart;
			int laneEnd = note.laneEnd;
			int laneCount = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.LaneCount;
			note.laneStart = laneCount + -1 - laneEnd;
			note.laneEnd = laneCount + -1 - laneStart;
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

		private void CalculateDisplayRange(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> notes, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> events)
		{
			long displayEndTicks;
			if (notes != null)
			{
				int count = notes.Count;
				if (count == 0)
				{
					_displayStartTicks = 0L;
					displayEndTicks = 1920L;
				}
				else
				{
					long num2;
					if (count >= 1)
					{
						int num = 0;
						num2 = long.MaxValue;
						while (true)
						{
							if (notes[num].ticks < num2)
							{
								num2 = notes[num].ticks;
							}
							if (num + 1 >= notes.Count)
							{
								break;
							}
							num++;
						}
					}
					else
					{
						num2 = long.MaxValue;
					}
					_displayStartTicks = num2 / 1920L * 1920L;
					displayEndTicks = num2 / 1920L * 1920L + 1920L;
				}
			}
			else
			{
				_displayStartTicks = 0L;
				displayEndTicks = 1920L;
			}
			_displayEndTicks = displayEndTicks;
		}

		private float CalculateScale()
		{
			long displayStartTicks = _displayStartTicks;
			long displayEndTicks = _displayEndTicks;
			if (displayEndTicks <= displayStartTicks)
			{
				return 1f;
			}
			return (float)(displayEndTicks - displayStartTicks) / 1920f;
		}

		private void ClearPreview()
		{
			if (_notesPreview != null)
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData tempMusicScoreMakerData = _tempMusicScoreMakerData;
				if (tempMusicScoreMakerData != null)
				{
					tempMusicScoreMakerData.ClearNoteList();
					_tempMusicScoreMakerData.ClearEventList();
					_notesPreview.UpdateView(_tempMusicScoreMakerData, 0L, 0L);
				}
			}
			if (_barLinePreview != null)
			{
				_barLinePreview.UpdateView(1f, 0L, 0L, _emptyEventList, showQuantizeLines: false, showBarNumbers: false);
			}
		}

		private void OnDestroy()
		{
			if (_notesPreview != null)
			{
				_notesPreview.Dispose();
			}
			_tempMusicScoreMakerData = null;
			_currentCacheData = null;
		}
	}
}
