using System;
using System.Collections.Generic;
using UnityEngine;

namespace CP.Serialize
{
	public class SerializableValueTypeDefinition
	{
		public SerializableValueType _valueType = SerializableValueType.Invalid;

		public global::System.Type _type;

		private static global::System.Collections.Generic.Dictionary<int, byte> _valueTypeCache = new global::System.Collections.Generic.Dictionary<int, byte>();

		private static readonly SerializableValueTypeDefinition[] ValueTypes = new SerializableValueTypeDefinition[18]
		{
			new SerializableValueTypeDefinition(SerializableValueType.Byte, typeof(byte)),
			new SerializableValueTypeDefinition(SerializableValueType.Short, typeof(short)),
			new SerializableValueTypeDefinition(SerializableValueType.Int, typeof(int)),
			new SerializableValueTypeDefinition(SerializableValueType.UInt, typeof(uint)),
			new SerializableValueTypeDefinition(SerializableValueType.Long, typeof(long)),
			new SerializableValueTypeDefinition(SerializableValueType.Bool, typeof(bool)),
			new SerializableValueTypeDefinition(SerializableValueType.Float, typeof(float)),
			new SerializableValueTypeDefinition(SerializableValueType.Double, typeof(double)),
			new SerializableValueTypeDefinition(SerializableValueType.String, typeof(string)),
			new SerializableValueTypeDefinition(SerializableValueType.ByteArray, typeof(byte[])),
			new SerializableValueTypeDefinition(SerializableValueType.IntArray, typeof(int[])),
			new SerializableValueTypeDefinition(SerializableValueType.LongArray, typeof(long[])),
			new SerializableValueTypeDefinition(SerializableValueType.Vector3, typeof(global::UnityEngine.Vector3)),
			new SerializableValueTypeDefinition(SerializableValueType.Quaternion, typeof(global::UnityEngine.Quaternion)),
			new SerializableValueTypeDefinition(SerializableValueType.DictionaryStrObj, typeof(global::System.Collections.Generic.Dictionary<string, object>)),
			new SerializableValueTypeDefinition(SerializableValueType.DictionaryIntObj, typeof(global::System.Collections.Generic.Dictionary<int, object>)),
			new SerializableValueTypeDefinition(SerializableValueType.DictionaryIntInt, typeof(global::System.Collections.Generic.Dictionary<int, int>)),
			new SerializableValueTypeDefinition(SerializableValueType.Objects, typeof(object[]))
		};

		private static readonly global::System.Collections.Generic.Dictionary<string, byte> ValueTypeDictionary = new global::System.Collections.Generic.Dictionary<string, byte>
		{
			{
				ValueTypes[0]._type.FullName,
				0
			},
			{
				ValueTypes[17]._type.FullName,
				17
			},
			{
				ValueTypes[1]._type.FullName,
				1
			},
			{
				ValueTypes[2]._type.FullName,
				2
			},
			{
				ValueTypes[3]._type.FullName,
				3
			},
			{
				ValueTypes[4]._type.FullName,
				4
			},
			{
				ValueTypes[5]._type.FullName,
				5
			},
			{
				ValueTypes[6]._type.FullName,
				6
			},
			{
				ValueTypes[7]._type.FullName,
				7
			},
			{
				ValueTypes[8]._type.FullName,
				8
			},
			{
				ValueTypes[14]._type.FullName,
				14
			},
			{
				ValueTypes[15]._type.FullName,
				15
			},
			{
				ValueTypes[9]._type.FullName,
				9
			},
			{
				ValueTypes[10]._type.FullName,
				10
			},
			{
				ValueTypes[11]._type.FullName,
				11
			},
			{
				ValueTypes[12]._type.FullName,
				12
			},
			{
				ValueTypes[16]._type.FullName,
				16
			},
			{
				ValueTypes[13]._type.FullName,
				13
			}
		};

		private static readonly global::System.Collections.Generic.Dictionary<string, int> MyNamespaces = new global::System.Collections.Generic.Dictionary<string, int>
		{
			{ "CP", 0 },
			{ "Sekai", 1 }
		};

		public SerializableValueTypeDefinition(SerializableValueType valueType, global::System.Type type)
		{
			_valueType = valueType;
			_type = type;
		}

		public static byte GetValueType(global::System.Type type, object obj)
		{
			int hashCode = type.GetHashCode();
			if (_valueTypeCache.ContainsKey(hashCode))
			{
				return _valueTypeCache[hashCode];
			}
			string fullName = type.FullName;
			if (ValueTypeDictionary.TryGetValue(fullName, out var value))
			{
				_valueTypeCache.Add(hashCode, value);
				return value;
			}
			try
			{
				if (type.IsEnum && global::System.Enum.IsDefined(type, obj))
				{
					_valueTypeCache.Add(hashCode, 254);
					return 254;
				}
			}
			catch (global::System.Exception)
			{
			}
			_valueTypeCache.Add(hashCode, byte.MaxValue);
			return byte.MaxValue;
		}

		public static string GetEnumTypeName(global::System.Type type)
		{
			if (MyNamespaces.ContainsKey(type.Namespace))
			{
				return type.FullName;
			}
			return type.AssemblyQualifiedName;
		}
	}
}
