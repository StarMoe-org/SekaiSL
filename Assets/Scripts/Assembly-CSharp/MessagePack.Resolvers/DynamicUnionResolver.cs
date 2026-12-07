using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using MessagePack.Formatters;
using MessagePack.Internal;

namespace MessagePack.Resolvers
{
	public sealed class DynamicUnionResolver : global::MessagePack.IFormatterResolver
	{
		private static class FormatterCache<T>
		{
			public static readonly global::MessagePack.Formatters.IMessagePackFormatter<T> formatter;

			static FormatterCache()
			{
				global::System.Reflection.TypeInfo typeInfo = typeof(T).GetTypeInfo();
				object obj;
				if (typeInfo.IsNullable())
				{
					global::System.Reflection.TypeInfo typeInfo2 = typeInfo.GenericTypeArguments[0].GetTypeInfo();
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(DynamicUnionResolver).TypeHandle);
					object formatterDynamic = Instance.GetFormatterDynamic(typeInfo2.AsType());
					if (formatterDynamic == null)
					{
						return;
					}
					obj = global::System.Activator.CreateInstance(typeof(global::MessagePack.Formatters.StaticNullableFormatter<>).MakeGenericType(typeInfo2.AsType()), formatterDynamic);
				}
				else
				{
					global::System.Reflection.TypeInfo typeInfo3 = BuildType(typeof(T));
					if (typeInfo3 == null)
					{
						return;
					}
					obj = global::System.Activator.CreateInstance(typeInfo3.AsType());
				}
				global::MessagePack.Formatters.IMessagePackFormatter<T> messagePackFormatter;
				if (obj != null)
				{
					messagePackFormatter = obj as global::MessagePack.Formatters.IMessagePackFormatter<T>;
					if (messagePackFormatter == null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					messagePackFormatter = null;
				}
				formatter = messagePackFormatter;
				if (obj != null && !(obj is global::MessagePack.Formatters.IMessagePackFormatter<T>))
				{
					throw new global::System.InvalidCastException();
				}
			}
		}

		private static class MessagePackBinaryTypeInfo
		{
			public static global::System.Reflection.TypeInfo TypeInfo;

			public static global::System.Reflection.MethodInfo WriteFixedMapHeaderUnsafe;

			public static global::System.Reflection.MethodInfo WriteFixedArrayHeaderUnsafe;

			public static global::System.Reflection.MethodInfo WriteMapHeader;

			public static global::System.Reflection.MethodInfo WriteArrayHeader;

			public static global::System.Reflection.MethodInfo WritePositiveFixedIntUnsafe;

			public static global::System.Reflection.MethodInfo WriteInt32;

			public static global::System.Reflection.MethodInfo WriteBytes;

			public static global::System.Reflection.MethodInfo WriteNil;

			public static global::System.Reflection.MethodInfo ReadBytes;

			public static global::System.Reflection.MethodInfo ReadInt32;

			public static global::System.Reflection.MethodInfo ReadString;

			public static global::System.Reflection.MethodInfo IsNil;

			public static global::System.Reflection.MethodInfo ReadNextBlock;

			public static global::System.Reflection.MethodInfo WriteStringUnsafe;

			public static global::System.Reflection.MethodInfo ReadArrayHeader;

			public static global::System.Reflection.MethodInfo ReadMapHeader;

