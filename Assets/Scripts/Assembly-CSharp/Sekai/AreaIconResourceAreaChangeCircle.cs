using System;
using CP;
using UnityEngine;

namespace Sekai
{
	public class AreaIconResourceAreaChangeCircle : AreaIconResource
	{
		private AreaCamera areaCamera;

		private global::UnityEngine.Camera uiCamera;

		private global::UnityEngine.Transform hudTransform;

		private AreaChangeIconHUD hudComponent;

		private AreaIconAreaChange iconAreaChange;

		private bool isEnabled = true;

		public bool Enabled
		{
			get
			{
				return isEnabled;
			}
			set
			{
				isEnabled = value;
				if (hudComponent != null)
				{
					hudComponent.gameObject.SetActive(isEnabled);
				}
				gameObject.SetActive(isEnabled);
			}
		}

		public void Setup(AreaIconAreaChange iconAreaChange, AreaCamera areaCamera, global::UnityEngine.Camera uiCamera, global::UnityEngine.Transform uiTransform, global::System.Action onClickHUD)
		{
			this.iconAreaChange = iconAreaChange;
			this.areaCamera = areaCamera;
			this.uiCamera = uiCamera;
			hudTransform = uiTransform;
			hudComponent = global::CP.GameObjectUtility.Instantiate<AreaChangeIconHUD>(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("Area/Prefabs/AreaIcons/AreaChangeIconHUD"), uiTransform);
			hudComponent.Setup(iconAreaChange.NextAreaId);
			hudComponent.OnClickItem = onClickHUD;
		}

		public void Active()
		{
			if (!(hudComponent == null))
			{
				hudComponent.FadeIn(0f);
			}
		}

		public void Deactive()
		{
			if (!(hudComponent == null))
			{
				hudComponent.FadeOut(0f);
			}
		}

		public void FadeOut(float duration)
		{
			if (!(hudComponent == null))
			{
				hudComponent.FadeOut(duration);
			}
		}

		public void FadeIn(float duration)
		{
			if (!(hudComponent == null))
			{
				hudComponent.FadeIn(duration);
			}
		}

		private void LateUpdate()
		{
			if (hudComponent == null)
			{
				return;
			}
			AreaCamera areaCamera = this.areaCamera;
			AreaIconAreaChange areaIconAreaChange = iconAreaChange;
			global::UnityEngine.Vector3 vector = areaCamera.ViewCamera.WorldToScreenPoint(areaIconAreaChange.transform.position);
			int width = global::UnityEngine.Screen.width;
			AreaChangeIconHUD areaChangeIconHUD = hudComponent;
			AreaChangeIconHUD.Status currentStatus = areaChangeIconHUD.CurrentStatus;
			if (vector.x > 100f && vector.x < (float)width + -100f)
			{
				if (currentStatus == AreaChangeIconHUD.Status.Closed)
				{
					areaChangeIconHUD.Open();
				}
			}
			else if (currentStatus == AreaChangeIconHUD.Status.Open)
			{
				areaChangeIconHUD.Close();
			}
			if ((uint)hudComponent.CurrentStatus <= 2u)
			{
				global::UnityEngine.Vector3 position = transform.position;
				global::UnityEngine.Vector3 position2 = this.areaCamera.ViewCamera.WorldToScreenPoint(position);
				global::UnityEngine.Vector3 position3 = uiCamera.ScreenToWorldPoint(position2);
				hudComponent.transform.position = position3;
			}
		}
	}
}
