using System.Collections.Generic;
using UnityEngine.XR;

namespace UnityEngine.Rendering.Universal
{
	internal static class PlatformAutoDetect
	{
		private static global::System.Collections.Generic.List<global::UnityEngine.XR.XRDisplaySubsystem> displaySubsystemList = new global::System.Collections.Generic.List<global::UnityEngine.XR.XRDisplaySubsystem>();

		internal static bool isXRMobile { get; private set; } = false;

		internal static void Initialize()
		{
			isXRMobile = IsRunningXRMobile();
		}

		private static bool IsRunningXRMobile()
		{
			global::UnityEngine.RuntimePlatform platform = global::UnityEngine.Application.platform;
			if ((uint)platform > 20u)
			{
				return false;
			}
			if ((((((uint)(1 << (int)platform) >> 11) & 1) << 11) | ((((uint)(1 << (int)platform) >> 18) & 7) << 18)) == 0)
			{
				return false;
			}
			global::UnityEngine.SubsystemManager.GetInstances(displaySubsystemList);
			if (displaySubsystemList.Count >= 1)
			{
				if (displaySubsystemList[0] == null)
				{
					return false;
				}
				return true;
			}
			return false;
		}
	}
}
