using System;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	internal struct RenderGraphLogIndent : global::System.IDisposable
	{
		private int m_Indentation;

		private RenderGraphLogger m_Logger;

		private bool m_Disposed;

		public RenderGraphLogIndent(RenderGraphLogger logger, int indentation = 1)
		{
			m_Disposed = false;
			m_Indentation = indentation;
			m_Logger = logger;
			m_Logger.IncrementIndentation(m_Indentation);
		}

		public void Dispose()
		{
			if (!m_Disposed)
			{
				m_Logger?.DecrementIndentation(m_Indentation);
				m_Disposed = true;
			}
		}

		private void Dispose(bool disposing)
		{
			if (m_Disposed)
			{
				return;
			}
			if (disposing)
			{
				RenderGraphLogger logger = m_Logger;
				if (logger == null)
				{
					m_Disposed = true;
					return;
				}
				logger.DecrementIndentation(m_Indentation);
				m_Disposed = true;
			}
			else
			{
				m_Disposed = true;
			}
		}
	}
}
