using System;
using ReSekai.Decompiler;
using Sekai.Core;
using UnityEngine;

namespace Sekai
{
	[global::UnityEngine.DefaultExecutionOrder(1)]
	[global::UnityEngine.ExecuteInEditMode]
	public class CameraDecoration : global::UnityEngine.MonoBehaviour
	{
		private static readonly float Distance = 0.15f;

		private global::UnityEngine.Camera targetCamera;

		public void Setup(global::UnityEngine.Camera targetCamera)
		{
			this.targetCamera = targetCamera;
			base.transform.parent = targetCamera.transform;
			global::UnityEngine.Transform transform = base.transform;
			float x = global::UnityEngine.Vector3.forward.x;
			float y = global::UnityEngine.Vector3.forward.y;
			float z = global::UnityEngine.Vector3.forward.z;
			float distance = Distance;
			transform.localPosition = new global::UnityEngine.Vector3
			{
				x = x * distance,
				y = y * distance,
				z = z * distance
			};
			base.transform.localEulerAngles = global::UnityEngine.Vector3.zero;
			base.transform.localScale = global::UnityEngine.Vector3.one;
		}

		private void LateUpdate()
		{
			if (targetCamera == null)
			{
				targetCamera = GetComponentInParent<global::UnityEngine.Camera>();
				if (targetCamera == null)
				{
					return;
				}
			}
			float num = global::ReSekai.Decompiler.NativeImports.tanf(global::Sekai.Core.SekaiCameraAspect.CalculateInvertVerticalFov(targetCamera.fieldOfView) * 0.5f * ((float)3.141592653589793 / 180f));
			float distance = Distance;
			global::UnityEngine.Transform transform = base.transform;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			float x = global::UnityEngine.Vector3.one.x;
			transform.localScale = new global::UnityEngine.Vector3
			{
				x = num * distance * x,
				y = num * distance * y,
				z = num * distance * z
			};
		}
	}
}
