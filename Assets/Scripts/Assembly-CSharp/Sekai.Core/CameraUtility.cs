using CP;
using UnityEngine;

namespace Sekai.Core
{
	public class CameraUtility
	{
		private const string FRONT_CAMERA_TAG = "FrontCamera";

		private static readonly string PVPath = "Core/Common/";

		private static readonly string RenderCanvasPath = "Camera/RenderCanvas";

		private static readonly string MainCameraVLPath = "Camera/MainCamera_VL";

		private static readonly string MainCameraMVPath = "Camera/MainCamera_MV";

		private static readonly string SubCameraPath = "Camera/SubCamera";

		public static global::UnityEngine.GameObject CreateRenderCanvas(global::UnityEngine.Transform parent, bool worldPoitionStays = false)
		{
			return LoadObject(PVPath + RenderCanvasPath, parent, worldPoitionStays);
		}

		public static global::UnityEngine.GameObject CreateMVMainCamera(global::UnityEngine.Transform parent, bool worldPoitionStays = false)
		{
			return CreateMainCamera(PVPath + MainCameraMVPath, parent, worldPoitionStays);
		}

		public static global::UnityEngine.GameObject CreateVLMainCamera(global::UnityEngine.Transform parent, bool worldPoitionStays = false)
		{
			return CreateMainCamera(PVPath + MainCameraVLPath, parent, worldPoitionStays);
		}

		private static global::UnityEngine.GameObject CreateMainCamera(string path, global::UnityEngine.Transform parent, bool worldPoitionStays = false)
		{
			global::UnityEngine.GameObject gameObject = LoadObject(path, parent, worldPoitionStays);
			gameObject.name = "MainCamera";
			return gameObject;
		}

		public static global::UnityEngine.GameObject CreateSubCamera(global::UnityEngine.Transform parent, bool worldPoitionStays = false)
		{
			global::UnityEngine.GameObject gameObject = LoadObject(PVPath + SubCameraPath, parent, worldPoitionStays);
			gameObject.name = "SubCamera";
			return gameObject;
		}

		private static global::UnityEngine.GameObject LoadObject(string path, global::UnityEngine.Transform parent, bool worldPoitionStays = false)
		{
			return global::CP.GameObjectUtility.Instantiate(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>(path), parent, worldPoitionStays);
		}

		public static global::UnityEngine.Camera GetFrontCamera()
		{
			global::UnityEngine.Camera[] allCameras = global::UnityEngine.Camera.allCameras;
			if (allCameras.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (allCameras[(nint)num].tag != "FrontCamera")
				{
					if (num2 + 1 < allCameras.Length)
					{
						num = (uint)(num2 + 1);
						num2++;
						continue;
					}
					return null;
				}
				return allCameras[(nint)num];
			}
			return null;
		}
	}
}
