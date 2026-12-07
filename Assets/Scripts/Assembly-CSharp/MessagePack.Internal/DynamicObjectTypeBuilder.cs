using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using MessagePack.Formatters;

namespace MessagePack.Internal
{
	internal static class DynamicObjectTypeBuilder
	{
		internal static class MessagePackBinaryTypeInfo
		{
			public static global::System.Reflection.TypeInfo TypeInfo;

			public static readonly global::System.Reflection.MethodInfo GetEncodedStringBytes;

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

			public static global::System.Reflection.MethodInfo ReadStringSegment;

			public static global::System.Reflection.MethodInfo IsNil;

			public static global::System.Reflection.MethodInfo ReadNextBlock;

			public static global::System.Reflection.MethodInfo WriteStringUnsafe;

			public static global::System.Reflection.MethodInfo WriteStringBytes;

			public static global::System.Reflection.MethodInfo WriteRaw;

			public static global::System.Reflection.MethodInfo ReadArrayHeader;

			public static global::System.Reflection.MethodInfo ReadMapHeader;

			static MessagePackBinaryTypeInfo()
			{
				TypeInfo = typeof(global::MessagePack.MessagePackBinary).GetTypeInfo();
				GetEncodedStringBytes = typeof(global::MessagePack.MessagePackBinary).GetRuntimeMethod("GetEncodedStringBytes", new global::System.Type[1] { typeof(string) });
				WriteFixedMapHeaderUnsafe = typeof(global::MessagePack.MessagePackBinary).GetRuntimeMethod("WriteFixedMapHeaderUnsafe", new global::System.Type[3]
				{
					refByte,
					typeof(int),
					typeof(int)
				});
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
					DynamicObjectTypeBuilder.refInt
				});
				ReadInt32 = typeof(global::MessagePack.MessagePackBinary).GetRuntimeMethod("ReadInt32", new global::System.Type[3]
				{
					typeof(byte[]),
					typeof(int),
					DynamicObjectTypeBuilder.refInt
				});
				ReadString = typeof(global::MessagePack.MessagePackBinary).GetRuntimeMethod("ReadString", new global::System.Type[3]
				{
					typeof(byte[]),
					typeof(int),
					DynamicObjectTypeBuilder.refInt
				});
				ReadStringSegment = typeof(global::MessagePack.MessagePackBinary).GetRuntimeMethod("ReadStringSegment", new global::System.Type[3]
				{
					typeof(byte[]),
					typeof(int),
					DynamicObjectTypeBuilder.refInt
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
				WriteStringBytes = typeof(global::MessagePack.MessagePackBinary).GetRuntimeMethod("WriteStringBytes", new global::System.Type[3]
				{
					refByte,
					typeof(int),
					typeof(byte[])
				});
				WriteRaw = typeof(global::MessagePack.MessagePackBinary).GetRuntimeMethod("WriteRaw", new global::System.Type[3]
				{
					refByte,
					typeof(int),
					typeof(byte[])
				});
				ReadArrayHeader = typeof(global::MessagePack.MessagePackBinary).GetRuntimeMethod("ReadArrayHeader", new global::System.Type[3]
				{
					typeof(byte[]),
					typeof(int),
					DynamicObjectTypeBuilder.refInt
				});
				global::System.Type typeFromHandle = typeof(global::MessagePack.MessagePackBinary);
				global::System.Type[] array = new global::System.Type[3]
				{
					typeof(byte[]),
					typeof(int),
					null
				};
				global::System.Type refInt = DynamicObjectTypeBuilder.refInt;
				if (refInt is not null)
				{
					array[2] = refInt;
					ReadMapHeader = typeFromHandle.GetRuntimeMethod("ReadMapHeader", array);
				}
				else
				{
					array[2] = refInt;
					ReadMapHeader = typeFromHandle.GetRuntimeMethod("ReadMapHeader", array);
				}
			}
		}

		internal static class EmitInfo
		{
			internal static class MessagePackFormatterAttr
			{
				internal static readonly global::System.Reflection.MethodInfo FormatterType;

				internal static readonly global::System.Reflection.MethodInfo Arguments;

				static MessagePackFormatterAttr()
				{
					global::System.Linq.Expressions.ParameterExpression parameterExpression = global::System.Linq.Expressions.Expression.Parameter(typeof(global::MessagePack.MessagePackFormatterAttribute), "attr");
					global::System.Reflection.MethodBase methodFromHandle = typeof(MessagePack.MessagePackFormatterAttribute).GetMethod("get_FormatterType", (global::System.Reflection.BindingFlags)60, null, new global::System.Type[] { }, null);
					if (methodFromHandle is not null)
					{
						bool flag = methodFromHandle is global::System.Reflection.MethodInfo;
						if (!flag)
						{
							throw new global::System.InvalidCastException();
						}
						global::System.Reflection.MethodInfo methodInfo = methodFromHandle as global::System.Reflection.MethodInfo;
						if (!flag)
						{
							throw new global::System.InvalidCastException();
						}
					}
					FormatterType = ExpressionUtility.GetPropertyInfo(global::System.Linq.Expressions.Expression.Lambda<global::System.Func<global::MessagePack.MessagePackFormatterAttribute, global::System.Type>>(global::System.Linq.Expressions.Expression.Property(parameterExpression, methodFromHandle as global::System.Reflection.MethodInfo), new global::System.Linq.Expressions.ParameterExpression[1] { parameterExpression })).GetGetMethod();
					global::System.Linq.Expressions.ParameterExpression parameterExpression2 = global::System.Linq.Expressions.Expression.Parameter(typeof(global::MessagePack.MessagePackFormatterAttribute), "attr");
					global::System.Reflection.MethodBase methodFromHandle2 = typeof(MessagePack.MessagePackFormatterAttribute).GetMethod("get_Arguments", (global::System.Reflection.BindingFlags)60, null, new global::System.Type[] { }, null);
					if (methodFromHandle2 is not null)
					{
						bool flag2 = methodFromHandle2 is global::System.Reflection.MethodInfo;
						if (!flag2)
						{
							throw new global::System.InvalidCastException();
						}
						global::System.Reflection.MethodInfo methodInfo2 = methodFromHandle2 as global::System.Reflection.MethodInfo;
						if (!flag2)
						{
							throw new global::System.InvalidCastException();
						}
					}
					Arguments = ExpressionUtility.GetPropertyInfo(global::System.Linq.Expressions.Expression.Lambda<global::System.Func<global::MessagePack.MessagePackFormatterAttribute, object[]>>(global::System.Linq.Expressions.Expression.Property(parameterExpression2, methodFromHandle2 as global::System.Reflection.MethodInfo), new global::System.Linq.Expressions.ParameterExpression[1] { parameterExpression2 })).GetGetMethod();
				}
			}

			public static readonly global::System.Reflection.MethodInfo GetTypeFromHandle;

			public static readonly global::System.Reflection.MethodInfo TypeGetProperty;

			public static readonly global::System.Reflection.MethodInfo TypeGetField;

			public static readonly global::System.Reflection.MethodInfo GetCustomAttributeMessagePackFormatterAttribute;

			public static readonly global::System.Reflection.MethodInfo ActivatorCreateInstance;

