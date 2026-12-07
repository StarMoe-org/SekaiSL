using System.Collections.Generic;
using UnityEngine;

namespace Sekai.Rendering
{
	[global::UnityEngine.ExecuteInEditMode]
	public class ProFlare : global::UnityEngine.MonoBehaviour
	{
		public ProFlareAtlas _Atlas;

		public ProFlareBatch[] FlareBatches = new ProFlareBatch[0];

		public bool EditingAtlas;

		public bool isVisible = true;

		public global::System.Collections.Generic.List<global::Sekai.Rendering.ProFlareElement> Elements = new global::System.Collections.Generic.List<global::Sekai.Rendering.ProFlareElement>();

		public global::UnityEngine.Transform thisTransform;

		public global::UnityEngine.GameObject thisGameObject;

		public global::UnityEngine.Vector3 LensPosition;

		public bool EditGlobals;

		public float GlobalScale = 100f;

		public bool MultiplyScaleByTransformScale;

		public float GlobalBrightness = 1f;

		public global::UnityEngine.Color GlobalTintColor;

		public bool useMaxDistance;

		public bool useDistanceScale;

		public bool useDistanceFade = true;

		public float GlobalMaxDistance;

		public bool UseAngleLimit;

		public float maxAngle;

		public bool UseAngleScale;

		public bool UseAngleBrightness;

		public bool UseAngleCurve;

		public global::UnityEngine.AnimationCurve AngleCurve;

		public global::UnityEngine.LayerMask mask;

		public bool RaycastPhysics;

		public bool Occluded;

		public float OccludeScale;

		public bool pixelBasedOcclusion;

		public global::UnityEngine.LayerMask pixelLayerMask;

		public float occlusionScaleSpeed;

		public float occlusionBrightnessSpeed;

		public float OffScreenFadeDist;

		public bool useDynamicEdgeBoost;

		public float DynamicEdgeBoost;

		public float DynamicEdgeBrightness;

		public float DynamicEdgeRange;

		public float DynamicEdgeBias;

		public global::UnityEngine.AnimationCurve DynamicEdgeCurve;

		public bool useDynamicCenterBoost;

		public float DynamicCenterBoost;

		public float DynamicCenterBrightness;

		public float DynamicCenterRange;

		public float DynamicCenterBias;

		public bool neverCull;

		public bool sunMode;

		public global::UnityEngine.Transform sunModeTransformA;

		public global::UnityEngine.Transform sunModeTransformB;

		private bool Initialised;

		public bool DisabledPlayMode;

		private void Awake()
		{
			Initialised = false;
			DisabledPlayMode = false;
			thisTransform = transform;
			thisGameObject = gameObject;
		}

		private void Start()
		{
			if (!Initialised)
			{
				Init();
			}
			global::System.Collections.Generic.List<global::Sekai.Rendering.ProFlareElement> elements = Elements;
			for (int num = 0; num < elements.Count; num++)
			{
				elements[num].flareAtlas = _Atlas;
				Elements[num].flare = this;
				elements = Elements;
			}
			if (!sunMode)
			{
				return;
			}
			if (!(sunModeTransformA == null))
			{
				if (sunModeTransformB == null)
				{
					setupSunMode();
				}
			}
			else
			{
				setupSunMode();
			}
		}

		private void Init()
		{
			if (thisTransform == null)
			{
				thisTransform = transform;
			}
			if (!(_Atlas == null))
			{
				global::System.Collections.Generic.List<global::Sekai.Rendering.ProFlareElement> elements = Elements;
				for (int num = 0; num < elements.Count; num++)
				{
					elements[num].flareAtlas = _Atlas;
					elements = Elements;
				}
				if (ProFlareBatch.Instance != null)
				{
					ProFlareBatch.Instance.AddFlare(this);
				}
				Initialised = true;
			}
		}

		public void ReInitialise()
		{
			Initialised = false;
			Init();
		}

		private void OnEnable()
		{
			if ((bool)_Atlas)
			{
				if (ProFlareBatch.Instance != null)
				{
					ProFlareBatch.Instance.dirty = true;
				}
				else
				{
					Initialised = false;
				}
			}
			Init();
		}

