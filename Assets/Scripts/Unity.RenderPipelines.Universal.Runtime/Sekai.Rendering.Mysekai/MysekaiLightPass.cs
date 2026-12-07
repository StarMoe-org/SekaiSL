using System;
using Sekai.Mysekai.Rendering;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering.Mysekai
{
	public class MysekaiLightPass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		private static class PropertyId
		{
			public static readonly int DirectionalLightVector = global::UnityEngine.Shader.PropertyToID("_GlobalDirectionalLightVector");

			public static readonly int CharacterDirectionalLightColor = global::UnityEngine.Shader.PropertyToID("_GlobalCharacterDirectionalLightColor");

			public static readonly int PhenomenaDirectionalLightColor = global::UnityEngine.Shader.PropertyToID("_GlobalPhenomenaDirectionalLightColor");

			public static readonly int CharacterSkinShadeColor = global::UnityEngine.Shader.PropertyToID("_GlobalCharacterSkinShadeColor");

			public static readonly int CharacterBodyShadeColor = global::UnityEngine.Shader.PropertyToID("_GlobalCharacterBodyShadeColor");

			public static readonly int PhenomenaShadeColor = global::UnityEngine.Shader.PropertyToID("_GlobalPhenomenaShadeColor");

			public static readonly int DropShadowColor1 = global::UnityEngine.Shader.PropertyToID("_MysekaiDropShadowColor1");

			public static readonly int DropShadowColor2 = global::UnityEngine.Shader.PropertyToID("_MysekaiDropShadowColor2");

			public static readonly int DropShadowEdgeSmoothness = global::UnityEngine.Shader.PropertyToID("_MysekaiDropShadowEdgeSmoothness");

			public static readonly int Object3DPreviewLightColor = global::UnityEngine.Shader.PropertyToID("_Object3DPreviewLightColor");

			public static readonly int Object3DPreviewShadeColor = global::UnityEngine.Shader.PropertyToID("_Object3DPreviewShadeColor");

			public static readonly int Object3DPreviewLightDirection = global::UnityEngine.Shader.PropertyToID("_Object3DPreviewLightDirection");
		}

		private static class OldPropertyId
		{
			public static readonly int DropShadowColor1 = global::UnityEngine.Shader.PropertyToID("_MysekaiDropShadowColor1");

			public static readonly int DropShadowColor2 = global::UnityEngine.Shader.PropertyToID("_MysekaiDropShadowColor2");

			public static readonly int DropShadowEdgeSmoothness = global::UnityEngine.Shader.PropertyToID("_MysekaiDropShadowEdgeSmoothness");

			public static readonly int EnvironmentAmbientLightColor = global::UnityEngine.Shader.PropertyToID("_MysekaiEnvironmentAmbientLightColor");

			public static readonly int CharacterAmbientLightColor = global::UnityEngine.Shader.PropertyToID("_MysekaiCharacterAmbientLightColor");

			public static readonly int DirectionalLightVector = global::UnityEngine.Shader.PropertyToID("_MysekaiDirectionalLightVector");

			public static readonly int DirectionalLightColor = global::UnityEngine.Shader.PropertyToID("_MysekaiDirectionalLightColor");

			public static readonly int CharacterDirectionalLightColor = global::UnityEngine.Shader.PropertyToID("_CharacterDirectionalLightColor");

			public static readonly int CharacterShade1SkinColor = global::UnityEngine.Shader.PropertyToID("_CharacterShade1SkinColor");

			public static readonly int IsFixtureShade = global::UnityEngine.Shader.PropertyToID("_IsFixtureShade");

			public static readonly int FixtureDirectionalLightColor = global::UnityEngine.Shader.PropertyToID("_FixtureDirectionalLightColor");

			public static readonly int FixtureShadeColor = global::UnityEngine.Shader.PropertyToID("_MysekaiFixtureShadeColor");

			public static readonly int DropShadowEdgeSize = global::UnityEngine.Shader.PropertyToID("_MysekaiDropShadowEdgeSize");

			public static readonly int CharacterReceiveShadowQuality = global::UnityEngine.Shader.PropertyToID("_MysekaiCharacterReceiveShadowQuality");
		}

		private readonly global::UnityEngine.Rendering.ProfilingSampler _lightPassSampler;

		public MysekaiLightPass()
		{
			_lightPassSampler = new global::UnityEngine.Rendering.ProfilingSampler("Set Mysekai Light");
		}

		public void Setup(global::UnityEngine.Rendering.Universal.RenderPassEvent renderPassEvent)
		{
			base.renderPassEvent = renderPassEvent;
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = global::UnityEngine.Rendering.CommandBufferPool.Get();
			commandBuffer.Clear();
			global::UnityEngine.Rendering.ProfilingSampler lightPassSampler = _lightPassSampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			profilingScope = new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, lightPassSampler);
			int directionalLightVector = PropertyId.DirectionalLightVector;
			float x = MysekaiLightSettings.DirectionalLightVector.x;
			float y = MysekaiLightSettings.DirectionalLightVector.y;
			float z = MysekaiLightSettings.DirectionalLightVector.z;
			try
			{
				commandBuffer.SetGlobalVectorSafe(directionalLightVector, new global::UnityEngine.Vector4
				{
					x = x,
					y = y,
					z = z
				});
				commandBuffer.SetGlobalColorSafe(PropertyId.CharacterDirectionalLightColor, MysekaiLightSettings.CharacterDirectionalLightColor);
				commandBuffer.SetGlobalColorSafe(PropertyId.PhenomenaDirectionalLightColor, MysekaiLightSettings.PhenomenaDirectionalLightColor);
				commandBuffer.SetGlobalColorSafe(PropertyId.CharacterSkinShadeColor, MysekaiLightSettings.CharacterSkinShadeColor);
				commandBuffer.SetGlobalColorSafe(PropertyId.CharacterBodyShadeColor, MysekaiLightSettings.CharacterBodyShadeColor);
				commandBuffer.SetGlobalColorSafe(PropertyId.PhenomenaShadeColor, MysekaiLightSettings.PhenomenaShadeColor);
				commandBuffer.SetGlobalColorSafe(PropertyId.DropShadowColor1, MysekaiLightSettings.DropShadowColor1);
				commandBuffer.SetGlobalColorSafe(PropertyId.DropShadowColor2, MysekaiLightSettings.DropShadowColor2);
				commandBuffer.SetGlobalFloatSafe(PropertyId.DropShadowEdgeSmoothness, MysekaiLightSettings.DropShadowEdgeSmoothness);
				commandBuffer.SetGlobalColorSafe(PropertyId.Object3DPreviewLightColor, MysekaiLightSettings.Object3DPreviewLightColor);
				commandBuffer.SetGlobalColorSafe(PropertyId.Object3DPreviewShadeColor, MysekaiLightSettings.Object3DPreviewShadeColor);
				int object3DPreviewLightDirection = PropertyId.Object3DPreviewLightDirection;
				float x2 = MysekaiLightSettings.Object3DPreviewLightDirection.x;
				float y2 = MysekaiLightSettings.Object3DPreviewLightDirection.y;
				float z2 = MysekaiLightSettings.Object3DPreviewLightDirection.z;
				commandBuffer.SetGlobalVectorSafe(object3DPreviewLightDirection, new global::UnityEngine.Vector4
				{
					x = x2,
					y = y2,
					z = z2
				});
				int directionalLightVector2 = OldPropertyId.DirectionalLightVector;
				float x3 = MysekaiLightSettings.DirectionalLightVector.x;
				float y3 = MysekaiLightSettings.DirectionalLightVector.y;
				float z3 = MysekaiLightSettings.DirectionalLightVector.z;
				commandBuffer.SetGlobalVectorSafe(directionalLightVector2, new global::UnityEngine.Vector4
				{
					x = x3,
					y = y3,
					z = z3
				});
				commandBuffer.SetGlobalColorSafe(OldPropertyId.DirectionalLightColor, MysekaiLightSettings.CharacterDirectionalLightColor);
				commandBuffer.SetGlobalColorSafe(OldPropertyId.CharacterAmbientLightColor, new global::UnityEngine.Color
				{
					r = 1f,
					g = 1f,
					b = 1f,
					a = 1f
				});
				commandBuffer.SetGlobalColorSafe(OldPropertyId.EnvironmentAmbientLightColor, new global::UnityEngine.Color
				{
					r = 1f,
					g = 1f,
					b = 1f,
					a = 1f
				});
				commandBuffer.SetGlobalColorSafe(OldPropertyId.CharacterDirectionalLightColor, MysekaiLightSettings.CharacterDirectionalLightColor);
				commandBuffer.SetGlobalInt(OldPropertyId.IsFixtureShade, 1);
				commandBuffer.SetGlobalColorSafe(OldPropertyId.FixtureDirectionalLightColor, MysekaiLightSettings.PhenomenaDirectionalLightColor);
				commandBuffer.SetGlobalColorSafe(OldPropertyId.FixtureShadeColor, MysekaiLightSettings.PhenomenaShadeColor);
				commandBuffer.SetGlobalColorSafe(OldPropertyId.DropShadowColor1, MysekaiLightSettings.DropShadowColor1);
				commandBuffer.SetGlobalColorSafe(OldPropertyId.DropShadowColor2, MysekaiLightSettings.DropShadowColor2);
				commandBuffer.SetGlobalFloatSafe(OldPropertyId.DropShadowEdgeSize, 0f);
				commandBuffer.SetGlobalInt(OldPropertyId.CharacterReceiveShadowQuality, 0);
			}
			finally
			{
				profilingScope.Dispose();
			}
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(commandBuffer);
			global::UnityEngine.Rendering.CommandBufferPool.Release(commandBuffer);
		}
	}
}
