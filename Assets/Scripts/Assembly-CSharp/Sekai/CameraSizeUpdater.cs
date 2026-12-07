using UnityEngine;

namespace Sekai
{
	public class CameraSizeUpdater : global::UnityEngine.MonoBehaviour
	{
		private enum BaseType
		{
			Both,
			Width,
			Height
		}

		[global::UnityEngine.SerializeField]
		private float baseWidth = 1920f;

		[global::UnityEngine.SerializeField]
		private float baseHeight = 1080f;

		[global::UnityEngine.SerializeField]
		private float pixelPerUnit = 108f;

		[global::UnityEngine.SerializeField]
		private BaseType baseType;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Camera camera;

		public float OrthographicSize => camera.orthographicSize;

		public float BaseWidth => baseWidth;

		public float BaseHeight => baseHeight;

		public float BaseOrthographicSize => baseHeight / pixelPerUnit * 0.5f;

		private void Awake()
		{
			UpdateOrthographicSize();
		}

		private void UpdateOrthographicSize()
		{
			int height = global::UnityEngine.Screen.height;
			int width = global::UnityEngine.Screen.width;
			float num = baseHeight;
			float num2 = pixelPerUnit;
			BaseType baseType = this.baseType;
			global::UnityEngine.Camera camera;
			float orthographicSize;
			if (baseType != BaseType.Height)
			{
				float num3 = baseWidth;
				if (num / num3 > (float)height / (float)width && baseType != BaseType.Width)
				{
					camera = this.camera;
					orthographicSize = num / num2 * 0.5f;
				}
				else
				{
					camera = this.camera;
					orthographicSize = (float)height / (float)width / (num / num3) * (num / num2 * 0.5f);
				}
			}
			else
			{
				camera = this.camera;
				orthographicSize = num / num2 * 0.5f;
			}
			camera.orthographicSize = orthographicSize;
		}
	}
}
