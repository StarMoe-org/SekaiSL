using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering.Mysekai
{
	public class MysekaiShadowPass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		private static class ShaderPropertyId
		{
			public static readonly int LightPos = global::UnityEngine.Shader.PropertyToID("_LightPos");

			public static readonly int LightVP = global::UnityEngine.Shader.PropertyToID("_LightVP");

			public static readonly int ShadowBias = global::UnityEngine.Shader.PropertyToID("_ShadowBias");
		}

		private static readonly global::UnityEngine.Rendering.ProfilingSampler sampler = new global::UnityEngine.Rendering.ProfilingSampler("Custom Shadow");

		private global::UnityEngine.Rendering.RTHandle _depthAttachment;

		private MysekaiAreaLight _light;

		private global::UnityEngine.Rendering.ShaderTagId _shaderTagId;

		public void Setup(global::UnityEngine.Rendering.Universal.RenderPassEvent passEvent, global::UnityEngine.Rendering.ShaderTagId shaderTagId, MysekaiAreaLight light, global::UnityEngine.Rendering.RTHandle depthAttachment)
		{
			renderPassEvent = passEvent;
			_shaderTagId = shaderTagId;
			_light = light;
			_depthAttachment = depthAttachment;
		}

		public override void Configure(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.RenderTextureDescriptor cameraTextureDescriptor)
		{
			base.Configure(cmd, cameraTextureDescriptor);
			ConfigureTarget(_depthAttachment);
			ConfigureClear(global::UnityEngine.Rendering.ClearFlag.All, default);
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			global::UnityEngine.Rendering.ScriptableRenderContext scriptableRenderContext = context;
			if (_light == null)
			{
				return;
			}
			MysekaiAreaLight light = _light;
			if (light.IsCastShadowActive && light.gameObject.activeSelf && _light.enabled && !MysekaiRenderSettings.IsDisableCastShadow)
			{
				global::UnityEngine.Rendering.CommandBuffer commandBuffer = global::UnityEngine.Rendering.CommandBufferPool.Get();
				commandBuffer.Clear();
				global::UnityEngine.Rendering.ProfilingSampler profilingSampler = sampler;
				global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
				profilingScope = new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, profilingSampler);
				MysekaiAreaLight light2 = _light;
				try
				{
					global::UnityEngine.Matrix4x4 viewMatrix = GetViewMatrix(light2);
					commandBuffer.SetGlobalMatrix(ShaderPropertyId.LightVP, GetProjectionMatrix(_light) * viewMatrix);
					commandBuffer.SetGlobalFloat(value: _light.Settings.shadowBias, nameID: ShaderPropertyId.ShadowBias);
					MysekaiAreaLight light3 = _light;
					int lightPos = ShaderPropertyId.LightPos;
					global::UnityEngine.Vector3 position = light3.transform.position;
					commandBuffer.SetGlobalVector(lightPos, new global::UnityEngine.Vector4
					{
						x = position.x,
						y = position.y,
						z = position.z
					});
					global::UnityEngine.Rendering.CullingResults cullResults = renderingData.cullResults;
					global::UnityEngine.Rendering.DrawingSettings drawingSettings = CreateDrawingSettings(_shaderTagId, ref renderingData, global::UnityEngine.Rendering.SortingCriteria.CommonOpaque);
					global::UnityEngine.Rendering.RenderQueueRange all = global::UnityEngine.Rendering.RenderQueueRange.all;
					global::UnityEngine.Rendering.RenderQueueRange? renderQueueRange = null;
					renderQueueRange = all;
					global::UnityEngine.Rendering.FilteringSettings filteringSettings = default;
					filteringSettings = new global::UnityEngine.Rendering.FilteringSettings(renderQueueRange);
					scriptableRenderContext.DrawRenderers(cullResults, ref drawingSettings, ref filteringSettings);
				}
				finally
				{
					profilingScope.Dispose();
				}
				scriptableRenderContext.ExecuteCommandBuffer(commandBuffer);
				global::UnityEngine.Rendering.CommandBufferPool.Release(commandBuffer);
			}
		}

		private static global::UnityEngine.Matrix4x4 GetViewMatrix(MysekaiAreaLight light)
		{
			global::UnityEngine.Transform transform = light.transform;
			global::UnityEngine.Vector3 right = transform.right;
			global::UnityEngine.Vector3 up = transform.up;
			global::UnityEngine.Vector3 forward = transform.forward;
			global::UnityEngine.Vector3 position = transform.position;
			global::UnityEngine.Matrix4x4 matrix4x = default;
			matrix4x = new global::UnityEngine.Matrix4x4(new global::UnityEngine.Vector4
			{
				x = right.x,
				y = right.y,
				z = right.z
			}, new global::UnityEngine.Vector4
			{
				x = up.x,
				y = up.y,
				z = up.z
			}, new global::UnityEngine.Vector4
			{
				x = forward.x,
				y = forward.y,
				z = forward.z
			}, new global::UnityEngine.Vector4
			{
				x = position.x,
				y = position.y,
				z = position.z,
				w = 1f
			});
			return matrix4x.inverse;
		}

		private static global::UnityEngine.Matrix4x4 GetProjectionMatrix(MysekaiAreaLight light)
		{
			MysekaiShadowSettings settings = light.Settings;
			return GetProjectionMatrix(settings.viewSizeX, settings.viewSizeY, settings.near, settings.far);
		}

		private static global::UnityEngine.Matrix4x4 GetProjectionMatrix(float viewSizeX, float viewSizeY, float near, float far)
		{
			float m = global::UnityEngine.Matrix4x4.identity.m32;
			float m2 = global::UnityEngine.Matrix4x4.identity.m03;
			float m3 = global::UnityEngine.Matrix4x4.identity.m13;
			float m4 = global::UnityEngine.Matrix4x4.identity.m23;
			float m5 = global::UnityEngine.Matrix4x4.identity.m01;
			float m6 = global::UnityEngine.Matrix4x4.identity.m11;
			float m7 = global::UnityEngine.Matrix4x4.identity.m21;
			float m8 = global::UnityEngine.Matrix4x4.identity.m31;
			float m9 = global::UnityEngine.Matrix4x4.identity.m02;
			float m10 = global::UnityEngine.Matrix4x4.identity.m12;
			float m11 = global::UnityEngine.Matrix4x4.identity.m22;
			float m12 = global::UnityEngine.Matrix4x4.identity.m32;
			float m13 = global::UnityEngine.Matrix4x4.identity.m00;
			float m14 = global::UnityEngine.Matrix4x4.identity.m10;
			float m15 = global::UnityEngine.Matrix4x4.identity.m20;
			float m16 = global::UnityEngine.Matrix4x4.identity.m30;
			float m17 = global::UnityEngine.Matrix4x4.identity.m33;
			bool graphicsUVStartsAtTop = global::UnityEngine.SystemInfo.graphicsUVStartsAtTop;
			bool usesReversedZBuffer = global::UnityEngine.SystemInfo.usesReversedZBuffer;
			return new global::UnityEngine.Matrix4x4
			{
				m00 = 2f / viewSizeX,
				m10 = m14,
				m20 = m15,
				m30 = m16,
				m01 = m5,
				m11 = ((!graphicsUVStartsAtTop) ? (2f / viewSizeY) : (-(2f / viewSizeY))),
				m21 = m7,
				m31 = m8,
				m02 = m9,
				m12 = m10,
				m22 = ((!usesReversedZBuffer) ? 1f : (-1f)) / (far - near),
				m32 = m12,
				m03 = m2,
				m13 = m3,
				m23 = ((!usesReversedZBuffer) ? (-near) : far) / (far - near),
				m33 = m17
			};
		}
	}
}
