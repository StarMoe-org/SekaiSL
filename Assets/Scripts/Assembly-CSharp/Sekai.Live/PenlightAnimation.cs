using Beebyte.Obfuscator;
using UnityEngine;

namespace Sekai.Live
{
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class PenlightAnimation : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve rotateX;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve rotateZ;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve positionY;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve active;

		[global::UnityEngine.SerializeField]
		private float speed = 1f;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float offsetTime = 0.05f;

		public float Speed => speed;

		public float OffsetTime => offsetTime;

		public global::UnityEngine.Texture2D CreateTexture()
		{
			global::UnityEngine.Texture2D texture2D = new global::UnityEngine.Texture2D(128, 1);
			if (texture2D.width >= 1)
			{
				int num = 0;
				while (true)
				{
					float r = rotateX.Evaluate((float)num * (1f / 128f));
					float g = rotateZ.Evaluate((float)num * (1f / 128f));
					float b = positionY.Evaluate((float)num * (1f / 128f));
					float a = active.Evaluate((float)num * (1f / 128f));
					texture2D.SetPixel(num, 0, new global::UnityEngine.Color
					{
						r = r,
						g = g,
						b = b,
						a = a
					});
					if (num + 1 >= texture2D.width)
					{
						break;
					}
					num++;
				}
				texture2D.Apply();
				return texture2D;
			}
			texture2D.Apply();
			return texture2D;
		}
	}
}
