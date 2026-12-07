using System;
using CP;
using Sekai.MusicScoreMaker.Ingame.Events;
using Sekai.MusicScoreMaker.Ingame.Utilities;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class MusicScoreSelectArea : global::UnityEngine.MonoBehaviour
	{
		private static readonly global::UnityEngine.Vector2 CENTER_VECTOR;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _selectAreaView;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _startMarker;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _cursorMarker;

		private global::UnityEngine.RectTransform _notesViewRectTransform;

		private global::UnityEngine.EventSystems.PointerEventData _eventData;

		public void Setup(MusicScorePreview musicScorePreview)
		{
			_notesViewRectTransform = musicScorePreview.NotesPreview.RectTransform;
			_selectAreaView.anchorMin = CENTER_VECTOR;
			_selectAreaView.anchorMax = CENTER_VECTOR;
			_selectAreaView.pivot = global::UnityEngine.Vector2.zero;
			SetupMarkers();
			SetupEventDispatcher();
		}

		public void Dispose()
		{
			DisposeEventDispatcher();
			_notesViewRectTransform = null;
			_eventData = null;
		}

		private void SetupEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreSelectAreaEvent>(UpdateMusicScoreSelectArea);
		}

		private void DisposeEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreSelectAreaEvent>(UpdateMusicScoreSelectArea);
		}

		private void UpdateMusicScoreSelectArea(global::Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreSelectAreaEvent obj)
		{
			UpdateAreaRect();
		}

		public void SetSelectAreaRect(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			_eventData = eventData;
			SetSelectAreaRect();
		}

		public void SetSelectAreaRect()
		{
			bool activeSelectArea;
			if (_eventData != null)
			{
				if (_selectAreaView == null)
				{
					activeSelectArea = false;
				}
				else if (_notesViewRectTransform == null)
				{
					activeSelectArea = false;
				}
				else
				{
					global::UnityEngine.EventSystems.PointerEventData eventData = _eventData;
					global::UnityEngine.Vector2 pressPosition = eventData.pressPosition;
					global::UnityEngine.Vector2 position = eventData.position;
					if ((pressPosition.x - position.x) * (pressPosition.x - position.x) + (pressPosition.y - position.y) * (pressPosition.y - position.y) < 9.9999994E-11f)
					{
						activeSelectArea = false;
					}
					else
					{
						global::UnityEngine.Rect selectionRect = CalcSelectionRect(out var startPos, out var endPos);
						_selectAreaView.anchoredPosition = new global::UnityEngine.Vector2
						{
							x = selectionRect.x,
							y = selectionRect.y
						};
						_selectAreaView.sizeDelta = new global::UnityEngine.Vector2
						{
							x = selectionRect.width,
							y = selectionRect.height
						};
						UpdateMarkerPositionsFromRect(selectionRect, startPos, endPos);
						activeSelectArea = true;
					}
				}
			}
			else
			{
				activeSelectArea = false;
			}
			SetActiveSelectArea(activeSelectArea);
		}

		private global::UnityEngine.Rect CalcSelectionRect(out global::UnityEngine.Vector2 startPos, out global::UnityEngine.Vector2 endPos)
		{
			global::UnityEngine.Transform parent = _selectAreaView.parent;
			global::UnityEngine.RectTransform rectTransform = ((parent is null) ? null : (parent as global::UnityEngine.RectTransform));
			float num = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcScrollDiffTicksToPreviewY(_notesViewRectTransform);
			global::UnityEngine.EventSystems.PointerEventData eventData = _eventData;
			global::UnityEngine.Vector2 vector = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcLocalPoint(eventData, eventData.pressPosition, rectTransform);
			global::UnityEngine.EventSystems.PointerEventData eventData2 = _eventData;
			global::UnityEngine.Vector2 vector2 = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcLocalPoint(eventData2, eventData2.position, rectTransform);
			startPos = new global::UnityEngine.Vector2
			{
				x = vector.x,
				y = vector.y - num
			};
			endPos = vector2;
			float num2 = global::System.Math.Min(vector.x, vector2.x);
			float num3 = global::System.Math.Max(vector.x, vector2.x);
			float num4 = global::System.Math.Min(vector.y - num, vector2.y);
			return new global::UnityEngine.Rect(num2, num4, num3 - num2, global::System.Math.Max(vector.y - num, vector2.y) - num4);
		}

		public void SetActiveSelectArea(bool value)
		{
			_selectAreaView.gameObject.SetActive(value);
			if (!value)
			{
				_eventData = null;
			}
			if (_startMarker != null)
			{
				_startMarker.gameObject.SetActive(value);
			}
			if (_cursorMarker != null)
			{
				_cursorMarker.gameObject.SetActive(value);
			}
		}

		public void UpdateAreaRect()
		{
			if (_eventData != null && _selectAreaView.gameObject.activeSelf)
			{
				SetSelectAreaRect();
			}
		}

		private void SetupMarkers()
		{
			global::UnityEngine.Transform parent = _selectAreaView.parent;
			global::UnityEngine.RectTransform parent2 = ((parent is null) ? null : (parent as global::UnityEngine.RectTransform));
			if (_startMarker != null)
			{
				_startMarker.SetParent(parent2, worldPositionStays: true);
				_startMarker.anchorMin = CENTER_VECTOR;
				_startMarker.anchorMax = CENTER_VECTOR;
				_startMarker.pivot = CENTER_VECTOR;
				_startMarker.anchoredPosition3D = global::UnityEngine.Vector3.zero;
				_startMarker.localRotation = global::UnityEngine.Quaternion.identity;
				_startMarker.localScale = global::UnityEngine.Vector3.one;
				_startMarker.gameObject.SetActive(value: false);
			}
			if (_cursorMarker != null)
			{
				_cursorMarker.SetParent(parent2, worldPositionStays: true);
				_cursorMarker.anchorMin = CENTER_VECTOR;
				_cursorMarker.anchorMax = CENTER_VECTOR;
				_cursorMarker.pivot = CENTER_VECTOR;
				_cursorMarker.anchoredPosition3D = global::UnityEngine.Vector3.zero;
				_cursorMarker.localRotation = global::UnityEngine.Quaternion.identity;
				_cursorMarker.localScale = global::UnityEngine.Vector3.one;
				_cursorMarker.gameObject.SetActive(value: false);
			}
		}

		private void UpdateMarkerPositionsFromRect(global::UnityEngine.Rect selectionRect, global::UnityEngine.Vector2 startPos, global::UnityEngine.Vector2 endPos)
		{
			float y2;
			float x2;
			float y3;
			float x3;
			if (startPos.x <= endPos.x && startPos.y <= endPos.y)
			{
				float x = selectionRect.x;
				float y = selectionRect.y;
				float num = selectionRect.width + selectionRect.x;
				y2 = selectionRect.height + selectionRect.y;
				x2 = num;
				y3 = y;
				x3 = x;
			}
			else if (!(startPos.y <= endPos.y) && startPos.x <= endPos.x)
			{
				float x4 = selectionRect.x;
				float num2 = selectionRect.height + selectionRect.y;
				float num3 = selectionRect.width + selectionRect.x;
				y2 = selectionRect.y;
				x2 = num3;
				y3 = num2;
				x3 = x4;
			}
			else
			{
				float num4 = selectionRect.width + selectionRect.x;
				float num5 = ((!(startPos.y <= endPos.y) || startPos.x <= endPos.x) ? (selectionRect.height + selectionRect.y) : selectionRect.y);
				float x5 = selectionRect.x;
				y2 = ((!(startPos.y <= endPos.y) || startPos.x <= endPos.x) ? selectionRect.y : (selectionRect.height + selectionRect.y));
				x2 = x5;
				y3 = num5;
				x3 = num4;
			}
			if (_startMarker != null)
			{
				_startMarker.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = x3,
					y = y3
				};
			}
			if (_cursorMarker != null)
			{
				_cursorMarker.anchoredPosition = new global::UnityEngine.Vector2
				{
					x = x2,
					y = y2
				};
			}
		}

		static MusicScoreSelectArea()
		{
			global::UnityEngine.Vector2 one = global::UnityEngine.Vector2.one;
			CENTER_VECTOR = new global::UnityEngine.Vector2
			{
				x = one.x * 0.5f,
				y = one.y * 0.5f
			};
		}
	}
}
