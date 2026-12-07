using System;
using CP;
using DG.Tweening;
using UnityEngine;

namespace Sekai
{
	public class AreaIconBase : global::UnityEngine.MonoBehaviour, IAreaObject
	{
		protected global::UnityEngine.GameObject colliderObject;

		protected global::UnityEngine.GameObject tapAnimObject;

		protected ICustomSpriteRenderer bodySpriteRenderer;

		protected ColorFader colorFader;

		protected global::System.Action<global::Sekai.IAreaObject> onClick;

		private AreaDataController areaDataController;

		protected global::UnityEngine.BoxCollider2D tapCollider;

		protected EventSystemGestureHandler eventGestureHandler;

		protected AreaIconResource iconResource;

		public EventSystemGestureHandler EventGestureHandler => eventGestureHandler;

		public virtual AreaObjectRoleType RoleType => AreaObjectRoleType.None;

		public virtual global::System.Action<global::Sekai.IAreaObject> OnClick
		{
			get
			{
				return onClick;
			}
			set
			{
				onClick = value;
			}
		}

		public virtual global::UnityEngine.Vector2 Size => bodySpriteRenderer.PixcelSize;

		public ColorFader ColorFader => colorFader;

		protected virtual void Awake()
		{
			areaDataController = GetComponentInParent<AreaDataController>();
		}

		protected virtual void OnClickAnimation()
		{
			TouchAnimation(1.2f);
		}

		protected void TouchAnimation(float scaleSize)
		{
			global::UnityEngine.GameObject gameObject = ((!(tapAnimObject != null)) ? base.gameObject : tapAnimObject);
			gameObject.transform.localScale = new global::UnityEngine.Vector3
			{
				x = scaleSize,
				y = scaleSize,
				z = 1f
			};
			gameObject.transform.DOScale(1f, 0.25f);
		}

		public virtual void Active()
		{
			gameObject.SetActive(value: true);
		}

		public virtual void Deactive()
		{
			gameObject.SetActive(value: false);
		}

		public void SetTapEvent(bool enable)
		{
			if (tapCollider != null)
			{
				tapCollider.enabled = enable;
			}
		}

		public virtual void FadeOut(float duration)
		{
			if (colorFader != null)
			{
				colorFader.Play(ColorUtility.WHITE_ALPHA_0, 0f, duration);
			}
			else
			{
				gameObject.SetActive(value: false);
			}
		}

		public virtual void FadeIn(float duration)
		{
			if (colorFader != null)
			{
				colorFader.Play(ColorUtility.WHITE_ALPHA_1, 0f, duration);
			}
			else
			{
				gameObject.SetActive(value: true);
			}
		}

		protected virtual void OnClickObject()
		{
			global::CP.SystemUtility.SafeCallback(onClick, this);
		}

		public void AddTapEvent()
		{
			AttachCollider2D();
			if (eventGestureHandler == null)
			{
				eventGestureHandler = colliderObject.AddComponent<EventSystemGestureHandler>();
				eventGestureHandler.OnClickEvent.AddListener(OnClickObject);
			}
		}

		public void AddTapEvent(global::UnityEngine.Vector2 size, global::UnityEngine.Vector2 offset)
		{
			AttachCollider2D(size, offset);
			if (eventGestureHandler == null)
			{
				eventGestureHandler = colliderObject.AddComponent<EventSystemGestureHandler>();
				eventGestureHandler.OnClickEvent.AddListener(OnClickObject);
			}
		}

		protected void AttachCollider2D()
		{
			AttachCollider2D(Size, global::UnityEngine.Vector2.zero);
		}

		protected void AttachCollider2D(global::UnityEngine.Vector2 size, global::UnityEngine.Vector2 offset)
		{
			tapCollider = colliderObject.GetComponent<global::UnityEngine.BoxCollider2D>();
			if (tapCollider == null)
			{
				tapCollider = colliderObject.gameObject.AddComponent<global::UnityEngine.BoxCollider2D>();
			}
			tapCollider.isTrigger = true;
			tapCollider.offset = offset;
			tapCollider.size = size;
		}

		protected virtual global::UnityEngine.GameObject InstantiateIconResource(string prefabPath)
		{
			UnityEngine.Object obj = global::UnityEngine.Resources.Load(prefabPath);
			if (obj is not null && !(obj is global::UnityEngine.GameObject))
			{
				throw new global::System.InvalidCastException();
			}
			global::UnityEngine.GameObject gameObject = obj as global::UnityEngine.GameObject;
			global::UnityEngine.GameObject result;
			if (gameObject == null)
			{
				global::CP.LogUtility.LogError("prefab is null:" + prefabPath);
				result = null;
			}
			else
			{
				result = (colliderObject = global::CP.GameObjectUtility.Instantiate(gameObject, transform, gameObject.name));
				iconResource = colliderObject.GetComponent<AreaIconResource>();
				if (iconResource == null)
				{
					global::CP.LogUtility.LogError("AreaIconResource is null:" + gameObject.name);
				}
				else
				{
					bodySpriteRenderer = (AreaSpriteRenderer)iconResource.IBodySprite;
					colorFader = colliderObject.GetComponent<ColorFader>();
				}
			}
			return result;
		}
	}
}
