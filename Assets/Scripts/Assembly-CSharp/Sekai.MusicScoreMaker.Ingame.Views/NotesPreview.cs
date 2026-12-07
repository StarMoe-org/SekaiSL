using System.Collections.Generic;
using System.Linq;
using Sekai.MusicScoreMaker.Ingame.Models;
using Sekai.MusicScoreMaker.Ingame.Utilities;
using UnityEngine;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class NotesPreview : global::UnityEngine.MonoBehaviour
	{
		private global::UnityEngine.CanvasGroup _raycastControlCanvasGroup;

		private bool _isRaycastEnabledCache = true;

		[global::UnityEngine.SerializeField]
		private NotePreview _notePreviewPrefab;

		[global::UnityEngine.SerializeField]
		private LongNoteLinesPreview _longNoteLinesPreview;

		private global::UnityEngine.RectTransform _rectTransform;

		internal NotePreviewPool _notePreviewPool;

		private global::UnityEngine.RectTransform _cachedNoteInstanceRect;

		private long _beforeStartTicks;

		private long _beforeEndTicks;

		private global::System.Collections.Generic.HashSet<int> _inRangeNoteIdsCache = new global::System.Collections.Generic.HashSet<int>();

		private global::System.Collections.Generic.HashSet<int> _inRangeIdsOnly = new global::System.Collections.Generic.HashSet<int>();

		private global::System.Collections.Generic.List<int> _noteIdsToReleaseCache = new global::System.Collections.Generic.List<int>();

		private global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> _tempConnectedNotesList = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();

		public LongNoteLinesPreview LongNoteLinesPreview => _longNoteLinesPreview;

		public global::UnityEngine.RectTransform RectTransform => _rectTransform;

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Views.NotePreview> NoteDict => _notePreviewPool?.NoteDict;

		public void UpdateView(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData MusicScoreMakerData, long startTicks, long endTicks)
		{
			UpdateView(MusicScoreMakerData, startTicks, endTicks, null);
		}

		public void UpdateView(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData MusicScoreMakerData, long startTicks, long endTicks, float? customMusicScoreScale)
		{
			if (MusicScoreMakerData != null && MusicScoreMakerData.NoteList != null)
			{
				UpdateNotes(MusicScoreMakerData, startTicks, endTicks, customMusicScoreScale);
				_longNoteLinesPreview.UpdateView(MusicScoreMakerData.NoteList, startTicks, endTicks, MusicScoreMakerData);
				_beforeStartTicks = startTicks;
				_beforeEndTicks = endTicks;
			}
		}

		private static int LowerBoundIndexByTicks(global::System.Collections.Generic.IList<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteList, long startTicks)
		{
			int num = noteList.Count;
			if (num >= 1)
			{
				int num2 = 0;
				long ticks;
				while (true)
				{
					ticks = noteList[(int)((uint)((num2 + num < 0) ? (num2 + num + 1) : (num2 + num)) >> 1 << 1) >> 1].ticks;
					if (((ticks < startTicks) ? (((int)((uint)((num2 + num < 0) ? (num2 + num + 1) : (num2 + num)) >> 1 << 1) >> 1) + 1) : num2) >= ((ticks >= startTicks) ? ((int)((uint)((num2 + num < 0) ? (num2 + num + 1) : (num2 + num)) >> 1 << 1) >> 1) : num))
					{
						break;
					}
					int num3 = ((ticks < startTicks) ? (((int)((uint)((num2 + num < 0) ? (num2 + num + 1) : (num2 + num)) >> 1 << 1) >> 1) + 1) : num2);
					num = ((ticks >= startTicks) ? ((int)((uint)((num2 + num < 0) ? (num2 + num + 1) : (num2 + num)) >> 1 << 1) >> 1) : num);
					num2 = num3;
				}
				return (ticks < startTicks) ? (((int)((uint)((num2 + num < 0) ? (num2 + num + 1) : (num2 + num)) >> 1 << 1) >> 1) + 1) : num2;
			}
			return 0;
		}

		private static int UpperBoundIndexByTicks(global::System.Collections.Generic.IList<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteList, long endTicks)
		{
			int num = noteList.Count;
			if (num >= 1)
			{
				int num2 = 0;
				long ticks;
				while (true)
				{
					ticks = noteList[(int)((uint)((num2 + num < 0) ? (num2 + num + 1) : (num2 + num)) >> 1 << 1) >> 1].ticks;
					if (((ticks <= endTicks) ? (((int)((uint)((num2 + num < 0) ? (num2 + num + 1) : (num2 + num)) >> 1 << 1) >> 1) + 1) : num2) >= ((ticks <= endTicks) ? num : ((int)((uint)((num2 + num < 0) ? (num2 + num + 1) : (num2 + num)) >> 1 << 1) >> 1)))
					{
						break;
					}
					int num3 = ((ticks <= endTicks) ? (((int)((uint)((num2 + num < 0) ? (num2 + num + 1) : (num2 + num)) >> 1 << 1) >> 1) + 1) : num2);
					num = ((ticks <= endTicks) ? num : ((int)((uint)((num2 + num < 0) ? (num2 + num + 1) : (num2 + num)) >> 1 << 1) >> 1));
					num2 = num3;
				}
				return (ticks <= endTicks) ? (((int)((uint)((num2 + num < 0) ? (num2 + num + 1) : (num2 + num)) >> 1 << 1) >> 1) + 1) : num2;
			}
			return 0;
		}

		private void UpdateNotes(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData MusicScoreMakerData, long startTicks, long endTicks, float? customMusicScoreScale = null)
		{
			_inRangeNoteIdsCache.Clear();
			_inRangeIdsOnly.Clear();
			_notePreviewPool.RefreshParentRectCache();
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteList = MusicScoreMakerData.NoteList;
			if (noteList.Count != 0)
			{
				int num = LowerBoundIndexByTicks(noteList, startTicks);
				int num2 = UpperBoundIndexByTicks(noteList, endTicks);
				if (num < num2)
				{
					while (true)
					{
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = noteList[num];
						NotePreviewPool notePreviewPool = _notePreviewPool;
						int id = musicScoreNoteBase.id;
						notePreviewPool.UpdateOrSpawn(musicScoreNoteBase, startTicks, endTicks, MusicScoreMakerData, customMusicScoreScale);
						bool flag = _inRangeNoteIdsCache.Add(id);
						bool flag2 = _inRangeIdsOnly.Add(id);
						int previousConnectionId = musicScoreNoteBase.previousConnectionId;
						if (previousConnectionId != -1)
						{
							bool flag3 = _inRangeNoteIdsCache.Add(previousConnectionId);
						}
						int nextConnectionId = musicScoreNoteBase.nextConnectionId;
						if (nextConnectionId != -1)
						{
							bool flag4 = _inRangeNoteIdsCache.Add(nextConnectionId);
						}
						if (num2 == num + 1)
						{
							break;
						}
						num++;
					}
				}
				global::System.Collections.Generic.List<int> noteIdsToReleaseCache = _noteIdsToReleaseCache;
				global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation selectedTargetOperation = MusicScoreMakerData.SelectedTargetOperation;
				noteIdsToReleaseCache.Clear();
				foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MusicScoreMaker.Ingame.Views.NotePreview> item in _notePreviewPool.NoteDict)
				{
					if (!_inRangeNoteIdsCache.Contains(item.Key) && (selectedTargetOperation == null || (!MusicScoreMakerData.SelectedTemporaryNoteIdList.Contains(item.Key) && !MusicScoreMakerData.SelectedNoteIdList.Contains(item.Key))))
					{
						_noteIdsToReleaseCache.Add(item.Key);
					}
				}
				global::System.Collections.Generic.List<int> noteIdsToReleaseCache2 = _noteIdsToReleaseCache;
				for (int num3 = 0; num3 < noteIdsToReleaseCache2.Count; num3++)
				{
					_notePreviewPool.Release(noteIdsToReleaseCache2[num3]);
					noteIdsToReleaseCache2 = _noteIdsToReleaseCache;
				}
				foreach (int item2 in _inRangeNoteIdsCache)
				{
					if (!_inRangeIdsOnly.Contains(item2))
					{
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase2 = MusicScoreMakerData.FindNote(item2);
						if (musicScoreNoteBase2 != null)
						{
							_notePreviewPool.UpdateOrSpawn(musicScoreNoteBase2, startTicks, endTicks, MusicScoreMakerData, customMusicScoreScale);
						}
					}
				}
			}
			else
			{
				_noteIdsToReleaseCache.Clear();
				foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.MusicScoreMaker.Ingame.Views.NotePreview> item3 in _notePreviewPool.NoteDict)
				{
					_noteIdsToReleaseCache.Add(item3.Key);
				}
				global::System.Collections.Generic.List<int> noteIdsToReleaseCache3 = _noteIdsToReleaseCache;
				for (int num4 = 0; num4 < noteIdsToReleaseCache3.Count; num4++)
				{
					_notePreviewPool.Release(noteIdsToReleaseCache3[num4]);
					noteIdsToReleaseCache3 = _noteIdsToReleaseCache;
				}
			}
			UpdateSelectedNoteTarget(MusicScoreMakerData, startTicks, endTicks, customMusicScoreScale);
		}

		private void UpdateSelectedNoteTarget(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData MusicScoreMakerData, long startTicks, long endTicks, float? customMusicScoreScale = null)
		{
			if (MusicScoreMakerData.SelectedTargetOperation != null)
			{
				global::System.Collections.Generic.List<int> selectedNoteIdList = MusicScoreMakerData.SelectedNoteIdList;
				for (int num = 0; num < selectedNoteIdList.Count; num++)
				{
					ProcessSelectedNoteTarget(selectedNoteIdList[num], MusicScoreMakerData, startTicks, endTicks, customMusicScoreScale);
					selectedNoteIdList = MusicScoreMakerData.SelectedNoteIdList;
				}
				global::System.Collections.Generic.List<int> selectedTemporaryNoteIdList = MusicScoreMakerData.SelectedTemporaryNoteIdList;
				for (int num2 = 0; num2 < selectedTemporaryNoteIdList.Count; num2++)
				{
					ProcessSelectedNoteTarget(selectedTemporaryNoteIdList[num2], MusicScoreMakerData, startTicks, endTicks, customMusicScoreScale);
					selectedTemporaryNoteIdList = MusicScoreMakerData.SelectedTemporaryNoteIdList;
				}
			}
		}

		private void ProcessSelectedNoteTarget(int noteId, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData MusicScoreMakerData, long startTicks, long endTicks, float? customMusicScoreScale = null)
		{
			if (_inRangeNoteIdsCache.Contains(noteId))
			{
				return;
			}
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = MusicScoreMakerData.FindNote(noteId);
			if (musicScoreNoteBase == null)
			{
				return;
			}
			long ticks = musicScoreNoteBase.ticks;
			int laneStart = musicScoreNoteBase.laneStart;
			int laneEnd = musicScoreNoteBase.laneEnd;
			global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcNoteOperation(MusicScoreMakerData, ref ticks, ref laneStart, ref laneEnd, musicScoreNoteBase);
			if (ticks < startTicks || ticks > endTicks)
			{
				if (_notePreviewPool.NoteDict.ContainsKey(noteId))
				{
					_notePreviewPool.UpdateOrSpawn(musicScoreNoteBase, startTicks, endTicks, MusicScoreMakerData, customMusicScoreScale);
				}
			}
			else
			{
				_notePreviewPool.UpdateOrSpawn(musicScoreNoteBase, startTicks, endTicks, MusicScoreMakerData, customMusicScoreScale);
			}
		}

		public void Refresh()
		{
			_notePreviewPool.ReleaseAll();
			_cachedNoteInstanceRect = null;
		}

		public void RefreshNoteDrawingOrder()
		{
			_notePreviewPool?.RefreshSiblingIndices();
			_longNoteLinesPreview?.EnsureDrawOrderBehindNotes();
		}

		public void MarkSiblingIndicesDirty()
		{
			_notePreviewPool?.MarkSiblingIndicesDirty();
		}

		public void SetInteractive(bool isInteractive)
		{
			NotePreviewPool notePreviewPool = _notePreviewPool;
			if (notePreviewPool == null)
			{
				return;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Views.NotePreview> noteDict = notePreviewPool.NoteDict;
			if (noteDict == null)
			{
				return;
			}
			foreach (NotePreview value in noteDict.Values)
			{
				if (value != null)
				{
					value.SetInteractive(isInteractive);
				}
			}
		}

		public void SetHideNoInGameSprite(bool hide)
		{
			_notePreviewPool?.SetHideNoInGameSprite(hide);
		}

		public void SetNoteScaleMultiplier(float multiplier)
		{
			_notePreviewPool?.SetNoteScaleMultiplier(multiplier);
		}

		public void Setup(int notePoolCount = 50, int linePoolCount = 10)
		{
			gameObject.SetActive(value: true);
			_longNoteLinesPreview.Setup(linePoolCount);
			if (_rectTransform is null)
			{
				_rectTransform = GetComponent<global::UnityEngine.RectTransform>();
			}
			if (_notePreviewPool == null)
			{
				_notePreviewPool = new NotePreviewPool(_notePreviewPrefab, transform, notePoolCount);
			}
			EnsureRaycastControlCanvasGroup();
		}

		public void SetNotesRaycastEnabled(bool isEnabled)
		{
			if (_isRaycastEnabledCache != isEnabled)
			{
				EnsureRaycastControlCanvasGroup();
				if (_raycastControlCanvasGroup != null)
				{
					_raycastControlCanvasGroup.blocksRaycasts = isEnabled;
				}
				_isRaycastEnabledCache = isEnabled;
			}
		}

		private void EnsureRaycastControlCanvasGroup()
		{
			if (!(_raycastControlCanvasGroup != null) && !TryGetComponent<global::UnityEngine.CanvasGroup>(out _raycastControlCanvasGroup))
			{
				_raycastControlCanvasGroup = gameObject.AddComponent<global::UnityEngine.CanvasGroup>();
			}
		}

		public void Dispose()
		{
			NotePreviewPool notePreviewPool = _notePreviewPool;
			if (notePreviewPool != null)
			{
				notePreviewPool.Dispose();
				_notePreviewPool = null;
			}
			_cachedNoteInstanceRect = null;
			_raycastControlCanvasGroup = null;
		}

		public global::UnityEngine.RectTransform GetNoteInstanceRectTransform()
		{
			if (!(_cachedNoteInstanceRect != null))
			{
				NotePreviewPool notePreviewPool = _notePreviewPool;
				if (notePreviewPool == null)
				{
					return _cachedNoteInstanceRect;
				}
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Views.NotePreview> noteDict = notePreviewPool.NoteDict;
				if (noteDict == null)
				{
					return _cachedNoteInstanceRect;
				}
				if (noteDict.Count < 1)
				{
					return _cachedNoteInstanceRect;
				}
				NotePreview notePreview = _notePreviewPool.NoteDict.Values.FirstOrDefault();
				if (!(notePreview != null))
				{
					return _cachedNoteInstanceRect;
				}
				_cachedNoteInstanceRect = notePreview.GetComponent<global::UnityEngine.RectTransform>();
			}
			return _cachedNoteInstanceRect;
		}
	}
}
