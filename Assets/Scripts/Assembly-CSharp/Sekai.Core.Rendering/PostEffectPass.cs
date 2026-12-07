using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Core.Rendering
{
	public abstract class PostEffectPass : global::System.IDisposable
	{
		public abstract void Setup();

		public abstract void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera camera, RenderPassData renderPassData);

		public abstract void Dispose();
	}
}
