using System;
using UnityEngine;

namespace Sekai.Rendering
{
	[global::System.SerializableAttribute]
	public class FlarePixelOcclusion
	{
		public global::UnityEngine.RenderTexture renderTexture;

		public global::UnityEngine.Texture2D texture2D;

		public global::UnityEngine.Rect rect = new global::UnityEngine.Rect(0f, 0f, 1f, 1f);

		public global::UnityEngine.Color pixelColor;

		public global::UnityEngine.Camera pixelCamera = new global::UnityEngine.Camera();

		public global::UnityEngine.Transform pixelCameraTransform;

		public bool pixelOcclusionPingPong;
	}
}
