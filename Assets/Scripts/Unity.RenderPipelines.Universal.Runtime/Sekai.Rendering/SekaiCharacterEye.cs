using System;
using Sekai.Rendering.Setup3DUtility;
using UnityEngine;
using UnityEngine.Events;

namespace Sekai.Rendering
{
	[global::UnityEngine.ExecuteAlways]
	public class SekaiCharacterEye : global::UnityEngine.MonoBehaviour
	{
		private static class DefaultValueDefine
		{
			public const float LightInfluence = 1f;

			public const float LightInfluenceForEyeHighlight = 1f;
		}

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float lightInfluence = 1f;

		private float lightInfluenceShaderParam = 1f;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float lightInfluenceForEyeHighlight = 1f;

		private float lightInfluenceForEyeHighlightShaderParam = 1f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.ColorUsageAttribute(true, true)]
		private global::UnityEngine.Color tintColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color emissionColor = new global::UnityEngine.Color
		{
			a = 1f
		};

		[global::UnityEngine.SerializeField]
		private SekaiEyeTiling baseTiling;

		[global::UnityEngine.SerializeField]
		private SekaiEyeTiling highlightTiling;

		private const string EYE_BASE_SHADER_NAME = "Sekai/Live/Character/Eye-Base";

		private const string EYE_HIGHLIGHT_SHADER_NAME = "Sekai/Live/Character/Eye-Highlight";

		private static readonly int MainTexId = global::UnityEngine.Shader.PropertyToID("_MainTex");

		private static readonly int TintColorId = global::UnityEngine.Shader.PropertyToID("_TintColor");

		private static readonly int EmissionColorId = global::UnityEngine.Shader.PropertyToID("_EmissionColor");

		private static readonly int LightInfluenceId = global::UnityEngine.Shader.PropertyToID("_LightInfluence");

		private static readonly int LightInfluenceForEyeHighlightId = global::UnityEngine.Shader.PropertyToID("_LightInfluenceForEyeHighlight");

		private global::UnityEngine.Material baseMaterial;

		private global::UnityEngine.Material highlightMaterial;

		private global::UnityEngine.Material eyelashMaterial;

		[global::UnityEngine.SerializeField]
		private float leftEyeCloseBlendShapeValue;

		[global::UnityEngine.SerializeField]
		private float rightEyeCloseBlendShapeValue;

		private global::UnityEngine.SkinnedMeshRenderer _eyeRenderer;

		private IBlendShapeIndexTable blendShapeIndexTable;

		private global::UnityEngine.Events.UnityAction characterEyeAction;

		private void Update()
		{
			GetBlendShapeValue();
			ApplyTiling(baseTiling, baseMaterial);
			ApplyTiling(highlightTiling, highlightMaterial);
			ApplyTintColor();
			ApplyEmissionColor();
			ApplyEyebrowTransparent();
			characterEyeAction();
			ApplyLightInfluence();
			ApplyLightInfluenceForHighlight();
		}

