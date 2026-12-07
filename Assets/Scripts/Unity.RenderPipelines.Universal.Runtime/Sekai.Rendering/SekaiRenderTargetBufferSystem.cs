using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering
{
	internal sealed class SekaiRenderTargetBufferSystem
	{
		private global::UnityEngine.Rendering.RTHandle _rtResolve;

		private string _name;

		private static global::UnityEngine.RenderTextureDescriptor _desc;

		private global::UnityEngine.FilterMode _filterMode;

		public SekaiRenderTargetBufferSystem(string name)
		{
			_name = name + "A";
		}

		public void Dispose()
		{
			_rtResolve?.Release();
		}

		public global::UnityEngine.Rendering.RTHandle PeekBackBuffer()
		{
			return _rtResolve;
		}

		public global::UnityEngine.Rendering.RTHandle GetBackBuffer(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			ReAllocate(cmd);
			return _rtResolve;
		}

		public global::UnityEngine.Rendering.RTHandle GetFrontBuffer(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			ReAllocate(cmd);
			return _rtResolve;
		}

		public void Swap()
		{
			global::UnityEngine.Debug.LogWarning("Swapを実行しようとしましたが、SekaiRenderTargetBufferSystemではサポートされていません");
		}

		internal void ReAllocate(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			global::UnityEngine.RenderTextureDescriptor descriptor = _desc;
			bool flag = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(filterMode: _filterMode, name: _name, handle: ref _rtResolve, descriptor: in descriptor, wrapMode: global::UnityEngine.TextureWrapMode.Clamp);
			cmd.SetGlobalTexture(_name, _rtResolve);
		}

		public void Clear()
		{
		}

		public void SetCameraSettings(global::UnityEngine.RenderTextureDescriptor desc, global::UnityEngine.FilterMode filterMode)
		{
			global::UnityEngine.RenderTextureDescriptor desc2 = desc;
			desc2.depthBufferBits = 0;
			_desc = desc2;
			_filterMode = filterMode;
			if (((global::UnityEngine.RenderTextureDescriptor)_desc).msaaSamples >= 2)
			{
				EnableMSAA(enable: true);
			}
		}

		public global::UnityEngine.Rendering.RTHandle GetBufferA()
		{
			return _rtResolve;
		}

		public void EnableMSAA(bool enable)
		{
			global::UnityEngine.Debug.LogWarning(string.Format("MSAAを設定しようとしましたが、{0}ではサポートされていません : enable={1}", "SekaiRenderTargetBufferSystem", enable));
		}
	}
}