			static EmitInfo()
			{
				global::System.Reflection.MethodBase methodFromHandle = typeof(System.Type).GetMethod("GetTypeFromHandle", (global::System.Reflection.BindingFlags)60, null, new global::System.Type[] { typeof(System.RuntimeTypeHandle) }, null);
				global::System.Linq.Expressions.Expression[] arguments = new global::System.Linq.Expressions.Expression[1] { global::System.Linq.Expressions.Expression.Constant(default(global::System.RuntimeTypeHandle), typeof(global::System.RuntimeTypeHandle)) };
				if (methodFromHandle is not null)
				{
					bool flag = methodFromHandle is global::System.Reflection.MethodInfo;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::System.Reflection.MethodInfo methodInfo = methodFromHandle as global::System.Reflection.MethodInfo;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				GetTypeFromHandle = ExpressionUtility.GetMethodInfo(global::System.Linq.Expressions.Expression.Lambda<global::System.Func<global::System.Type>>(global::System.Linq.Expressions.Expression.Call(null, methodFromHandle as global::System.Reflection.MethodInfo, arguments), global::System.Array.Empty<global::System.Linq.Expressions.ParameterExpression>()));
				global::System.Linq.Expressions.ParameterExpression parameterExpression = global::System.Linq.Expressions.Expression.Parameter(typeof(global::System.Type), "t");
				global::System.Reflection.MethodBase methodFromHandle2 = typeof(System.Reflection.IntrospectionExtensions).GetMethod("GetTypeInfo", (global::System.Reflection.BindingFlags)60, null, new global::System.Type[] { typeof(System.Type) }, null);
				global::System.Linq.Expressions.Expression[] arguments2 = new global::System.Linq.Expressions.Expression[1] { parameterExpression };
				if (methodFromHandle2 is not null)
				{
					bool flag2 = methodFromHandle2 is global::System.Reflection.MethodInfo;
					if (!flag2)
					{
						throw new global::System.InvalidCastException();
					}
					global::System.Reflection.MethodInfo methodInfo2 = methodFromHandle2 as global::System.Reflection.MethodInfo;
					if (!flag2)
					{
						throw new global::System.InvalidCastException();
					}
				}
				global::System.Linq.Expressions.MethodCallExpression instance = global::System.Linq.Expressions.Expression.Call(null, methodFromHandle2 as global::System.Reflection.MethodInfo, arguments2);
				global::System.Reflection.MethodBase methodFromHandle3 = typeof(System.Type).GetMethod("GetProperty", (global::System.Reflection.BindingFlags)60, null, new global::System.Type[]
				{
					typeof(string),
					typeof(System.Reflection.BindingFlags)
				}, null);
				global::System.Linq.Expressions.Expression[] arguments3 = new global::System.Linq.Expressions.Expression[2]
				{
					global::System.Linq.Expressions.Expression.Constant(null, typeof(string)),
					global::System.Linq.Expressions.Expression.Constant(global::System.Reflection.BindingFlags.Default, typeof(global::System.Reflection.BindingFlags))
				};
				if (methodFromHandle3 is not null)
				{
					bool flag3 = methodFromHandle3 is global::System.Reflection.MethodInfo;
					if (!flag3)
					{
						throw new global::System.InvalidCastException();
					}
					global::System.Reflection.MethodInfo methodInfo3 = methodFromHandle3 as global::System.Reflection.MethodInfo;
					if (!flag3)
					{
						throw new global::System.InvalidCastException();
					}
				}
				TypeGetProperty = ExpressionUtility.GetMethodInfo(global::System.Linq.Expressions.Expression.Lambda<global::System.Func<global::System.Type, global::System.Reflection.PropertyInfo>>(global::System.Linq.Expressions.Expression.Call(instance, methodFromHandle3 as global::System.Reflection.MethodInfo, arguments3), new global::System.Linq.Expressions.ParameterExpression[1] { parameterExpression }));
				global::System.Linq.Expressions.ParameterExpression parameterExpression2 = global::System.Linq.Expressions.Expression.Parameter(typeof(global::System.Type), "t");
				global::System.Reflection.MethodBase methodFromHandle4 = typeof(System.Reflection.IntrospectionExtensions).GetMethod("GetTypeInfo", (global::System.Reflection.BindingFlags)60, null, new global::System.Type[] { typeof(System.Type) }, null);
				global::System.Linq.Expressions.Expression[] arguments4 = new global::System.Linq.Expressions.Expression[1] { parameterExpression2 };
				if (methodFromHandle4 is not null)
				{
					bool flag4 = methodFromHandle4 is global::System.Reflection.MethodInfo;
					if (!flag4)
					{
						throw new global::System.InvalidCastException();
					}
					global::System.Reflection.MethodInfo methodInfo4 = methodFromHandle4 as global::System.Reflection.MethodInfo;
					if (!flag4)
					{
						throw new global::System.InvalidCastException();
					}
				}
				global::System.Linq.Expressions.MethodCallExpression instance2 = global::System.Linq.Expressions.Expression.Call(null, methodFromHandle4 as global::System.Reflection.MethodInfo, arguments4);
				global::System.Reflection.MethodBase methodFromHandle5 = typeof(System.Type).GetMethod("GetField", (global::System.Reflection.BindingFlags)60, null, new global::System.Type[]
				{
					typeof(string),
					typeof(System.Reflection.BindingFlags)
				}, null);
				global::System.Linq.Expressions.Expression[] arguments5 = new global::System.Linq.Expressions.Expression[2]
				{
					global::System.Linq.Expressions.Expression.Constant(null, typeof(string)),
					global::System.Linq.Expressions.Expression.Constant(global::System.Reflection.BindingFlags.Default, typeof(global::System.Reflection.BindingFlags))
				};
				if (methodFromHandle5 is not null)
				{
					bool flag5 = methodFromHandle5 is global::System.Reflection.MethodInfo;
					if (!flag5)
					{
						throw new global::System.InvalidCastException();
					}
					global::System.Reflection.MethodInfo methodInfo5 = methodFromHandle5 as global::System.Reflection.MethodInfo;
					if (!flag5)
					{
						throw new global::System.InvalidCastException();
					}
				}
				TypeGetField = ExpressionUtility.GetMethodInfo(global::System.Linq.Expressions.Expression.Lambda<global::System.Func<global::System.Type, global::System.Reflection.FieldInfo>>(global::System.Linq.Expressions.Expression.Call(instance2, methodFromHandle5 as global::System.Reflection.MethodInfo, arguments5), new global::System.Linq.Expressions.ParameterExpression[1] { parameterExpression2 }));
				global::System.Reflection.MethodBase methodFromHandle6 = new global::System.Func<System.Reflection.MemberInfo, bool, MessagePack.MessagePackFormatterAttribute>(System.Reflection.CustomAttributeExtensions.GetCustomAttribute<MessagePack.MessagePackFormatterAttribute>).Method;
				global::System.Linq.Expressions.Expression[] arguments6 = new global::System.Linq.Expressions.Expression[2]
				{
					global::System.Linq.Expressions.Expression.Constant(null, typeof(global::System.Reflection.MemberInfo)),
					global::System.Linq.Expressions.Expression.Constant(false, typeof(bool))
				};
				if (methodFromHandle6 is not null)
				{
					bool flag6 = methodFromHandle6 is global::System.Reflection.MethodInfo;
					if (!flag6)
					{
						throw new global::System.InvalidCastException();
					}
					global::System.Reflection.MethodInfo methodInfo6 = methodFromHandle6 as global::System.Reflection.MethodInfo;
					if (!flag6)
					{
						throw new global::System.InvalidCastException();
					}
				}
				GetCustomAttributeMessagePackFormatterAttribute = ExpressionUtility.GetMethodInfo(global::System.Linq.Expressions.Expression.Lambda<global::System.Func<global::MessagePack.MessagePackFormatterAttribute>>(global::System.Linq.Expressions.Expression.Call(null, methodFromHandle6 as global::System.Reflection.MethodInfo, arguments6), global::System.Array.Empty<global::System.Linq.Expressions.ParameterExpression>()));
				global::System.Reflection.MethodBase methodFromHandle7 = typeof(System.Activator).GetMethod("CreateInstance", (global::System.Reflection.BindingFlags)60, null, new global::System.Type[]
				{
					typeof(System.Type),
					typeof(object[])
				}, null);
				global::System.Linq.Expressions.Expression[] arguments7 = new global::System.Linq.Expressions.Expression[2]
				{
					global::System.Linq.Expressions.Expression.Constant(null, typeof(global::System.Type)),
					global::System.Linq.Expressions.Expression.Constant(null, typeof(object[]))
				};
				if (methodFromHandle7 is not null)
				{
					bool flag7 = methodFromHandle7 is global::System.Reflection.MethodInfo;
					if (!flag7)
					{
						throw new global::System.InvalidCastException();
					}
					global::System.Reflection.MethodInfo methodInfo7 = methodFromHandle7 as global::System.Reflection.MethodInfo;
					if (!flag7)
					{
						throw new global::System.InvalidCastException();
					}
				}
				ActivatorCreateInstance = ExpressionUtility.GetMethodInfo(global::System.Linq.Expressions.Expression.Lambda<global::System.Func<object>>(global::System.Linq.Expressions.Expression.Call(null, methodFromHandle7 as global::System.Reflection.MethodInfo, arguments7), global::System.Array.Empty<global::System.Linq.Expressions.ParameterExpression>()));
			}
		}

