using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	[global::System.Diagnostics.DebuggerDisplayAttribute("{m_Value} ({m_OverrideState})")]
	public class ObjectParameter<T> : VolumeParameter<T>
	{
		private global::System.Collections.ObjectModel.ReadOnlyCollection<global::UnityEngine.Rendering.VolumeParameter> _parameters;

		internal global::System.Collections.ObjectModel.ReadOnlyCollection<global::UnityEngine.Rendering.VolumeParameter> parameters
		{
			get
			{
				return _parameters;
			}
			private set
			{
				_parameters = value;
			}
		}

		public sealed override bool overrideState
		{
			get
			{
				return true;
			}
			set
			{
				m_OverrideState = true;
			}
		}

		public sealed override T value
		{
			get
			{
				return m_Value;
			}
			set
			{
				m_Value = value;
				parameters = ((m_Value == null) ? null : (from t in m_Value.GetType().GetFields(global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public)
					where t.FieldType.IsSubclassOf(typeof(VolumeParameter))
					orderby t.MetadataToken
					select t).Select((global::System.Reflection.FieldInfo t) =>
				{
					object obj = t.GetValue(m_Value);
					if (obj != null)
					{
						bool flag = obj is VolumeParameter;
						if (!flag)
						{
							throw new global::System.InvalidCastException();
						}
						VolumeParameter volumeParameter = obj as VolumeParameter;
						if (!flag)
						{
							throw new global::System.InvalidCastException();
						}
					}
					return obj as VolumeParameter;
				}).ToList().AsReadOnly());
			}
		}

		public ObjectParameter(T value)
		{
			m_OverrideState = true;
			this.value = value;
		}

		internal override void Interp(VolumeParameter from, VolumeParameter to, float t)
		{
			if (m_Value == null)
			{
				return;
			}
			global::System.Collections.ObjectModel.ReadOnlyCollection<global::UnityEngine.Rendering.VolumeParameter> readOnlyCollection = parameters;
			global::System.Collections.ObjectModel.ReadOnlyCollection<global::UnityEngine.Rendering.VolumeParameter> readOnlyCollection2 = ((ObjectParameter<T>)from).parameters;
			ObjectParameter<T> objectParameter = (ObjectParameter<T>)to;
			ObjectParameter<T> objectParameter2 = to as ObjectParameter<T>;
			global::System.Collections.ObjectModel.ReadOnlyCollection<global::UnityEngine.Rendering.VolumeParameter> readOnlyCollection3 = objectParameter.parameters;
			if (readOnlyCollection2.Count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				readOnlyCollection[num].overrideState = readOnlyCollection3[num].overrideState;
				if (readOnlyCollection3[num].overrideState)
				{
					readOnlyCollection[num].Interp(readOnlyCollection2[num], readOnlyCollection3[num], t);
				}
				if (num + 1 >= readOnlyCollection2.Count)
				{
					break;
				}
				num++;
			}
		}
	}
}
