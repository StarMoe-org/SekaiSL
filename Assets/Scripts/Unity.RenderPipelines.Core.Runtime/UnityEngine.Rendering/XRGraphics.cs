using System;
using UnityEngine.XR;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	public class XRGraphics
	{
		public enum StereoRenderingMode
		{
			MultiPass,
			SinglePass,
			SinglePassInstanced,
			SinglePassMultiView
		}

		public static float eyeTextureResolutionScale
		{
			get
			{
				if (global::UnityEngine.XR.XRSettings.enabled)
				{
					return global::UnityEngine.XR.XRSettings.eyeTextureResolutionScale;
				}
				return 1f;
			}
			set
			{
				global::UnityEngine.XR.XRSettings.eyeTextureResolutionScale = value;
			}
		}

		public static float renderViewportScale
		{
			get
			{
				if (global::UnityEngine.XR.XRSettings.enabled)
				{
					return global::UnityEngine.XR.XRSettings.renderViewportScale;
				}
				return 1f;
			}
		}

		public static bool enabled => global::UnityEngine.XR.XRSettings.enabled;

		public static bool isDeviceActive
		{
			get
			{
				if (global::UnityEngine.XR.XRSettings.enabled)
				{
					return global::UnityEngine.XR.XRSettings.isDeviceActive;
				}
				return false;
			}
		}

		public static string loadedDeviceName
		{
			get
			{
				if (global::UnityEngine.XR.XRSettings.enabled)
				{
					return global::UnityEngine.XR.XRSettings.loadedDeviceName;
				}
				return "No XR device loaded";
			}
		}

		public static string[] supportedDevices
		{
			get
			{
				if (global::UnityEngine.XR.XRSettings.enabled)
				{
					return global::UnityEngine.XR.XRSettings.supportedDevices;
				}
				return new string[1];
			}
		}

		public static StereoRenderingMode stereoRenderingMode
		{
			get
			{
				if (global::UnityEngine.XR.XRSettings.enabled)
				{
					return (StereoRenderingMode)global::UnityEngine.XR.XRSettings.stereoRenderingMode;
				}
				return StereoRenderingMode.SinglePass;
			}
		}

		public static global::UnityEngine.RenderTextureDescriptor eyeTextureDesc
		{
			get
			{
				if (global::UnityEngine.XR.XRSettings.enabled)
				{
					return global::UnityEngine.XR.XRSettings.eyeTextureDesc;
				}
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = default;
				return new global::UnityEngine.RenderTextureDescriptor(0, 0);
			}
		}

		public static int eyeTextureWidth
		{
			get
			{
				if (global::UnityEngine.XR.XRSettings.enabled)
				{
					return global::UnityEngine.XR.XRSettings.eyeTextureWidth;
				}
				return 0;
			}
		}

		public static int eyeTextureHeight
		{
			get
			{
				if (global::UnityEngine.XR.XRSettings.enabled)
				{
					return global::UnityEngine.XR.XRSettings.eyeTextureHeight;
				}
				return 0;
			}
		}
	}
}