		internal class DeserializeInfo
		{
			public ObjectSerializationInfo.EmittableMember MemberInfo { get; set; }

			public global::System.Reflection.Emit.LocalBuilder LocalField { get; set; }

			public global::System.Reflection.Emit.Label SwitchLabel { get; set; }
		}

		private static readonly global::System.Text.RegularExpressions.Regex SubtractFullNameRegex = new global::System.Text.RegularExpressions.Regex(", Version=\\d+.\\d+.\\d+.\\d+, Culture=\\w+, PublicKeyToken=\\w+");

		private static int nameSequence = 0;

		private static global::System.Collections.Generic.HashSet<global::System.Type> ignoreTypes;

		private static readonly global::System.Type refByte;

		private static readonly global::System.Type refInt;

		private static readonly global::System.Reflection.MethodInfo getFormatterWithVerify;

		private static readonly global::System.Func<global::System.Type, global::System.Reflection.MethodInfo> getSerialize;

		private static readonly global::System.Func<global::System.Type, global::System.Reflection.MethodInfo> getDeserialize;

		private static readonly global::System.Reflection.ConstructorInfo invalidOperationExceptionConstructor;

		private static readonly global::System.Reflection.MethodInfo onBeforeSerialize;

		private static readonly global::System.Reflection.MethodInfo onAfterDeserialize;

		private static readonly global::System.Reflection.ConstructorInfo objectCtor;

		public static global::System.Reflection.TypeInfo BuildType(DynamicAssembly assembly, global::System.Type type, bool forceStringKey, bool contractless)
		{
			if (!ignoreTypes.Contains(type))
			{
				ObjectSerializationInfo objectSerializationInfo = ObjectSerializationInfo.CreateOrNull(type, forceStringKey, contractless, allowPrivate: false);
				if (objectSerializationInfo == null)
				{
					return null;
				}
				global::System.Type type2 = typeof(global::MessagePack.Formatters.IMessagePackFormatter<>).MakeGenericType(type);
				global::System.Reflection.Emit.TypeBuilder typeBuilder = assembly.DefineType("MessagePack.Formatters." + SubtractFullNameRegex.Replace(type.FullName, "").Replace(".", "_") + "Formatter" + global::System.Threading.Interlocked.Increment(ref nameSequence), global::System.Reflection.TypeAttributes.NotPublic, null, new global::System.Type[1] { type2 });
				global::System.Reflection.Emit.FieldBuilder stringByteKeysField = null;
				global::System.Collections.Generic.Dictionary<global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember, global::System.Reflection.FieldInfo> customFormatterLookup = null;
				bool isStringKey = objectSerializationInfo.IsStringKey;
				global::System.Reflection.Emit.ConstructorBuilder constructorBuilder = typeBuilder.DefineConstructor(global::System.Reflection.MethodAttributes.PrivateScope, (global::System.Reflection.CallingConventions)0, global::System.Type.EmptyTypes);
				throw null;
			}
			return null;
		}

		public static object BuildFormatterToDynamicMethod(global::System.Type type, bool forceStringKey, bool contractless, bool allowPrivate)
		{
			if (ObjectSerializationInfo.CreateOrNull(type, forceStringKey, contractless, allowPrivate) != null)
			{
				global::System.Type typeFromHandle = typeof(int);
				global::System.Type[] array = new global::System.Type[6]
				{
					typeof(byte[][]),
					typeof(object[]),
					typeof(byte[]).MakeByRefType(),
					typeof(int),
					type,
					null
				};
				global::System.Type typeFromHandle2 = typeof(global::MessagePack.IFormatterResolver);
				global::System.Reflection.Emit.DynamicMethod dynamicMethod;
				if (typeFromHandle2 is not null)
				{
					array[5] = typeFromHandle2;
					dynamicMethod = new global::System.Reflection.Emit.DynamicMethod("Serialize", typeFromHandle, array, type, skipVisibility: false);
					throw null;
				}
				array[5] = typeFromHandle2;
				dynamicMethod = new global::System.Reflection.Emit.DynamicMethod("Serialize", typeFromHandle, array, type, skipVisibility: false);
				throw null;
			}
			return null;
		}

		private static void BuildConstructor(global::System.Type type, ObjectSerializationInfo info, global::System.Reflection.ConstructorInfo method, global::System.Reflection.Emit.FieldBuilder stringByteKeysField, global::System.Reflection.Emit.ILGenerator il)
		{
			il.EmitLdarg(0);
			il.Emit(global::System.Reflection.Emit.OpCodes.Call, objectCtor);
			int value = info.Members.Count((ObjectSerializationInfo.EmittableMember x) => x.IsReadable);
			il.EmitLdarg(0);
			il.EmitLdc_I4(value);
			il.Emit(global::System.Reflection.Emit.OpCodes.Newarr, typeof(byte[]));
			using (global::System.Collections.Generic.IEnumerator<global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember> enumerator = info.Members.Where((ObjectSerializationInfo.EmittableMember x) => x.IsReadable).GetEnumerator())
			{
				int num = 0;
				while (enumerator.MoveNext())
				{
					ObjectSerializationInfo.EmittableMember current = enumerator.Current;
					il.Emit(global::System.Reflection.Emit.OpCodes.Dup);
					il.EmitLdc_I4(num);
					il.Emit(str: current.StringKey, opcode: global::System.Reflection.Emit.OpCodes.Ldstr);
					il.EmitCall(MessagePackBinaryTypeInfo.GetEncodedStringBytes);
					il.Emit(global::System.Reflection.Emit.OpCodes.Stelem_Ref);
					num++;
				}
			}
			il.Emit(global::System.Reflection.Emit.OpCodes.Stfld, stringByteKeysField);
		}

		private static global::System.Collections.Generic.Dictionary<global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember, global::System.Reflection.FieldInfo> BuildCustomFormatterField(global::System.Reflection.Emit.TypeBuilder builder, ObjectSerializationInfo info, global::System.Reflection.Emit.ILGenerator il)
		{
			global::System.Collections.Generic.Dictionary<global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember, global::System.Reflection.FieldInfo> result = new global::System.Collections.Generic.Dictionary<global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember, global::System.Reflection.FieldInfo>();
			foreach (ObjectSerializationInfo.EmittableMember item in info.Members.Where((ObjectSerializationInfo.EmittableMember x) => x.IsReadable || x.IsWritable))
			{
				global::MessagePack.MessagePackFormatterAttribute messagePackFormatterAttribtue = item.GetMessagePackFormatterAttribtue();
				if (messagePackFormatterAttribtue == null)
				{
					continue;
				}
				global::System.Reflection.Emit.FieldBuilder fieldBuilder = builder.DefineField(item.Name + "_formatter", messagePackFormatterAttribtue.FormatterType, global::System.Reflection.FieldAttributes.PrivateScope);
				throw null;
			}
			return result;
		}