		private void GetBlendShapeValue()
		{
			IBlendShapeIndexTable blendShapeIndexTable = this.blendShapeIndexTable;
			if (blendShapeIndexTable == null)
			{
				return;
			}
			leftEyeCloseBlendShapeValue = 0f;
			rightEyeCloseBlendShapeValue = 0f;
			int[] leftEyeClose = blendShapeIndexTable.LeftEyeClose;
			int num = leftEyeClose.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				uint num3 = (uint)num;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.SkinnedMeshRenderer eyeRenderer = _eyeRenderer;
					if (eyeRenderer is null)
					{
						throw new global::System.NullReferenceException();
					}
					float blendShapeWeight = eyeRenderer.GetBlendShapeWeight(leftEyeClose[(nint)num2]);
					if (leftEyeCloseBlendShapeValue < blendShapeWeight)
					{
						leftEyeCloseBlendShapeValue = blendShapeWeight;
					}
					int num4 = leftEyeClose.Length;
					if (num2 + 1L >= num4)
					{
						break;
					}
					num2++;
					num3 = (uint)num4;
				}
			}
			int[] rightEyeClose = this.blendShapeIndexTable.RightEyeClose;
			int num5 = rightEyeClose.Length;
			if (num5 < 1)
			{
				return;
			}
			long num6 = 0L;
			uint num7 = (uint)num5;
			while (true)
			{
				if ((uint)num6 >= num7)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.SkinnedMeshRenderer eyeRenderer2 = _eyeRenderer;
				if (eyeRenderer2 is null)
				{
					throw new global::System.NullReferenceException();
				}
				float blendShapeWeight2 = eyeRenderer2.GetBlendShapeWeight(rightEyeClose[(nint)num6]);
				if (rightEyeCloseBlendShapeValue < blendShapeWeight2)
				{
					rightEyeCloseBlendShapeValue = blendShapeWeight2;
				}
				int num8 = rightEyeClose.Length;
				if (num6 + 1L >= num8)
				{
					break;
				}
				num6++;
				num7 = (uint)num8;
			}
		}

		private void ApplyEyebrowTransparent()
		{
			float num = leftEyeCloseBlendShapeValue;
			float num2 = rightEyeCloseBlendShapeValue;
			baseMaterial.SetInt(EyeShaderPropertyId.IsLeftEyeClose, ((num >= 99.9f) ? 1 : 0) & 1);
			highlightMaterial.SetInt(EyeShaderPropertyId.IsLeftEyeClose, ((num >= 99.9f) ? 1 : 0) & 1);
			eyelashMaterial.SetInt(EyeShaderPropertyId.IsLeftEyeClose, ((num >= 99.9f) ? 1 : 0) & 1);
			baseMaterial.SetInt(EyeShaderPropertyId.IsRightEyeClose, ((num2 >= 99.9f) ? 1 : 0) & 1);
			highlightMaterial.SetInt(EyeShaderPropertyId.IsRightEyeClose, ((num2 >= 99.9f) ? 1 : 0) & 1);
			eyelashMaterial.SetInt(EyeShaderPropertyId.IsRightEyeClose, ((num2 >= 99.9f) ? 1 : 0) & 1);
		}

		private void TryGetRenderer(ref global::UnityEngine.SkinnedMeshRenderer eyeRenderer)
		{
			if (eyeRenderer == null)
			{
				eyeRenderer = GetComponent<global::UnityEngine.SkinnedMeshRenderer>();
			}
		}

		private void GetMaterials(global::UnityEngine.SkinnedMeshRenderer renderer)
		{
			global::UnityEngine.Material[] sharedMaterials = renderer.sharedMaterials;
			if (sharedMaterials.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				global::UnityEngine.Material material = sharedMaterials[(nint)num];
				if (!(material == null))
				{
					if (eyelashMaterial == null && material.name.Contains("Eyelash"))
					{
						eyelashMaterial = material;
					}
					string text = material.shader.name;
					if (text == "Sekai/Live/Character/Eye-Base")
					{
						baseMaterial = material;
					}
					else if (text == "Sekai/Live/Character/Eye-Highlight")
					{
						highlightMaterial = material;
					}
				}
				if (num + 1L >= sharedMaterials.Length)
				{
					break;
				}
				num++;
			}
		}

		private void ApplyTiling(SekaiEyeTiling tiling, global::UnityEngine.Material material)
		{
			material.SetTextureOffset(MainTexId, ((SekaiEyeTiling)tiling).GetTileOffset());
		}

		private void ApplyTintColor()
		{
			baseMaterial.SetColor(TintColorId, tintColor);
			highlightMaterial.SetColor(TintColorId, tintColor);
		}

		private void ApplyEmissionColor()
		{
			highlightMaterial.SetColor(EmissionColorId, emissionColor);
		}

		private void ApplyLightInfluence()
		{
			baseMaterial.SetFloat(LightInfluenceId, lightInfluenceShaderParam);
		}

		private void ApplyLightInfluenceForHighlight()
		{
			highlightMaterial.SetFloat(LightInfluenceForEyeHighlightId, lightInfluenceForEyeHighlightShaderParam);
		}

		private void UpdateLightInfluenceShaderParams()
		{
			float num = lightInfluence;
			float num2 = lightInfluenceForEyeHighlight;
			lightInfluenceShaderParam = num;
			lightInfluenceForEyeHighlightShaderParam = num2;
		}

		public void Setup(IBlendShapeIndexTable blendShapeIndexTable, global::Sekai.Rendering.Setup3DUtility.SetupType.Setup3DType setup3DType)
		{
			this.blendShapeIndexTable = blendShapeIndexTable;
			TryGetRenderer(ref _eyeRenderer);
			if (_eyeRenderer == null)
			{
				global::UnityEngine.Debug.LogError("EyeRendererが存在しません.");
				return;
			}
			GetMaterials(_eyeRenderer);
			lightInfluence = 1f;
			lightInfluenceForEyeHighlight = 1f;
			if ((uint)(setup3DType + 1) > 6u)
			{
				return;
			}
			if ((((((uint)(1 << (int)(setup3DType + 1)) >> 2) & 3) << 2) | ((((uint)(1 << (int)(setup3DType + 1)) >> 6) & 1) << 6)) == 0)
			{
				if ((((((uint)(1 << (int)(setup3DType + 1)) >> 1) & 1) << 1) | ((((uint)(1 << (int)(setup3DType + 1)) >> 5) & 1) << 5)) != 0)
				{
					global::System.Delegate obj = global::System.Delegate.Combine(characterEyeAction, new global::UnityEngine.Events.UnityAction(UpdateLightInfluenceShaderParams));
					if (obj is not null)
					{
						if (!(obj is global::UnityEngine.Events.UnityAction))
						{
							throw new global::System.InvalidCastException();
						}
						characterEyeAction = obj as global::UnityEngine.Events.UnityAction;
						if (!(obj is global::UnityEngine.Events.UnityAction))
						{
							throw new global::System.InvalidCastException();
						}
					}
					else
					{
						characterEyeAction = null;
					}
				}
				else if (setup3DType + 1 == global::Sekai.Rendering.Setup3DUtility.SetupType.Setup3DType.MusicVideo)
				{
					global::UnityEngine.Debug.LogWarning("SetupTypeが定義されていないため, 瞳の明るさパラメータ(LightInfluence)を更新しません.");
				}
			}
			else
			{
				global::UnityEngine.Debug.LogWarning($"{setup3DType}では瞳の明るさパラメータ(LightInfluence)を更新しません.");
			}
		}

		public SekaiCharacterEye()
		{
			baseTiling.TileX = 2;
			baseTiling.TileY = 2;
			baseTiling.Sample = 0;
			highlightTiling.TileX = 5;
			highlightTiling.TileY = 5;
			highlightTiling.Sample = 0;
			characterEyeAction = () =>
			{
			};
		}
	}
}
