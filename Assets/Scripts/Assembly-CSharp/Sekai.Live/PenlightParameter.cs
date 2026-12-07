using System;
using Beebyte.Obfuscator;
using NaughtyAttributes;
using UnityEngine;

namespace Sekai.Live
{
	[global::UnityEngine.ExecuteAlways]
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.MeshRenderer))]
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class PenlightParameter : global::UnityEngine.MonoBehaviour
	{
		private enum PenlightPatternFadePreset
		{
			None,
			Circle,
			Line
		}

		public static int COLOR_COUNT = 8;

		public static string COLOR_OBJECT_NAME = "Color_";

		public static int ANIM_COUNT = 8;

		public static string ANIM_OBJECT_NAME = "Anim_";

		public static float ROTATION_MULTIPLIER = 1.7f;

		public static int WEIGHT_TEX_SIZE = 128;

		private static readonly string USE_PENLIGHT_PATTERN_KEYWARD = "_USE_PATTERN_TEXTURE";

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float viewThreshold = 1f;

		[global::UnityEngine.RangeAttribute(0f, 2f)]
		public float bloomIntensity = 0.5f;

		[global::UnityEngine.RangeAttribute(0f, 5f)]
		public float BloomSatMultiplier = 3.5f;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float consolidationRateY = 0.2f;

		private const string GROUP_NAME_PENLIGHT_PATTERN = "■ ペンライト模様";

		[global::NaughtyAttributes.BoxGroupAttribute("■ ペンライト模様")]
		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.LabelAttribute("ペンライト模様を使用する")]
		private bool _usePatternTexture;

		[global::NaughtyAttributes.ShowIfAttribute("_usePatternTexture")]
		[global::NaughtyAttributes.LabelAttribute("ペンライト模様に使うフェードのプリセット")]
		[global::NaughtyAttributes.BoxGroupAttribute("■ ペンライト模様")]
		[global::UnityEngine.SerializeField]
		private PenlightPatternFadePreset _patternFadePreset;

		[global::NaughtyAttributes.LabelAttribute("ペンライト模様のアニメーション")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::NaughtyAttributes.BoxGroupAttribute("■ ペンライト模様")]
		[global::NaughtyAttributes.ShowIfAttribute("_usePatternTexture")]
		private float _patternAnimation;

		[global::NaughtyAttributes.LabelAttribute("模様を表示する割合")]
		[global::NaughtyAttributes.BoxGroupAttribute("■ ペンライト模様")]
		[global::NaughtyAttributes.ShowIfAttribute("_usePatternTexture")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float _patternThreshold;

		[global::NaughtyAttributes.BoxGroupAttribute("■ ペンライト模様")]
		[global::NaughtyAttributes.ShowIfAttribute("_usePatternTexture")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::NaughtyAttributes.LabelAttribute("模様をフェードさせる")]
		[global::UnityEngine.SerializeField]
		private float _patternFade;

		[global::NaughtyAttributes.LabelAttribute("模様のアニメーションUVを極座標にする")]
		[global::NaughtyAttributes.BoxGroupAttribute("■ ペンライト模様")]
		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.ShowIfAttribute("_usePatternTexture")]
		private bool _usePolarPatternAnimation;

		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.BoxGroupAttribute("■ ペンライト模様")]
		[global::NaughtyAttributes.ShowIfAttribute("_usePatternTexture")]
		[global::NaughtyAttributes.LabelAttribute("模様のアニメーションUVのOffset")]
		private global::UnityEngine.Vector2 _patternAnimationOffset = global::UnityEngine.Vector2.zero;

		[global::NaughtyAttributes.LabelAttribute("模様のアニメーションUVの回転")]
		[global::UnityEngine.RangeAttribute(0f, 360f)]
		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.ShowIfAttribute("_usePatternTexture")]
		[global::NaughtyAttributes.BoxGroupAttribute("■ ペンライト模様")]
		private float _patternAnimationUVRotation;

		[global::NaughtyAttributes.BoxGroupAttribute("■ ペンライト模様")]
		[global::NaughtyAttributes.ShowIfAttribute("_usePatternTexture")]
		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.LabelAttribute("模様の色UVを極座標にする")]
		private bool _usePolarPatternColor;

		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.LabelAttribute("模様の色UVのOffset")]
		[global::NaughtyAttributes.BoxGroupAttribute("■ ペンライト模様")]
		[global::NaughtyAttributes.ShowIfAttribute("_usePatternTexture")]
		private global::UnityEngine.Vector2 _patternColorOffset = global::UnityEngine.Vector2.zero;

		[global::NaughtyAttributes.BoxGroupAttribute("■ ペンライト模様")]
		[global::NaughtyAttributes.ShowIfAttribute("_usePatternTexture")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 360f)]
		[global::NaughtyAttributes.LabelAttribute("模様の色UVの回転")]
		private float _patternColorUVRotation;

		[global::NaughtyAttributes.BoxGroupAttribute("■ ペンライト模様")]
		[global::NaughtyAttributes.ShowIfAttribute("_usePatternTexture")]
		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.LabelAttribute("模様のマスク機能を使用する")]
		private bool _usePatternMask;

		[global::NaughtyAttributes.LabelAttribute("模様をマスクする閾値")]
		[global::NaughtyAttributes.BoxGroupAttribute("■ ペンライト模様")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.ShowIfAttribute(global::NaughtyAttributes.EConditionOperator.And, new string[] { "_usePatternTexture", "_usePatternMask" })]
		private float _patternMaskThreshold;

		public PenlightColor[] penlightColors = new PenlightColor[COLOR_COUNT];

		public PenlightAnimationKey[] animationKeys = new PenlightAnimationKey[ANIM_COUNT];

		private global::UnityEngine.Material _material;

		private global::UnityEngine.Matrix4x4[] _animMat = new global::UnityEngine.Matrix4x4[ANIM_COUNT];

		private global::UnityEngine.Matrix4x4 _tmpMat;

		private global::UnityEngine.Vector4[] _colorArray;

		private global::UnityEngine.Color _tmpWeightColor;

		private global::UnityEngine.Bounds _bounds;

		private bool _beforeUsePatternTexture;

		private void InitializeChildObjects()
		{
			global::UnityEngine.Transform[] componentsInChildren = GetComponentsInChildren<global::UnityEngine.Transform>();
			int num2;
			if (componentsInChildren.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					global::UnityEngine.Transform transform = componentsInChildren[(nint)num];
					if (transform != base.transform)
					{
						UnityEngine.Object.DestroyImmediate(transform.gameObject);
					}
					if (num + 1L >= componentsInChildren.Length)
					{
						break;
					}
					num++;
				}
				num2 = 0;
			}
			else
			{
				num2 = 0;
			}
			while (true)
			{
				int cOLOR_COUNT = COLOR_COUNT;
				if (num2 < cOLOR_COUNT)
				{
					global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject();
					gameObject.name = COLOR_OBJECT_NAME + num2.ToString("00");
					gameObject.transform.parent = base.transform;
					PenlightColor penlightColor = gameObject.AddComponent<PenlightColor>();
					PenlightColor[] array = penlightColors;
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (penlightColor is not null)
					{
						object obj = penlightColor;
						if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							break;
						}
					}
					array[num2] = penlightColor;
					global::UnityEngine.Animator animator = gameObject.AddComponent<global::UnityEngine.Animator>();
					num2++;
					continue;
				}
				int num3 = 0;
				while (true)
				{
					int aNIM_COUNT = ANIM_COUNT;
					if (num3 >= aNIM_COUNT)
					{
						return;
					}
					global::UnityEngine.GameObject gameObject2 = new global::UnityEngine.GameObject();
					gameObject2.name = ANIM_OBJECT_NAME + num3.ToString("00");
					gameObject2.transform.parent = base.transform;
					PenlightAnimationKey penlightAnimationKey = gameObject2.AddComponent<PenlightAnimationKey>();
					PenlightAnimationKey[] array2 = animationKeys;
					if (array2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (penlightAnimationKey is not null)
					{
						object obj2 = penlightAnimationKey;
						if (((!array2.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
						{
							break;
						}
					}
					array2[num3] = penlightAnimationKey;
					global::UnityEngine.Animator animator2 = gameObject2.AddComponent<global::UnityEngine.Animator>();
					num3++;
				}
				throw new global::System.ArrayTypeMismatchException();
			}
			throw new global::System.ArrayTypeMismatchException();
		}

		private void InitializeParameters()
		{
			penlightColors = new PenlightColor[COLOR_COUNT];
			animationKeys = new PenlightAnimationKey[ANIM_COUNT];
			_animMat = new global::UnityEngine.Matrix4x4[ANIM_COUNT];
			_tmpMat = global::UnityEngine.Matrix4x4.identity;
		}

		public void Initialize()
		{
			_colorArray = new global::UnityEngine.Vector4[WEIGHT_TEX_SIZE];
			InitializeParameters();
			InitializeChildObjects();
		}

		private void Reset()
		{
			Initialize();
			Start();
		}

		private void Start()
		{
			_colorArray = new global::UnityEngine.Vector4[WEIGHT_TEX_SIZE];
			global::UnityEngine.MeshRenderer component = GetComponent<global::UnityEngine.MeshRenderer>();
			_material = component.sharedMaterial;
			_bounds = component.bounds;
			global::UnityEngine.Material material = _material;
			float z = ((global::UnityEngine.Bounds)_bounds).extents.z;
			float z2 = ((global::UnityEngine.Bounds)_bounds).center.z;
			float x = ((global::UnityEngine.Bounds)_bounds).extents.x;
			float x2 = ((global::UnityEngine.Bounds)_bounds).center.x;
			material.SetVector(global::Sekai.ShaderPropertyID.PENLIGHT_BOUNDS_ID, new global::UnityEngine.Vector4
			{
				x = x2,
				y = z2,
				z = x + x,
				w = z + z
			});
		}

		private void Update()
		{
			long num = 4L;
			long num2 = 0L;
			while (num + -4L < ANIM_COUNT)
			{
				if (animationKeys[(nint)(num + -4L)] != null)
				{
					AnimKeyToMatrix(animationKeys[(nint)(num + -4L)], ref _tmpMat);
					global::UnityEngine.Matrix4x4 tmpMat = _tmpMat;
					global::UnityEngine.Matrix4x4[] animMat = _animMat;
					if ((uint)(num + -4L) >= (uint)animMat.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					animMat[(nint)num2] = tmpMat;
				}
				num++;
				num2++;
			}
			float weightSum = GetWeightSum(penlightColors);
			PenlightColor penlightColor = penlightColors[0];
			PenlightAnimationKey[] penlightKey = animationKeys;
			float weight = penlightColor.weight;
			float weightSum2 = GetWeightSum(penlightKey);
			float weight2 = animationKeys[0].weight;
			float num3 = weight / ((weightSum <= 0f) ? 1f : weightSum);
			float num4 = weight2 / ((weightSum2 <= 0f) ? 1f : weightSum2);
			int num5 = 0;
			float num6 = num4;
			long num7 = 0L;
			int num8 = 0;
			float num9 = num3;
			int num10 = 0;
			long num11 = 0L;
			while (num11 < WEIGHT_TEX_SIZE)
			{
				while ((float)num10 / (float)WEIGHT_TEX_SIZE > num9 && num8 + 1 < COLOR_COUNT)
				{
					float num12 = num9 + penlightColors[num8 + 1].weight / ((weightSum <= 0f) ? 1f : weightSum);
					int num13 = num8 + 1;
					num7 = (uint)(num8 + 1);
					num8 = num13;
					num9 = num12;
				}
				_tmpWeightColor = penlightColors[(nint)num7].color;
				while ((float)num10 / (float)WEIGHT_TEX_SIZE > num6 && num5 + 1 < ANIM_COUNT)
				{
					float num14 = num6 + animationKeys[num5 + 1].weight / ((weightSum2 <= 0f) ? 1f : weightSum2);
					num5++;
					num6 = num14;
				}
				global::UnityEngine.Vector4[] colorArray = _colorArray;
				_tmpWeightColor.a = (float)num5 / 255f;
				if ((uint)num11 >= (uint)colorArray.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float r = _tmpWeightColor.r;
				float g = _tmpWeightColor.g;
				float b = _tmpWeightColor.b;
				colorArray[(nint)num11] = new global::UnityEngine.Vector4
				{
					x = r,
					y = g,
					z = b,
					w = (float)num5 / 255f
				};
				num11++;
				num10++;
			}
			_material.SetVectorArray(global::Sekai.ShaderPropertyID.COLOR_ARRAY_ID, _colorArray);
			_material.SetMatrixArray(global::Sekai.ShaderPropertyID.ANIMATION_KEY_ID, _animMat);
			_material.SetFloat(global::Sekai.ShaderPropertyID.VIEW_THRESHOLD_ID, viewThreshold);
			_material.SetFloat(global::Sekai.ShaderPropertyID.CONSOLIDATION_RATE_Y, consolidationRateY);
			_material.SetFloat(global::Sekai.ShaderPropertyID.INTENSITY_ID, bloomIntensity);
			_material.SetFloat(global::Sekai.ShaderPropertyID.BLOOM_SAT_ID, BloomSatMultiplier);
			SetPenlightPatternParameters();
		}

		private void AnimKeyToMatrix(PenlightAnimationKey key, ref global::UnityEngine.Matrix4x4 matrix)
		{
			float armPitch = key.armPitch;
			float rOTATION_MULTIPLIER = ROTATION_MULTIPLIER;
			matrix.m00 = armPitch * rOTATION_MULTIPLIER;
			matrix.m01 = rOTATION_MULTIPLIER * key.armRoll;
			matrix.m02 = rOTATION_MULTIPLIER * key.handPitch;
			matrix.m03 = rOTATION_MULTIPLIER * key.handRoll;
			matrix.m10 = key.yawOffset;
			matrix.m11 = key.elbowPosition.y;
			matrix.m13 = key.yawRandomness;
			matrix.m20 = key.armLength;
			matrix.m21 = key.handLength;
			float z = key.elbowPosition.z;
			float x = key.centerPosition.x;
			matrix.m12 = z;
			matrix.m22 = x;
			matrix.m23 = key.centerPosition.y;
			matrix.m30 = key.armRandomness.x;
			matrix.m31 = key.armRandomness.y;
			matrix.m32 = key.handRandomness.x;
			matrix.m33 = key.handRandomness.y;
		}

		private float NormalizeWeight(float weight, float sum)
		{
			return weight / ((sum <= 0f) ? 1f : sum);
		}

		private float GetWeightSum(PenlightKey[] penlightKey)
		{
			float num2;
			if (penlightKey.Length >= 1)
			{
				long num = 0L;
				num2 = 0f;
				while (true)
				{
					if (penlightKey[(nint)num] != null)
					{
						num2 += penlightKey[(nint)num].weight;
					}
					if (num + 1L >= penlightKey.Length)
					{
						break;
					}
					num++;
				}
			}
			else
			{
				num2 = 0f;
			}
			return num2;
		}

		private void SetPenlightPatternParameters()
		{
			bool beforeUsePatternTexture = _beforeUsePatternTexture;
			bool usePatternTexture = _usePatternTexture;
			if (beforeUsePatternTexture != usePatternTexture)
			{
				global::UnityEngine.Material material = _material;
				string uSE_PENLIGHT_PATTERN_KEYWARD = USE_PENLIGHT_PATTERN_KEYWARD;
				bool beforeUsePatternTexture2;
				if (usePatternTexture)
				{
					material.EnableKeyword(uSE_PENLIGHT_PATTERN_KEYWARD);
					beforeUsePatternTexture2 = true;
				}
				else
				{
					material.DisableKeyword(uSE_PENLIGHT_PATTERN_KEYWARD);
					beforeUsePatternTexture2 = false;
				}
				_beforeUsePatternTexture = beforeUsePatternTexture2;
			}
			_material.SetInt(global::Sekai.ShaderPropertyID.PENLIGHT_PATTERN_FADE_PRESET_ID, (int)_patternFadePreset);
			_material.SetFloat(global::Sekai.ShaderPropertyID.PENLIGHT_PATTERN_ANIMATION_ID, _patternAnimation);
			_material.SetFloat(global::Sekai.ShaderPropertyID.PENLIGHT_PATTERN_THRESHOLD_ID, _patternThreshold);
			_material.SetFloat(global::Sekai.ShaderPropertyID.PENLIGHT_PATTERN_FADE_ID, _patternFade);
			global::UnityEngine.Material material2 = _material;
			float x = _patternAnimationOffset.x;
			float y = _patternAnimationOffset.y;
			material2.SetVector(global::Sekai.ShaderPropertyID.PENLIGHT_PATTERN_ANIMATION_OFFSET_ID, new global::UnityEngine.Vector4
			{
				x = x,
				y = y
			});
			global::UnityEngine.Material material3 = _material;
			float x2 = _patternColorOffset.x;
			float y2 = _patternColorOffset.y;
			material3.SetVector(global::Sekai.ShaderPropertyID.PENLIGHT_PATTERN_COLOR_OFFSET_ID, new global::UnityEngine.Vector4
			{
				x = x2,
				y = y2
			});
			_material.SetFloat(global::Sekai.ShaderPropertyID.PENLIGHT_PATTERN_ANIMATION_UV_ROTATION_ID, _patternAnimationUVRotation * ((float)3.141592653589793 / 180f));
			_material.SetFloat(global::Sekai.ShaderPropertyID.PENLIGHT_PATTERN_COLOR_UV_ROTAION_ID, _patternColorUVRotation * ((float)3.141592653589793 / 180f));
			_material.SetInt(global::Sekai.ShaderPropertyID.USE_PENLIGHT_PATTERN_MASK_ID, global::System.Convert.ToInt32(_usePatternMask));
			_material.SetFloat(global::Sekai.ShaderPropertyID.PENLIGHT_PATTERN_MASK_THRESHOLD_ID, _patternMaskThreshold);
			bool usePolarPatternAnimation = _usePolarPatternAnimation;
			_material.SetInt(global::Sekai.ShaderPropertyID.POLAR_PATTERN_ANIMATION_ID, global::System.Convert.ToInt32(usePolarPatternAnimation));
			bool usePolarPatternColor = _usePolarPatternColor;
			_material.SetInt(global::Sekai.ShaderPropertyID.POLAR_PATTERN_COLOR_ID, global::System.Convert.ToInt32(usePolarPatternColor));
		}

		public PenlightParameter()
		{
			global::UnityEngine.Matrix4x4 identity = global::UnityEngine.Matrix4x4.identity;
			_tmpWeightColor = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			};
			_tmpMat = identity;
		}
	}
}
