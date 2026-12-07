namespace UnityEngine.Rendering.Universal.Internal
{
	internal sealed class RenderTargetBufferSystem
	{
		private struct SwapBuffer
		{
			public global::UnityEngine.Rendering.RTHandle rtMSAA;

			public global::UnityEngine.Rendering.RTHandle rtResolve;

			public string name;

			public int msaa;
		}

		private SwapBuffer m_A;

		private SwapBuffer m_B;

		private static bool m_AisBackBuffer = true;

		private static global::UnityEngine.RenderTextureDescriptor m_Desc;

		private global::UnityEngine.FilterMode m_FilterMode;

		private bool m_AllowMSAA = true;

		private ref SwapBuffer backBuffer => ref m_AisBackBuffer ? ref m_A : ref m_B;

		private ref SwapBuffer frontBuffer => ref m_AisBackBuffer ? ref m_B : ref m_A;

		public RenderTargetBufferSystem(string name)
		{
			string name2 = name + "A";
			m_A.name = name2;
			string name3 = name + "B";
			m_B.name = name3;
		}

		public void Dispose()
		{
			m_A.rtMSAA?.Release();
			m_B.rtMSAA?.Release();
			m_A.rtResolve?.Release();
			m_B.rtResolve?.Release();
		}

		public global::UnityEngine.Rendering.RTHandle PeekBackBuffer()
		{
			if (m_AllowMSAA)
			{
				if (backBuffer.msaa <= 1)
				{
					return backBuffer.rtResolve;
				}
				return backBuffer.rtMSAA;
			}
			return backBuffer.rtResolve;
		}

		public global::UnityEngine.Rendering.RTHandle GetBackBuffer(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			ReAllocate(cmd);
			return PeekBackBuffer();
		}

		public global::UnityEngine.Rendering.RTHandle GetFrontBuffer(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			if (!m_AllowMSAA && frontBuffer.msaa >= 2)
			{
				frontBuffer.msaa = 1;
			}
			ReAllocate(cmd);
			if (m_AllowMSAA)
			{
				if (frontBuffer.msaa <= 1)
				{
					return frontBuffer.rtResolve;
				}
				return frontBuffer.rtMSAA;
			}
			return frontBuffer.rtResolve;
		}

		public void Swap()
		{
			m_AisBackBuffer = (byte)(sbyte)((m_AisBackBuffer ? 1u : 0u) ^ 1u) != 0;
		}

		private void ReAllocate(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			global::UnityEngine.RenderTextureDescriptor desc = m_Desc;
			int msaa = m_A.msaa;
			if (msaa >= 2)
			{
				global::UnityEngine.FilterMode filterMode = m_FilterMode;
				string name = m_A.name;
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = desc;
				renderTextureDescriptor.msaaSamples = msaa;
				bool flag = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(ref m_A.rtMSAA, (global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor, filterMode, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, name);
			}
			int msaa2 = m_B.msaa;
			if (msaa2 >= 2)
			{
				global::UnityEngine.FilterMode filterMode2 = m_FilterMode;
				string name2 = m_B.name;
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = desc;
				renderTextureDescriptor2.msaaSamples = msaa2;
				bool flag2 = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(ref m_B.rtMSAA, (global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor2, filterMode2, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, name2);
			}
			global::UnityEngine.FilterMode filterMode3 = m_FilterMode;
			string name3 = m_A.name;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor3 = desc;
			renderTextureDescriptor3.msaaSamples = 1;
			bool flag3 = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(ref m_A.rtResolve, (global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor3, filterMode3, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, name3);
			global::UnityEngine.FilterMode filterMode4 = m_FilterMode;
			string name4 = m_B.name;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor4 = desc;
			renderTextureDescriptor4.msaaSamples = 1;
			bool flag4 = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(ref m_B.rtResolve, (global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor4, filterMode4, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, name4);
			cmd.SetGlobalTexture(m_A.name, m_A.rtResolve);
			cmd.SetGlobalTexture(m_B.name, m_B.rtResolve);
		}

		public void Clear()
		{
			m_AisBackBuffer = true;
			m_AllowMSAA = m_A.msaa > 1 || m_B.msaa > 1;
		}

		public void SetCameraSettings(global::UnityEngine.RenderTextureDescriptor desc, global::UnityEngine.FilterMode filterMode)
		{
			global::UnityEngine.RenderTextureDescriptor desc2 = desc;
			desc2.depthBufferBits = 0;
			m_Desc = desc2;
			m_FilterMode = filterMode;
			int msaaSamples = ((global::UnityEngine.RenderTextureDescriptor)m_Desc).msaaSamples;
			m_A.msaa = msaaSamples;
			m_B.msaa = msaaSamples;
			if (msaaSamples >= 2)
			{
				EnableMSAA(enable: true);
			}
		}

		public global::UnityEngine.Rendering.RTHandle GetBufferA()
		{
			if (m_AllowMSAA)
			{
				if (m_A.msaa <= 1)
				{
					return m_A.rtResolve;
				}
				return m_A.rtMSAA;
			}
			return m_A.rtResolve;
		}

		public void EnableMSAA(bool enable)
		{
			m_AllowMSAA = enable;
			if (enable)
			{
				int msaaSamples = ((global::UnityEngine.RenderTextureDescriptor)m_Desc).msaaSamples;
				m_A.msaa = msaaSamples;
				m_B.msaa = msaaSamples;
			}
		}
	}
}