			static MessagePackBinaryTypeInfo()
			{
				TypeInfo = typeof(global::MessagePack.MessagePackBinary).GetTypeInfo();
				global::System.Type typeFromHandle = typeof(global::MessagePack.MessagePackBinary);
				global::System.Type[] array = new global::System.Type[3];
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(DynamicUnionResolver).TypeHandle);
				array[0] = refByte;
				array[1] = typeof(int);
				array[2] = typeof(int);
				WriteFixedMapHeaderUnsafe = typeFromHandle.GetRuntimeMethod("WriteFixedMapHeaderUnsafe", array);
				WriteFixedArrayHeaderUnsafe = typeof(global::MessagePack.MessagePackBinary).GetRuntimeMethod("WriteFixedArrayHeaderUnsafe", new global::System.Type[3]
				{
					refByte,
					typeof(int),
					typeof(int)
				});
				WriteMapHeader = typeof(global::MessagePack.MessagePackBinary).GetRuntimeMethod("WriteMapHeader", new global::System.Type[3]
				{
					refByte,
					typeof(int),
					typeof(int)
				});
				WriteArrayHeader = typeof(global::MessagePack.MessagePackBinary).GetRuntimeMethod("WriteArrayHeader", new global::System.Type[3]
				{
					refByte,
					typeof(int),
					typeof(int)
				});
				WritePositiveFixedIntUnsafe = typeof(global::MessagePack.MessagePackBinary).GetRuntimeMethod("WritePositiveFixedIntUnsafe", new global::System.Type[3]
				{
					refByte,
					typeof(int),
					typeof(int)
				});
				WriteInt32 = typeof(global::MessagePack.MessagePackBinary).GetRuntimeMethod("WriteInt32", new global::System.Type[3]
				{
					refByte,
					typeof(int),
					typeof(int)
				});
				WriteBytes = typeof(global::MessagePack.MessagePackBinary).GetRuntimeMethod("WriteBytes", new global::System.Type[3]
				{
					refByte,
					typeof(int),
					typeof(byte[])
				});
				WriteNil = typeof(global::MessagePack.MessagePackBinary).GetRuntimeMethod("WriteNil", new global::System.Type[2]
				{
					refByte,
					typeof(int)
				});
				ReadBytes = typeof(global::MessagePack.MessagePackBinary).GetRuntimeMethod("ReadBytes", new global::System.Type[3]
				{
					typeof(byte[]),
					typeof(int),
					DynamicUnionResolver.refInt
				});
				ReadInt32 = typeof(global::MessagePack.MessagePackBinary).GetRuntimeMethod("ReadInt32", new global::System.Type[3]
				{
					typeof(byte[]),
					typeof(int),
					DynamicUnionResolver.refInt
				});
				ReadString = typeof(global::MessagePack.MessagePackBinary).GetRuntimeMethod("ReadString", new global::System.Type[3]
				{
					typeof(byte[]),
					typeof(int),
					DynamicUnionResolver.refInt
				});
				IsNil = typeof(global::MessagePack.MessagePackBinary).GetRuntimeMethod("IsNil", new global::System.Type[2]
				{
					typeof(byte[]),
					typeof(int)
				});
				ReadNextBlock = typeof(global::MessagePack.MessagePackBinary).GetRuntimeMethod("ReadNextBlock", new global::System.Type[2]
				{
					typeof(byte[]),
					typeof(int)
				});
				WriteStringUnsafe = typeof(global::MessagePack.MessagePackBinary).GetRuntimeMethod("WriteStringUnsafe", new global::System.Type[4]
				{
					refByte,
					typeof(int),
					typeof(string),
					typeof(int)
				});
				ReadArrayHeader = typeof(global::MessagePack.MessagePackBinary).GetRuntimeMethod("ReadArrayHeader", new global::System.Type[3]
				{
					typeof(byte[]),
					typeof(int),
					DynamicUnionResolver.refInt
				});
				global::System.Type typeFromHandle2 = typeof(global::MessagePack.MessagePackBinary);
				global::System.Type[] array2 = new global::System.Type[3]
				{
					typeof(byte[]),
					typeof(int),
					null
				};
				global::System.Type refInt = DynamicUnionResolver.refInt;
				if (refInt is not null)
				{
					array2[2] = refInt;
					ReadMapHeader = typeFromHandle2.GetRuntimeMethod("ReadMapHeader", array2);
				}
				else
				{
					array2[2] = refInt;
					ReadMapHeader = typeFromHandle2.GetRuntimeMethod("ReadMapHeader", array2);
				}
			}
		}

		public static readonly DynamicUnionResolver Instance;

		private const string ModuleName = "MessagePack.Resolvers.DynamicUnionResolver";

		private static readonly global::MessagePack.Internal.DynamicAssembly assembly;

		private static readonly global::System.Text.RegularExpressions.Regex SubtractFullNameRegex;

		private static int nameSequence;

		private static readonly global::System.Type refByte;

		private static readonly global::System.Type refInt;

		private static readonly global::System.Type refKvp;

		private static readonly global::System.Reflection.MethodInfo getFormatterWithVerify;

		private static readonly global::System.Func<global::System.Type, global::System.Reflection.MethodInfo> getSerialize;

		private static readonly global::System.Func<global::System.Type, global::System.Reflection.MethodInfo> getDeserialize;

		private static readonly global::System.Reflection.FieldInfo runtimeTypeHandleEqualityComparer;

		private static readonly global::System.Reflection.ConstructorInfo intIntKeyValuePairConstructor;

		private static readonly global::System.Reflection.ConstructorInfo typeMapDictionaryConstructor;

		private static readonly global::System.Reflection.MethodInfo typeMapDictionaryAdd;

		private static readonly global::System.Reflection.MethodInfo typeMapDictionaryTryGetValue;

		private static readonly global::System.Reflection.ConstructorInfo keyMapDictionaryConstructor;

		private static readonly global::System.Reflection.MethodInfo keyMapDictionaryAdd;

		private static readonly global::System.Reflection.MethodInfo keyMapDictionaryTryGetValue;

