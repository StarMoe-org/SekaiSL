using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using MessagePack.Formatters;

namespace MessagePack.Internal
{
	internal static class DynamicGenericResolverGetFormatterHelper
	{
		private static readonly global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Type> formatterMap = new global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Type>
		{
			{
				typeof(global::System.Collections.Generic.List<>),
				typeof(global::MessagePack.Formatters.ListFormatter<>)
			},
			{
				typeof(global::System.Collections.Generic.LinkedList<>),
				typeof(global::MessagePack.Formatters.LinkedListFormatter<>)
			},
			{
				typeof(global::System.Collections.Generic.Queue<>),
				typeof(global::MessagePack.Formatters.QeueueFormatter<>)
			},
			{
				typeof(global::System.Collections.Generic.Stack<>),
				typeof(global::MessagePack.Formatters.StackFormatter<>)
			},
			{
				typeof(global::System.Collections.Generic.HashSet<>),
				typeof(global::MessagePack.Formatters.HashSetFormatter<>)
			},
			{
				typeof(global::System.Collections.ObjectModel.ReadOnlyCollection<>),
				typeof(global::MessagePack.Formatters.ReadOnlyCollectionFormatter<>)
			},
			{
				typeof(global::System.Collections.Generic.IList<>),
				typeof(global::MessagePack.Formatters.InterfaceListFormatter<>)
			},
			{
				typeof(global::System.Collections.Generic.ICollection<>),
				typeof(global::MessagePack.Formatters.InterfaceCollectionFormatter<>)
			},
			{
				typeof(global::System.Collections.Generic.IEnumerable<>),
				typeof(global::MessagePack.Formatters.InterfaceEnumerableFormatter<>)
			},
			{
				typeof(global::System.Collections.Generic.Dictionary<, >),
				typeof(global::MessagePack.Formatters.DictionaryFormatter<, >)
			},
			{
				typeof(global::System.Collections.Generic.IDictionary<, >),
				typeof(global::MessagePack.Formatters.InterfaceDictionaryFormatter<, >)
			},
			{
				typeof(global::System.Collections.Generic.SortedDictionary<, >),
				typeof(global::MessagePack.Formatters.SortedDictionaryFormatter<, >)
			},
			{
				typeof(global::System.Collections.Generic.SortedList<, >),
				typeof(global::MessagePack.Formatters.SortedListFormatter<, >)
			},
			{
				typeof(global::System.Linq.ILookup<, >),
				typeof(global::MessagePack.Formatters.InterfaceLookupFormatter<, >)
			},
			{
				typeof(global::System.Linq.IGrouping<, >),
				typeof(global::MessagePack.Formatters.InterfaceGroupingFormatter<, >)
			}
		};

