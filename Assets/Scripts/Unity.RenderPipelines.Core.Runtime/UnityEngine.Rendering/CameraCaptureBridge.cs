using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering
{
	public static class CameraCaptureBridge
	{
		private static global::System.Collections.Generic.Dictionary<global::UnityEngine.Camera, global::System.Collections.Generic.HashSet<global::System.Action<global::UnityEngine.Rendering.RenderTargetIdentifier, global::UnityEngine.Rendering.CommandBuffer>>> actionDict = new global::System.Collections.Generic.Dictionary<global::UnityEngine.Camera, global::System.Collections.Generic.HashSet<global::System.Action<global::UnityEngine.Rendering.RenderTargetIdentifier, global::UnityEngine.Rendering.CommandBuffer>>>();

		private static bool _enabled;

		public static bool enabled
		{
			get
			{
				return _enabled;
			}
			set
			{
				_enabled = value;
			}
		}

		public static global::System.Collections.Generic.IEnumerator<global::System.Action<global::UnityEngine.Rendering.RenderTargetIdentifier, global::UnityEngine.Rendering.CommandBuffer>> GetCaptureActions(global::UnityEngine.Camera camera)
		{
			if (actionDict.TryGetValue(camera, out var value))
			{
				if (value.Count == 0)
				{
					return null;
				}
				return value.GetEnumerator();
			}
			return null;
		}

		public static void AddCaptureAction(global::UnityEngine.Camera camera, global::System.Action<global::UnityEngine.Rendering.RenderTargetIdentifier, global::UnityEngine.Rendering.CommandBuffer> action)
		{
			bool flag = actionDict.TryGetValue(camera, out var value);
			global::System.Collections.Generic.HashSet<global::System.Action<global::UnityEngine.Rendering.RenderTargetIdentifier, global::UnityEngine.Rendering.CommandBuffer>> hashSet;
			if (value != null)
			{
				hashSet = value;
			}
			else
			{
				hashSet = new global::System.Collections.Generic.HashSet<global::System.Action<global::UnityEngine.Rendering.RenderTargetIdentifier, global::UnityEngine.Rendering.CommandBuffer>>();
				actionDict.Add(camera, hashSet);
			}
			bool flag2 = hashSet.Add(action);
		}

		public static void RemoveCaptureAction(global::UnityEngine.Camera camera, global::System.Action<global::UnityEngine.Rendering.RenderTargetIdentifier, global::UnityEngine.Rendering.CommandBuffer> action)
		{
			if (!(camera == null) && actionDict.TryGetValue(camera, out var value))
			{
				bool flag = value.Remove(action);
			}
		}
	}
}
