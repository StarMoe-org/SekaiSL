using System;
using System.Collections.Generic;
using Sekai.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.Device;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sekai.UI
{
	[global::UnityEngine.AddComponentMenu("Custom UI/Custom Dropdown")]
	public class CustomDropdown : global::TMPro.TMP_Dropdown
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject baseObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject arrowObject;

		[global::UnityEngine.SerializeField]
		private bool showsAllItems;

		[global::UnityEngine.SerializeField]
		private bool enableItemClickEvent;

		[global::UnityEngine.SerializeField]
		private bool centerScrollOnOpen;

		private global::UnityEngine.UI.ScrollRect scrollRect;

		private global::TMPro.TMP_Dropdown.DropdownItem templateItem;

		[global::UnityEngine.SerializeField]
		protected SeType se = SeType.Decide;

		private global::System.Action onSelect;

		private global::System.Action onPointerClick;

		private global::System.Collections.Generic.Dictionary<int, global::System.Action> onItemClickCallbacks = new global::System.Collections.Generic.Dictionary<int, global::System.Action>();

		public void Setup(global::System.Collections.Generic.List<string> keys, int index, global::System.Action<int> onSelect)
		{
			ClearOptions();
			AddOptions(keys);
			onValueChanged.RemoveAllListeners();
			value = index;
			onValueChanged.AddListener((int x) =>
			{
				onSelect?.Invoke(x);
			});
		}

		public void RegisterOnValueChanged(global::System.Action<int> callback)
		{
			onValueChanged.RemoveAllListeners();
			onValueChanged.AddListener(callback.Invoke);
		}

		public void Refresh(global::System.Collections.Generic.List<string> keys, int index)
		{
			ClearOptions();
			AddOptions(keys);
			SetValueWithoutNotify(index);
		}

		public override void OnPointerClick(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if (!IsExpanded)
			{
				CustomSelectableDefine.PlaySE(se, string.Empty);
				base.OnPointerClick(eventData);
				SetLayout();
				SetArrowObject(isSelected: true);
				AdjustHeight();
				if (centerScrollOnOpen && scrollRect != null)
				{
					global::UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(scrollRect.content);
					TargetScrollPosition();
				}
				UpdateAllItemCallbacks();
				onPointerClick?.Invoke();
			}
		}

		private void UpdateAllItemCallbacks()
		{
			if (!enableItemClickEvent || scrollRect == null || onItemClickCallbacks.Count == 0)
			{
				return;
			}
			global::TMPro.TMP_Dropdown.DropdownItem[] componentsInChildren = scrollRect.GetComponentsInChildren<global::TMPro.TMP_Dropdown.DropdownItem>();
			if (componentsInChildren == null)
			{
				return;
			}
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::System.Action> onItemClickCallback in onItemClickCallbacks)
			{
				int num = componentsInChildren.Length;
				if (onItemClickCallback.Key < num)
				{
					global::TMPro.TMP_Dropdown.DropdownItem dropdownItem = componentsInChildren[onItemClickCallback.Key];
					DropdownItemClickHandler dropdownItemClickHandler = dropdownItem.GetComponent<DropdownItemClickHandler>();
					if (dropdownItemClickHandler == null)
					{
						dropdownItemClickHandler = dropdownItem.gameObject.AddComponent<DropdownItemClickHandler>();
					}
					global::System.Action callback = onItemClickCallback.Value;
					dropdownItemClickHandler.SetCallback(() =>
					{
						callback?.Invoke();
					});
				}
			}
		}

		public override void OnSelect(global::UnityEngine.EventSystems.BaseEventData eventData)
		{
			base.OnSelect(eventData);
			onSelect?.Invoke();
		}

		public void SetOnSelectCallback(global::System.Action onSelect)
		{
			this.onSelect = onSelect;
		}

		public void SetOnPointerClick(global::System.Action onPointerClick)
		{
			this.onPointerClick = onPointerClick;
		}

		public void SetOnItemClick(int index, global::System.Action callback)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Action> dictionary = onItemClickCallbacks;
			if (callback != null)
			{
				dictionary[index] = callback;
			}
			else
			{
				dictionary.Remove(index);
			}
		}

		public void ClearItemClickCallbacks()
		{
			onItemClickCallbacks.Clear();
		}

		public void SetDropDownLayout(global::UnityEngine.Vector2 anchorMin, global::UnityEngine.Vector2 anchorMax, int anchoredPositionY, global::UnityEngine.Vector2 pivot)
		{
			global::UnityEngine.RectTransform component = scrollRect.GetComponent<global::UnityEngine.RectTransform>();
			component.anchorMin = anchorMin;
			component.anchorMax = anchorMax;
			global::UnityEngine.Vector2 anchoredPosition = component.anchoredPosition;
			component.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = anchoredPosition.x,
				y = anchoredPositionY
			};
			component.pivot = pivot;
		}

		public bool Contains(int index)
		{
			return options.Count > index;
		}

		private void SetLayout()
		{
			if (scrollRect == null)
			{
				return;
			}
			global::UnityEngine.RectTransform component = scrollRect.GetComponent<global::UnityEngine.RectTransform>();
			float num;
			if (showsAllItems)
			{
				global::UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(scrollRect.content);
				num = scrollRect.content.rect.height;
			}
			else
			{
				num = component.sizeDelta.y;
			}
			global::UnityEngine.Vector2 sizeDelta = transform.GetComponent<global::UnityEngine.RectTransform>().sizeDelta;
			global::UnityEngine.Vector2 sizeDelta2 = component.sizeDelta;
			component.sizeDelta = new global::UnityEngine.Vector2
			{
				x = sizeDelta2.x,
				y = num + sizeDelta.y * 0.5f
			};
			global::UnityEngine.Vector2 anchoredPosition = component.anchoredPosition;
			component.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = anchoredPosition.x,
				y = -(sizeDelta.y * 0.5f)
			};
			scrollRect.viewport.offsetMax = new global::UnityEngine.Vector2
			{
				y = -(sizeDelta.y * 0.5f)
			};
			if (baseObject.GetComponent<global::UnityEngine.Canvas>() == null)
			{
				global::UnityEngine.Canvas canvas = global::Sekai.Extensions.ComponentExtensions.AddComponent(other: scrollRect.GetComponent<global::UnityEngine.Canvas>(), self: baseObject);
				if (canvas != null)
				{
					canvas.sortingOrder += 1;
				}
			}
		}

		protected override global::UnityEngine.GameObject CreateDropdownList(global::UnityEngine.GameObject template)
		{
			global::UnityEngine.GameObject gameObject = base.CreateDropdownList(template);
			scrollRect = gameObject.GetComponent<CustomScrollRect>();
			global::TMPro.TMP_Dropdown.DropdownItem[] componentsInChildren = gameObject.GetComponentsInChildren<global::TMPro.TMP_Dropdown.DropdownItem>();
			templateItem = componentsInChildren.First();
			if (enableItemClickEvent)
			{
				SetupItemClickEvents(componentsInChildren);
			}
			return gameObject;
		}

		private void SetupItemClickEvents(global::TMPro.TMP_Dropdown.DropdownItem[] items)
		{
			if (items.Length < 1)
			{
				return;
			}
			int num = 0;
			long num2 = 0L;
			while (num < options.Count)
			{
				global::TMPro.TMP_Dropdown.DropdownItem dropdownItem = items[(nint)num2];
				if (dropdownItem.GetComponent<DropdownItemClickHandler>() == null)
				{
					DropdownItemClickHandler dropdownItemClickHandler = dropdownItem.gameObject.AddComponent<DropdownItemClickHandler>();
				}
				if (num + 1 >= items.Length)
				{
					break;
				}
				num2 = (uint)(num + 1);
				num++;
			}
		}

		protected override void DestroyDropdownList(global::UnityEngine.GameObject dropdownList)
		{
			SetArrowObject(isSelected: false);
			baseObject.RemoveComponentIfExists<global::UnityEngine.Canvas>();
			base.DestroyDropdownList(dropdownList);
		}

		protected override global::UnityEngine.GameObject CreateBlocker(global::UnityEngine.Canvas rootCanvas)
		{
			global::UnityEngine.GameObject result = base.CreateBlocker(rootCanvas);
			if (!centerScrollOnOpen)
			{
				TargetScrollPosition();
			}
			return result;
		}

		private void TargetScrollPosition()
		{
			global::UnityEngine.Rect rect = scrollRect.viewport.rect;
			global::UnityEngine.Rect rect2 = scrollRect.content.rect;
			int num = value;
			global::System.Collections.Generic.List<global::TMPro.TMP_Dropdown.OptionData> list = options;
			global::UnityEngine.RectTransform rectTransform = templateItem.rectTransform;
			int count = list.Count;
			global::UnityEngine.Rect rect3 = rectTransform.rect;
			global::UnityEngine.RectTransform content = scrollRect.content;
			global::UnityEngine.Vector2 anchoredPosition = content.anchoredPosition;
			content.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = anchoredPosition.x,
				y = ((rect2.height * ((float)num / (float)count) + (rect3.height * 0.5f - rect.height * 0.5f) < 0f) ? 0f : ((!(rect2.height * ((float)num / (float)count) + (rect3.height * 0.5f - rect.height * 0.5f) > rect2.height - rect.height)) ? (rect2.height * ((float)num / (float)count) + (rect3.height * 0.5f - rect.height * 0.5f)) : (rect2.height - rect.height)))
			};
		}

		private void SetArrowObject(bool isSelected)
		{
			arrowObject.transform.localEulerAngles = new global::UnityEngine.Vector3
			{
				z = ((!isSelected) ? 180f : 0f)
			};
			global::UnityEngine.Transform transform = arrowObject.transform;
			global::UnityEngine.Vector3 localPosition = arrowObject.transform.localPosition;
			transform.localPosition = new global::UnityEngine.Vector3
			{
				x = localPosition.x,
				y = ((!isSelected) ? 0f : 0.5f)
			};
		}

		private void AdjustHeight()
		{
			if (!(scrollRect == null))
			{
				global::UnityEngine.RectTransform component = scrollRect.GetComponent<global::UnityEngine.RectTransform>();
				global::Sekai.ScreenManager instance = global::Sekai.ScreenManager.Instance;
				global::UnityEngine.Vector3 position = transform.position;
				global::UnityEngine.Vector2? referencePoint = null;
				referencePoint = default(global::UnityEngine.Vector2);
				global::UnityEngine.Vector2 vector = instance.WorldToScreenPoint(position, referencePoint);
				global::UnityEngine.Rect rect = component.rect;
				if (!(rect.height - vector.y < 0f))
				{
					global::UnityEngine.Rect safeAreaRect = SafeAreaUtility.GetSafeAreaRect(new global::UnityEngine.Vector2Int(UnityEngine.Device.Screen.width, UnityEngine.Device.Screen.height));
					global::UnityEngine.Rect rect2 = component.rect;
					global::UnityEngine.Rect rect3 = component.rect;
					global::UnityEngine.Vector2 sizeDelta = component.sizeDelta;
					component.sizeDelta = new global::UnityEngine.Vector2
					{
						x = sizeDelta.x,
						y = ((!(rect2.height < rect3.height - (rect.height - vector.y) - safeAreaRect.y + -10f)) ? (rect3.height - (rect.height - vector.y) - safeAreaRect.y + -10f) : rect2.height)
					};
				}
			}
		}
	}
}
