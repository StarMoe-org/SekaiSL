using Sekai.Core;
using UnityEngine;

namespace Sekai
{
	[global::UnityEngine.ExecuteInEditMode]
	public class SpriteAnchor : global::UnityEngine.MonoBehaviour
	{
		public enum VerticalAnchor
		{
			Top,
			Middle,
			Bottom
		}

		public enum HoraizontalAnchor
		{
			Left,
			Center,
			Right
		}

		public const float SAFEAREA_WIDTH = 60f;

		[global::UnityEngine.SerializeField]
		private VerticalAnchor verticalAnchor;

		[global::UnityEngine.SerializeField]
		private HoraizontalAnchor horaizontalAnchor;

		private global::UnityEngine.Camera cachedCamera;

		private void Start()
		{
			cachedCamera = global::Sekai.Core.CameraUtility.GetFrontCamera();
		}

		private void Update()
		{
			float orthographicSize = cachedCamera.orthographicSize;
			float spriteAnchorSizeOffset = ClientConfig.Live.SpriteAnchorSizeOffset;
			global::UnityEngine.Rect safeArea = global::UnityEngine.Screen.safeArea;
			int width = global::UnityEngine.Screen.width;
			float num;
			if (!(safeArea.width < (float)width))
			{
				int height = global::UnityEngine.Screen.height;
				num = ((safeArea.height < (float)height) ? (safeArea.width + -120f) : safeArea.width);
			}
			else
			{
				num = safeArea.width + -120f;
			}
			global::UnityEngine.Vector3 localPosition = transform.localPosition;
			float y = verticalAnchor switch
			{
				VerticalAnchor.Top => orthographicSize + spriteAnchorSizeOffset, 
				VerticalAnchor.Bottom => -(orthographicSize + spriteAnchorSizeOffset), 
				_ => 0f, 
			};
			float x = horaizontalAnchor switch
			{
				HoraizontalAnchor.Left => num / safeArea.height * -(orthographicSize + spriteAnchorSizeOffset), 
				HoraizontalAnchor.Right => (orthographicSize + spriteAnchorSizeOffset) * (num / safeArea.height), 
				_ => 0f, 
			};
			transform.localPosition = new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = localPosition.z
			};
		}
	}
}
