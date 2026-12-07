using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Core.Rendering
{
	public class FlareLightPass : PostEffectPass
	{
		private global::UnityEngine.Rendering.RenderTargetIdentifier cameraTarget;

		private global::UnityEngine.Mesh flareLightMesh;

		private global::UnityEngine.Texture flareLightTexture;

		private global::UnityEngine.Material flareLightMaterial;

		public FlareLightPass(global::UnityEngine.Mesh mesh, global::UnityEngine.Texture texture)
		{
			global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier = default;
			cameraTarget = new global::UnityEngine.Rendering.RenderTargetIdentifier(global::UnityEngine.Rendering.BuiltinRenderTextureType.CameraTarget);
			flareLightMesh = mesh;
			flareLightTexture = texture;
			flareLightMaterial = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial("Hidden/Sekai/SekaiRP/Flarelight");
		}

		public override void Setup()
		{
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera camera, RenderPassData renderPassData)
		{
			Execute(context, camera, renderPassData, cameraTarget);
		}

		internal void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera camera, RenderPassData renderPassData, global::UnityEngine.Rendering.RenderTargetIdentifier target)
		{
			global::UnityEngine.Rendering.CommandBuffer commandBuffer = global::UnityEngine.Rendering.CommandBufferPool.Get("FlareLight");
			commandBuffer.SetRenderTarget(target);
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(RenderProperty).TypeHandle);
			commandBuffer.SetGlobalTexture(RenderProperty.FlareLightTexProperty, flareLightTexture);
			commandBuffer.SetViewProjectionMatrices(global::UnityEngine.Matrix4x4.identity, global::UnityEngine.Matrix4x4.identity);
			commandBuffer.DrawMesh(flareLightMesh, global::UnityEngine.Matrix4x4.identity, flareLightMaterial);
			commandBuffer.SetViewProjectionMatrices(camera.worldToCameraMatrix, camera.projectionMatrix);
			((global::UnityEngine.Rendering.ScriptableRenderContext)context).ExecuteCommandBuffer(commandBuffer);
			global::UnityEngine.Rendering.CommandBufferPool.Release(commandBuffer);
		}

		public override void Dispose()
		{
			if (flareLightMaterial != null)
			{
				global::UnityEngine.Object.DestroyImmediate(flareLightMaterial);
			}
		}
	}
}
