using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering
{
	public abstract class DebugDisplaySettings<T> : IDebugDisplaySettings, IDebugDisplaySettingsQuery where T : IDebugDisplaySettings, new()
	{
		protected readonly global::System.Collections.Generic.HashSet<global::UnityEngine.Rendering.IDebugDisplaySettingsData> m_Settings = new global::System.Collections.Generic.HashSet<global::UnityEngine.Rendering.IDebugDisplaySettingsData>();

		private static readonly global::System.Lazy<T> s_Instance = new global::System.Lazy<T>(() =>
		{
			T result = new T();
			result.Reset();
			return result;
		});

		public static T Instance => s_Instance.Value;

		public virtual bool AreAnySettingsActive
		{
			get
			{
				bool flag;
				int num;
				using (global::System.Collections.Generic.HashSet<global::UnityEngine.Rendering.IDebugDisplaySettingsData>.Enumerator enumerator = m_Settings.GetEnumerator())
				{
					while (true)
					{
						flag = enumerator.MoveNext();
						if (!flag)
						{
							num = 5;
							break;
						}
						if (!enumerator.Current.AreAnySettingsActive)
						{
							continue;
						}
						num = 4;
						break;
					}
				}
				return flag && num == 4;
			}
		}

		public virtual bool IsPostProcessingAllowed
		{
			get
			{
				global::System.Collections.Generic.HashSet<global::UnityEngine.Rendering.IDebugDisplaySettingsData>.Enumerator enumerator = m_Settings.GetEnumerator();
				bool flag = true;
				try
				{
					while (enumerator.MoveNext())
					{
						bool isPostProcessingAllowed = enumerator.Current.IsPostProcessingAllowed;
						flag = flag && isPostProcessingAllowed;
					}
					return flag;
				}
				finally
				{
					enumerator.Dispose();
				}
			}
		}

		public virtual bool IsLightingActive
		{
			get
			{
				global::System.Collections.Generic.HashSet<global::UnityEngine.Rendering.IDebugDisplaySettingsData>.Enumerator enumerator = m_Settings.GetEnumerator();
				bool flag = true;
				try
				{
					while (enumerator.MoveNext())
					{
						bool isLightingActive = enumerator.Current.IsLightingActive;
						flag = flag && isLightingActive;
					}
					return flag;
				}
				finally
				{
					enumerator.Dispose();
				}
			}
		}

		protected TData Add<TData>(TData newData) where TData : IDebugDisplaySettingsData
		{
			bool flag = m_Settings.Add(newData);
			return newData;
		}

		public void ForEach(global::System.Action<global::UnityEngine.Rendering.IDebugDisplaySettingsData> onExecute)
		{
			foreach (IDebugDisplaySettingsData setting in m_Settings)
			{
				onExecute(setting);
			}
		}

		public virtual void Reset()
		{
			m_Settings.Clear();
		}

		public virtual bool TryGetScreenClearColor(ref global::UnityEngine.Color color)
		{
			bool flag;
			int num;
			using (global::System.Collections.Generic.HashSet<global::UnityEngine.Rendering.IDebugDisplaySettingsData>.Enumerator enumerator = m_Settings.GetEnumerator())
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						num = 5;
						break;
					}
					if (!enumerator.Current.TryGetScreenClearColor(ref color))
					{
						continue;
					}
					num = 4;
					break;
				}
			}
			return flag && num == 4;
		}
	}
}
