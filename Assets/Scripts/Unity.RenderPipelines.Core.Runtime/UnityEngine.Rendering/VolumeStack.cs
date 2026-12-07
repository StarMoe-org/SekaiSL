using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering
{
	public sealed class VolumeStack : global::System.IDisposable
	{
		internal readonly global::System.Collections.Generic.Dictionary<global::System.Type, global::UnityEngine.Rendering.VolumeComponent> components = new global::System.Collections.Generic.Dictionary<global::System.Type, global::UnityEngine.Rendering.VolumeComponent>();

		internal (VolumeParameter parameter, VolumeParameter defaultValue)[] defaultParameters;

		internal bool requiresReset = true;

		internal VolumeStack()
		{
		}

		internal void Clear()
		{
			foreach (global::System.Collections.Generic.KeyValuePair<global::System.Type, global::UnityEngine.Rendering.VolumeComponent> component in components)
			{
				CoreUtils.Destroy(component.Value);
			}
			components.Clear();
			(VolumeParameter, VolumeParameter)[] array = defaultParameters;
			if (array == null)
			{
				return;
			}
			int num = array.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				uint num3 = (uint)num;
				while (true)
				{
					VolumeParameter item = array[(nint)num2].Item2;
					if (item != null)
					{
						item.Release();
						num3 = (uint)array.Length;
					}
					if (num2 + 1L >= (int)num3)
					{
						break;
					}
					num2++;
				}
				defaultParameters = null;
			}
			else
			{
				defaultParameters = null;
			}
		}

		internal void Reload(global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeComponent> componentDefaultStates)
		{
			Clear();
			requiresReset = true;
			global::System.Collections.Generic.List<(global::UnityEngine.Rendering.VolumeParameter, global::UnityEngine.Rendering.VolumeParameter)> list = new global::System.Collections.Generic.List<(global::UnityEngine.Rendering.VolumeParameter, global::UnityEngine.Rendering.VolumeParameter)>();
			foreach (VolumeComponent componentDefaultState in componentDefaultStates)
			{
				global::System.Type type = componentDefaultState.GetType();
				global::UnityEngine.ScriptableObject scriptableObject = global::UnityEngine.ScriptableObject.CreateInstance(type);
				if (scriptableObject is not null)
				{
					bool flag = scriptableObject is VolumeComponent;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					VolumeComponent volumeComponent = scriptableObject as VolumeComponent;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				VolumeComponent volumeComponent2 = scriptableObject as VolumeComponent;
				components.Add(type, volumeComponent2);
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeParameter> parameterList = volumeComponent2.parameterList;
				for (int num = 0; num < parameterList.Count; num++)
				{
					VolumeParameter item = volumeComponent2.parameters[num];
					object obj = componentDefaultState.parameterList[num].Clone();
					VolumeParameter item2;
					if (obj != null)
					{
						item2 = obj as VolumeParameter;
						if (obj is VolumeParameter)
						{
							VolumeParameter volumeParameter = obj as VolumeParameter;
						}
					}
					else
					{
						item2 = null;
					}
					list.Add(new global::System.ValueTuple<VolumeParameter, VolumeParameter>
					{
						Item1 = item,
						Item2 = item2
					});
					parameterList = volumeComponent2.parameterList;
				}
			}
			defaultParameters = list.ToArray();
		}

		public T GetComponent<T>() where T : VolumeComponent
		{
			VolumeComponent component = GetComponent(typeof(T));
			T val;
			if (component is not null)
			{
				val = component as T;
				if (val is null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				val = null;
			}
			return val;
		}

		public VolumeComponent GetComponent(global::System.Type type)
		{
			bool flag = components.TryGetValue(type, out var value);
			return value;
		}

		public void Dispose()
		{
			Clear();
		}
	}
}
