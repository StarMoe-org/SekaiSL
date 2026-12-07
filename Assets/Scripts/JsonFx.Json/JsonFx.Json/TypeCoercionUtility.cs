using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;

namespace JsonFx.Json
{
	internal class TypeCoercionUtility
	{
		private global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Collections.Generic.Dictionary<string, global::System.Reflection.MemberInfo>> memberMapCache;

		private bool allowNullValueTypes = true;

		private global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Collections.Generic.Dictionary<string, global::System.Reflection.MemberInfo>> MemberMapCache
		{
			get
			{
				global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Collections.Generic.Dictionary<string, global::System.Reflection.MemberInfo>> dictionary = memberMapCache;
				if (dictionary == null)
				{
					memberMapCache = new global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Collections.Generic.Dictionary<string, global::System.Reflection.MemberInfo>>();
					dictionary = memberMapCache;
				}
				return dictionary;
			}
		}

		internal object ProcessTypeHint(global::System.Collections.IDictionary result, string typeInfo, out global::System.Type objectType, out global::System.Collections.Generic.Dictionary<string, global::System.Reflection.MemberInfo> memberMap)
		{
			if (!string.IsNullOrEmpty(typeInfo))
			{
				global::System.Type type = global::System.Type.GetType(typeInfo, throwOnError: false);
				if (type is null)
				{
					objectType = null;
					memberMap = null;
					return result;
				}
				objectType = type;
				return CoerceType(type, result, out memberMap);
			}
			objectType = null;
			memberMap = null;
			return result;
		}

		internal object InstantiateObject(global::System.Type objectType, out global::System.Collections.Generic.Dictionary<string, global::System.Reflection.MemberInfo> memberMap)
		{
			string fullName;
			string format;
			if (!objectType.IsInterface)
			{
				if (objectType.IsAbstract)
				{
					fullName = objectType.FullName;
					format = "Interfaces, Abstract classes, and unsupported ValueTypes cannot be deserialized. ({0})";
				}
				else if (objectType.IsValueType)
				{
					fullName = objectType.FullName;
					format = "Interfaces, Abstract classes, and unsupported ValueTypes cannot be deserialized. ({0})";
				}
				else
				{
					global::System.Reflection.ConstructorInfo constructor = objectType.GetConstructor(global::System.Type.EmptyTypes);
					if (constructor is not null)
					{
						object result;
						try
						{
							result = constructor.Invoke(null);
						}
						catch (global::System.Exception innerException)
						{
							if (innerException is global::System.Reflection.TargetInvocationException)
							{
								string message;
								if (((global::System.Reflection.TargetInvocationException)innerException).InnerException == null)
								{
									message = "Error instantiating " + objectType.FullName;
								}
								else
								{
									message = ((global::System.Reflection.TargetInvocationException)innerException).InnerException.Message;
									innerException = ((global::System.Reflection.TargetInvocationException)innerException).InnerException;
								}
								throw new JsonTypeCoercionException(message, innerException);
							}
							throw innerException;
						}
						if (typeof(global::System.Collections.IDictionary).IsAssignableFrom(objectType))
						{
							memberMap = null;
						}
						else
						{
							memberMap = CreateMemberMap(objectType);
						}
						return result;
					}
					fullName = objectType.FullName;
					format = "Only objects with default constructors can be deserialized. ({0})";
				}
			}
			else
			{
				fullName = objectType.FullName;
				format = "Interfaces, Abstract classes, and unsupported ValueTypes cannot be deserialized. ({0})";
			}
			throw new JsonTypeCoercionException(string.Format(format, fullName));
		}

