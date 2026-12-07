using UnityEngine;

namespace RampTextureGenerator
{
	public class RampTexture : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Gradient _gradient;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(-1f, 1f)]
		private float _hueShift;

		[global::UnityEngine.RangeAttribute(-1f, 1f)]
		[global::UnityEngine.SerializeField]
		private float _saturateShift;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(-1f, 1f)]
		private float _valueShift;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0.001f, 4f)]
		private float _gamma;

		[global::UnityEngine.RangeAttribute(5f, 8f)]
		[global::UnityEngine.HeaderAttribute("テクスチャ解像度")]
		[global::UnityEngine.SerializeField]
		private int _widthNpot2;

		private int _height;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private global::UnityEngine.Texture2D _texture;

		public global::UnityEngine.Texture2D Texture => _texture;

		public global::UnityEngine.Gradient Gradient => _gradient;

		public float Gamma => _gamma;

		public float HueShift => _hueShift;

		public float SaturateShift => _saturateShift;

		public float ValueShift => _valueShift;

		public int Width => 1 << _widthNpot2;

		public int Height => _height;

		public void Initialize(global::UnityEngine.Texture2D texture)
		{
			_texture = texture;
		}

		public global::UnityEngine.Color GetSkyBottomColor()
		{
			return _gradient.Evaluate(1f);
		}

		public RampTexture()
		{
			global::UnityEngine.Gradient gradient = new global::UnityEngine.Gradient();
			global::UnityEngine.GradientColorKey[] array = new global::UnityEngine.GradientColorKey[2];
			global::UnityEngine.GradientColorKey gradientColorKey = default;
			gradientColorKey = new global::UnityEngine.GradientColorKey(new global::UnityEngine.Color
			{
				a = 1f
			}, 0f);
			array[0] = gradientColorKey;
			global::UnityEngine.GradientColorKey gradientColorKey2 = default;
			gradientColorKey2 = new global::UnityEngine.GradientColorKey(new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			}, 1f);
			array[1] = gradientColorKey2;
			gradient.colorKeys = array;
			_gradient = gradient;
			_gamma = 1f;
			_widthNpot2 = 5;
			_height = 1;
		}
	}
}
