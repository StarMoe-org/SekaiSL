using CP;
using UnityEngine;

namespace Sekai
{
	public class AreaIconAreaChange : AreaIconBase, IAreaObjectAreaChange
	{
		public enum PlaceIconType
		{
			TopLeft,
			TopRight,
			BottomLeft,
			BottomRight,
			Circle
		}

		[global::UnityEngine.SerializeField]
		protected PlaceIconType iconType;

		[global::UnityEngine.SerializeField]
		protected int nextAreaId;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.Vector3 nextAreaCameraPosition;

		[global::UnityEngine.SerializeField]
		private bool debugInstance;

		private AreaIconResourceAreaChangeCircle iconCircle;

		private bool isEnabled;

		public int NextAreaId => nextAreaId;

		public global::UnityEngine.Vector3 WorldPosition => transform.position;

		public override global::UnityEngine.Vector2 Size => bodySpriteRenderer.PixcelSize;

		public global::UnityEngine.Vector3 NextAreaCameraPosition => nextAreaCameraPosition;

		public override AreaObjectRoleType RoleType => AreaObjectRoleType.AreaChange;

		public bool Enabled
		{
			get
			{
				return isEnabled;
			}
			set
			{
				isEnabled = value;
				if (iconCircle != null)
				{
					iconCircle.Enabled = isEnabled;
				}
				gameObject.SetActive(isEnabled);
			}
		}

		protected override void Awake()
		{
		}

		protected void AwakeProcess()
		{
			base.Awake();
		}

		public void Setup(AreaCamera areaCamera, global::UnityEngine.Camera uiCamera, global::UnityEngine.Transform uiTransform)
		{
			base.Awake();
			global::UnityEngine.GameObject gameObject = InstantiateIconResource(GetPrefabPath());
			global::UnityEngine.Vector2 size = Size;
			AddTapEvent(offset: global::UnityEngine.Vector2.zero, size: new global::UnityEngine.Vector2
			{
				x = size.x * 1.75f,
				y = size.y * 1.75f
			});
			if (iconType != PlaceIconType.Circle)
			{
				return;
			}
			AreaIconResource areaIconResource = iconResource;
			if (areaIconResource is not null)
			{
				iconCircle = areaIconResource as AreaIconResourceAreaChangeCircle;
				if (areaIconResource is AreaIconResourceAreaChangeCircle)
				{
					AreaIconResourceAreaChangeCircle areaIconResourceAreaChangeCircle = areaIconResource as AreaIconResourceAreaChangeCircle;
				}
			}
			else
			{
				iconCircle = null;
			}
			iconCircle.Setup(this, areaCamera, uiCamera, uiTransform, OnClickHUD);
		}

		private void OnClickHUD()
		{
			OnClickObject();
		}

		protected override void OnClickObject()
		{
			OnClickAnimation();
			global::CP.SystemUtility.SafeCallback(onClick, this);
		}

		private string GetPrefabPath()
		{
			return $"Area/Prefabs/AreaIcons/AreaChangeIcon_{iconType.ToString()}";
		}

		public override void Active()
		{
			if (iconCircle != null)
			{
				iconCircle.Active();
			}
		}

		public override void Deactive()
		{
			if (iconCircle != null)
			{
				iconCircle.Deactive();
			}
		}

		public override void FadeOut(float duration)
		{
			base.FadeOut(duration);
			if (iconCircle != null)
			{
				iconCircle.FadeOut(duration);
			}
		}

		public override void FadeIn(float duration)
		{
			base.FadeIn(duration);
			if (iconCircle != null)
			{
				iconCircle.FadeIn(duration);
			}
		}
	}
}
