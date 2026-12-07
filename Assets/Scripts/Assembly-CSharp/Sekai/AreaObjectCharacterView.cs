using System;
using CP;
using UnityEngine;

namespace Sekai
{
	public class AreaObjectCharacterView : global::UnityEngine.MonoBehaviour
	{
		public enum StatusIconType
		{
			None,
			New
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject statusIconRoot;

		private ColorFader statusIconFader;

		private global::UnityEngine.GameObject statusIconObject;

		private StatusIconType currentStatusIcon;

		private AreaIconBase areaIconBase;

		private global::UnityEngine.GameObject shopIconObj;

		public AreaIconBase AreaIcon => areaIconBase;

		

		public StatusIconType CurrentStatusIcon => currentStatusIcon;

		public ColorFader StatusIconFader => statusIconFader;

		public void Initialize()
		{
			areaIconBase = null;
			statusIconFader = statusIconRoot.GetComponent<ColorFader>();
			SetupStatusIcon(StatusIconType.None);
		}

		public void SetupStatusIcon(StatusIconType type)
		{
			global::UnityEngine.GameObject gameObject = statusIconObject;
			currentStatusIcon = type;
			if (gameObject == null)
			{
				UnityEngine.Object.Destroy(statusIconObject);
				statusIconObject = null;
			}
			global::UnityEngine.GameObject gameObject2;
			bool active;
			switch (currentStatusIcon)
			{
			default:
				return;
			case StatusIconType.None:
				gameObject2 = statusIconRoot;
				active = false;
				break;
			case StatusIconType.New:
			{
				statusIconObject = global::CP.GameObjectUtility.Instantiate(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("Area/Prefabs/AreaStatusIconNew"), statusIconRoot.transform);
				statusIconObject.transform.localPosition = new global::UnityEngine.Vector3
				{
					x = 32f
				};
				bool flag = statusIconFader.FindFadeTarget();
				gameObject2 = statusIconRoot;
				active = true;
				break;
			}
			}
			gameObject2.SetActive(active);
		}

		public void CreateShopIcon(int shopId, global::System.Action<global::Sekai.IAreaObject> onClickIcon)
		{
			DestroyShopIcon();
			shopIconObj = new global::UnityEngine.GameObject();
			shopIconObj.name = "AreaIcon";
			shopIconObj.transform.parent = transform;
			shopIconObj.transform.localScale = global::UnityEngine.Vector3.one;
			shopIconObj.transform.localPosition = new global::UnityEngine.Vector3
			{
				y = 225f
			};
			
			
			
			
		}

		public void DestroyShopIcon()
		{
			if (shopIconObj != null)
			{
				UnityEngine.Object.Destroy(shopIconObj);
				shopIconObj = null;
			}
		}

		public void FadeColor(global::UnityEngine.Color target, float delay, float duration, global::System.Action onFinish)
		{
			global::System.Action onFinish2;
			if (currentStatusIcon == StatusIconType.None)
			{
				onFinish2 = onFinish;
			}
			else
			{
				statusIconFader.Play(target, delay, duration, onFinish);
				onFinish2 = null;
			}
			if (areaIconBase != null)
			{
				areaIconBase.ColorFader.Play(target, delay, duration, onFinish2);
			}
		}

		public void FadeAlpha(float target, float delay, float duration, global::System.Action onFinish)
		{
			global::System.Action onFinish2;
			if (currentStatusIcon == StatusIconType.None)
			{
				onFinish2 = onFinish;
			}
			else
			{
				statusIconFader.PlayAlpha(target, delay, duration, onFinish);
				onFinish2 = null;
			}
			if (areaIconBase != null)
			{
				areaIconBase.ColorFader.PlayAlpha(target, delay, duration, onFinish2);
			}
		}

		public void TutorialHighlight(int sortingOrder)
		{
			global::CP.GameObjectUtility.ExecuteProcessRecursion(transform, (global::UnityEngine.Renderer x) =>
			{
				int sortingOrder2 = x.sortingOrder;
				x.sortingOrder = sortingOrder + sortingOrder2;
				x.sortingLayerName = "AreaHighlight";
			});
		}

		public void DisableColliders()
		{
			global::CP.GameObjectUtility.ExecuteProcessRecursion(transform, (global::UnityEngine.BoxCollider2D x) =>
			{
				x.enabled = false;
			});
		}
	}
}
