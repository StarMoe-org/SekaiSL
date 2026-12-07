using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CP;
using Sekai.Live;
using UnityEngine;

namespace Sekai.Core.Rendering
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.Camera))]
	[global::UnityEngine.ExecuteAlways]
	public class RenderCameraSettings : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		public class Data
		{
			public CameraType CameraType;

			[global::UnityEngine.SerializeField]
			[global::UnityEngine.RangeAttribute(0f, 1f)]
			public float BloomIntensity = 0.12f;

			[global::UnityEngine.RangeAttribute(0f, 3f)]
			[global::UnityEngine.SerializeField]
			public float BloomScatter = 1f;

			[global::UnityEngine.SerializeField]
			public bool EnableBlurBlend = true;

			[global::UnityEngine.SerializeField]
			[global::UnityEngine.RangeAttribute(0f, 2f)]
			public float BlurBlendContrast = 1.4f;

			[global::UnityEngine.SerializeField]
			[global::UnityEngine.RangeAttribute(0f, 1f)]
			public float BlurBlendAlpha;

			[global::UnityEngine.SerializeField]
			public bool EnableMultiResolutionRendering;

			[global::UnityEngine.SerializeField]
			public bool isOverrideResolution;

			[global::UnityEngine.SerializeField]
			public int overrideWidth;

			[global::UnityEngine.SerializeField]
			public int overrideHeight;
		}

		public enum CameraType
		{
			Main = 0,
			Monitor = 1,
			Debug = 99
		}

		private static readonly global::System.Collections.Generic.Dictionary<int, global::Sekai.Core.Rendering.RenderCameraSettings> DataMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.Core.Rendering.RenderCameraSettings>();

		private static readonly Data DefaultData = new Data();

		[global::UnityEngine.SerializeField]
		private Data data = new Data();

		private global::UnityEngine.Camera myCamera;

		public Data SettingData => data;

		private void Awake()
		{
			myCamera = GetComponent<global::UnityEngine.Camera>();
			int instanceID = myCamera.GetInstanceID();
			if (DataMap.ContainsKey(instanceID))
			{
				global::UnityEngine.Debug.LogError("CameraSettingsが重複しています.");
			}
			DataMap[instanceID] = this;
		}

		private void OnDestroy()
		{
			global::UnityEngine.Camera camera = myCamera;
			if (!DataMap.Remove(camera.GetInstanceID()))
			{
				global::UnityEngine.Debug.LogError("CameraSettingsがデータマップから不正に削除されています.");
			}
		}

		public void UpdateBlurAlpha(float alpha)
		{
			data.BlurBlendAlpha = alpha;
		}

		public void UpdateRenderQuality(global::Sekai.VLQuality quality)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.Live.ScreenConfig).TypeHandle);
			int height;
			int num;
			if (quality != global::Sekai.VLQuality.Low)
			{
				if (quality == global::Sekai.VLQuality.High)
				{
					global::Sekai.Live.ScreenConfig.ScreenSize highDPISize = global::Sekai.Live.ScreenConfig.HighDPISize;
					int width = highDPISize.width;
					height = highDPISize.height;
					num = width;
				}
				else
				{
					global::Sekai.Live.ScreenConfig.ScreenSize virtualLiveDefaultDPISize = global::Sekai.Live.ScreenConfig.VirtualLiveDefaultDPISize;
					int width2 = virtualLiveDefaultDPISize.width;
					height = virtualLiveDefaultDPISize.height;
					num = width2;
				}
				global::CP.FramerateUtility.SetFrameRate(60);
				Data data = this.data;
				data.EnableBlurBlend = true;
				data.EnableMultiResolutionRendering = false;
			}
			else
			{
				global::Sekai.Live.ScreenConfig.ScreenSize lowDPISize = global::Sekai.Live.ScreenConfig.LowDPISize;
				global::CP.FramerateUtility.SetFrameRate(30);
				Data data2 = this.data;
				data2.EnableBlurBlend = false;
				data2.EnableMultiResolutionRendering = false;
				int width3 = lowDPISize.width;
				height = lowDPISize.height;
				num = width3;
			}
			if (global::UnityEngine.Screen.width == num && global::UnityEngine.Screen.height == height)
			{
				this.data.isOverrideResolution = false;
				return;
			}
			Data data3 = this.data;
			data3.isOverrideResolution = true;
			data3.overrideWidth = num;
			data3.overrideHeight = height;
		}

		public void UpdateRenderQualityStreaming(global::Sekai.VLQuality quality)
		{
			switch (quality)
			{
			case global::Sekai.VLQuality.High:
			{
				global::Sekai.Live.ScreenConfig.DownResolutionStreaming(global::Sekai.Live.ScreenConfig.ResolutionQuality.High);
				global::CP.FramerateUtility.SetFrameRate(60);
				Data data4 = this.data;
				data4.EnableBlurBlend = true;
				data4.EnableMultiResolutionRendering = false;
				data4.isOverrideResolution = false;
				break;
			}
			default:
			{
				Data data3 = this.data;
				data3.EnableMultiResolutionRendering = false;
				data3.isOverrideResolution = false;
				break;
			}
			case global::Sekai.VLQuality.Default:
			{
				global::Sekai.Live.ScreenConfig.DownResolutionStreaming(global::Sekai.Live.ScreenConfig.ResolutionQuality.Middle);
				global::CP.FramerateUtility.SetFrameRate(30);
				Data data2 = this.data;
				data2.EnableBlurBlend = true;
				data2.EnableMultiResolutionRendering = false;
				data2.isOverrideResolution = false;
				break;
			}
			case global::Sekai.VLQuality.Low:
			{
				global::Sekai.Live.ScreenConfig.DownResolutionStreaming(global::Sekai.Live.ScreenConfig.ResolutionQuality.Low);
				global::CP.FramerateUtility.SetFrameRate(30);
				Data data = this.data;
				data.EnableBlurBlend = false;
				data.EnableMultiResolutionRendering = false;
				data.isOverrideResolution = false;
				break;
			}
			}
		}

		public static Data GetSettingData(global::UnityEngine.Camera camera)
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.Core.Rendering.RenderCameraSettings> dataMap = DataMap;
			Data data = DefaultData;
			if (dataMap.TryGetValue(camera.GetInstanceID(), out var value))
			{
				Data data2 = value.data;
				data = ((data2 != null) ? data2 : data);
			}
			return data;
		}
	}
}