		private static void BuildSerialize(global::System.Type type, ObjectSerializationInfo info, global::System.Reflection.Emit.ILGenerator il, global::System.Action emitStringByteKeys, global::System.Func<int, global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember, global::System.Action> tryEmitLoadCustomFormatter, int firstArgIndex)
		{
			global::System.Reflection.Emit.ILGenerator il2 = il;
			global::System.Reflection.Emit.ILGenerator il3 = il;
			global::System.Reflection.Emit.ILGenerator il4 = il;
			ArgumentField argumentField = default;
			argumentField = new ArgumentField(il4, firstArgIndex + 2, type);
			global::System.Reflection.Emit.ILGenerator il5 = il;
			ArgumentField argBytes;
			ArgumentField argOffset;
			if (!type.GetTypeInfo().IsClass)
			{
				ArgumentField argumentField2 = new ArgumentField(il3, firstArgIndex + 1);
				argBytes = new ArgumentField(il2, firstArgIndex);
				argOffset = argumentField2;
			}
			else
			{
				global::System.Reflection.Emit.Label label = il.DefineLabel();
				argumentField.EmitLoad();
				il.Emit(global::System.Reflection.Emit.OpCodes.Brtrue_S, label);
				argBytes = new ArgumentField(il2, firstArgIndex);
				argBytes.EmitLoad();
				argOffset = new ArgumentField(il3, firstArgIndex + 1);
				argOffset.EmitLoad();
				il.EmitCall(MessagePackBinaryTypeInfo.WriteNil);
				il.Emit(global::System.Reflection.Emit.OpCodes.Ret);
				il.MarkLabel(label);
			}
			if (type.GetTypeInfo().ImplementedInterfaces.Any((global::System.Type x) => x == typeof(global::MessagePack.IMessagePackSerializationCallbackReceiver)))
			{
				global::System.Reflection.MethodInfo[] array = (from x in type.GetRuntimeMethods()
					where x.Name == "OnBeforeSerialize"
					select x).ToArray();
				if (array.Length == 1)
				{
					argumentField.EmitLoad();
					il.Emit(meth: array[0], opcode: global::System.Reflection.Emit.OpCodes.Call);
				}
				else
				{
					argumentField.EmitLdarg();
					il.EmitBoxOrDoNothing(type);
					il.EmitCall(onBeforeSerialize);
				}
			}
			global::System.Reflection.Emit.LocalBuilder local = il.DeclareLocal(typeof(int));
			argOffset.EmitLoad();
			il.EmitStloc(local);
			if (info.IsIntKey)
			{
				int maxKey = (from x in info.Members
					where x.IsReadable
					select x.IntKey).DefaultIfEmpty(-1).Max();
				global::System.Collections.Generic.Dictionary<int, global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember> dictionary = info.Members.Where((ObjectSerializationInfo.EmittableMember x) => x.IsReadable).ToDictionary((ObjectSerializationInfo.EmittableMember x) => x.IntKey);
				EmitOffsetPlusEqual(il, null, () =>
				{
					int num4 = maxKey;
					il.EmitLdc_I4(num4 + 1);
					il.EmitCall((num4 + 1 <= 15) ? MessagePackBinaryTypeInfo.WriteFixedArrayHeaderUnsafe : MessagePackBinaryTypeInfo.WriteArrayHeader);
				}, argBytes, argOffset);
				if ((uint)maxKey >> 31 << 31 == 0)
				{
					int num = 0;
					while (true)
					{
						bool flag = dictionary.TryGetValue(num, out var value);
						global::System.Reflection.Emit.ILGenerator il6 = il;
						int num2;
						if (flag)
						{
							global::System.Reflection.TypeInfo typeInfo = type.GetTypeInfo();
							EmitSerializeValue(il6, null, value, num, tryEmitLoadCustomFormatter, argBytes, argOffset, argumentField, new ArgumentField(il5, firstArgIndex + 3));
							num2 = maxKey;
						}
						else
						{
							EmitOffsetPlusEqual(il6, null, () =>
							{
								il.EmitCall(MessagePackBinaryTypeInfo.WriteNil);
							}, argBytes, argOffset);
							num2 = maxKey;
						}
						if (num + 1 > num2)
						{
							break;
						}
						num++;
					}
				}
			}
			else
			{
				int num3 = info.Members.Count((ObjectSerializationInfo.EmittableMember x) => x.IsReadable);
				int writeCount = num3;
				EmitOffsetPlusEqual(il, null, () =>
				{
					il.EmitLdc_I4(writeCount);
					ILGeneratorExtensions.EmitCall(il, (writeCount <= 15) ? MessagePackBinaryTypeInfo.WriteFixedMapHeaderUnsafe : MessagePackBinaryTypeInfo.WriteMapHeader);
				}, argBytes, argOffset);
				int index = 0;
				global::System.Action action2 = default;
				foreach (ObjectSerializationInfo.EmittableMember item in info.Members.Where((ObjectSerializationInfo.EmittableMember x) => x.IsReadable))
				{
					global::System.Action action = action2;
					global::System.Reflection.Emit.ILGenerator il7 = il;
					if (action == null)
					{
						action = (action2 = () =>
						{
							emitStringByteKeys();
							il.EmitLdc_I4(index);
							il.Emit(global::System.Reflection.Emit.OpCodes.Ldelem_Ref);
							il.EmitCall(MessagePackBinaryTypeInfo.WriteRaw);
						});
					}
					EmitOffsetPlusEqual(il7, null, action, argBytes, argOffset);
					global::System.Reflection.Emit.ILGenerator il8 = il;
					global::System.Reflection.TypeInfo typeInfo2 = type.GetTypeInfo();
					EmitSerializeValue(il8, null, item, index, tryEmitLoadCustomFormatter, argBytes, argOffset, argumentField, new ArgumentField(il5, firstArgIndex + 3));
					index++;
				}
			}
			argOffset.EmitLoad();
			il.EmitLdloc(local);
			il.Emit(global::System.Reflection.Emit.OpCodes.Sub);
			il.Emit(global::System.Reflection.Emit.OpCodes.Ret);
		}

		private static void EmitOffsetPlusEqual(global::System.Reflection.Emit.ILGenerator il, global::System.Action loadEmit, global::System.Action emit, ArgumentField argBytes, ArgumentField argOffset)
		{
			ArgumentField argumentField = argOffset;
			argumentField.EmitLoad();
			loadEmit?.Invoke();
			((ArgumentField)argBytes).EmitLoad();
			argumentField.EmitLoad();
			emit();
			il.Emit(global::System.Reflection.Emit.OpCodes.Add);
			argOffset.il.EmitStarg(argOffset.i);
		}

		private static void EmitSerializeValue(global::System.Reflection.Emit.ILGenerator il, global::System.Reflection.TypeInfo type, ObjectSerializationInfo.EmittableMember member, int index, global::System.Func<int, global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember, global::System.Action> tryEmitLoadCustomFormatter, ArgumentField argBytes, ArgumentField argOffset, ArgumentField argValue, ArgumentField argResolver)
		{
			global::System.Type t = member.Type;
			global::System.Action emitter = tryEmitLoadCustomFormatter(index, member);
			global::System.Reflection.Emit.ILGenerator il2;
			global::System.Action loadEmit;
			global::System.Action action;
			if (emitter != null)
			{
				il2 = il;
				action = () =>
				{
					emitter();
				};
				global::System.Action action2 = () =>
				{
					argValue.EmitLoad();
					member.EmitLoadValue(il);
					argResolver.EmitLoad();
					global::System.Reflection.Emit.ILGenerator il3 = il;
					global::System.Type typeFromHandle = typeof(global::MessagePack.Formatters.IMessagePackFormatter<>);
					global::System.Type[] array = new global::System.Type[1];
					global::System.Type type2 = t;
					if (type2 is null || type2 is global::System.Type)
					{
						array[0] = type2;
						global::System.Type type3 = typeFromHandle.MakeGenericType(array);
						global::System.Type[] array2 = new global::System.Type[4];
						global::System.Type type4 = refByte;
						if (type4 is not null && !(type4 is global::System.Type))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array2[0] = type4;
						global::System.Type typeFromHandle2 = typeof(int);
						if (typeFromHandle2 is not null && !(typeFromHandle2 is global::System.Type))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array2[1] = typeFromHandle2;
						global::System.Type type5 = t;
						if (type5 is not null && !(type5 is global::System.Type))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array2[2] = type5;
						global::System.Type typeFromHandle3 = typeof(global::MessagePack.IFormatterResolver);
						if (typeFromHandle3 is not null)
						{
							if (!(typeFromHandle3 is global::System.Type))
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							array2[3] = typeFromHandle3;
							il3.EmitCall(type3.GetRuntimeMethod("Serialize", array2));
						}
						else
						{
							array2[3] = typeFromHandle3;
							il3.EmitCall(type3.GetRuntimeMethod("Serialize", array2));
						}
						return;
					}
					throw new global::System.ArrayTypeMismatchException();
				};
				loadEmit = action;
				action = action2;
			}
			else
			{
				bool flag = IsOptimizeTargetType(t);
				il2 = il;
				if (flag)
				{
					action = () =>
					{
						argValue.EmitLoad();
						member.EmitLoadValue(il);
						bool flag2 = t == typeof(byte[]);
						global::System.Reflection.Emit.ILGenerator il3 = il;
						global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinaryTypeInfo).TypeHandle);
						global::System.Reflection.MethodInfo methodInfo;
						if (flag2)
						{
							methodInfo = MessagePackBinaryTypeInfo.WriteBytes;
						}
						else
						{
							global::System.Type type2 = t;
							methodInfo = (from x in MessagePackBinaryTypeInfo.TypeInfo.GetDeclaredMethods("Write" + type2.Name)
								orderby x.GetParameters().Length descending
								select x).First();
						}
						il3.EmitCall(methodInfo);
					};
					loadEmit = null;
				}
				else
				{
					action = () =>
					{
						argResolver.EmitLoad();
						global::System.Reflection.Emit.ILGenerator iLGenerator = il;
						global::System.Reflection.Emit.OpCode call = global::System.Reflection.Emit.OpCodes.Call;
						global::System.Reflection.MethodInfo methodInfo = getFormatterWithVerify;
						global::System.Type[] array = new global::System.Type[1];
						global::System.Type type2 = t;
						if (type2 is not null)
						{
							if (!(type2 is global::System.Type))
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							array[0] = type2;
							iLGenerator.Emit(call, methodInfo.MakeGenericMethod(array));
						}
						else
						{
							array[0] = type2;
							iLGenerator.Emit(call, methodInfo.MakeGenericMethod(array));
						}
					};
					global::System.Action action2 = () =>
					{
						argValue.EmitLoad();
						member.EmitLoadValue(il);
						argResolver.EmitLoad();
						il.EmitCall(getSerialize(t));
					};
					loadEmit = action;
					action = action2;
				}
			}
			EmitOffsetPlusEqual(il2, loadEmit, action, argBytes, argOffset);
		}

