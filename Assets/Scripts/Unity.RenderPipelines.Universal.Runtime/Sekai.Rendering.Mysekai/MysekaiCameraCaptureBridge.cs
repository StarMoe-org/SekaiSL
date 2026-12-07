using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Rendering.Mysekai
{
	public static class MysekaiCameraCaptureBridge
	{
		public static global::UnityEngine.RenderTexture TargetRenderTexture => ScreenshotTextureHandle?.rt;

		public static global::UnityEngine.Rendering.RTHandle ScreenshotTextureHandle { get; private set; }

		public static MysekaCameraCaptureFilterType FilterType { get; private set; } = MysekaCameraCaptureFilterType.None;

		public static readonly DepthOfFieldOverrideData DepthOfField = new DepthOfFieldOverrideData();

		private static readonly global::System.Collections.Generic.HashSet<global::UnityEngine.Camera> CameraSet = new global::System.Collections.Generic.HashSet<global::UnityEngine.Camera>();

		public static MysekaCameraCaptureFilterData FilterData { get; private set; }

		public static float DofIntensity
		{
			get
			{
				return DepthOfField.Indensity;
			}
			set
			{
				DepthOfField.Indensity = value;
			}
		}

		public static bool IsCameraActive(global::UnityEngine.Camera camera)
		{
			return CameraSet.Contains(camera);
		}

		public static void SetFilter(MysekaCameraCaptureFilterType filterType)
		{
			FilterType = filterType;
			FilterData = MysekaCameraCaptureFilterDataLoader.LoadFromResource(filterType);
		}

		public static void ResetFilter()
		{
			SetFilter(MysekaCameraCaptureFilterType.None);
		}

		public static void SetDofActive(bool active)
		{
			DepthOfField.IsActive = active;
		}

		public static void StartCapture(global::UnityEngine.Camera camera, global::UnityEngine.RenderTexture renderTexture)
		{
			AddCamera(camera);
			bool flag = renderTexture == null;
			if (ScreenshotTextureHandle != null)
			{
				ScreenshotTextureHandle.SetRenderTexture(renderTexture);
			}
			else
			{
				ScreenshotTextureHandle = global::UnityEngine.Rendering.RTHandles.Alloc(renderTexture);
			}
		}

		public static void EndCapture(global::UnityEngine.Camera camera)
		{
			if (!(camera == null))
			{
				CameraSet.Remove(camera);
			}
		}

		public static void EndCaptureAll()
		{
			CameraSet.Clear();
		}

		private static void AddCamera(global::UnityEngine.Camera camera)
		{
			if (!(camera == null))
			{
				CameraSet.Add(camera);
			}
		}

		private static void LogWarning(string message)
		{
		}
	}
}
