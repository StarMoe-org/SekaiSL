using UnityEngine;

namespace Sekai
{
	public class WorldMapAreaContainer : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private int areaId;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject enableObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject disableObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.BoxCollider2D collider;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform hudIconRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform hudNameRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform hudBalloonRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform currentIconRoot;

		[global::UnityEngine.SerializeField]
		private EventSystemGestureHandler gestureHandler;

		public int AreaId => areaId;

		public bool IsLock
		{
			get
			{
				return !enableObject.activeSelf;
			}
			set
			{
				enableObject.SetActive(!value);
				disableObject.SetActive(value);
			}
		}

		public global::UnityEngine.Transform HUDNameRoot => hudNameRoot;

		public global::UnityEngine.Transform HUDIconRoot => hudIconRoot;

		public global::UnityEngine.Transform HUDBalloonRoot => hudBalloonRoot;

		public global::UnityEngine.Transform CurrentIconRoot => currentIconRoot;

		public global::UnityEngine.Vector2 ColliderSize => collider.size;

		public EventSystemGestureHandler GestureHandler => gestureHandler;

		public void Highlight()
		{
			global::UnityEngine.SpriteRenderer component = enableObject.GetComponent<global::UnityEngine.SpriteRenderer>();
			if (component != null)
			{
				component.sortingLayerName = "WorldmapHighlight";
			}
			collider.enabled = true;
		}

		public void Lowlight()
		{
			global::UnityEngine.SpriteRenderer component = enableObject.GetComponent<global::UnityEngine.SpriteRenderer>();
			if (component != null)
			{
				component.sortingLayerName = "AreaOverlay";
			}
			collider.enabled = false;
		}

		public void DisableCollider()
		{
			collider.enabled = false;
		}

		public void EnableCollider()
		{
			collider.enabled = true;
		}
	}
}
