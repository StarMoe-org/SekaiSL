using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	public class VolumeComponent : global::UnityEngine.ScriptableObject
	{
		public sealed class Indent : global::UnityEngine.PropertyAttribute
		{
			public readonly int relativeAmount;

			public Indent(int relativeAmount = 1)
			{
				this.relativeAmount = relativeAmount;
			}
		}

		public bool active = true;

		private global::System.Collections.ObjectModel.ReadOnlyCollection<global::UnityEngine.Rendering.VolumeParameter> m_ParameterReadOnlyCollection;

		public string displayName { get; protected set; } = "";

		internal readonly global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeParameter> parameterList = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeParameter>();

		public global::System.Collections.ObjectModel.ReadOnlyCollection<global::UnityEngine.Rendering.VolumeParameter> parameters
		{
			get
			{
				global::System.Collections.ObjectModel.ReadOnlyCollection<global::UnityEngine.Rendering.VolumeParameter> parameterReadOnlyCollection = m_ParameterReadOnlyCollection;
				if (parameterReadOnlyCollection == null)
				{
					m_ParameterReadOnlyCollection = parameterList.AsReadOnly();
					parameterReadOnlyCollection = m_ParameterReadOnlyCollection;
				}
				return parameterReadOnlyCollection;
			}
		}

		internal static void FindParameters(object o, global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeParameter> parameters, global::System.Func<global::System.Reflection.FieldInfo, bool> filter = null)
		{
			if (o == null)
			{
				return;
			}
			foreach (global::System.Reflection.FieldInfo item in from t in o.GetType().GetFields(global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic)
				orderby t.MetadataToken
				select t)
			{
				if (item.FieldType.IsSubclassOf(typeof(VolumeParameter)))
				{
					if (filter != null && !filter(item))
					{
						continue;
					}
					object value = item.GetValue(o);
					if (value != null)
					{
						bool flag = value is VolumeParameter;
						if (!flag)
						{
							throw new global::System.InvalidCastException();
						}
						VolumeParameter volumeParameter = value as VolumeParameter;
						if (!flag)
						{
							throw new global::System.InvalidCastException();
						}
					}
					parameters.Add(value as VolumeParameter);
				}
				else if (!item.FieldType.IsArray && item.FieldType.IsClass)
				{
					FindParameters(item.GetValue(o), parameters, filter);
				}
			}
		}

		protected virtual void OnEnable()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeParameter> list = parameterList;
			int count = list.Count;
			list.Clear();
			if (count > 0)
			{
				list = parameterList;
			}
			FindParameters(this, list);
			foreach (VolumeParameter parameter in parameterList)
			{
				if (parameter != null)
				{
					parameter.OnEnable();
				}
				else
				{
					global::UnityEngine.Debug.LogWarning("Volume Component " + GetType().Name + " contains a null parameter; please make sure all parameters are initialized to a default value. Until this is fixed the null parameters will not be considered by the system.");
				}
			}
		}

		protected virtual void OnDisable()
		{
			foreach (VolumeParameter parameter in parameterList)
			{
				parameter?.OnDisable();
			}
		}

		public virtual void Override(VolumeComponent state, float interpFactor)
		{
			int count = parameterList.Count;
			if (count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				VolumeParameter volumeParameter = state.parameterList[num];
				VolumeParameter volumeParameter2 = parameterList[num];
				if (volumeParameter2.overrideState)
				{
					volumeParameter.overrideState = volumeParameter2.overrideState;
					volumeParameter.Interp(volumeParameter, volumeParameter2, interpFactor);
				}
				if (count == num + 1)
				{
					break;
				}
				num++;
			}
		}

		public void SetAllOverridesTo(bool state)
		{
			SetOverridesTo(parameterList, state);
		}

		internal void SetOverridesTo(global::System.Collections.Generic.IEnumerable<global::UnityEngine.Rendering.VolumeParameter> enumerable, bool state)
		{
			foreach (VolumeParameter item in enumerable)
			{
				item.overrideState = state;
				global::System.Type type = item.GetType();
				if (!VolumeParameter.IsObjectParameter(type))
				{
					continue;
				}
				object value = type.GetProperty("parameters", global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.NonPublic).GetValue(item, null);
				if (value != null)
				{
					if (!(value is global::System.Collections.ObjectModel.ReadOnlyCollection<global::UnityEngine.Rendering.VolumeParameter>))
					{
						throw new global::System.InvalidCastException();
					}
					SetOverridesTo(value as global::System.Collections.ObjectModel.ReadOnlyCollection<global::UnityEngine.Rendering.VolumeParameter>, state);
				}
			}
		}

		public override int GetHashCode()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeParameter> list = parameterList;
			int num = 0;
			int num2 = 17;
			while (num < list.Count)
			{
				int hashCode = list[num].GetHashCode();
				list = parameterList;
				num++;
				num2 = hashCode + num2 * 23;
			}
			return num2;
		}

		public bool AnyPropertiesIsOverridden()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeParameter> list = parameterList;
			int num = 0;
			int count;
			while (true)
			{
				count = list.Count;
				if (num >= count)
				{
					break;
				}
				if (list[num].overrideState)
				{
					return num < count;
				}
				list = parameterList;
				num++;
			}
			return num < count;
		}

		protected virtual void OnDestroy()
		{
			Release();
		}

		public void Release()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeParameter> list = parameterList;
			if (list == null)
			{
				return;
			}
			for (int num = 0; num < list.Count; num++)
			{
				if (list[num] != null)
				{
					parameterList[num].Release();
				}
				list = parameterList;
			}
		}
	}
}
