using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using JetBrains.Annotations;
using UnityEngine;

namespace SRF.Helpers
{
	public sealed class PropertyReference
	{
		[global::JetBrains.Annotations.CanBeNullAttribute]
		private readonly global::System.Reflection.PropertyInfo _property;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private readonly object _target;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private readonly global::System.Attribute[] _attributes;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private readonly global::System.Func<object> _getter;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private readonly global::System.Action<object> _setter;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private global::System.Collections.Generic.List<global::SRF.Helpers.PropertyValueChangedHandler> _valueChangedListeners;

		public global::System.Type PropertyType { get; private set; }

		public bool CanRead => _getter != null;

		public bool CanWrite => _setter != null;

		public event PropertyValueChangedHandler ValueChanged
		{
			add
			{
				global::System.Collections.Generic.List<global::SRF.Helpers.PropertyValueChangedHandler> valueChangedListeners = _valueChangedListeners;
				if (valueChangedListeners == null)
				{
					_valueChangedListeners = new global::System.Collections.Generic.List<global::SRF.Helpers.PropertyValueChangedHandler>();
					valueChangedListeners = _valueChangedListeners;
				}
				valueChangedListeners.Add(value);
				if (_valueChangedListeners.Count == 1 && _target is global::System.ComponentModel.INotifyPropertyChanged)
				{
					object target = _target;
					global::System.ComponentModel.PropertyChangedEventHandler value2 = OnTargetPropertyChanged;
					if (target == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (!(target is global::System.ComponentModel.INotifyPropertyChanged))
					{
						throw new global::System.InvalidCastException();
					}
					if (!(target is global::System.ComponentModel.INotifyPropertyChanged notifyPropertyChanged3))
					{
						throw new global::System.InvalidCastException();
					}
					notifyPropertyChanged3.PropertyChanged += value2;
				}
			}
			remove
			{
				global::System.Collections.Generic.List<global::SRF.Helpers.PropertyValueChangedHandler> valueChangedListeners = _valueChangedListeners;
				if (valueChangedListeners != null && valueChangedListeners.Remove(value) && _valueChangedListeners.Count == 0 && _target is global::System.ComponentModel.INotifyPropertyChanged)
				{
					object target = _target;
					global::System.ComponentModel.PropertyChangedEventHandler value2 = OnTargetPropertyChanged;
					if (target == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (!(target is global::System.ComponentModel.INotifyPropertyChanged))
					{
						throw new global::System.InvalidCastException();
					}
					if (!(target is global::System.ComponentModel.INotifyPropertyChanged notifyPropertyChanged3))
					{
						throw new global::System.InvalidCastException();
					}
					notifyPropertyChanged3.PropertyChanged -= value2;
				}
			}
		}

		public static PropertyReference FromLambda<T>(global::System.Func<T> getter, global::System.Action<T> setter = null, params global::System.Attribute[] attributes)
		{
			return new PropertyReference(setter: (setter == null) ? null : ((global::System.Action<object>)((object o) =>
			{
				global::System.Action<T> action = setter;
				T obj = (T)o;
				if (action == null)
				{
					throw new global::System.NullReferenceException();
				}
				action(obj);
			})), type: typeof(T), getter: () =>
			{
				global::System.Func<T> func = getter;
				if (func == null)
				{
					throw new global::System.NullReferenceException();
				}
				return func();
			}, attributes: attributes);
		}

		public PropertyReference(object target, global::System.Reflection.PropertyInfo property)
		{
			SRDebugUtil.AssertNotNull(target);
			SRDebugUtil.AssertNotNull(property);
			PropertyType = property.PropertyType;
			_property = property;
			_target = target;
			if (property.GetGetMethod() != null)
			{
				_getter = () => SRReflection.GetPropertyValue(target, property);
			}
			if (property.GetSetMethod() != null)
			{
				_setter = (object v) =>
				{
					SRReflection.SetPropertyValue(target, property, v);
				};
			}
		}

		public PropertyReference(global::System.Type type, global::System.Func<object> getter = null, global::System.Action<object> setter = null, global::System.Attribute[] attributes = null)
		{
			SRDebugUtil.AssertNotNull(type);
			PropertyType = type;
			_attributes = attributes;
			_getter = getter;
			_setter = setter;
		}

		public void NotifyValueChanged()
		{
			global::System.Collections.Generic.List<global::SRF.Helpers.PropertyValueChangedHandler> valueChangedListeners = _valueChangedListeners;
			if (valueChangedListeners == null)
			{
				return;
			}
			foreach (PropertyValueChangedHandler item in valueChangedListeners)
			{
				item(this);
			}
		}

		public object GetValue()
		{
			return _getter?.Invoke();
		}

		public void SetValue(object value)
		{
			global::System.Action<object> setter = _setter;
			if (setter != null)
			{
				setter(value);
				return;
			}
			throw new global::System.InvalidOperationException("Can not write to property");
		}

		public T GetAttribute<T>() where T : global::System.Attribute
		{
			global::System.Attribute[] attributes = _attributes;
			object obj;
			T val;
			if (attributes != null)
			{
				obj = attributes.FirstOrDefault((global::System.Attribute p) => p is T);
			}
			else
			{
				if (!(_property != null))
				{
					val = null;
					return val;
				}
				obj = _property.GetCustomAttributes(typeof(T), inherit: true).FirstOrDefault();
			}
			if (obj is T val2)
			{
				val = val2;
				if (val == null)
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

		private void OnTargetPropertyChanged(object sender, global::System.ComponentModel.PropertyChangedEventArgs e)
		{
			global::System.Collections.Generic.List<global::SRF.Helpers.PropertyValueChangedHandler> valueChangedListeners = _valueChangedListeners;
			if (valueChangedListeners != null)
			{
				if (valueChangedListeners.Count == 0)
				{
					global::UnityEngine.Debug.LogWarning("[PropertyReference] Received property value changed event when there are no listeners. Did the event not get unsubscribed correctly?");
				}
				else
				{
					NotifyValueChanged();
				}
			}
			else
			{
				global::UnityEngine.Debug.LogWarning("[PropertyReference] Received property value changed event when there are no listeners. Did the event not get unsubscribed correctly?");
			}
		}

		public override string ToString()
		{
			if (_property != null)
			{
				object[] array = new object[2]
				{
					_property.DeclaringType.Name,
					null
				};
				string name = _property.Name;
				if (name != null)
				{
					array[1] = name;
					return string.Format("{0}.{1}", array);
				}
				array[1] = name;
				return string.Format("{0}.{1}", array);
			}
			return "<delegate>";
		}
	}
}
