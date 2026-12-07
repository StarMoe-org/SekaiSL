using System.Collections.Generic;
using Sekai.Extensions;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Sekai
{
	public class ScreenCameraStack
	{
		internal class StackCameraLayer
		{
			public global::UnityEngine.Camera Camera;

			public global::UnityEngine.Rendering.Universal.UniversalAdditionalCameraData CameraData;

			public int Priority;

			public StackCameraLayer(global::UnityEngine.Camera camera, global::UnityEngine.Rendering.Universal.UniversalAdditionalCameraData cameraData, int priority)
			{
				Camera = camera;
				CameraData = cameraData;
				Priority = priority;
			}
		}

		private global::UnityEngine.Camera baseCamera;

		private global::UnityEngine.Rendering.Universal.UniversalAdditionalCameraData baseCameraData;

		private global::System.Collections.Generic.List<global::Sekai.ScreenCameraStack.StackCameraLayer> cameraStackList;

		public global::UnityEngine.Camera BaseCamera => baseCamera;

		public ScreenCameraStack()
		{
			cameraStackList = new global::System.Collections.Generic.List<global::Sekai.ScreenCameraStack.StackCameraLayer>();
		}

		public global::UnityEngine.Camera CreateEmptyBaseCamera(global::UnityEngine.Transform parent)
		{
			global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject("BaseCamera");
			gameObject.transform.parent = parent;
			global::UnityEngine.Camera camera = gameObject.AddComponent<global::UnityEngine.Camera>();
			global::UnityEngine.Rendering.Universal.UniversalAdditionalCameraData universalAdditionalCameraData = camera.GetUniversalAdditionalCameraData();
			camera.backgroundColor = new global::UnityEngine.Color
			{
				a = 1f
			};
			camera.clearFlags = global::UnityEngine.CameraClearFlags.Color;
			camera.cullingMask = 0;
			camera.useOcclusionCulling = false;
			universalAdditionalCameraData.renderShadows = false;
			universalAdditionalCameraData.renderType = global::UnityEngine.Rendering.Universal.CameraRenderType.Base;
			universalAdditionalCameraData.SetRenderer(2);
			return camera;
		}

		public void AddToStack(global::UnityEngine.Camera camera, int priority)
		{
			global::UnityEngine.Rendering.Universal.UniversalAdditionalCameraData universalAdditionalCameraData = camera.GetUniversalAdditionalCameraData();
			if (universalAdditionalCameraData.renderType != global::UnityEngine.Rendering.Universal.CameraRenderType.Overlay)
			{
				universalAdditionalCameraData.renderType = global::UnityEngine.Rendering.Universal.CameraRenderType.Overlay;
			}
			if (baseCamera == camera)
			{
				baseCamera = null;
				baseCameraData = null;
			}
			StackCameraLayer item = new StackCameraLayer(camera, universalAdditionalCameraData, priority);
			cameraStackList.Add(item);
			cameraStackList.Sort((StackCameraLayer x, StackCameraLayer y) => x.Priority - y.Priority);
			StackToBaseCamera();
		}

		public void SetBaseCamera(global::UnityEngine.Camera camera)
		{
			baseCamera = camera;
			baseCameraData = baseCamera.GetUniversalAdditionalCameraData();
			global::UnityEngine.Rendering.Universal.UniversalAdditionalCameraData universalAdditionalCameraData = baseCameraData;
			if (universalAdditionalCameraData.renderType != global::UnityEngine.Rendering.Universal.CameraRenderType.Base)
			{
				universalAdditionalCameraData.renderType = global::UnityEngine.Rendering.Universal.CameraRenderType.Base;
			}
			StackToBaseCamera();
		}

		private void StackToBaseCamera()
		{
			if (baseCameraData == null || cameraStackList.IsNullOrEmpty())
			{
				return;
			}
			global::System.Collections.Generic.List<global::UnityEngine.Camera> cameraStack = baseCameraData.cameraStack;
			int count = cameraStack.Count;
			cameraStack.Clear();
			foreach (StackCameraLayer cameraStack2 in cameraStackList)
			{
				baseCameraData.cameraStack.Add(cameraStack2.Camera);
			}
		}
	}
}
