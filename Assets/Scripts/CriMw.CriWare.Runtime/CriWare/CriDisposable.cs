#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;

namespace CriWare
{
	public abstract class CriDisposable : global::System.IDisposable
	{
		public global::System.Guid guid;

		public CriDisposable()
		{
			guid = global::System.Guid.NewGuid();
		}

		public abstract void Dispose();
	}
}

#endif
