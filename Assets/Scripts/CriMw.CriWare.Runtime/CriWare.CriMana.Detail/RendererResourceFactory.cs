#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;
using System.Collections.Generic;
using UnityEngine;

namespace CriWare.CriMana.Detail
{
	public abstract class RendererResourceFactory : global::System.IDisposable
	{
		private static global::System.Collections.Generic.SortedList<int, global::CriWare.CriMana.Detail.RendererResourceFactory> factoryList = new global::System.Collections.Generic.SortedList<int, global::CriWare.CriMana.Detail.RendererResourceFactory>();

		private bool disposed;

		public static void RegisterFactory(RendererResourceFactory factory, int priority)
		{
			factoryList.Add(priority, factory);
		}

		public static void DisposeAllFactories()
		{
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::CriWare.CriMana.Detail.RendererResourceFactory> factory in factoryList)
			{
				factory.Value.Dispose();
			}
			factoryList.Clear();
		}

		public static RendererResource DispatchAndCreate(int playerId, global::CriWare.CriMana.MovieInfo movieInfo, bool additive, global::UnityEngine.Shader userShader)
		{
			global::System.Collections.Generic.IEnumerator<global::System.Collections.Generic.KeyValuePair<int, global::CriWare.CriMana.Detail.RendererResourceFactory>> enumerator = factoryList.GetEnumerator();
			RendererResource rendererResource;
			global::System.Exception ex2;
			int num;
			try
			{
				while (enumerator.MoveNext())
				{
					rendererResource = enumerator.Current.Value.CreateRendererResource(playerId, movieInfo, additive, userShader);
					if (rendererResource != null)
					{
						goto IL_00cf;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (enumerator != null)
				{
					num = 0;
					rendererResource = null;
					enumerator.Dispose();
					goto IL_0159;
				}
				num = 0;
				rendererResource = null;
				goto IL_0159;
			}
			if (enumerator != null)
			{
				ex2 = null;
				num = 5;
				rendererResource = null;
				enumerator.Dispose();
				goto IL_0159;
			}
			ex2 = null;
			num = 5;
			rendererResource = null;
			goto IL_0159;
			IL_00cf:
			if (enumerator != null)
			{
				ex2 = null;
				num = 4;
				enumerator.Dispose();
			}
			else
			{
				ex2 = null;
				num = 4;
			}
			IL_0159:
			if (ex2 == null)
			{
				if (num == 5)
				{
					global::UnityEngine.Debug.LogError("[CRIWARE] unsupported movie.");
					rendererResource = null;
				}
				return rendererResource;
			}
			throw ex2;
		}

		~RendererResourceFactory()
		{
			if (!disposed)
			{
				try
				{
					OnDisposeUnmanaged();
					disposed = true;
					return;
				}
				finally
				{
				}
			}
		}

		public void Dispose()
		{
			if (!disposed)
			{
				OnDisposeManaged();
				OnDisposeUnmanaged();
				disposed = true;
			}
			global::System.GC.SuppressFinalize(this);
		}

		private void Dispose(bool disposing)
		{
			if (!disposed)
			{
				if (disposing)
				{
					OnDisposeManaged();
				}
				OnDisposeUnmanaged();
				disposed = true;
			}
		}

		protected abstract void OnDisposeManaged();

		protected abstract void OnDisposeUnmanaged();

		public abstract RendererResource CreateRendererResource(int playerId, global::CriWare.CriMana.MovieInfo movieInfo, bool additive, global::UnityEngine.Shader userShader);
	}
}

#endif
