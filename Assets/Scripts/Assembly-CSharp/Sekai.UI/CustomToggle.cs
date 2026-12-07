using System;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sekai.UI
{
	[global::UnityEngine.AddComponentMenu("Custom UI/Custom Toggle")]
	public class CustomToggle : global::UnityEngine.UI.Toggle
	{
		public enum DisableActionType
		{
			None,
			Grayout
		}

		private readonly global::System.Lazy<global::UnityEngine.Color> disableColor = new global::System.Lazy<global::UnityEngine.Color>(() => global::Sekai.ColorUtility.COLOR_DISABLE_ALPHA_50);

		[global::UnityEngine.SerializeField]
		protected SeType se;

		[global::UnityEngine.SerializeField]
		private global::Sekai.InputManager.IntervalUseType interval = global::Sekai.InputManager.IntervalUseType.Use;

		[global::UnityEngine.SerializeField]
		private DisableActionType disableActionType = DisableActionType.Grayout;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Graphic coverImage;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::UnityEngine.UI.Graphic> optionalCoverImages;

		[global::UnityEngine.SerializeField]
		private ButtonViewInteractionBase interaction;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh _captionText;

		public global::System.Action onPointerClickAction;

		protected override void Awake()
		{
			base.Awake();
			CustomSelectableDefine.SetDefalutValue(this);
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			HideCover();
		}

		protected override void OnDisable()
		{
			base.OnDisable();
			if (disableActionType == DisableActionType.Grayout)
			{
				ShowCover(disableColor.Value);
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void OnPointerClick(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			if ((!(group != null) || !isOn) && CustomSelectableDefine.CheckPointerClickAction(this, interval, se))
			{
				base.OnPointerClick(eventData);
				onPointerClickAction?.Invoke();
			}
		}

		private void ShowCover(global::UnityEngine.Color color)
		{
			if (!(coverImage != null))
			{
				return;
			}
			if (!coverImage.gameObject.activeSelf)
			{
				coverImage.gameObject.SetActive(value: true);
			}
			coverImage.color = color;
			global::System.Collections.Generic.List<global::UnityEngine.UI.Graphic> list = optionalCoverImages;
			if (list == null)
			{
				return;
			}
			foreach (global::UnityEngine.UI.Graphic item in list)
			{
				item.gameObject.SetActive(value: true);
				item.color = color;
			}
		}

		public void HideCover()
		{
			if (coverImage != null && coverImage.gameObject.activeSelf)
			{
				coverImage.gameObject.SetActive(value: false);
			}
			global::System.Collections.Generic.List<global::UnityEngine.UI.Graphic> list = optionalCoverImages;
			if (list == null)
			{
				return;
			}
			foreach (global::UnityEngine.UI.Graphic item in list)
			{
				item.gameObject.SetActive(value: false);
			}
		}

		public void SetOptionalCoverImage(int index)
		{
			global::System.Collections.Generic.List<global::UnityEngine.UI.Graphic> list = optionalCoverImages;
			for (int num = 0; num < list.Count; num++)
			{
				list[num].gameObject.SetActive(index == num);
				list = optionalCoverImages;
			}
		}

		public override void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			base.OnPointerDown(eventData);
			if (currentSelectionState == global::UnityEngine.UI.Selectable.SelectionState.Pressed)
			{
				interaction?.OnPressed();
			}
		}

		public override void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
		{
			base.OnPointerUp(eventData);
			if (currentSelectionState != global::UnityEngine.UI.Selectable.SelectionState.Pressed)
			{
				interaction?.OnReleased();
			}
		}

		public void SetCaptionText(string caption)
		{
			if (!(_captionText == null))
			{
				_captionText.SetText(caption);
			}
		}
	}
}
