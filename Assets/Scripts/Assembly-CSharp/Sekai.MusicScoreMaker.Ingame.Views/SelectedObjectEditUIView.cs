using System.Collections.Generic;
using CP;
using Sekai.MusicScoreMaker.Ingame.Events;
using Sekai.MusicScoreMaker.Ingame.Input;
using Sekai.MusicScoreMaker.Ingame.Models;
using Sekai.MusicScoreMaker.Ingame.Utilities;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class SelectedObjectEditUIView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private DispatcherEventBaseButton _mirrorButton;

		[global::UnityEngine.SerializeField]
		private DispatcherEventBaseButton _invertButton;

		[global::UnityEngine.SerializeField]
		private DispatcherEventBaseButton _copyButton;

		[global::UnityEngine.SerializeField]
		private DispatcherEventBaseButton _changeButton;

		[global::UnityEngine.SerializeField]
		private DispatcherEventBaseButton _deleteButton;

		[global::UnityEngine.SerializeField]
		private DispatcherEventBaseButton _selectAllConnectedNotesButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.MusicScoreMaker.Ingame.Input.ToolInputHandler _expandLeftInputHandler;

		[global::UnityEngine.SerializeField]
		private global::Sekai.MusicScoreMaker.Ingame.Input.ToolInputHandler _expandRightInputHandler;

		[global::UnityEngine.SerializeField]
		private global::Sekai.MusicScoreMaker.Ingame.Input.ToolInputHandler _moveInputHandler;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _buttonsContainer;

		[global::UnityEngine.SerializeField]
		private float _screenMargin = 10f;

		private global::UnityEngine.RectTransform _rectTransform;

		private global::UnityEngine.RectTransform _parentCanvasRectTransform;

		private global::UnityEngine.Vector2 _initialContainerPosition;

		private bool _isInitialPositionSet;

		private global::UnityEngine.Vector3[] _worldCornersCache = new global::UnityEngine.Vector3[4];

		private global::UnityEngine.Vector3[] _canvasWorldCornersCache = new global::UnityEngine.Vector3[4];

		private global::UnityEngine.Vector3 _tempVector3Cache;

		private global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation _selectedTargetOperation;

		private global::UnityEngine.Vector2 _leftPressPosition;

		private global::UnityEngine.Vector2 _rightPressPosition;

		private int _moveDragNoteId = -1;

		private int _moveDragEventId = -1;

		private bool _isLeftExpandInputDragging;

		private bool _isRightExpandInputDragging;

		private static bool _sIsExpandInputDragging;

		private void Awake()
		{
			_rectTransform = GetComponent<global::UnityEngine.RectTransform>();
			global::UnityEngine.Canvas componentInParent = GetComponentInParent<global::UnityEngine.Canvas>();
			if (componentInParent != null)
			{
				_parentCanvasRectTransform = componentInParent.GetComponent<global::UnityEngine.RectTransform>();
			}
			if (_expandLeftInputHandler != null)
			{
				_expandLeftInputHandler.AddListener(onPointerDownEvent: OnLeftExpandInputPointerDown, onClickEvent: null, onLongPressEvent: null, onDragEvent: OnLeftExpandInputDrag, onPointerUpEvent: OnLeftExpandInputPointerUp);
			}
			if (_expandRightInputHandler != null)
			{
				_expandRightInputHandler.AddListener(onPointerDownEvent: OnRightExpandInputPointerDown, onClickEvent: null, onLongPressEvent: null, onDragEvent: OnRightExpandInputDrag, onPointerUpEvent: OnRightExpandInputPointerUp);
			}
			if (_moveInputHandler != null)
			{
				_moveInputHandler.AddListener(OnMoveInputClick, onPointerDownEvent: OnMoveInputPointerDown, onLongPressEvent: null, onDragEvent: OnMoveInputDrag, onPointerUpEvent: OnMoveInputPointerUp);
			}
			SetupEventDispatcher();
		}

		private void OnDestroy()
		{
			if (_expandLeftInputHandler != null)
			{
				_expandLeftInputHandler.RemoveAllListeners();
			}
			if (_expandRightInputHandler != null)
			{
				_expandRightInputHandler.RemoveAllListeners();
			}
			if (_moveInputHandler != null)
			{
				_moveInputHandler.RemoveAllListeners();
			}
			RemoveEventDispatcher();
		}

		private void SetupEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.ShowSelectedObjectEditUIViewEvent>(Show);
		}

		private void RemoveEventDispatcher()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.ShowSelectedObjectEditUIViewEvent>(Show);
		}

		private void Show(global::Sekai.MusicScoreMaker.Ingame.Events.ShowSelectedObjectEditUIViewEvent eventData)
		{
			if (eventData.isShow)
			{
				if (_rectTransform != null)
				{
					if (eventData.anchoredPosition.HasValue)
					{
						global::UnityEngine.RectTransform rectTransform;
						global::UnityEngine.Vector2 anchoredPosition;
						if (eventData.coordinateSpaceTransform != null)
						{
							if (!(_rectTransform.parent != null))
							{
								rectTransform = _rectTransform;
								anchoredPosition = eventData.anchoredPosition.Value;
							}
							else
							{
								global::UnityEngine.RectTransform coordinateSpaceTransform = eventData.coordinateSpaceTransform;
								global::UnityEngine.Vector2 value = eventData.anchoredPosition.Value;
								global::UnityEngine.Vector3 position = coordinateSpaceTransform.TransformPoint(new global::UnityEngine.Vector3
								{
									x = value.x,
									y = value.y
								});
								global::UnityEngine.Transform parent = _rectTransform.parent;
								global::UnityEngine.RectTransform rectTransform2 = ((parent is null) ? null : (parent as global::UnityEngine.RectTransform));
								if (rectTransform2 != null)
								{
									global::UnityEngine.Vector3 vector = rectTransform2.InverseTransformPoint(position);
									rectTransform = _rectTransform;
									anchoredPosition = new global::UnityEngine.Vector2
									{
										x = vector.x,
										y = vector.y
									};
								}
								else
								{
									rectTransform = _rectTransform;
									anchoredPosition = eventData.anchoredPosition.Value;
								}
							}
						}
						else
						{
							rectTransform = _rectTransform;
							anchoredPosition = eventData.anchoredPosition.Value;
						}
						rectTransform.anchoredPosition = anchoredPosition;
					}
					bool hasValue = eventData.sizeDelta.HasValue;
					float x = eventData.sizeDelta.GetValueOrDefault().x;
					global::UnityEngine.Vector2? sizeDelta = eventData.sizeDelta;
					if (hasValue)
					{
						_rectTransform.sizeDelta = sizeDelta.Value;
					}
				}
				_selectedTargetOperation = eventData.selectedTargetOperation;
				_mirrorButton.SetActive(eventData.isMirror);
				_invertButton.SetActive(eventData.isInvert);
				_changeButton.SetActive(eventData.isChange);
				_copyButton.SetActive(eventData.isCopy);
				_deleteButton.SetActive(eventData.isDelete);
				_selectAllConnectedNotesButton.SetActive(eventData.isSelectAllConnectedNotes);
				_expandLeftInputHandler.SetActive(eventData.isLeftExpand);
				_expandRightInputHandler.SetActive(eventData.isRightExpand);
				gameObject.SetActive(eventData.isShow);
				if (!_isInitialPositionSet)
				{
					if (!(_buttonsContainer != null))
					{
						AdjustPositionToFitScreen();
						return;
					}
					_initialContainerPosition = _buttonsContainer.anchoredPosition;
					_isInitialPositionSet = true;
					AdjustPositionToFitScreen();
				}
				else
				{
					AdjustPositionToFitScreen();
				}
			}
			else
			{
				gameObject.SetActive(eventData.isShow);
				_selectedTargetOperation = null;
				_isLeftExpandInputDragging = false;
				_isRightExpandInputDragging = false;
				_moveDragNoteId = -1;
				_moveDragEventId = -1;
				_sIsExpandInputDragging = false;
			}
		}

		private void OnMoveInputClick(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreMakerData();
			if (musicScoreMakerData != null)
			{
				global::System.Collections.Generic.List<int> selectedNoteIdList = musicScoreMakerData.SelectedNoteIdList;
				if (selectedNoteIdList != null && selectedNoteIdList.Count == 1)
				{
					int noteId = selectedNoteIdList[0];
					global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
					global::Sekai.MusicScoreMaker.Ingame.Events.OnNotePreviewClickEvent onNotePreviewClickEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.OnNotePreviewClickEvent();
					onNotePreviewClickEvent.PointerEventData = eventData;
					onNotePreviewClickEvent.NoteId = noteId;
					instance.Publish(onNotePreviewClickEvent);
				}
			}
		}

		private void OnMoveInputPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			_moveDragNoteId = -1;
			_moveDragEventId = -1;
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreMakerData();
			if (musicScoreMakerData == null)
			{
				return;
			}
			global::System.Collections.Generic.List<int> selectedNoteIdList = musicScoreMakerData.SelectedNoteIdList;
			if (selectedNoteIdList == null || selectedNoteIdList.Count < 1)
			{
				selectedNoteIdList = musicScoreMakerData.SelectedTemporaryNoteIdList;
				if (selectedNoteIdList != null && selectedNoteIdList.Count >= 1)
				{
					_moveDragNoteId = selectedNoteIdList[0];
					return;
				}
				global::System.Collections.Generic.List<int> selectedEventIdList = musicScoreMakerData.SelectedEventIdList;
				if (selectedEventIdList == null || selectedEventIdList.Count < 1)
				{
					selectedEventIdList = musicScoreMakerData.SelectedTemporaryEventIdList;
					if (selectedEventIdList != null && selectedEventIdList.Count >= 1)
					{
						_moveDragEventId = selectedEventIdList[0];
					}
				}
				else
				{
					_moveDragEventId = selectedEventIdList[0];
				}
			}
			else
			{
				_moveDragNoteId = selectedNoteIdList[0];
			}
		}

		private void OnMoveInputDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (_moveDragNoteId != -1)
			{
				global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
				global::Sekai.MusicScoreMaker.Ingame.Events.OnNotePreviewDragEvent onNotePreviewDragEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.OnNotePreviewDragEvent();
				int moveDragNoteId = _moveDragNoteId;
				onNotePreviewDragEvent.PointerEventData = eventData;
				onNotePreviewDragEvent.NoteId = moveDragNoteId;
				onNotePreviewDragEvent.NoteTapPosition = global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition.center;
				instance.Publish(onNotePreviewDragEvent);
			}
			else if (_moveDragEventId != -1)
			{
				global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance2 = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
				global::Sekai.MusicScoreMaker.Ingame.Events.OnEventPreviewDragEvent onEventPreviewDragEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.OnEventPreviewDragEvent();
				int moveDragEventId = _moveDragEventId;
				onEventPreviewDragEvent.PointerEventData = eventData;
				onEventPreviewDragEvent.Id = moveDragEventId;
				instance2.Publish(onEventPreviewDragEvent);
			}
		}

		private void OnMoveInputPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData, bool isLongPress, bool isDragging)
		{
			if (_moveDragNoteId != -1)
			{
				global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
				global::Sekai.MusicScoreMaker.Ingame.Events.OnNotePreviewPointerUpEvent onNotePreviewPointerUpEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.OnNotePreviewPointerUpEvent();
				int moveDragNoteId = _moveDragNoteId;
				onNotePreviewPointerUpEvent.PointerEventData = eventData;
				onNotePreviewPointerUpEvent.NoteId = moveDragNoteId;
				onNotePreviewPointerUpEvent.NoteTapPosition = global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition.center;
				onNotePreviewPointerUpEvent.IsLongPress = isLongPress;
				onNotePreviewPointerUpEvent.IsDragging = isDragging;
				instance.Publish(onNotePreviewPointerUpEvent);
			}
			else if (_moveDragEventId != -1)
			{
				global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher instance2 = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance;
				global::Sekai.MusicScoreMaker.Ingame.Events.OnEventPreviewPointerUpEvent onEventPreviewPointerUpEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.OnEventPreviewPointerUpEvent();
				int moveDragEventId = _moveDragEventId;
				onEventPreviewPointerUpEvent.PointerEventData = eventData;
				onEventPreviewPointerUpEvent.Id = moveDragEventId;
				onEventPreviewPointerUpEvent.IsLongPress = isLongPress;
				onEventPreviewPointerUpEvent.IsDragging = isDragging;
				instance2.Publish(onEventPreviewPointerUpEvent);
			}
			_moveDragNoteId = -1;
			_moveDragEventId = -1;
		}

		public void SetSelectedTargetOperation(global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation operation)
		{
			_selectedTargetOperation = operation;
		}

		private void OnLeftExpandInputPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			_leftPressPosition = eventData.position;
		}

		private void OnRightExpandInputPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			_rightPressPosition = eventData.position;
		}

		private void OnLeftExpandInputDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			_isLeftExpandInputDragging = true;
			_sIsExpandInputDragging = true;
			global::Sekai.MusicScoreMaker.Ingame.Events.OnExpandInputDragEvent onExpandInputDragEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.OnExpandInputDragEvent();
			onExpandInputDragEvent.PointerEventData = eventData;
			onExpandInputDragEvent.NoteTapPosition = global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition.left;
			onExpandInputDragEvent.PressPosition = _leftPressPosition;
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(onExpandInputDragEvent);
		}

		private void OnLeftExpandInputPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData, bool isLongPress, bool isDragging)
		{
			bool isRightExpandInputDragging = _isRightExpandInputDragging;
			_isLeftExpandInputDragging = false;
			if (!isRightExpandInputDragging)
			{
				_sIsExpandInputDragging = false;
			}
			global::Sekai.MusicScoreMaker.Ingame.Events.OnExpandInputPointerUpEvent onExpandInputPointerUpEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.OnExpandInputPointerUpEvent();
			onExpandInputPointerUpEvent.PointerEventData = eventData;
			onExpandInputPointerUpEvent.NoteTapPosition = global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition.left;
			global::UnityEngine.Vector2 leftPressPosition = _leftPressPosition;
			onExpandInputPointerUpEvent.IsLongPress = isLongPress;
			onExpandInputPointerUpEvent.PressPosition = leftPressPosition;
			onExpandInputPointerUpEvent.IsDragging = isDragging;
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(onExpandInputPointerUpEvent);
		}

		private void OnRightExpandInputDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			_isRightExpandInputDragging = true;
			_sIsExpandInputDragging = true;
			global::Sekai.MusicScoreMaker.Ingame.Events.OnExpandInputDragEvent onExpandInputDragEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.OnExpandInputDragEvent();
			onExpandInputDragEvent.PointerEventData = eventData;
			onExpandInputDragEvent.NoteTapPosition = global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition.right;
			onExpandInputDragEvent.PressPosition = _rightPressPosition;
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(onExpandInputDragEvent);
		}

		private void OnRightExpandInputPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData, bool isLongPress, bool isDragging)
		{
			bool isLeftExpandInputDragging = _isLeftExpandInputDragging;
			_isRightExpandInputDragging = false;
			if (!isLeftExpandInputDragging)
			{
				_sIsExpandInputDragging = false;
			}
			global::Sekai.MusicScoreMaker.Ingame.Events.OnExpandInputPointerUpEvent onExpandInputPointerUpEvent = new global::Sekai.MusicScoreMaker.Ingame.Events.OnExpandInputPointerUpEvent();
			onExpandInputPointerUpEvent.PointerEventData = eventData;
			onExpandInputPointerUpEvent.NoteTapPosition = global::Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation.NoteTapPosition.right;
			global::UnityEngine.Vector2 rightPressPosition = _rightPressPosition;
			onExpandInputPointerUpEvent.IsLongPress = isLongPress;
			onExpandInputPointerUpEvent.PressPosition = rightPressPosition;
			onExpandInputPointerUpEvent.IsDragging = isDragging;
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(onExpandInputPointerUpEvent);
		}

		public static bool IsExpandInputDragging()
		{
			return _sIsExpandInputDragging;
		}

		private void AdjustPositionToFitScreen()
		{
			if (_buttonsContainer == null || _parentCanvasRectTransform == null || !_isInitialPositionSet)
			{
				return;
			}
			_buttonsContainer.anchoredPosition = _initialContainerPosition;
			global::UnityEngine.Canvas.ForceUpdateCanvases();
			if (CheckPositionFitsInScreen())
			{
				return;
			}
			_buttonsContainer.GetWorldCorners(_worldCornersCache);
			global::UnityEngine.Vector3[] worldCornersCache = _worldCornersCache;
			global::UnityEngine.Vector3 vector = _parentCanvasRectTransform.InverseTransformPoint(worldCornersCache[0]);
			global::UnityEngine.Vector3[] worldCornersCache2 = _worldCornersCache;
			int num = worldCornersCache2.Length;
			global::UnityEngine.Vector3 vector2 = _parentCanvasRectTransform.InverseTransformPoint(worldCornersCache2[2]);
			global::UnityEngine.Rect rect = _parentCanvasRectTransform.rect;
			float screenMargin = _screenMargin;
			float num2;
			if (vector2.y > rect.height + rect.y - screenMargin)
			{
				num2 = rect.height + rect.y - screenMargin - vector2.y;
			}
			else
			{
				if (!(vector.y < rect.y + screenMargin))
				{
					return;
				}
				num2 = rect.y + screenMargin - vector.y;
			}
			if (num2 != 0f)
			{
				global::UnityEngine.Transform parent = _buttonsContainer.parent;
				global::UnityEngine.RectTransform rectTransform = ((parent is null) ? null : (parent as global::UnityEngine.RectTransform));
				if (rectTransform != null)
				{
					global::UnityEngine.RectTransform parentCanvasRectTransform = _parentCanvasRectTransform;
					_tempVector3Cache = new global::UnityEngine.Vector3
					{
						y = num2
					};
					global::UnityEngine.Vector3 vector3 = rectTransform.InverseTransformVector(parentCanvasRectTransform.TransformVector(new global::UnityEngine.Vector3
					{
						y = num2
					}));
					global::UnityEngine.RectTransform buttonsContainer = _buttonsContainer;
					global::UnityEngine.Vector2 anchoredPosition = buttonsContainer.anchoredPosition;
					global::UnityEngine.Vector2 anchoredPosition2 = _buttonsContainer.anchoredPosition;
					buttonsContainer.anchoredPosition = new global::UnityEngine.Vector2
					{
						x = anchoredPosition.x,
						y = vector3.y + anchoredPosition2.y
					};
				}
			}
		}

		private bool CheckPositionFitsInScreen()
		{
			if (!(_buttonsContainer == null))
			{
				if (_parentCanvasRectTransform == null)
				{
					return true;
				}
				_buttonsContainer.GetWorldCorners(_worldCornersCache);
				global::UnityEngine.Vector3[] worldCornersCache = _worldCornersCache;
				global::UnityEngine.Vector3 vector = _parentCanvasRectTransform.InverseTransformPoint(worldCornersCache[0]);
				global::UnityEngine.Vector3[] worldCornersCache2 = _worldCornersCache;
				int num = worldCornersCache2.Length;
				global::UnityEngine.Vector3 vector2 = _parentCanvasRectTransform.InverseTransformPoint(worldCornersCache2[2]);
				global::UnityEngine.Rect rect = _parentCanvasRectTransform.rect;
				float screenMargin = _screenMargin;
				return vector.y >= rect.y + screenMargin && vector2.y <= rect.height + rect.y - screenMargin;
			}
			return true;
		}
	}
}
