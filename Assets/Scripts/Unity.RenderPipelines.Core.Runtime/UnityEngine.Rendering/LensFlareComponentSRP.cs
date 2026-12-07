using System;
using ReSekai.Decompiler;

namespace UnityEngine.Rendering
{
	[global::UnityEngine.AddComponentMenu("Rendering/Lens Flare (SRP)")]
	[global::UnityEngine.ExecuteAlways]
	public sealed class LensFlareComponentSRP : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private LensFlareDataSRP m_LensFlareData;

		[global::UnityEngine.MinAttribute(0f)]
		public float intensity = 1f;

		[global::UnityEngine.MinAttribute(1E-05f)]
		public float maxAttenuationDistance = 100f;

		[global::UnityEngine.MinAttribute(1E-05f)]
		public float maxAttenuationScale = 100f;

		public global::UnityEngine.AnimationCurve distanceAttenuationCurve;

		public global::UnityEngine.AnimationCurve scaleByDistanceCurve;

		public bool attenuationByLightShape;

		public global::UnityEngine.AnimationCurve radialScreenAttenuationCurve;

		public bool useOcclusion;

		[global::UnityEngine.MinAttribute(0f)]
		public float occlusionRadius;

		public bool useBackgroundCloudOcclusion;

		[global::UnityEngine.RangeAttribute(1f, 64f)]
		public uint sampleCount;

		public float occlusionOffset;

		[global::UnityEngine.MinAttribute(0f)]
		public float scale;

		public bool allowOffScreen;

		public bool volumetricCloudOcclusion;

		private static float sCelestialAngularRadius = 0.057595868f;

		public TextureCurve occlusionRemapCurve;

		public LensFlareDataSRP lensFlareData
		{
			get
			{
				return m_LensFlareData;
			}
			set
			{
				m_LensFlareData = value;
				OnValidate();
			}
		}

		public float celestialProjectedOcclusionRadius(global::UnityEngine.Camera mainCam)
		{
			float num = sCelestialAngularRadius;
			if (mainCam is null)
			{
				throw new global::System.NullReferenceException();
			}
			double num2 = global::ReSekai.Decompiler.NativeImports.tan(num);
			float farClipPlane = mainCam.farClipPlane;
			return occlusionRadius * (farClipPlane * (float)num2);
		}

		private void OnEnable()
		{
			bool flag = m_LensFlareData;
			LensFlareCommonSRP instance = LensFlareCommonSRP.Instance;
			if (flag)
			{
				instance.AddData(this);
			}
			else
			{
				instance.RemoveData(this);
			}
		}

		private void OnDisable()
		{
			LensFlareCommonSRP.Instance.RemoveData(this);
		}

		private void OnValidate()
		{
			if (isActiveAndEnabled)
			{
				if (!(m_LensFlareData != null))
				{
					LensFlareCommonSRP.Instance.RemoveData(this);
				}
				else
				{
					LensFlareCommonSRP.Instance.AddData(this);
				}
			}
			else
			{
				LensFlareCommonSRP.Instance.RemoveData(this);
			}
		}

		public LensFlareComponentSRP()
		{
			global::UnityEngine.Keyframe[] array = new global::UnityEngine.Keyframe[2];
			global::UnityEngine.Keyframe keyframe = default;
			array[0] = new global::UnityEngine.Keyframe(0f, 1f);
			global::UnityEngine.Keyframe keyframe2 = default;
			keyframe2 = new global::UnityEngine.Keyframe(1f, 0f);
			int num = array.Length;
			array[1] = keyframe2;
			distanceAttenuationCurve = new global::UnityEngine.AnimationCurve(array);
			global::UnityEngine.Keyframe[] array2 = new global::UnityEngine.Keyframe[2];
			global::UnityEngine.Keyframe keyframe3 = default;
			array2[0] = new global::UnityEngine.Keyframe(0f, 1f);
			global::UnityEngine.Keyframe keyframe4 = default;
			keyframe4 = new global::UnityEngine.Keyframe(1f, 0f);
			int num2 = array2.Length;
			array2[1] = keyframe4;
			scaleByDistanceCurve = new global::UnityEngine.AnimationCurve(array2);
			attenuationByLightShape = true;
			global::UnityEngine.Keyframe[] array3 = new global::UnityEngine.Keyframe[2];
			global::UnityEngine.Keyframe keyframe5 = default;
			array3[0] = new global::UnityEngine.Keyframe(0f, 1f);
			global::UnityEngine.Keyframe keyframe6 = default;
			keyframe6 = new global::UnityEngine.Keyframe(1f, 1f);
			int num3 = array3.Length;
			array3[1] = keyframe6;
			radialScreenAttenuationCurve = new global::UnityEngine.AnimationCurve(array3);
			occlusionRadius = 0.1f;
			occlusionOffset = 0.05f;
			scale = 1f;
			sampleCount = 32u;
			occlusionRemapCurve = new TextureCurve(global::UnityEngine.AnimationCurve.Linear(0f, 0f, 1f, 1f), 1f, loop: false, new global::UnityEngine.Vector2
			{
				y = 1f
			});
		}
	}
}
