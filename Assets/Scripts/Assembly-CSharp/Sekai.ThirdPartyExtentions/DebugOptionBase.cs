using System;
using System.Collections.Generic;
using System.Reflection;
using Beebyte.Obfuscator;

using UnityEngine;

namespace Sekai.ThirdPartyExtentions
{
	[global::Beebyte.Obfuscator.SkipAttribute]
	public abstract class DebugOptionBase<T> where T : class, new()
	{
		private static T _current;

		private string _propertyPrefix = "";

		private global::System.Collections.Generic.Dictionary<string, global::System.Reflection.PropertyInfo> _properties = new global::System.Collections.Generic.Dictionary<string, global::System.Reflection.PropertyInfo>();

		private bool _lockPropertyExport;

		private static readonly int TYPE_BYTE = typeof(byte).GetHashCode();

		private static readonly int TYPE_INT = typeof(int).GetHashCode();

		private static readonly int TYPE_UINT = typeof(uint).GetHashCode();

		private static readonly int TYPE_LONG = typeof(long).GetHashCode();

		private static readonly int TYPE_ULONG = typeof(ulong).GetHashCode();

		private static readonly int TYPE_BOOL = typeof(bool).GetHashCode();

		private static readonly int TYPE_FLOAT = typeof(float).GetHashCode();

		private static readonly int TYPE_DOUBLE = typeof(double).GetHashCode();

		private static readonly int TYPE_STRING = typeof(string).GetHashCode();

		

		public static T Current
		{
			get
			{
				T val = _current;
				if (val == null)
				{
					val = (_current = new T());
				}
				return val;
			}
		}

		protected virtual global::System.Collections.Generic.List<string> PropertySaveList => null;

		public DebugOptionBase()
		{
			InitProperty();
		}

		protected void InitProperty()
		{
			global::System.Collections.Generic.List<string> propertySaveList = PropertySaveList;
			if (propertySaveList == null)
			{
				return;
			}
			global::System.Type typeFromHandle = typeof(T);
			_propertyPrefix = typeFromHandle.Name + ".";
			_properties.Clear();
			if (propertySaveList.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					global::System.Reflection.PropertyInfo property = typeFromHandle.GetProperty(propertySaveList[num]);
					if (!(property == null))
					{
						_properties[propertySaveList[num]] = property;
					}
					if (num + 1 >= propertySaveList.Count)
					{
						break;
					}
					num++;
				}
				ImportProperty();
			}
			else
			{
				ImportProperty();
			}
		}

		private void ImportProperty()
		{
			global::System.Collections.Generic.List<string> propertySaveList = PropertySaveList;
			if (propertySaveList == null || propertySaveList.Count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				string name = propertySaveList[num];
				_lockPropertyExport = true;
				ImportPropertyValue(name);
				_lockPropertyExport = false;
				if (num + 1 >= propertySaveList.Count)
				{
					break;
				}
				num++;
			}
		}

		private void ImportProperty(string name)
		{
			_lockPropertyExport = true;
			ImportPropertyValue(name);
			_lockPropertyExport = false;
		}

		private void ImportPropertyValue(string name)
		{
			if (!_properties.TryGetValue(name, out var value))
			{
				return;
			}
			string key = _propertyPrefix + name;
			if (!global::UnityEngine.PlayerPrefs.HasKey(key))
			{
				return;
			}
			string text = global::UnityEngine.PlayerPrefs.GetString(key, "");
			object obj;
			if (value.PropertyType.IsEnum)
			{
				if (int.TryParse(text, out var result))
				{
					obj = global::System.Enum.ToObject(value.PropertyType, result);
					if (obj != null)
					{
						value.SetValue(this, obj);
					}
				}
				return;
			}
			int hashCode = value.PropertyType.GetHashCode();
			if (hashCode == TYPE_BYTE)
			{
				if (!byte.TryParse(text, out var result2))
				{
					return;
				}
				obj = result2;
			}
			else if (hashCode == TYPE_INT)
			{
				if (!int.TryParse(text, out var result3))
				{
					return;
				}
				obj = result3;
			}
			else if (hashCode == TYPE_UINT)
			{
				if (!uint.TryParse(text, out var result4))
				{
					return;
				}
				obj = result4;
			}
			else if (hashCode == TYPE_LONG)
			{
				if (!long.TryParse(text, out var result5))
				{
					return;
				}
				obj = result5;
			}
			else if (hashCode == TYPE_ULONG)
			{
				if (!ulong.TryParse(text, out var result6))
				{
					return;
				}
				obj = result6;
			}
			else if (hashCode == TYPE_BOOL)
			{
				if (!bool.TryParse(text, out var result7))
				{
					return;
				}
				obj = result7;
			}
			else if (hashCode == TYPE_FLOAT)
			{
				if (!float.TryParse(text, out var result8))
				{
					return;
				}
				obj = result8;
			}
			else if (hashCode == TYPE_DOUBLE)
			{
				if (!double.TryParse(text, out var result9))
				{
					return;
				}
				obj = result9;
			}
			else
			{
				
				if (!int.TryParse(text, out var result10))
				{
					return;
				}
				object value2 = value.GetValue(this);
				if (value2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				
				
			}
			
		}

		protected void ExportProperty()
		{
			global::System.Collections.Generic.List<string> propertySaveList = PropertySaveList;
			if (propertySaveList == null || propertySaveList.Count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				ExportProperty(propertySaveList[num]);
				if (num + 1 >= propertySaveList.Count)
				{
					break;
				}
				num++;
			}
		}

		protected void ExportProperty(string name)
		{
			if (_lockPropertyExport || !_properties.TryGetValue(name, out var value))
			{
				return;
			}
			string key = _propertyPrefix + name;
			object value2 = value.GetValue(this);
			string value3;
			if (value.PropertyType.IsEnum)
			{
				if (value2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				value3 = ((int)value2).ToString();
			}
			else {
				value3 = value2.ToString();
			}
			global::UnityEngine.PlayerPrefs.SetString(key, value3);
			global::UnityEngine.PlayerPrefs.Save();
		}

		protected virtual void ResetProperty()
		{
		}
	}
}