		private unsafe static void BuildDeserialize(global::System.Type type, ObjectSerializationInfo info, global::System.Reflection.Emit.ILGenerator il, global::System.Func<int, global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember, global::System.Action> tryEmitLoadCustomFormatter, int firstArgIndex)
		{
			_003C_003Ec__DisplayClass10_0 obj = new _003C_003Ec__DisplayClass10_0();
			obj.il = il;
			obj.tryEmitLoadCustomFormatter = tryEmitLoadCustomFormatter;
			obj.argBytes = new ArgumentField(obj.il, firstArgIndex);
			obj.argOffset = new ArgumentField(obj.il, firstArgIndex + 1);
			obj.argResolver = new ArgumentField(obj.il, firstArgIndex + 2);
			obj.argReadSize = new ArgumentField(obj.il, firstArgIndex + 3);
			global::System.Reflection.Emit.Label label = obj.il.DefineLabel();
			obj.argBytes.EmitLoad();
			obj.argOffset.EmitLoad();
			obj.il.EmitCall(MessagePackBinaryTypeInfo.IsNil);
			obj.il.Emit(global::System.Reflection.Emit.OpCodes.Brfalse_S, label);
			global::System.Reflection.Emit.LocalBuilder local;
			global::System.Reflection.Emit.LocalBuilder localBuilder;
			if (type.GetTypeInfo().IsClass)
			{
				obj.argReadSize.EmitLoad();
				obj.il.EmitLdc_I4(1);
				obj.il.Emit(global::System.Reflection.Emit.OpCodes.Stind_I4);
				obj.il.Emit(global::System.Reflection.Emit.OpCodes.Ldnull);
				obj.il.Emit(global::System.Reflection.Emit.OpCodes.Ret);
				obj.il.MarkLabel(label);
				local = obj.il.DeclareLocal(typeof(int));
				obj.argOffset.EmitLoad();
				obj.il.EmitStloc(local);
				localBuilder = obj.il.DeclareLocal(typeof(int));
				obj.argBytes.EmitLoad();
				obj.argOffset.EmitLoad();
				obj.argReadSize.EmitLoad();
			}
			else
			{
				obj.il.Emit(global::System.Reflection.Emit.OpCodes.Ldstr, "typecode is null, struct not supported");
				obj.il.Emit(global::System.Reflection.Emit.OpCodes.Newobj, invalidOperationExceptionConstructor);
				obj.il.Emit(global::System.Reflection.Emit.OpCodes.Throw);
				obj.il.MarkLabel(label);
				local = obj.il.DeclareLocal(typeof(int));
				obj.argOffset.EmitLoad();
				obj.il.EmitStloc(local);
				localBuilder = obj.il.DeclareLocal(typeof(int));
				obj.argBytes.EmitLoad();
				obj.argOffset.EmitLoad();
				obj.argReadSize.EmitLoad();
			}
			ILGeneratorExtensions.EmitCall(obj.il, info.IsIntKey ? MessagePackBinaryTypeInfo.ReadArrayHeader : MessagePackBinaryTypeInfo.ReadMapHeader);
			obj.il.EmitStloc(localBuilder);
			EmitOffsetPlusReadSize(obj.il, obj.argOffset, obj.argReadSize);
			obj.gotoDefault = null;
			if (info.IsIntKey)
			{
				_003C_003Ec__DisplayClass10_1 obj2 = new _003C_003Ec__DisplayClass10_1();
				obj2.CS_0024_003C_003E8__locals1 = obj;
				ObjectSerializationInfo.EmittableMember[] members = info.Members;
				int num = members.Select(_003C_003Ec._003C_003E9._003CBuildDeserialize_003Eb__10_2).DefaultIfEmpty(-1).Max();
				ObjectSerializationInfo.EmittableMember[] members2 = info.Members;
				obj2.intKeyMap = members2.ToDictionary(_003C_003Ec._003C_003E9._003CBuildDeserialize_003Eb__10_3);
				obj2.CS_0024_003C_003E8__locals1.infoList = global::System.Linq.Enumerable.Range(0, num + 1).Select(obj2._003CBuildDeserialize_003Eb__4).ToArray();
			}
			else
			{
				obj.infoList = info.Members.Select(obj._003CBuildDeserialize_003Eb__0).ToArray();
			}
			if (info.IsStringKey)
			{
				_003C_003Ec__DisplayClass10_2 obj3 = new _003C_003Ec__DisplayClass10_2();
				obj3.CS_0024_003C_003E8__locals2 = obj;
				obj3.automata = new AutomataDictionary();
				ObjectSerializationInfo.EmittableMember[] members3 = info.Members;
				int num2 = 0;
				long num3 = 0L;
				while (num2 < members3.Length)
				{
					ObjectSerializationInfo.EmittableMember emittableMember = members3[(nint)num3];
					obj3.automata.Add(emittableMember.StringKey, num2);
					members3 = info.Members;
					num2++;
					num3++;
				}
				obj3.buffer = obj3.CS_0024_003C_003E8__locals2.il.DeclareLocal(typeof(byte).MakeByRefType(), pinned: true);
				obj3.keyArraySegment = obj3.CS_0024_003C_003E8__locals2.il.DeclareLocal(typeof(global::System.ArraySegment<byte>));
				obj3.longKey = obj3.CS_0024_003C_003E8__locals2.il.DeclareLocal(typeof(ulong));
				obj3.p = obj3.CS_0024_003C_003E8__locals2.il.DeclareLocal(typeof(byte*));
				obj3.rest = obj3.CS_0024_003C_003E8__locals2.il.DeclareLocal(typeof(int));
				obj3.CS_0024_003C_003E8__locals2.argBytes.EmitLoad();
				obj3.CS_0024_003C_003E8__locals2.il.EmitLdc_I4(0);
				obj3.CS_0024_003C_003E8__locals2.il.Emit(global::System.Reflection.Emit.OpCodes.Ldelema, typeof(byte));
				obj3.CS_0024_003C_003E8__locals2.il.EmitStloc(obj3.buffer);
				obj3.CS_0024_003C_003E8__locals2.il.EmitIncrementFor(localBuilder, obj3._003CBuildDeserialize_003Eb__5);
				obj3.CS_0024_003C_003E8__locals2.il.Emit(global::System.Reflection.Emit.OpCodes.Ldc_I4_0);
				obj3.CS_0024_003C_003E8__locals2.il.Emit(global::System.Reflection.Emit.OpCodes.Conv_U);
				obj3.CS_0024_003C_003E8__locals2.il.EmitStloc(obj3.buffer);
			}
			else
			{
				_003C_003Ec__DisplayClass10_4 obj4 = new _003C_003Ec__DisplayClass10_4();
				obj4.CS_0024_003C_003E8__locals4 = obj;
				obj4.key = obj4.CS_0024_003C_003E8__locals4.il.DeclareLocal(typeof(int));
				global::System.Reflection.Emit.Label switchDefault = obj4.CS_0024_003C_003E8__locals4.il.DefineLabel();
				_003C_003Ec__DisplayClass10_0 obj5 = obj4.CS_0024_003C_003E8__locals4;
				obj4.switchDefault = switchDefault;
				obj5.il.EmitIncrementFor(localBuilder, obj4._003CBuildDeserialize_003Eb__8);
			}
			obj.argReadSize.EmitLoad();
			obj.argOffset.EmitLoad();
			obj.il.EmitLdloc(local);
			obj.il.Emit(global::System.Reflection.Emit.OpCodes.Sub);
			obj.il.Emit(global::System.Reflection.Emit.OpCodes.Stind_I4);
			global::System.Reflection.Emit.LocalBuilder local2 = EmitNewObject(obj.il, type, info, obj.infoList);
			global::System.Collections.Generic.IEnumerable<global::System.Type> implementedInterfaces = type.GetTypeInfo().ImplementedInterfaces;
			if (implementedInterfaces.Any(_003C_003Ec._003C_003E9._003CBuildDeserialize_003Eb__10_1))
			{
				global::System.Collections.Generic.IEnumerable<global::System.Reflection.MethodInfo> runtimeMethods = type.GetRuntimeMethods();
				global::System.Reflection.MethodInfo[] array = runtimeMethods.Where(_003C_003Ec._003C_003E9._003CBuildDeserialize_003Eb__10_10).ToArray();
				if (array.Length == 1)
				{
					bool isClass = info.IsClass;
					global::System.Reflection.Emit.ILGenerator iLGenerator = obj.il;
					if (isClass)
					{
						iLGenerator.Emit(global::System.Reflection.Emit.OpCodes.Dup);
					}
					else
					{
						iLGenerator.EmitLdloca(local2);
					}
					obj.il.Emit(meth: array[0], opcode: global::System.Reflection.Emit.OpCodes.Call);
				}
				else
				{
					bool isStruct = info.IsStruct;
					global::System.Reflection.Emit.ILGenerator iLGenerator2 = obj.il;
					if (isStruct)
					{
						iLGenerator2.EmitLdloc(local2);
						obj.il.Emit(global::System.Reflection.Emit.OpCodes.Box, type);
					}
					else
					{
						iLGenerator2.Emit(global::System.Reflection.Emit.OpCodes.Dup);
					}
					obj.il.EmitCall(onAfterDeserialize);
				}
			}
			if (info.IsStruct)
			{
				obj.il.Emit(global::System.Reflection.Emit.OpCodes.Ldloc, local2);
			}
			obj.il.Emit(global::System.Reflection.Emit.OpCodes.Ret);
		}