		private void OnDisable()
		{
			if (ProFlareBatch.Instance != null)
			{
				ProFlareBatch.Instance.RemoveFlare(this);
				ProFlareBatch.Instance.dirty = true;
			}
		}

		public void setupSunMode()
		{
			sunModeTransformA = new global::UnityEngine.GameObject(name + "_SunTransform_Pos").transform;
			sunModeTransformB = new global::UnityEngine.GameObject(name + "_SunTransform_Rot").transform;
			sunModeTransformB.parent = sunModeTransformA;
			sunModeTransformB.localPosition = global::UnityEngine.Vector3.back;
		}

		private void OnDestroy()
		{
			if (ProFlareBatch.Instance != null)
			{
				ProFlareBatch.Instance.RemoveFlare(this);
				ProFlareBatch.Instance.dirty = true;
			}
			else
			{
				Initialised = false;
			}
			if (!sunMode)
			{
				return;
			}
			bool isPlaying = global::UnityEngine.Application.isPlaying;
			bool flag = sunModeTransformA != null;
			if (isPlaying)
			{
				if (flag)
				{
					global::UnityEngine.Object.Destroy(sunModeTransformA.gameObject);
				}
				if (sunModeTransformB != null)
				{
					global::UnityEngine.Object.Destroy(sunModeTransformB.gameObject);
				}
			}
			else
			{
				if (flag)
				{
					global::UnityEngine.Object.DestroyImmediate(sunModeTransformA.gameObject);
				}
				if (sunModeTransformB != null)
				{
					global::UnityEngine.Object.DestroyImmediate(sunModeTransformB.gameObject);
				}
			}
		}

		private void Update()
		{
			if (!Initialised)
			{
				Init();
			}
		}

		private void OnDrawGizmos()
		{
			global::UnityEngine.Gizmos.color = GlobalTintColor;
			global::UnityEngine.Gizmos.DrawSphere(transform.position, 0.1f);
		}

		public ProFlare()
		{
			GlobalTintColor.r = 1f;
			GlobalTintColor.g = 1f;
			GlobalTintColor.b = 1f;
			GlobalTintColor.a = 1f;
			useMaxDistance = true;
			useDistanceScale = true;
			GlobalMaxDistance = 150f;
			maxAngle = 90f;
			UseAngleBrightness = true;
			global::UnityEngine.Keyframe[] array = new global::UnityEngine.Keyframe[2];
			global::UnityEngine.Keyframe keyframe = default;
			array[0] = new global::UnityEngine.Keyframe(0f, 0f);
			global::UnityEngine.Keyframe keyframe2 = default;
			keyframe2 = new global::UnityEngine.Keyframe(1f, 1f);
			int num = array.Length;
			array[1] = keyframe2;
			AngleCurve = new global::UnityEngine.AnimationCurve(array);
			mask = 1;
			OccludeScale = 1f;
			pixelLayerMask = -257;
			OffScreenFadeDist = 0.2f;
			occlusionScaleSpeed = 4f;
			occlusionBrightnessSpeed = 32f;
			DynamicEdgeBoost = 1f;
			DynamicEdgeBrightness = 0.1f;
			DynamicEdgeRange = 0.3f;
			DynamicEdgeBias = -0.1f;
			global::UnityEngine.Keyframe[] array2 = new global::UnityEngine.Keyframe[3];
			global::UnityEngine.Keyframe keyframe3 = default;
			array2[0] = new global::UnityEngine.Keyframe(0f, 0f);
			global::UnityEngine.Keyframe keyframe4 = default;
			keyframe4 = new global::UnityEngine.Keyframe(0.5f, 1f);
			int num2 = array2.Length;
			array2[1] = keyframe4;
			global::UnityEngine.Keyframe keyframe5 = default;
			keyframe5 = new global::UnityEngine.Keyframe(1f, 0f);
			int num3 = array2.Length;
			array2[2] = keyframe5;
			DynamicEdgeCurve = new global::UnityEngine.AnimationCurve(array2);
			DynamicCenterBoost = 1f;
			DynamicCenterBrightness = 0.2f;
			DynamicCenterRange = 0.3f;
		}
	}
}