		internal static object GetFormatter(global::System.Type t)
		{
			global::System.Reflection.TypeInfo typeInfo = t.GetTypeInfo();
			global::System.Type typeFromHandle;
			global::System.Type[] array;
			global::System.Type type;
			if (t.IsArray)
			{
				int arrayRank = t.GetArrayRank();
				if ((uint)(arrayRank + -1) > 3u)
				{
					return null;
				}
				global::System.RuntimeTypeHandle handle;
				switch (arrayRank + -1)
				{
				case 3:
					handle = typeof(global::MessagePack.Formatters.FourDimentionalArrayFormatter<>).TypeHandle;
					break;
				case 2:
					handle = typeof(global::MessagePack.Formatters.ThreeDimentionalArrayFormatter<>).TypeHandle;
					break;
				case 1:
					handle = typeof(global::MessagePack.Formatters.TwoDimentionalArrayFormatter<>).TypeHandle;
					break;
				default:
					if (t.GetElementType() == typeof(byte))
					{
						return global::MessagePack.Formatters.ByteArrayFormatter.Instance;
					}
					handle = typeof(global::MessagePack.Formatters.ArrayFormatter<>).TypeHandle;
					break;
				}
				typeFromHandle = global::System.Type.GetTypeFromHandle(handle);
				array = new global::System.Type[1];
				type = t.GetElementType();
				if (type is null)
				{
					array[0] = null;
					return global::System.Activator.CreateInstance(typeFromHandle.MakeGenericType(array));
				}
			}
			else
			{
				if (typeInfo.IsGenericType)
				{
					global::System.Type genericTypeDefinition = typeInfo.GetGenericTypeDefinition();
					bool flag = genericTypeDefinition.GetTypeInfo().IsNullable();
					global::System.Type type2 = (flag ? typeInfo.GenericTypeArguments[0] : null);
					global::System.Type genericType;
					global::System.Type[] array2;
					object[] arguments;
					if (genericTypeDefinition == typeof(global::System.Collections.Generic.KeyValuePair<, >))
					{
						genericType = typeof(global::MessagePack.Formatters.KeyValuePairFormatter<, >);
						array2 = typeInfo.GenericTypeArguments;
						arguments = global::System.Array.Empty<object>();
						return CreateInstance(genericType, array2, arguments);
					}
					if (!flag || !type2.GetTypeInfo().IsConstructedGenericType() || !(type2.GetGenericTypeDefinition() == typeof(global::System.Collections.Generic.KeyValuePair<, >)))
					{
						if (genericTypeDefinition == typeof(global::System.ArraySegment<>))
						{
							if (typeInfo.GenericTypeArguments[0] == typeof(byte))
							{
								return global::MessagePack.Formatters.ByteArraySegmentFormatter.Instance;
							}
							genericType = typeof(global::MessagePack.Formatters.ArraySegmentFormatter<>);
							array2 = typeInfo.GenericTypeArguments;
							arguments = global::System.Array.Empty<object>();
							return CreateInstance(genericType, array2, arguments);
						}
						if (!flag || !type2.GetTypeInfo().IsConstructedGenericType() || !(type2.GetGenericTypeDefinition() == typeof(global::System.ArraySegment<>)))
						{
							if (formatterMap.TryGetValue(genericTypeDefinition, out var value))
							{
								array2 = typeInfo.GenericTypeArguments;
								genericType = value;
								arguments = global::System.Array.Empty<object>();
								return CreateInstance(genericType, array2, arguments);
							}
							if (typeInfo.GenericTypeArguments.Length == 1 && typeInfo.ImplementedInterfaces.Any((global::System.Type x) => x.GetTypeInfo().IsConstructedGenericType() && x.GetGenericTypeDefinition() == typeof(global::System.Collections.Generic.ICollection<>)) && typeInfo.DeclaredConstructors.Any((global::System.Reflection.ConstructorInfo x) => x.GetParameters().Length == 0))
							{
								global::System.Type type3 = typeInfo.GenericTypeArguments[0];
								genericType = typeof(global::MessagePack.Formatters.GenericCollectionFormatter<, >);
								array2 = new global::System.Type[2];
								if (type3 is null || type3 is global::System.Type)
								{
									array2[0] = type3;
									if (t is global::System.Type)
									{
										array2[1] = t;
										arguments = global::System.Array.Empty<object>();
										return CreateInstance(genericType, array2, arguments);
									}
								}
							}
							else
							{
								if (typeInfo.GenericTypeArguments.Length != 2)
								{
									return null;
								}
								if (!typeInfo.ImplementedInterfaces.Any((global::System.Type x) => x.GetTypeInfo().IsConstructedGenericType() && x.GetGenericTypeDefinition() == typeof(global::System.Collections.Generic.IDictionary<, >)))
								{
									return null;
								}
								if (!typeInfo.DeclaredConstructors.Any((global::System.Reflection.ConstructorInfo x) => x.GetParameters().Length == 0))
								{
									return null;
								}
								global::System.Type type5 = typeInfo.GenericTypeArguments[0];
								global::System.Type type6 = typeInfo.GenericTypeArguments[1];
								genericType = typeof(global::MessagePack.Formatters.GenericDictionaryFormatter<, , >);
								array2 = new global::System.Type[3];
								if (type5 is null || type5 is global::System.Type)
								{
									array2[0] = type5;
									if (type6 is null || type6 is global::System.Type)
									{
										array2[1] = type6;
										if (t is global::System.Type)
										{
											array2[2] = t;
											arguments = global::System.Array.Empty<object>();
											return CreateInstance(genericType, array2, arguments);
										}
									}
								}
							}
							throw new global::System.ArrayTypeMismatchException();
						}
						if (type2 == typeof(global::System.ArraySegment<byte>))
						{
							return new global::MessagePack.Formatters.StaticNullableFormatter<global::System.ArraySegment<byte>>(global::MessagePack.Formatters.ByteArraySegmentFormatter.Instance);
						}
					}
					genericType = typeof(global::MessagePack.Formatters.NullableFormatter<>);
					array2 = new global::System.Type[1];
					if (!(type2 is global::System.Type))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array2[0] = type2;
					arguments = global::System.Array.Empty<object>();
					return CreateInstance(genericType, array2, arguments);
				}
				if (t == typeof(global::System.Collections.IList))
				{
					return global::MessagePack.Formatters.NonGenericInterfaceListFormatter.Instance;
				}
				if (t == typeof(global::System.Collections.IDictionary))
				{
					return global::MessagePack.Formatters.NonGenericInterfaceDictionaryFormatter.Instance;
				}
				global::System.RuntimeTypeHandle handle2;
				if (typeof(global::System.Collections.IList).GetTypeInfo().IsAssignableFrom(typeInfo) && typeInfo.DeclaredConstructors.Any((global::System.Reflection.ConstructorInfo x) => x.GetParameters().Length == 0))
				{
					handle2 = typeof(global::MessagePack.Formatters.NonGenericListFormatter<>).TypeHandle;
				}
				else
				{
					if (!typeof(global::System.Collections.IDictionary).GetTypeInfo().IsAssignableFrom(typeInfo))
					{
						return null;
					}
					if (!typeInfo.DeclaredConstructors.Any((global::System.Reflection.ConstructorInfo x) => x.GetParameters().Length == 0))
					{
						return null;
					}
					handle2 = typeof(global::MessagePack.Formatters.NonGenericDictionaryFormatter<>).TypeHandle;
				}
				typeFromHandle = global::System.Type.GetTypeFromHandle(handle2);
				array = new global::System.Type[1];
				type = t;
			}
			object obj = type;
			if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
			{
				throw new global::System.ArrayTypeMismatchException();
			}
			array[0] = type;
			return global::System.Activator.CreateInstance(typeFromHandle.MakeGenericType(array));
		}

		private static object CreateInstance(global::System.Type genericType, global::System.Type[] genericTypeArguments, params object[] arguments)
		{
			return global::System.Activator.CreateInstance(genericType.MakeGenericType(genericTypeArguments), arguments);
		}
	}
}
