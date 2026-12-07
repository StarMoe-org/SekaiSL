using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace UnityEngine.Rendering
{
	public abstract class VolumeParameter : global::System.ICloneable
	{
		public const string k_DebuggerDisplay = "{m_Value} ({m_OverrideState})";

		[global::UnityEngine.SerializeField]
		protected bool m_OverrideState;

		public virtual bool overrideState
		{
			get
			{
				return m_OverrideState;
			}
			set
			{
				m_OverrideState = value;
			}
		}

		internal abstract void Interp(VolumeParameter from, VolumeParameter to, float t);

		public T GetValue<T>()
		{
			return ((VolumeParameter<T>)this).value;
		}

		public abstract void SetValue(VolumeParameter parameter);

		protected internal virtual void OnEnable()
		{
		}

		protected internal virtual void OnDisable()
		{
		}

		public static bool IsObjectParameter(global::System.Type type)
		{
			global::System.Type genericTypeDefinition;
			global::System.Type type2;
			if (type.IsGenericType)
			{
				genericTypeDefinition = type.GetGenericTypeDefinition();
				type2 = type;
				goto IL_00c6;
			}
			global::System.Type baseType = type.BaseType;
			type2 = type;
			IL_005b:
			while (true)
			{
				if (baseType != null)
				{
					type2 = type2.BaseType;
					if (type2.IsGenericType)
					{
						break;
					}
					baseType = type2.BaseType;
					continue;
				}
				return false;
			}
			genericTypeDefinition = type2.GetGenericTypeDefinition();
			IL_00c6:
			if (!(genericTypeDefinition == typeof(ObjectParameter<>)))
			{
				baseType = type2.BaseType;
				goto IL_005b;
			}
			return true;
		}

		public virtual void Release()
		{
		}

		public abstract object Clone();
	}
	[global::System.SerializableAttribute]
	[global::System.Diagnostics.DebuggerDisplayAttribute("{m_Value} ({m_OverrideState})")]
	public class VolumeParameter<T> : VolumeParameter, global::System.IEquatable<global::UnityEngine.Rendering.VolumeParameter<T>>
	{
		[global::UnityEngine.SerializeField]
		protected internal T m_Value;

		public virtual T value
		{
			get
			{
				return m_Value;
			}
			set
			{
				m_Value = value;
			}
		}

		public VolumeParameter()
		{
			m_Value = default;
			overrideState = false;
		}

		protected internal VolumeParameter(T value, bool overrideState)
		{
			m_Value = value;
			this.overrideState = overrideState;
		}

		internal override void Interp(VolumeParameter from, VolumeParameter to, float t)
		{
			Interp((from as VolumeParameter<T>).value, (to as VolumeParameter<T>).value, t);
		}

		public virtual void Interp(T from, T to, float t)
		{
			m_Value = ((!(t > 0f)) ? from : to);
		}

		public void Override(T x)
		{
			overrideState = true;
			m_Value = x;
		}

		[MethodImpl((MethodImplOptions)256)]
		public override void SetValue(VolumeParameter parameter)
		{
			m_Value = ((VolumeParameter<T>)parameter).m_Value;
		}

		public override int GetHashCode()
		{
			int hashCode = overrideState.GetHashCode();
			if (global::System.Collections.Generic.EqualityComparer<T>.Default.Equals(value, default))
			{
				return hashCode + 391;
			}
			return value.GetHashCode() + (hashCode + 391) * 23;
		}

		public override string ToString()
		{
			return $"{value} ({overrideState})";
		}

		public static bool operator ==(VolumeParameter<T> lhs, T rhs)
		{
			if (lhs != null)
			{
				if (lhs.value == null)
				{
					return false;
				}
				return lhs.value.Equals(rhs);
			}
			return false;
		}

		public static bool operator !=(VolumeParameter<T> lhs, T rhs)
		{
			return !(lhs == rhs);
		}

		public bool Equals(VolumeParameter<T> other)
		{
			if (other != null)
			{
				if (this != other)
				{
					return global::System.Collections.Generic.EqualityComparer<T>.Default.Equals(x: m_Value, y: other.m_Value);
				}
				return true;
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (obj != null)
			{
				if (this != obj)
				{
					if (obj.GetType() != GetType())
					{
						return false;
					}
					if (!(obj is VolumeParameter<T>))
					{
						throw new global::System.InvalidCastException();
					}
					return Equals(obj as VolumeParameter<T>);
				}
				return true;
			}
			return false;
		}

		public override object Clone()
		{
			return new VolumeParameter<T>(GetValue<T>(), overrideState);
		}

		public static explicit operator T(VolumeParameter<T> prop)
		{
			return prop.m_Value;
		}
	}
}