		private global::System.Collections.Generic.Dictionary<string, global::System.Reflection.MemberInfo> CreateMemberMap(global::System.Type objectType)
		{
			if (MemberMapCache.ContainsKey(objectType))
			{
				return MemberMapCache[objectType];
			}
			global::System.Collections.Generic.Dictionary<string, global::System.Reflection.MemberInfo> dictionary = new global::System.Collections.Generic.Dictionary<string, global::System.Reflection.MemberInfo>();
			global::System.Reflection.PropertyInfo[] properties = objectType.GetProperties();
			if (properties.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::System.Reflection.PropertyInfo propertyInfo = properties[(nint)num];
					if (propertyInfo.CanRead && propertyInfo.CanWrite && !JsonIgnoreAttribute.IsJsonIgnore(propertyInfo))
					{
						string text = JsonNameAttribute.GetJsonName(propertyInfo);
						if (string.IsNullOrEmpty(text))
						{
							text = propertyInfo.Name;
						}
						dictionary[text] = propertyInfo;
					}
					if (num2 + 1 >= properties.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			global::System.Reflection.FieldInfo[] fields = objectType.GetFields();
			if (fields.Length >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					global::System.Reflection.FieldInfo fieldInfo = fields[(nint)num3];
					if (fieldInfo.IsPublic && !JsonIgnoreAttribute.IsJsonIgnore(fieldInfo))
					{
						string text2 = JsonNameAttribute.GetJsonName(fieldInfo);
						if (string.IsNullOrEmpty(text2))
						{
							text2 = fieldInfo.Name;
						}
						dictionary[text2] = fieldInfo;
					}
					if (num4 + 1 >= fields.Length)
					{
						break;
					}
					num3 = (uint)(num4 + 1);
					num4++;
				}
				MemberMapCache[objectType] = dictionary;
				return dictionary;
			}
			MemberMapCache[objectType] = dictionary;
			return dictionary;
		}

		internal static global::System.Type GetMemberInfo(global::System.Collections.Generic.Dictionary<string, global::System.Reflection.MemberInfo> memberMap, string memberName, out global::System.Reflection.MemberInfo memberInfo)
		{
			if (memberMap != null)
			{
				if (!memberMap.ContainsKey(memberName))
				{
					memberInfo = null;
					return null;
				}
				memberInfo = memberMap[memberName];
				global::System.Reflection.MemberInfo memberInfo2 = memberInfo;
				if (memberInfo2 is null)
				{
					memberInfo = null;
					return null;
				}
				if (memberInfo2 is global::System.Reflection.PropertyInfo)
				{
					return (memberInfo2 as global::System.Reflection.PropertyInfo).PropertyType;
				}
				if (!(memberInfo2 is global::System.Reflection.FieldInfo))
				{
					memberInfo = null;
					return null;
				}
				return (memberInfo2 as global::System.Reflection.FieldInfo).FieldType;
			}
			memberInfo = null;
			return null;
		}

		internal void SetMemberValue(object result, global::System.Type memberType, global::System.Reflection.MemberInfo memberInfo, object value)
		{
			if (memberInfo is null)
			{
				return;
			}
			if (memberInfo is global::System.Reflection.PropertyInfo)
			{
				global::System.Reflection.PropertyInfo propertyInfo = memberInfo as global::System.Reflection.PropertyInfo;
				object value2 = CoerceType(memberType, value);
				if (!(memberInfo is global::System.Reflection.PropertyInfo))
				{
					throw new global::System.InvalidCastException();
				}
				global::System.Reflection.PropertyInfo propertyInfo2 = memberInfo as global::System.Reflection.PropertyInfo;
				propertyInfo.SetValue(result, value2, null);
			}
			else if (memberInfo is global::System.Reflection.FieldInfo)
			{
				global::System.Reflection.FieldInfo fieldInfo = memberInfo as global::System.Reflection.FieldInfo;
				object value3 = CoerceType(memberType, value);
				if (!(memberInfo is global::System.Reflection.FieldInfo))
				{
					throw new global::System.InvalidCastException();
				}
				global::System.Reflection.FieldInfo fieldInfo2 = memberInfo as global::System.Reflection.FieldInfo;
				fieldInfo.SetValue(result, value3);
			}
		}

		internal object CoerceType(global::System.Type targetType, object value)
		{
			bool flag = IsNullable(targetType);
			JsonTypeCoercionException ex;
			if (value != null)
			{
				global::System.Type type;
				global::System.Type type2;
				bool flag2;
				if (flag)
				{
					global::System.Type[] genericArguments = targetType.GetGenericArguments();
					if (genericArguments.Length == 1)
					{
						type = genericArguments[0];
						type2 = value.GetType();
						flag2 = type.IsAssignableFrom(type2);
					}
					else
					{
						type2 = value.GetType();
						flag2 = targetType.IsAssignableFrom(type2);
						type = targetType;
					}
				}
				else
				{
					type2 = value.GetType();
					flag2 = targetType.IsAssignableFrom(type2);
					type = targetType;
				}
				if (flag2)
				{
					return value;
				}
				if (type.IsEnum)
				{
					if (!(value is string))
					{
						return global::System.Enum.ToObject(type, CoerceType(global::System.Enum.GetUnderlyingType(type), value));
					}
					string text = value as string;
					if (!global::System.Enum.IsDefined(type, text))
					{
						global::System.Reflection.FieldInfo[] fields = type.GetFields();
						if (fields.Length >= 1)
						{
							long num = 0L;
							while (true)
							{
								global::System.Reflection.FieldInfo fieldInfo = fields[(nint)num];
								string jsonName = JsonNameAttribute.GetJsonName(fieldInfo);
								if (!(value is string))
								{
									throw new global::System.InvalidCastException();
								}
								if (!text.Equals(jsonName))
								{
									if (num + 1L >= fields.Length)
									{
										break;
									}
									num++;
									continue;
								}
								text = fieldInfo.Name;
								break;
							}
						}
					}
					if (text != null && !(text is string))
					{
						throw new global::System.InvalidCastException();
					}
					return global::System.Enum.Parse(type, text as string);
				}
				if (value is global::System.Collections.IDictionary)
				{
					if (!(value is global::System.Collections.IDictionary value2))
					{
						throw new global::System.InvalidCastException();
					}
					global::System.Collections.Generic.Dictionary<string, global::System.Reflection.MemberInfo> memberMap;
					return CoerceType(type, value2, out memberMap);
				}
				if (typeof(global::System.Collections.IEnumerable).IsAssignableFrom(type) && typeof(global::System.Collections.IEnumerable).IsAssignableFrom(type2))
				{
					if (!(value is global::System.Collections.IEnumerable value3))
					{
						throw new global::System.InvalidCastException();
					}
					return CoerceList(type, type2, value3);
				}
				if (!(value is string))
				{
					if ((object)type == typeof(global::System.TimeSpan))
					{
						object obj = CoerceType(typeof(long), value);
						if (obj == null)
						{
							throw new global::System.NullReferenceException();
						}
						return new global::System.TimeSpan((long)obj);
					}
				}
				else
				{
					string text2 = value as string;
					if ((object)type != typeof(global::System.DateTime))
					{
						if ((object)type == typeof(global::System.Guid))
						{
							if (!(value is string))
							{
								throw new global::System.InvalidCastException();
							}
							global::System.Guid guid = default;
							return new global::System.Guid(text2);
						}
						if ((object)type != typeof(char))
						{
							if ((object)type != typeof(global::System.Uri))
							{
								if ((object)type == typeof(global::System.Version))
								{
									if (!(value is string))
									{
										throw new global::System.InvalidCastException();
									}
									return new global::System.Version(text2);
								}
							}
							else
							{
								if (!(value is string))
								{
									throw new global::System.InvalidCastException();
								}
								if (global::System.Uri.TryCreate(text2, global::System.UriKind.RelativeOrAbsolute, out var result))
								{
									return result;
								}
							}
						}
						else
						{
							if (!(value is string))
							{
								throw new global::System.InvalidCastException();
							}
							if (text2.Length == 1)
							{
								return text2[0];
							}
						}
					}
					else
					{
						global::System.Globalization.DateTimeFormatInfo invariantInfo = global::System.Globalization.DateTimeFormatInfo.InvariantInfo;
						if (!(value is string))
						{
							throw new global::System.InvalidCastException();
						}
						if (global::System.DateTime.TryParse(text2, invariantInfo, global::System.Globalization.DateTimeStyles.AllowWhiteSpaces | global::System.Globalization.DateTimeStyles.NoCurrentDateDefault | global::System.Globalization.DateTimeStyles.RoundtripKind, out var result2))
						{
							return result2;
						}
					}
				}
				global::System.ComponentModel.TypeConverter converter = global::System.ComponentModel.TypeDescriptor.GetConverter(type);
				if (converter.CanConvertFrom(type2))
				{
					return converter.ConvertFrom(value);
				}
				global::System.ComponentModel.TypeConverter converter2 = global::System.ComponentModel.TypeDescriptor.GetConverter(type2);
				if (converter2.CanConvertTo(type))
				{
					return converter2.ConvertTo(value, type);
				}
				try
				{
					return global::System.Convert.ChangeType(value, type);
				}
				catch (global::System.Exception innerException)
				{
					ex = new JsonTypeCoercionException($"Error converting {value.GetType().FullName} to {type.FullName}", innerException);
				}
			}
			else
			{
				if (allowNullValueTypes)
				{
					return null;
				}
				if (!targetType.IsValueType)
				{
					return null;
				}
				if (flag)
				{
					return null;
				}
				ex = new JsonTypeCoercionException($"{targetType.FullName} does not accept null as a value");
			}
			throw ex;
		}

		private object CoerceType(global::System.Type targetType, global::System.Collections.IDictionary value, out global::System.Collections.Generic.Dictionary<string, global::System.Reflection.MemberInfo> memberMap)
		{
			object result = InstantiateObject(targetType, out memberMap);
			if (memberMap != null)
			{
				foreach (object key in value.Keys)
				{
					SetMemberValue(memberType: GetMemberInfo(memberMap, (key == null) ? null : (key as string), out var memberInfo), value: value[key], result: result, memberInfo: memberInfo);
				}
				return result;
			}
			return result;
		}

		private object CoerceList(global::System.Type targetType, global::System.Type arrayType, global::System.Collections.IEnumerable value)
		{
			if (targetType.IsArray)
			{
				return CoerceArray(targetType.GetElementType(), value);
			}
			global::System.Reflection.ConstructorInfo[] constructors = targetType.GetConstructors();
			global::System.Reflection.ConstructorInfo constructorInfo;
			if (constructors.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				constructorInfo = null;
				while (true)
				{
					global::System.Reflection.ConstructorInfo constructorInfo2 = constructors[(nint)num];
					global::System.Reflection.ParameterInfo[] parameters = constructorInfo2.GetParameters();
					switch (parameters.Length)
					{
					case 1:
						if (!parameters[0].ParameterType.IsAssignableFrom(arrayType))
						{
							break;
						}
						try
						{
							return constructorInfo2.Invoke(new object[1] { value });
						}
						catch (global::System.Exception ex)
						{
							if (ex is object)
							{
								break;
							}
							throw ex;
						}
					case 0:
						constructorInfo = constructorInfo2;
						break;
					}
					if (num2 + 1 >= constructors.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			else
			{
				constructorInfo = null;
			}
			global::System.Exception ex3;
			string message;
			if (constructorInfo is not null)
			{
				object obj;
				string fullName;
				string text;
				try
				{
					obj = constructorInfo.Invoke(null);
				}
				catch (global::System.Exception ex2)
				{
					ex3 = ex2;
					if (ex3 is global::System.Reflection.TargetInvocationException)
					{
						if (((global::System.Reflection.TargetInvocationException)ex3).InnerException != null)
						{
							goto IL_0531;
						}
						fullName = targetType.FullName;
						text = "Error instantiating ";
						message = text + fullName;
						throw new JsonTypeCoercionException(message, ex3);
					}
					throw ex3;
				}
				global::System.Reflection.MethodInfo method = targetType.GetMethod("AddRange");
				if (method is not null)
				{
					global::System.Reflection.ParameterInfo[] parameters2 = method.GetParameters();
					if (parameters2 != null && parameters2.Length == 1)
					{
						global::System.Type parameterType = parameters2[0].ParameterType;
						if (parameterType is not null && parameterType.IsAssignableFrom(arrayType))
						{
							try
							{
								object obj2 = method.Invoke(obj, new object[1] { value });
								return obj;
							}
							catch (global::System.Exception ex4)
							{
								ex3 = ex4;
								if (!(ex3 is global::System.Reflection.TargetInvocationException))
								{
									throw ex3;
								}
								if (((global::System.Reflection.TargetInvocationException)ex3).InnerException == null)
								{
									fullName = targetType.FullName;
									text = "Error calling AddRange on ";
									message = text + fullName;
									throw new JsonTypeCoercionException(message, ex3);
								}
							}
							goto IL_0531;
						}
					}
				}
				global::System.Reflection.MethodInfo method2 = targetType.GetMethod("Add");
				if (method2 is not null)
				{
					global::System.Reflection.ParameterInfo[] parameters3 = method2.GetParameters();
					if (parameters3 != null && parameters3.Length == 1)
					{
						global::System.Type parameterType2 = parameters3[0].ParameterType;
						if (parameterType2 is not null)
						{
							foreach (object item in value)
							{
								try
								{
									object obj3 = method2.Invoke(obj, new object[1] { CoerceType(parameterType2, item) });
								}
								catch (global::System.Exception ex5)
								{
									if (ex5 is global::System.Reflection.TargetInvocationException)
									{
										global::System.Exception innerException = ((global::System.Reflection.TargetInvocationException)ex5).InnerException;
										if (innerException == null)
										{
											throw new JsonTypeCoercionException("Error calling Add on " + targetType.FullName, ex5);
										}
										throw new JsonTypeCoercionException(innerException.Message, ((global::System.Reflection.TargetInvocationException)ex5).InnerException);
									}
									throw ex5;
								}
							}
							return obj;
						}
					}
				}
				try
				{
					return global::System.Convert.ChangeType(value, targetType);
				}
				catch (global::System.Exception ex6)
				{
					ex3 = ex6;
					message = $"Error converting {value.GetType().FullName} to {targetType.FullName}";
				}
				throw new JsonTypeCoercionException(message, ex3);
			}
			throw new JsonTypeCoercionException($"Only objects with default constructors can be deserialized. ({targetType.FullName})");
			IL_0531:
			message = ex3.InnerException.Message;
			ex3 = ex3.InnerException;
			throw new JsonTypeCoercionException(message, ex3);
		}

		private global::System.Array CoerceArray(global::System.Type elementType, global::System.Collections.IEnumerable value)
		{
			global::System.Collections.ArrayList arrayList = new global::System.Collections.ArrayList();
			foreach (object item in value)
			{
				int num = arrayList.Add(CoerceType(elementType, item));
			}
			return arrayList.ToArray(elementType);
		}

		private static bool IsNullable(global::System.Type type)
		{
			if (type.IsGenericType)
			{
				return (object)typeof(global::System.Nullable<>) == type.GetGenericTypeDefinition();
			}
			return false;
		}
	}
}