		private static readonly global::System.Reflection.MethodInfo objectGetType;

		private static readonly global::System.Reflection.MethodInfo getTypeHandle;

		private static readonly global::System.Reflection.MethodInfo intIntKeyValuePairGetKey;

		private static readonly global::System.Reflection.MethodInfo intIntKeyValuePairGetValue;

		private static readonly global::System.Reflection.ConstructorInfo invalidOperationExceptionConstructor;

		private static readonly global::System.Reflection.ConstructorInfo objectCtor;

		private DynamicUnionResolver()
		{
		}

		static DynamicUnionResolver()
		{
			Instance = new DynamicUnionResolver();
			SubtractFullNameRegex = new global::System.Text.RegularExpressions.Regex(", Version=\\d+.\\d+.\\d+.\\d+, Culture=\\w+, PublicKeyToken=\\w+");
			nameSequence = 0;
			refByte = typeof(byte[]).MakeByRefType();
			refInt = typeof(int).MakeByRefType();
			refKvp = typeof(global::System.Collections.Generic.KeyValuePair<int, int>).MakeByRefType();
			getFormatterWithVerify = typeof(global::MessagePack.FormatterResolverExtensions).GetRuntimeMethods().First((global::System.Reflection.MethodInfo x) => x.Name == "GetFormatterWithVerify");
			getSerialize = (global::System.Type t) =>
			{
				global::System.Type typeFromHandle = typeof(global::MessagePack.Formatters.IMessagePackFormatter<>);
				global::System.Type[] array = new global::System.Type[1];
				if (t is not null && !(t is global::System.Type))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[0] = t;
				global::System.Type type = typeFromHandle.MakeGenericType(array);
				global::System.Type[] array2 = new global::System.Type[4];
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(DynamicUnionResolver).TypeHandle);
				global::System.Type type2 = refByte;
				if (type2 is not null && !(type2 is global::System.Type))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array2[0] = type2;
				global::System.Type typeFromHandle2 = typeof(int);
				if (typeFromHandle2 is not null && !(typeFromHandle2 is global::System.Type))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array2[1] = typeFromHandle2;
				if (t is not null && !(t is global::System.Type))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array2[2] = t;
				global::System.Type typeFromHandle3 = typeof(global::MessagePack.IFormatterResolver);
				if (typeFromHandle3 is not null)
				{
					if (!(typeFromHandle3 is global::System.Type))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array2[3] = typeFromHandle3;
					return type.GetRuntimeMethod("Serialize", array2);
				}
				array2[3] = typeFromHandle3;
				return type.GetRuntimeMethod("Serialize", array2);
			};
			getDeserialize = (global::System.Type t) =>
			{
				global::System.Type typeFromHandle = typeof(global::MessagePack.Formatters.IMessagePackFormatter<>);
				global::System.Type[] array = new global::System.Type[1];
				if (t is not null && !(t is global::System.Type))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[0] = t;
				global::System.Type type = typeFromHandle.MakeGenericType(array);
				global::System.Type[] array2 = new global::System.Type[4];
				global::System.Type typeFromHandle2 = typeof(byte[]);
				if (typeFromHandle2 is not null && !(typeFromHandle2 is global::System.Type))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array2[0] = typeFromHandle2;
				global::System.Type typeFromHandle3 = typeof(int);
				if (typeFromHandle3 is not null && !(typeFromHandle3 is global::System.Type))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array2[1] = typeFromHandle3;
				global::System.Type typeFromHandle4 = typeof(global::MessagePack.IFormatterResolver);
				if (typeFromHandle4 is not null && !(typeFromHandle4 is global::System.Type))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array2[2] = typeFromHandle4;
				global::System.Type type2 = refInt;
				if (type2 is not null)
				{
					if (!(type2 is global::System.Type))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array2[3] = type2;
					return type.GetRuntimeMethod("Deserialize", array2);
				}
				array2[3] = type2;
				return type.GetRuntimeMethod("Deserialize", array2);
			};
			runtimeTypeHandleEqualityComparer = typeof(global::MessagePack.Internal.RuntimeTypeHandleEqualityComparer).GetRuntimeField("Default");
			intIntKeyValuePairConstructor = typeof(global::System.Collections.Generic.KeyValuePair<int, int>).GetTypeInfo().DeclaredConstructors.First((global::System.Reflection.ConstructorInfo x) => x.GetParameters().Length == 2);
			typeMapDictionaryConstructor = typeof(global::System.Collections.Generic.Dictionary<global::System.RuntimeTypeHandle, global::System.Collections.Generic.KeyValuePair<int, int>>).GetTypeInfo().DeclaredConstructors.First((global::System.Reflection.ConstructorInfo x) =>
			{
				global::System.Reflection.ParameterInfo[] parameters = x.GetParameters();
				return parameters.Length == 2 && parameters[0].ParameterType == typeof(int);
			});
			typeMapDictionaryAdd = typeof(global::System.Collections.Generic.Dictionary<global::System.RuntimeTypeHandle, global::System.Collections.Generic.KeyValuePair<int, int>>).GetRuntimeMethod("Add", new global::System.Type[2]
			{
				typeof(global::System.RuntimeTypeHandle),
				typeof(global::System.Collections.Generic.KeyValuePair<int, int>)
			});
			typeMapDictionaryTryGetValue = typeof(global::System.Collections.Generic.Dictionary<global::System.RuntimeTypeHandle, global::System.Collections.Generic.KeyValuePair<int, int>>).GetRuntimeMethod("TryGetValue", new global::System.Type[2]
			{
				typeof(global::System.RuntimeTypeHandle),
				refKvp
			});
			keyMapDictionaryConstructor = typeof(global::System.Collections.Generic.Dictionary<int, int>).GetTypeInfo().DeclaredConstructors.First((global::System.Reflection.ConstructorInfo x) =>
			{
				global::System.Reflection.ParameterInfo[] parameters = x.GetParameters();
				return parameters.Length == 1 && parameters[0].ParameterType == typeof(int);
			});
			keyMapDictionaryAdd = typeof(global::System.Collections.Generic.Dictionary<int, int>).GetRuntimeMethod("Add", new global::System.Type[2]
			{
				typeof(int),
				typeof(int)
			});
			keyMapDictionaryTryGetValue = typeof(global::System.Collections.Generic.Dictionary<int, int>).GetRuntimeMethod("TryGetValue", new global::System.Type[2]
			{
				typeof(int),
				refInt
			});
			objectGetType = typeof(object).GetRuntimeMethod("GetType", global::System.Type.EmptyTypes);
			getTypeHandle = typeof(global::System.Type).GetRuntimeProperty("TypeHandle").GetGetMethod();
			intIntKeyValuePairGetKey = typeof(global::System.Collections.Generic.KeyValuePair<int, int>).GetRuntimeProperty("Key").GetGetMethod();
			intIntKeyValuePairGetValue = typeof(global::System.Collections.Generic.KeyValuePair<int, int>).GetRuntimeProperty("Value").GetGetMethod();
			invalidOperationExceptionConstructor = typeof(global::System.InvalidOperationException).GetTypeInfo().DeclaredConstructors.First((global::System.Reflection.ConstructorInfo x) =>
			{
				global::System.Reflection.ParameterInfo[] parameters = x.GetParameters();
				return parameters.Length == 1 && parameters[0].ParameterType == typeof(string);
			});
			objectCtor = typeof(object).GetTypeInfo().DeclaredConstructors.First((global::System.Reflection.ConstructorInfo x) => x.GetParameters().Length == 0);
			global::MessagePack.Internal.DynamicAssembly dynamicAssembly = new global::MessagePack.Internal.DynamicAssembly("MessagePack.Resolvers.DynamicUnionResolver");
			throw null;
		}

		public global::MessagePack.Formatters.IMessagePackFormatter<T> GetFormatter<T>()
		{
			return FormatterCache<T>.formatter;
		}

		private static global::System.Reflection.TypeInfo BuildType(global::System.Type type)
		{
			global::System.Reflection.TypeInfo typeInfo = type.GetTypeInfo();
			global::MessagePack.UnionAttribute[] array = (from x in typeInfo.GetCustomAttributes<global::MessagePack.UnionAttribute>()
				orderby x.Key
				select x).ToArray();
			if (array.Length != 0)
			{
				string message;
				if (!typeInfo.IsInterface && !typeInfo.IsAbstract)
				{
					message = "Union can only be interface or abstract class. Type:" + type.Name;
					throw new global::MessagePack.Internal.MessagePackDynamicUnionResolverException(message);
				}
				global::System.Collections.Generic.HashSet<int> hashSet = new global::System.Collections.Generic.HashSet<int>();
				global::System.Collections.Generic.HashSet<global::System.Type> hashSet2 = new global::System.Collections.Generic.HashSet<global::System.Type>();
				if (array.Length >= 1)
				{
					int num = 1;
					while (true)
					{
						global::MessagePack.UnionAttribute unionAttribute = array[num + -1];
						string name;
						string text;
						string text2;
						string text3;
						if (hashSet.Add(unionAttribute.Key))
						{
							if (hashSet2.Add(unionAttribute.SubType))
							{
								if (num >= array.Length)
								{
									break;
								}
								num++;
								continue;
							}
							name = type.Name;
							text = unionAttribute.SubType?.ToString();
							text2 = " SubType: ";
							text3 = "Same union subType has found. Type:";
						}
						else
						{
							name = type.Name;
							text = unionAttribute.Key.ToString();
							text2 = " Key:";
							text3 = "Same union key has found. Type:";
						}
						message = text3 + name + text2 + text;
						throw new global::MessagePack.Internal.MessagePackDynamicUnionResolverException(message);
					}
				}
				global::System.Type type2 = typeof(global::MessagePack.Formatters.IMessagePackFormatter<>).MakeGenericType(type);
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(DynamicUnionResolver).TypeHandle);
				global::System.Reflection.Emit.ConstructorBuilder constructorBuilder = assembly.DefineType("MessagePack.Formatters." + SubtractFullNameRegex.Replace(type.FullName, "").Replace(".", "_") + "Formatter" + global::System.Threading.Interlocked.Increment(ref nameSequence), global::System.Reflection.TypeAttributes.NotPublic, null, new global::System.Type[1] { type2 }).DefineConstructor(global::System.Reflection.MethodAttributes.PrivateScope, (global::System.Reflection.CallingConventions)0, global::System.Type.EmptyTypes);
				throw null;
			}
			return null;
		}

		private static void BuildConstructor(global::System.Type type, global::MessagePack.UnionAttribute[] infos, global::System.Reflection.ConstructorInfo method, global::System.Reflection.Emit.FieldBuilder typeToKeyAndJumpMap, global::System.Reflection.Emit.FieldBuilder keyToJumpMap, global::System.Reflection.Emit.ILGenerator il)
		{
			il.EmitLdarg(0);
			global::System.Reflection.Emit.OpCode call = global::System.Reflection.Emit.OpCodes.Call;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(DynamicUnionResolver).TypeHandle);
			il.Emit(call, objectCtor);
			il.EmitLdarg(0);
			il.EmitLdc_I4(infos.Length);
			il.Emit(global::System.Reflection.Emit.OpCodes.Ldsfld, runtimeTypeHandleEqualityComparer);
			il.Emit(global::System.Reflection.Emit.OpCodes.Newobj, typeMapDictionaryConstructor);
			if (infos.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::MessagePack.UnionAttribute unionAttribute = infos[(nint)num];
					il.Emit(global::System.Reflection.Emit.OpCodes.Dup);
					il.Emit(cls: unionAttribute.SubType, opcode: global::System.Reflection.Emit.OpCodes.Ldtoken);
					il.EmitLdc_I4(unionAttribute.Key);
					il.EmitLdc_I4(num2);
					il.Emit(global::System.Reflection.Emit.OpCodes.Newobj, intIntKeyValuePairConstructor);
					il.EmitCall(typeMapDictionaryAdd);
					if (num2 + 1 >= infos.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			il.Emit(global::System.Reflection.Emit.OpCodes.Stfld, typeToKeyAndJumpMap);
			il.EmitLdarg(0);
			il.EmitLdc_I4(infos.Length);
			il.Emit(global::System.Reflection.Emit.OpCodes.Newobj, keyMapDictionaryConstructor);
			if (infos.Length >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					global::MessagePack.UnionAttribute unionAttribute2 = infos[(nint)num3];
					il.Emit(global::System.Reflection.Emit.OpCodes.Dup);
					il.EmitLdc_I4(unionAttribute2.Key);
					il.EmitLdc_I4(num4);
					il.EmitCall(keyMapDictionaryAdd);
					if (num4 + 1 >= infos.Length)
					{
						break;
					}
					num3++;
					num4++;
				}
			}
			il.Emit(global::System.Reflection.Emit.OpCodes.Stfld, keyToJumpMap);
			il.Emit(global::System.Reflection.Emit.OpCodes.Ret);
		}

		private static void BuildSerialize(global::System.Type type, global::MessagePack.UnionAttribute[] infos, global::System.Reflection.Emit.MethodBuilder method, global::System.Reflection.Emit.FieldBuilder typeToKeyAndJumpMap, global::System.Reflection.Emit.ILGenerator il)
		{
			_003C_003Ec__DisplayClass11_0 obj = new _003C_003Ec__DisplayClass11_0();
			obj.il = il;
			global::System.Reflection.Emit.Label label = obj.il.DefineLabel();
			global::System.Reflection.Emit.Label label2 = obj.il.DefineLabel();
			obj.il.EmitLdarg(3);
			obj.il.Emit(global::System.Reflection.Emit.OpCodes.Brtrue_S, label);
			obj.il.Emit(global::System.Reflection.Emit.OpCodes.Br, label2);
			obj.il.MarkLabel(label);
			obj.keyPair = obj.il.DeclareLocal(typeof(global::System.Collections.Generic.KeyValuePair<int, int>));
			obj.il.EmitLoadThis();
			obj.il.EmitLdfld(typeToKeyAndJumpMap);
			obj.il.EmitLdarg(3);
			obj.il.EmitCall(objectGetType);
			obj.il.EmitCall(getTypeHandle);
			obj.il.EmitLdloca(obj.keyPair);
			obj.il.EmitCall(typeMapDictionaryTryGetValue);
			obj.il.Emit(global::System.Reflection.Emit.OpCodes.Brfalse, label2);
			global::System.Reflection.Emit.LocalBuilder local = obj.il.DeclareLocal(typeof(int));
			obj.il.EmitLdarg(2);
			obj.il.EmitStloc(local);
			EmitOffsetPlusEqual(obj.il, null, obj._003CBuildSerialize_003Eb__0);
			EmitOffsetPlusEqual(obj.il, null, obj._003CBuildSerialize_003Eb__1);
			global::System.Reflection.Emit.Label label3 = obj.il.DefineLabel();
			_003C_003Ef__AnonymousType12<global::System.Reflection.Emit.Label, global::MessagePack.UnionAttribute>[] array = infos.Select(obj._003CBuildSerialize_003Eb__2).ToArray();
			obj.il.EmitLdloca(obj.keyPair);
			obj.il.EmitCall(intIntKeyValuePairGetValue);
			global::System.Reflection.Emit.ILGenerator iLGenerator = obj.il;
			global::System.Reflection.Emit.OpCode opcode = global::System.Reflection.Emit.OpCodes.Switch;
			iLGenerator.Emit(opcode, array.Select(_003C_003Ec._003C_003E9._003CBuildSerialize_003Eb__11_3).ToArray());
			obj.il.Emit(global::System.Reflection.Emit.OpCodes.Br, label3);
			if (array.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					_003C_003Ec__DisplayClass11_1 obj2 = new _003C_003Ec__DisplayClass11_1();
					obj2.CS_0024_003C_003E8__locals1 = obj;
					obj2.item = array[(nint)num];
					_003C_003Ec__DisplayClass11_0 obj3 = obj2.CS_0024_003C_003E8__locals1;
					_003C_003Ef__AnonymousType12<global::System.Reflection.Emit.Label, global::MessagePack.UnionAttribute> anon = obj2.item;
					obj3.il.MarkLabel(anon.Label);
					EmitOffsetPlusEqual(obj2.CS_0024_003C_003E8__locals1.il, obj2._003CBuildSerialize_003Eb__4, obj2._003CBuildSerialize_003Eb__5);
					obj2.CS_0024_003C_003E8__locals1.il.Emit(global::System.Reflection.Emit.OpCodes.Br, label3);
					if (num + 1L >= array.Length)
					{
						break;
					}
					num++;
				}
			}
			obj.il.MarkLabel(label3);
			obj.il.EmitLdarg(2);
			obj.il.EmitLdloc(local);
			obj.il.Emit(global::System.Reflection.Emit.OpCodes.Sub);
			obj.il.Emit(global::System.Reflection.Emit.OpCodes.Ret);
			obj.il.MarkLabel(label2);
			obj.il.EmitLdarg(1);
			obj.il.EmitLdarg(2);
			obj.il.EmitCall(MessagePackBinaryTypeInfo.WriteNil);
			obj.il.Emit(global::System.Reflection.Emit.OpCodes.Ret);
		}

		private static void EmitOffsetPlusEqual(global::System.Reflection.Emit.ILGenerator il, global::System.Action loadEmit, global::System.Action emit)
		{
			il.EmitLdarg(2);
			loadEmit?.Invoke();
			il.EmitLdarg(1);
			il.EmitLdarg(2);
			emit();
			il.Emit(global::System.Reflection.Emit.OpCodes.Add);
			il.EmitStarg(2);
		}

		private static void BuildDeserialize(global::System.Type type, global::MessagePack.UnionAttribute[] infos, global::System.Reflection.Emit.MethodBuilder method, global::System.Reflection.Emit.FieldBuilder keyToJumpMap, global::System.Reflection.Emit.ILGenerator il)
		{
			global::System.Reflection.Emit.Label label = il.DefineLabel();
			il.EmitLdarg(1);
			il.EmitLdarg(2);
			il.EmitCall(MessagePackBinaryTypeInfo.IsNil);
			il.Emit(global::System.Reflection.Emit.OpCodes.Brfalse_S, label);
			il.EmitLdarg(4);
			il.EmitLdc_I4(1);
			il.Emit(global::System.Reflection.Emit.OpCodes.Stind_I4);
			il.Emit(global::System.Reflection.Emit.OpCodes.Ldnull);
			il.Emit(global::System.Reflection.Emit.OpCodes.Ret);
			il.MarkLabel(label);
			global::System.Reflection.Emit.LocalBuilder local = il.DeclareLocal(typeof(int));
			il.EmitLdarg(2);
			il.EmitStloc(local);
			global::System.Reflection.Emit.Label label2 = il.DefineLabel();
			il.EmitLdarg(1);
			il.EmitLdarg(2);
			il.EmitLdarg(4);
			il.EmitCall(MessagePackBinaryTypeInfo.ReadArrayHeader);
			il.EmitLdc_I4(2);
			il.Emit(global::System.Reflection.Emit.OpCodes.Beq_S, label2);
			il.Emit(global::System.Reflection.Emit.OpCodes.Ldstr, "Invalid Union data was detected. Type:" + type.FullName);
			global::System.Reflection.Emit.ILGenerator iLGenerator = il;
			global::System.Reflection.Emit.OpCode newobj = global::System.Reflection.Emit.OpCodes.Newobj;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(DynamicUnionResolver).TypeHandle);
			iLGenerator.Emit(newobj, invalidOperationExceptionConstructor);
			il.Emit(global::System.Reflection.Emit.OpCodes.Throw);
			il.MarkLabel(label2);
			EmitOffsetPlusReadSize(il);
			global::System.Reflection.Emit.LocalBuilder local2 = il.DeclareLocal(typeof(int));
			il.EmitLdarg(1);
			il.EmitLdarg(2);
			il.EmitLdarg(4);
			il.EmitCall(MessagePackBinaryTypeInfo.ReadInt32);
			il.EmitStloc(local2);
			EmitOffsetPlusReadSize(il);
			if (!IsZeroStartSequential(infos))
			{
				global::System.Reflection.Emit.Label label3 = il.DefineLabel();
				il.EmitLdarg(0);
				il.EmitLdfld(keyToJumpMap);
				il.EmitLdloc(local2);
				il.EmitLdloca(local2);
				il.EmitCall(keyMapDictionaryTryGetValue);
				il.Emit(global::System.Reflection.Emit.OpCodes.Brtrue_S, label3);
				il.EmitLdc_I4(-1);
				il.EmitStloc(local2);
				il.MarkLabel(label3);
			}
			global::System.Reflection.Emit.LocalBuilder local3 = il.DeclareLocal(type);
			global::System.Reflection.Emit.Label label4 = il.DefineLabel();
			il.Emit(global::System.Reflection.Emit.OpCodes.Ldnull);
			il.EmitStloc(local3);
			il.Emit(global::System.Reflection.Emit.OpCodes.Ldloc, local2);
			var array = infos.Select((global::MessagePack.UnionAttribute x) => new
			{
				Label = il.DefineLabel(),
				Attr = x
			}).ToArray();
			il.Emit(global::System.Reflection.Emit.OpCodes.Switch, array.Select(x => x.Label).ToArray());
			il.EmitLdarg(2);
			il.EmitLdarg(1);
			il.EmitLdarg(2);
			il.EmitCall(MessagePackBinaryTypeInfo.ReadNextBlock);
			il.Emit(global::System.Reflection.Emit.OpCodes.Add);
			il.EmitStarg(2);
			il.Emit(global::System.Reflection.Emit.OpCodes.Br, label4);
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					var anon = array[(nint)num];
					il.MarkLabel(anon.Label);
					il.EmitLdarg(3);
					il.EmitCall(getFormatterWithVerify.MakeGenericMethod(anon.Attr.SubType));
					il.EmitLdarg(1);
					il.EmitLdarg(2);
					il.EmitLdarg(3);
					il.EmitLdarg(4);
					global::MessagePack.UnionAttribute attr = anon.Attr;
					if (attr == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::MessagePack.Internal.ILGeneratorExtensions.EmitCall(il, getDeserialize(attr.SubType));
					if (anon.Attr.SubType.GetTypeInfo().IsValueType)
					{
						il.Emit(cls: anon.Attr.SubType, opcode: global::System.Reflection.Emit.OpCodes.Box);
					}
					il.Emit(global::System.Reflection.Emit.OpCodes.Stloc, local3);
					EmitOffsetPlusReadSize(il);
					il.Emit(global::System.Reflection.Emit.OpCodes.Br, label4);
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			il.MarkLabel(label4);
			il.EmitLdarg(4);
			il.EmitLdarg(2);
			il.EmitLdloc(local);
			il.Emit(global::System.Reflection.Emit.OpCodes.Sub);
			il.Emit(global::System.Reflection.Emit.OpCodes.Stind_I4);
			il.Emit(global::System.Reflection.Emit.OpCodes.Ldloc, local3);
			il.Emit(global::System.Reflection.Emit.OpCodes.Ret);
		}

		private static bool IsZeroStartSequential(global::MessagePack.UnionAttribute[] infos)
		{
			int num = infos.Length;
			int num2;
			if (num >= 1)
			{
				num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if (num == num2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (num2 != infos[(nint)num3].Key)
					{
						break;
					}
					if (num != num2 + 1)
					{
						num3 = (uint)(num2 + 1);
						num2++;
						continue;
					}
					num2++;
					break;
				}
			}
			else
			{
				num2 = 0;
			}
			return num2 >= num;
		}

		private static void EmitOffsetPlusReadSize(global::System.Reflection.Emit.ILGenerator il)
		{
			il.EmitLdarg(2);
			il.EmitLdarg(4);
			il.Emit(global::System.Reflection.Emit.OpCodes.Ldind_I4);
			il.Emit(global::System.Reflection.Emit.OpCodes.Add);
			il.EmitStarg(2);
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec__DisplayClass11_0
		{
			public global::System.Reflection.Emit.ILGenerator il;

			public global::System.Reflection.Emit.LocalBuilder keyPair;

			internal void _003CBuildSerialize_003Eb__0()
			{
				il.EmitLdc_I4(2);
				il.EmitCall(MessagePackBinaryTypeInfo.WriteFixedArrayHeaderUnsafe);
			}

			internal void _003CBuildSerialize_003Eb__1()
			{
				il.EmitLdloca(keyPair);
				il.EmitCall(intIntKeyValuePairGetKey);
				il.EmitCall(MessagePackBinaryTypeInfo.WriteInt32);
			}

			internal _003C_003Ef__AnonymousType12<global::System.Reflection.Emit.Label, global::MessagePack.UnionAttribute> _003CBuildSerialize_003Eb__2(global::MessagePack.UnionAttribute x)
			{
				return new _003C_003Ef__AnonymousType12<global::System.Reflection.Emit.Label, global::MessagePack.UnionAttribute>(il.DefineLabel(), x);
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec__DisplayClass11_1
		{
			public _003C_003Ef__AnonymousType12<global::System.Reflection.Emit.Label, global::MessagePack.UnionAttribute> item;

			public _003C_003Ec__DisplayClass11_0 CS_0024_003C_003E8__locals1;

			internal void _003CBuildSerialize_003Eb__4()
			{
				CS_0024_003C_003E8__locals1.il.EmitLdarg(4);
				global::System.Reflection.Emit.ILGenerator iLGenerator = CS_0024_003C_003E8__locals1.il;
				global::System.Reflection.Emit.OpCode call = global::System.Reflection.Emit.OpCodes.Call;
				global::System.Reflection.MethodInfo getFormatterWithVerify = DynamicUnionResolver.getFormatterWithVerify;
				global::System.Type[] array = new global::System.Type[1];
				global::System.Type subType = item.Attr.SubType;
				if (subType is not null)
				{
					array[0] = subType;
					iLGenerator.Emit(call, getFormatterWithVerify.MakeGenericMethod(array));
				}
				else
				{
					array[0] = subType;
					iLGenerator.Emit(call, getFormatterWithVerify.MakeGenericMethod(array));
				}
			}

			internal void _003CBuildSerialize_003Eb__5()
			{
				CS_0024_003C_003E8__locals1.il.EmitLdarg(3);
				bool isValueType = item.Attr.SubType.GetTypeInfo().IsValueType;
				global::System.Reflection.Emit.ILGenerator iLGenerator = CS_0024_003C_003E8__locals1.il;
				if (!isValueType)
				{
					iLGenerator.Emit(global::System.Reflection.Emit.OpCodes.Castclass, item.Attr.SubType);
				}
				else
				{
					iLGenerator.Emit(global::System.Reflection.Emit.OpCodes.Unbox_Any, item.Attr.SubType);
				}
				CS_0024_003C_003E8__locals1.il.EmitLdarg(4);
				global::System.Reflection.Emit.ILGenerator iLGenerator2 = CS_0024_003C_003E8__locals1.il;
				global::System.Reflection.Emit.OpCode callvirt = global::System.Reflection.Emit.OpCodes.Callvirt;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(DynamicUnionResolver).TypeHandle);
				global::MessagePack.UnionAttribute attr = item.Attr;
				if (attr == null)
				{
					throw new global::System.NullReferenceException();
				}
				iLGenerator2.Emit(callvirt, getSerialize(attr.SubType));
			}
		}

		[global::System.SerializableAttribute]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

			internal global::System.Reflection.Emit.Label _003CBuildSerialize_003Eb__11_3(_003C_003Ef__AnonymousType12<global::System.Reflection.Emit.Label, global::MessagePack.UnionAttribute> x)
			{
				return x.Label;
			}
		}
	}
}
