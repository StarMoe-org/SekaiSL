using System;
using Unity.Profiling;
using UnityEngine.Profiling;

namespace UnityEngine.Rendering
{
	[global::Unity.Profiling.IgnoredByDeepProfilerAttribute]
	[global::System.ObsoleteAttribute("Please use ProfilingScope")]
	public struct ProfilingSample : global::System.IDisposable
	{
		private readonly CommandBuffer m_Cmd;

		private readonly string m_Name;

		private bool m_Disposed;

		private global::UnityEngine.Profiling.CustomSampler m_Sampler;

		public ProfilingSample(CommandBuffer cmd, string name, global::UnityEngine.Profiling.CustomSampler sampler = null)
		{
			m_Cmd = cmd;
			m_Name = name;
			m_Disposed = false;
			if (cmd != null)
			{
				if (!(name != ""))
				{
					m_Sampler = sampler;
					return;
				}
				cmd.BeginSample(name);
			}
			m_Sampler = sampler;
		}

		public ProfilingSample(CommandBuffer cmd, string format, object arg)
			: this(cmd, string.Format(format, arg))
		{
		}

		public ProfilingSample(CommandBuffer cmd, string format, params object[] args)
			: this(cmd, string.Format(format, args))
		{
		}

		public void Dispose()
		{
			Dispose(disposing: true);
		}

		private void Dispose(bool disposing)
		{
			if (m_Disposed)
			{
				return;
			}
			if (disposing)
			{
				if (m_Cmd == null)
				{
					m_Disposed = true;
					return;
				}
				if (!(m_Name != ""))
				{
					m_Disposed = true;
					return;
				}
				m_Cmd.EndSample(m_Name);
				m_Disposed = true;
			}
			else
			{
				m_Disposed = true;
			}
		}
	}
}
