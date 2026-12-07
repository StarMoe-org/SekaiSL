using Beebyte.Obfuscator;
using DG.Tweening;
using Sekai.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai
{
	public class UIPartsTabImage : global::UnityEngine.MonoBehaviour, global::UnityEngine.EventSystems.IPointerDownHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IPointerUpHandler
	{
		public enum PressActionType
		{
			None,
			Scale
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage backgroundImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage triangleImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText text;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject badge;

		[global::UnityEngine.SerializeField]
		private PressActionType pressActionType = PressActionType.Scale;

		private bool isOn;

		private float scaleTime = 0.125f;

		private global::DG.Tweening.Tweener pressTween;

		private global::Sekai.UI.CustomToggle toggle;

		public bool IsOn
		{
			get
			{
				return isOn;
			}
			set
			{
				isOn = value;
				if (value)
				{
					On();
				}
				else
				{
					Off();
				}
			}
		}

		public bool IsShowBadge
		{
			get
			{
				return badge.gameObject.activeSelf;
			}
			set
			{
				badge.gameObject.SetActive(value);
			}
		}

		public global::UnityEngine.Vector3 BaseScale { get; set; }

		protected void Awake()
		{
			BaseScale = transform.localScale;
			toggle = GetComponent<global::Sekai.UI.CustomToggle>();
			if (toggle != null)
			{
				IsOn = toggle.isOn;
			}
		}

		protected void OnEnable()
		{
			toggle.enabled = true;
			if (pressActionType == PressActionType.Scale)
			{
				ResetScale();
			}
		}

		protected void OnDisable()
		{
			toggle.enabled = false;
			if (pressActionType == PressActionType.Scale)
			{
				ResetScale();
			}
		}

		private void On()
		{
			backgroundImage.SpriteName = "bg_tab_yw";
			triangleImage.gameObject.SetActive(value: true);
			text.color = ColorUtility.FONT_COLOR_BLACK;
		}

		private void Off()
		{
			backgroundImage.SpriteName = "bg_tab_dbl";
			triangleImage.gameObject.SetActive(value: false);
			text.color = ColorUtility.FONT_COLOR_WHITE;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Change(bool isOn)
		{
			IsOn = isOn;
		}

		public void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData pointerEventData)
		{
			if (pressActionType == PressActionType.Scale)
			{
				ScalePointerDown();
			}
		}

		public void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData pointerEventData)
		{
			if (pressActionType == PressActionType.Scale)
			{
				ScalePointerUp();
			}
		}

		private void ResetScale()
		{
			global::DG.Tweening.Tweener tweener = pressTween;
			if (tweener != null)
			{
				if (!tweener.IsActive())
				{
					transform.localScale = BaseScale;
					return;
				}
				tweener.Kill();
			}
			transform.localScale = BaseScale;
		}

		private void ScalePointerDown()
		{
			global::DG.Tweening.Tweener tweener = pressTween;
			if (tweener != null && tweener.IsActive())
			{
				tweener.Kill();
			}
			global::UnityEngine.Transform target = transform;
			float x = BaseScale.x;
			float y = BaseScale.y;
			float z = BaseScale.z;
			pressTween = global::DG.Tweening.ShortcutExtensions.DOScale(target, new global::UnityEngine.Vector3
			{
				x = x * 0.95f,
				y = y * 0.95f,
				z = z * 0.95f
			}, scaleTime);
		}

		private void ScalePointerUp()
		{
			global::DG.Tweening.Tweener tweener = pressTween;
			if (tweener != null && tweener.IsActive())
			{
				tweener.Kill();
			}
			pressTween = transform.DOScale(BaseScale, scaleTime);
		}

		private void KillPressTween()
		{
			global::DG.Tweening.Tweener tweener = pressTween;
			if (tweener != null && tweener.IsActive())
			{
				tweener.Kill();
			}
		}
	}
}
