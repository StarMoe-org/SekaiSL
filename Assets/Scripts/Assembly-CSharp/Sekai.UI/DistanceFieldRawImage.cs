using UnityEngine;

namespace Sekai.UI
{
	[global::UnityEngine.ExecuteInEditMode]
	public class DistanceFieldRawImage : CustomRawImage
	{
		private readonly int SHADER_KEY_OUTLINE_COLOR = global::UnityEngine.Shader.PropertyToID("_OutlineColor");

		private readonly int SHADER_KEY_OUTLINE_FILL_RATIO = global::UnityEngine.Shader.PropertyToID("_OuterFillRatio");

		private readonly int SHADER_KEY_OUTLINE_SOFTNESS = global::UnityEngine.Shader.PropertyToID("_OutlineSoftness");

		private readonly int SHADER_KEY_FACE_DILATE = global::UnityEngine.Shader.PropertyToID("_FaceDilate");

		private readonly int SHADER_KEY_SHARPNESS = global::UnityEngine.Shader.PropertyToID("_Sharpness");

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color outlineColor = new global::UnityEngine.Color
		{
			a = 1f
		};

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float outlineFillRatio;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float outlineSoftness = 0.02f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(-1f, 1f)]
		private float faceDilate;

		[global::UnityEngine.RangeAttribute(-1f, 1f)]
		[global::UnityEngine.SerializeField]
		private float sharpness;

		public global::UnityEngine.Color OutlineColor
		{
			get
			{
				return outlineColor;
			}
			set
			{
				outlineColor = value;
			}
		}

		public float OutlineFillRatio
		{
			get
			{
				return outlineFillRatio;
			}
			set
			{
				outlineFillRatio = value;
			}
		}

		public float OutlineSoftness
		{
			get
			{
				return outlineSoftness;
			}
			set
			{
				outlineSoftness = value;
			}
		}

		public float FaceDilate
		{
			get
			{
				return faceDilate;
			}
			set
			{
				faceDilate = value;
			}
		}

		public float Sharpness
		{
			get
			{
				return sharpness;
			}
			set
			{
				sharpness = value;
			}
		}

		protected override void Awake()
		{
			base.Awake();
			if (m_Material != null)
			{
				global::UnityEngine.Object.Destroy(m_Material);
			}
			m_Material = new global::UnityEngine.Material(global::UnityEngine.Shader.Find("Sekai/UI/DistanceField"));
			SetMaterialDirty();
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			if (m_Material != null)
			{
				global::UnityEngine.Object.Destroy(m_Material);
			}
			m_Material = null;
		}

		private void Update()
		{
			material.SetColor(SHADER_KEY_OUTLINE_COLOR, outlineColor);
			material.SetFloat(SHADER_KEY_OUTLINE_FILL_RATIO, outlineFillRatio);
			material.SetFloat(SHADER_KEY_OUTLINE_SOFTNESS, outlineSoftness);
			material.SetFloat(SHADER_KEY_FACE_DILATE, faceDilate);
			material.SetFloat(SHADER_KEY_SHARPNESS, sharpness);
		}
	}
}