		private static void EmitOffsetPlusReadSize(global::System.Reflection.Emit.ILGenerator il, ArgumentField argOffset, ArgumentField argReadSize)
		{
			((ArgumentField)argOffset).EmitLoad();
			((ArgumentField)argReadSize).EmitLoad();
			il.Emit(global::System.Reflection.Emit.OpCodes.Ldind_I4);
			il.Emit(global::System.Reflection.Emit.OpCodes.Add);
			argOffset.il.EmitStarg(argOffset.i);
		}

		private static void EmitDeserializeValue(global::System.Reflection.Emit.ILGenerator il, DeserializeInfo info, int index, global::System.Func<int, global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember, global::System.Action> tryEmitLoadCustomFormatter, ArgumentField argBytes, ArgumentField argOffset, ArgumentField argResolver, ArgumentField argReadSize)
		{
			ObjectSerializationInfo.EmittableMember memberInfo = info.MemberInfo;
			global::System.Type type = memberInfo.Type;
			global::System.Action action = tryEmitLoadCustomFormatter(index, memberInfo);
			global::System.Reflection.MethodInfo methodInfo;
			if (action != null)
			{
				action();
				((ArgumentField)argBytes).EmitLoad();
				((ArgumentField)argOffset).EmitLoad();
				((ArgumentField)argResolver).EmitLoad();
				((ArgumentField)argReadSize).EmitLoad();
				global::System.Type type2 = typeof(global::MessagePack.Formatters.IMessagePackFormatter<>).MakeGenericType(type);
				global::System.Type[] array = new global::System.Type[4]
				{
					typeof(byte[]),
					typeof(int),
					typeof(global::MessagePack.IFormatterResolver),
					null
				};
				global::System.Type type3 = refInt;
				if (type3 is not null)
				{
					array[3] = type3;
					methodInfo = type2.GetRuntimeMethod("Deserialize", array);
				}
				else
				{
					array[3] = type3;
					methodInfo = type2.GetRuntimeMethod("Deserialize", array);
				}
			}
			else if (IsOptimizeTargetType(type))
			{
				il.EmitLdarg(1);
				il.EmitLdarg(2);
				il.EmitLdarg(4);
				bool flag = type == typeof(byte[]);
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinaryTypeInfo).TypeHandle);
				methodInfo = ((!flag) ? (from x in MessagePackBinaryTypeInfo.TypeInfo.GetDeclaredMethods("Read" + type.Name)
					orderby x.GetParameters().Length descending
					select x).First() : MessagePackBinaryTypeInfo.ReadBytes);
			}
			else
			{
				ArgumentField argumentField = argResolver;
				argumentField.EmitLoad();
				il.EmitCall(getFormatterWithVerify.MakeGenericMethod(type));
				((ArgumentField)argBytes).EmitLoad();
				((ArgumentField)argOffset).EmitLoad();
				argumentField.EmitLoad();
				((ArgumentField)argReadSize).EmitLoad();
				methodInfo = getDeserialize(type);
			}
			il.EmitCall(methodInfo);
			il.EmitStloc(info.LocalField);
		}

		private static global::System.Reflection.Emit.LocalBuilder EmitNewObject(global::System.Reflection.Emit.ILGenerator il, global::System.Type type, ObjectSerializationInfo info, DeserializeInfo[] members)
		{
			global::System.Collections.Generic.IEnumerator<global::MessagePack.Internal.DynamicObjectTypeBuilder.DeserializeInfo> enumerator;
			global::System.Exception ex2;
			if (info.IsClass)
			{
				ObjectSerializationInfo.EmittableMember[] constructorParameters = info.ConstructorParameters;
				if (constructorParameters.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						if ((uint)num >= (uint)constructorParameters.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						ObjectSerializationInfo.EmittableMember item = constructorParameters[(nint)num];
						il.EmitLdloc(members.First((DeserializeInfo x) => x.MemberInfo == item).LocalField);
						if (num + 1L >= constructorParameters.Length)
						{
							break;
						}
						num++;
					}
				}
				il.Emit(con: info.BestmatchConstructor, opcode: global::System.Reflection.Emit.OpCodes.Newobj);
				enumerator = members.Where((DeserializeInfo x) =>
				{
					ObjectSerializationInfo.EmittableMember memberInfo = x.MemberInfo;
					return memberInfo != null && memberInfo.IsWritable;
				}).GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						DeserializeInfo current = enumerator.Current;
						il.Emit(global::System.Reflection.Emit.OpCodes.Dup);
						il.EmitLdloc(current.LocalField);
						current.MemberInfo.EmitStoreValue(il);
					}
				}
				catch (global::System.Exception ex)
				{
					ex2 = ex;
					goto IL_0280;
				}
				ex2 = null;
			}
			else
			{
				global::System.Reflection.Emit.LocalBuilder localBuilder = il.DeclareLocal(type);
				if (info.BestmatchConstructor == null)
				{
					il.Emit(global::System.Reflection.Emit.OpCodes.Ldloca, localBuilder);
					il.Emit(global::System.Reflection.Emit.OpCodes.Initobj, type);
				}
				else
				{
					ObjectSerializationInfo.EmittableMember[] constructorParameters2 = info.ConstructorParameters;
					if (constructorParameters2.Length >= 1)
					{
						long num2 = 0L;
						while (true)
						{
							if ((uint)num2 >= (uint)constructorParameters2.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							ObjectSerializationInfo.EmittableMember item2 = constructorParameters2[(nint)num2];
							il.EmitLdloc(members.First((DeserializeInfo x) => x.MemberInfo == item2).LocalField);
							if (num2 + 1L >= constructorParameters2.Length)
							{
								break;
							}
							num2++;
						}
					}
					il.Emit(con: info.BestmatchConstructor, opcode: global::System.Reflection.Emit.OpCodes.Newobj);
					il.Emit(global::System.Reflection.Emit.OpCodes.Stloc, localBuilder);
				}
				foreach (DeserializeInfo item3 in members.Where((DeserializeInfo x) =>
				{
					ObjectSerializationInfo.EmittableMember memberInfo = x.MemberInfo;
					return memberInfo != null && memberInfo.IsWritable;
				}))
				{
					il.EmitLdloca(localBuilder);
					il.EmitLdloc(item3.LocalField);
					item3.MemberInfo.EmitStoreValue(il);
				}
				return localBuilder;
			}
			IL_0280:
			enumerator?.Dispose();
			if (ex2 == null)
			{
				return null;
			}
			throw ex2;
		}

		private static bool IsOptimizeTargetType(global::System.Type type)
		{
			if (!(type == typeof(short)) && !(type == typeof(int)) && !(type == typeof(long)) && !(type == typeof(ushort)) && !(type == typeof(uint)) && !(type == typeof(ulong)) && !(type == typeof(float)) && !(type == typeof(double)) && !(type == typeof(bool)) && !(type == typeof(byte)) && !(type == typeof(sbyte)))
			{
				return type == typeof(char);
			}
			return true;
		}

		static DynamicObjectTypeBuilder()
		{
			global::System.Collections.Generic.HashSet<global::System.Type> hashSet = new global::System.Collections.Generic.HashSet<global::System.Type>();
			bool flag = hashSet.Add(typeof(object));
			bool flag2 = hashSet.Add(typeof(short));
			bool flag3 = hashSet.Add(typeof(int));
			bool flag4 = hashSet.Add(typeof(long));
			bool flag5 = hashSet.Add(typeof(ushort));
			bool flag6 = hashSet.Add(typeof(uint));
			bool flag7 = hashSet.Add(typeof(ulong));
			bool flag8 = hashSet.Add(typeof(float));
			bool flag9 = hashSet.Add(typeof(double));
			bool flag10 = hashSet.Add(typeof(bool));
			bool flag11 = hashSet.Add(typeof(byte));
			bool flag12 = hashSet.Add(typeof(sbyte));
			bool flag13 = hashSet.Add(typeof(decimal));
			bool flag14 = hashSet.Add(typeof(char));
			bool flag15 = hashSet.Add(typeof(string));
			bool flag16 = hashSet.Add(typeof(global::System.Guid));
			bool flag17 = hashSet.Add(typeof(global::System.TimeSpan));
			bool flag18 = hashSet.Add(typeof(global::System.DateTime));
			bool flag19 = hashSet.Add(typeof(global::System.DateTimeOffset));
			bool flag20 = hashSet.Add(typeof(global::MessagePack.Nil));
			ignoreTypes = hashSet;
			refByte = typeof(byte[]).MakeByRefType();
			refInt = typeof(int).MakeByRefType();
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
			invalidOperationExceptionConstructor = typeof(global::System.InvalidOperationException).GetTypeInfo().DeclaredConstructors.First((global::System.Reflection.ConstructorInfo x) =>
			{
				global::System.Reflection.ParameterInfo[] parameters = x.GetParameters();
				return parameters.Length == 1 && parameters[0].ParameterType == typeof(string);
			});
			onBeforeSerialize = typeof(global::MessagePack.IMessagePackSerializationCallbackReceiver).GetRuntimeMethod("OnBeforeSerialize", global::System.Type.EmptyTypes);
			onAfterDeserialize = typeof(global::MessagePack.IMessagePackSerializationCallbackReceiver).GetRuntimeMethod("OnAfterDeserialize", global::System.Type.EmptyTypes);
			objectCtor = typeof(object).GetTypeInfo().DeclaredConstructors.First((global::System.Reflection.ConstructorInfo x) => x.GetParameters().Length == 0);
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec__DisplayClass10_0
		{
			public global::System.Reflection.Emit.ILGenerator il;

			public global::System.Reflection.Emit.Label? gotoDefault;

			public ArgumentField argBytes;

			public ArgumentField argOffset;

			public ArgumentField argReadSize;

			public DeserializeInfo[] infoList;

			public global::System.Func<int, global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember, global::System.Action> tryEmitLoadCustomFormatter;

			public ArgumentField argResolver;

			internal DeserializeInfo _003CBuildDeserialize_003Eb__0(ObjectSerializationInfo.EmittableMember item)
			{
				return new DeserializeInfo
				{
					MemberInfo = item,
					LocalField = il.DeclareLocal(item.Type)
				};
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec__DisplayClass10_1
		{
			public global::System.Collections.Generic.Dictionary<int, global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember> intKeyMap;

			public _003C_003Ec__DisplayClass10_0 CS_0024_003C_003E8__locals1;

			internal DeserializeInfo _003CBuildDeserialize_003Eb__4(int x)
			{
				DeserializeInfo result;
				if (intKeyMap.TryGetValue(x, out var value))
				{
					result = new DeserializeInfo
					{
						MemberInfo = value,
						LocalField = CS_0024_003C_003E8__locals1.il.DeclareLocal(value.Type),
						SwitchLabel = CS_0024_003C_003E8__locals1.il.DefineLabel()
					};
				}
				else
				{
					_003C_003Ec__DisplayClass10_0 obj = CS_0024_003C_003E8__locals1;
					if (!((global::System.Reflection.Emit.Label?)obj.gotoDefault).HasValue)
					{
						global::System.Reflection.Emit.Label value2 = obj.il.DefineLabel();
						global::System.Reflection.Emit.Label? label = null;
						obj.gotoDefault = value2;
					}
					result = new DeserializeInfo
					{
						MemberInfo = null,
						LocalField = null,
						SwitchLabel = CS_0024_003C_003E8__locals1.gotoDefault.Value
					};
				}
				return result;
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec__DisplayClass10_2
		{
			public global::System.Reflection.Emit.LocalBuilder keyArraySegment;

			public global::System.Reflection.Emit.LocalBuilder buffer;

			public global::System.Reflection.Emit.LocalBuilder p;

			public global::System.Reflection.Emit.LocalBuilder rest;

			public AutomataDictionary automata;

			public global::System.Reflection.Emit.LocalBuilder longKey;

			public _003C_003Ec__DisplayClass10_0 CS_0024_003C_003E8__locals2;

			internal void _003CBuildDeserialize_003Eb__5(global::System.Reflection.Emit.LocalBuilder forILocal)
			{
				_003C_003Ec__DisplayClass10_3 obj = new _003C_003Ec__DisplayClass10_3();
				obj.CS_0024_003C_003E8__locals3 = this;
				obj.readNext = CS_0024_003C_003E8__locals2.il.DefineLabel();
				obj.loopEnd = CS_0024_003C_003E8__locals2.il.DefineLabel();
				CS_0024_003C_003E8__locals2.argBytes.EmitLoad();
				CS_0024_003C_003E8__locals2.argOffset.EmitLoad();
				CS_0024_003C_003E8__locals2.argReadSize.EmitLoad();
				CS_0024_003C_003E8__locals2.il.EmitCall(MessagePackBinaryTypeInfo.ReadStringSegment);
				CS_0024_003C_003E8__locals2.il.EmitStloc(keyArraySegment);
				_003C_003Ec__DisplayClass10_0 obj2 = CS_0024_003C_003E8__locals2;
				EmitOffsetPlusReadSize(obj2.il, obj2.argOffset, obj2.argReadSize);
				CS_0024_003C_003E8__locals2.il.EmitLdloc(buffer);
				CS_0024_003C_003E8__locals2.il.Emit(global::System.Reflection.Emit.OpCodes.Conv_I);
				CS_0024_003C_003E8__locals2.il.EmitLdloca(keyArraySegment);
				CS_0024_003C_003E8__locals2.il.EmitCall(typeof(global::System.ArraySegment<byte>).GetRuntimeProperty("Offset").GetGetMethod());
				CS_0024_003C_003E8__locals2.il.Emit(global::System.Reflection.Emit.OpCodes.Add);
				CS_0024_003C_003E8__locals2.il.EmitStloc(p);
				CS_0024_003C_003E8__locals2.il.EmitLdloca(keyArraySegment);
				CS_0024_003C_003E8__locals2.il.EmitCall(typeof(global::System.ArraySegment<byte>).GetRuntimeProperty("Count").GetGetMethod());
				CS_0024_003C_003E8__locals2.il.EmitStloc(rest);
				CS_0024_003C_003E8__locals2.il.EmitLdloc(rest);
				CS_0024_003C_003E8__locals2.il.Emit(global::System.Reflection.Emit.OpCodes.Brfalse, obj.readNext);
				global::System.Reflection.Emit.ILGenerator il = CS_0024_003C_003E8__locals2.il;
				global::System.Reflection.Emit.LocalBuilder localBuilder = p;
				global::System.Reflection.Emit.LocalBuilder localBuilder2 = rest;
				automata.EmitMatch(il, localBuilder, localBuilder2, longKey, obj._003CBuildDeserialize_003Eb__6, obj._003CBuildDeserialize_003Eb__7);
				CS_0024_003C_003E8__locals2.il.MarkLabel(obj.readNext);
				CS_0024_003C_003E8__locals2.argReadSize.EmitLoad();
				CS_0024_003C_003E8__locals2.argBytes.EmitLoad();
				CS_0024_003C_003E8__locals2.argOffset.EmitLoad();
				CS_0024_003C_003E8__locals2.il.EmitCall(MessagePackBinaryTypeInfo.ReadNextBlock);
				CS_0024_003C_003E8__locals2.il.Emit(global::System.Reflection.Emit.OpCodes.Stind_I4);
				CS_0024_003C_003E8__locals2.il.MarkLabel(obj.loopEnd);
				_003C_003Ec__DisplayClass10_0 obj3 = CS_0024_003C_003E8__locals2;
				EmitOffsetPlusReadSize(obj3.il, obj3.argOffset, obj3.argReadSize);
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec__DisplayClass10_4
		{
			public global::System.Reflection.Emit.LocalBuilder key;

			public global::System.Reflection.Emit.Label switchDefault;

			public _003C_003Ec__DisplayClass10_0 CS_0024_003C_003E8__locals4;

			internal void _003CBuildDeserialize_003Eb__8(global::System.Reflection.Emit.LocalBuilder forILocal)
			{
				global::System.Reflection.Emit.Label label = CS_0024_003C_003E8__locals4.il.DefineLabel();
				CS_0024_003C_003E8__locals4.il.EmitLdloc(forILocal);
				CS_0024_003C_003E8__locals4.il.EmitStloc(key);
				CS_0024_003C_003E8__locals4.il.EmitLdloc(key);
				global::System.Reflection.Emit.ILGenerator iLGenerator = CS_0024_003C_003E8__locals4.il;
				DeserializeInfo[] source = CS_0024_003C_003E8__locals4.infoList;
				global::System.Reflection.Emit.OpCode opcode = global::System.Reflection.Emit.OpCodes.Switch;
				iLGenerator.Emit(opcode, source.Select(_003C_003Ec._003C_003E9._003CBuildDeserialize_003Eb__10_9).ToArray());
				CS_0024_003C_003E8__locals4.il.MarkLabel(switchDefault);
				CS_0024_003C_003E8__locals4.argReadSize.EmitLoad();
				CS_0024_003C_003E8__locals4.argBytes.EmitLoad();
				CS_0024_003C_003E8__locals4.argOffset.EmitLoad();
				CS_0024_003C_003E8__locals4.il.EmitCall(MessagePackBinaryTypeInfo.ReadNextBlock);
				CS_0024_003C_003E8__locals4.il.Emit(global::System.Reflection.Emit.OpCodes.Stind_I4);
				CS_0024_003C_003E8__locals4.il.Emit(global::System.Reflection.Emit.OpCodes.Br, label);
				if (((global::System.Reflection.Emit.Label?)CS_0024_003C_003E8__locals4.gotoDefault).HasValue)
				{
					CS_0024_003C_003E8__locals4.il.MarkLabel(CS_0024_003C_003E8__locals4.gotoDefault.Value);
					CS_0024_003C_003E8__locals4.il.Emit(global::System.Reflection.Emit.OpCodes.Br, switchDefault);
				}
				DeserializeInfo[] array = CS_0024_003C_003E8__locals4.infoList;
				if (array.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					int num3 = 0;
					while (true)
					{
						DeserializeInfo deserializeInfo = array[(nint)num];
						if (deserializeInfo.MemberInfo != null)
						{
							CS_0024_003C_003E8__locals4.il.MarkLabel(deserializeInfo.SwitchLabel);
							_003C_003Ec__DisplayClass10_0 obj = CS_0024_003C_003E8__locals4;
							EmitDeserializeValue(obj.il, deserializeInfo, num2, obj.tryEmitLoadCustomFormatter, obj.argBytes, obj.argOffset, obj.argResolver, obj.argReadSize);
							CS_0024_003C_003E8__locals4.il.Emit(global::System.Reflection.Emit.OpCodes.Br, label);
							num2++;
						}
						if (num3 + 1 >= array.Length)
						{
							break;
						}
						num = (uint)(num3 + 1);
						num3++;
					}
				}
				CS_0024_003C_003E8__locals4.il.MarkLabel(label);
				_003C_003Ec__DisplayClass10_0 obj2 = CS_0024_003C_003E8__locals4;
				EmitOffsetPlusReadSize(obj2.il, obj2.argOffset, obj2.argReadSize);
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec__DisplayClass10_3
		{
			public global::System.Reflection.Emit.Label loopEnd;

			public global::System.Reflection.Emit.Label readNext;

			public _003C_003Ec__DisplayClass10_2 CS_0024_003C_003E8__locals3;

			internal void _003CBuildDeserialize_003Eb__6(global::System.Collections.Generic.KeyValuePair<string, int> x)
			{
				_003C_003Ec__DisplayClass10_0 obj = CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2;
				DeserializeInfo deserializeInfo = obj.infoList[x.Value];
				ObjectSerializationInfo.EmittableMember memberInfo = deserializeInfo.MemberInfo;
				global::System.Reflection.Emit.ILGenerator iLGenerator = obj.il;
				if (memberInfo != null)
				{
					EmitDeserializeValue(argBytes: obj.argBytes, argOffset: obj.argOffset, tryEmitLoadCustomFormatter: obj.tryEmitLoadCustomFormatter, argResolver: obj.argResolver, argReadSize: obj.argReadSize, il: iLGenerator, info: deserializeInfo, index: x.Value);
					CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.il.Emit(global::System.Reflection.Emit.OpCodes.Br, loopEnd);
					return;
				}
				iLGenerator.Emit(global::System.Reflection.Emit.OpCodes.Br, readNext);
			}

			internal void _003CBuildDeserialize_003Eb__7()
			{
				CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals2.il.Emit(global::System.Reflection.Emit.OpCodes.Br, readNext);
			}
		}

		[global::System.SerializableAttribute]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

			internal int _003CBuildDeserialize_003Eb__10_2(ObjectSerializationInfo.EmittableMember x)
			{
				return x.IntKey;
			}

			internal int _003CBuildDeserialize_003Eb__10_3(ObjectSerializationInfo.EmittableMember x)
			{
				return x.IntKey;
			}

			internal global::System.Reflection.Emit.Label _003CBuildDeserialize_003Eb__10_9(DeserializeInfo x)
			{
				return x.SwitchLabel;
			}

			internal bool _003CBuildDeserialize_003Eb__10_1(global::System.Type x)
			{
				return x == typeof(global::MessagePack.IMessagePackSerializationCallbackReceiver);
			}

			internal bool _003CBuildDeserialize_003Eb__10_10(global::System.Reflection.MethodInfo x)
			{
				return x.Name == "OnAfterDeserialize";
			}
		}
	}
}
