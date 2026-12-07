using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace MessagePack.Internal
{
	internal class ObjectSerializationInfo
	{
		public class EmittableMember
		{
			public bool IsProperty => PropertyInfo != null;

			public bool IsField => FieldInfo != null;

			public bool IsWritable { get; set; }

			public bool IsReadable { get; set; }

			public int IntKey { get; set; }

			public string StringKey { get; set; }

			public global::System.Type Type
			{
				get
				{
					if (FieldInfo != null)
					{
						return FieldInfo.FieldType;
					}
					return PropertyInfo.PropertyType;
				}
			}

			public global::System.Reflection.FieldInfo FieldInfo { get; set; }

			public global::System.Reflection.PropertyInfo PropertyInfo { get; set; }

			public string Name
			{
				get
				{
					if (PropertyInfo != null)
					{
						return PropertyInfo.Name;
					}
					return FieldInfo.Name;
				}
			}

			public bool IsValueType => ((!(PropertyInfo != null)) ? ((global::System.Reflection.MemberInfo)FieldInfo) : ((global::System.Reflection.MemberInfo)PropertyInfo)).DeclaringType.GetTypeInfo().IsValueType;

			public global::MessagePack.MessagePackFormatterAttribute GetMessagePackFormatterAttribtue()
			{
				return ((!(PropertyInfo != null)) ? ((global::System.Reflection.MemberInfo)FieldInfo) : ((global::System.Reflection.MemberInfo)PropertyInfo)).GetCustomAttribute<global::MessagePack.MessagePackFormatterAttribute>(inherit: true);
			}

			public global::System.Runtime.Serialization.DataMemberAttribute GetDataMemberAttribute()
			{
				return ((!(PropertyInfo != null)) ? ((global::System.Reflection.MemberInfo)FieldInfo) : ((global::System.Reflection.MemberInfo)PropertyInfo)).GetCustomAttribute<global::System.Runtime.Serialization.DataMemberAttribute>(inherit: true);
			}

			public void EmitLoadValue(global::System.Reflection.Emit.ILGenerator il)
			{
				if (PropertyInfo != null)
				{
					il.EmitCall(PropertyInfo.GetGetMethod(nonPublic: true));
				}
				else
				{
					il.Emit(field: FieldInfo, opcode: global::System.Reflection.Emit.OpCodes.Ldfld);
				}
			}

			public void EmitStoreValue(global::System.Reflection.Emit.ILGenerator il)
			{
				if (PropertyInfo != null)
				{
					il.EmitCall(PropertyInfo.GetSetMethod(nonPublic: true));
				}
				else
				{
					il.Emit(field: FieldInfo, opcode: global::System.Reflection.Emit.OpCodes.Stfld);
				}
			}
		}

		[global::System.SerializableAttribute]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

			public static global::System.Func<global::System.Reflection.ConstructorInfo, bool> _003C_003E9__29_0;

			public static global::System.Func<global::System.Reflection.ConstructorInfo, bool> _003C_003E9__29_1;

			public static global::System.Func<global::System.Reflection.ConstructorInfo, bool> _003C_003E9__29_2;

			public static global::System.Func<global::System.Reflection.ConstructorInfo, int> _003C_003E9__29_3;

			public static global::System.Func<global::System.Collections.Generic.KeyValuePair<string, global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember>, string> _003C_003E9__29_6;

			public static global::System.Func<global::System.Collections.Generic.KeyValuePair<string, global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember>, global::System.Collections.Generic.KeyValuePair<string, global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember>> _003C_003E9__29_7;

			public static global::System.Func<global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember, int> _003C_003E9__29_4;

			public static global::System.Func<global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember, int> _003C_003E9__29_5;

			internal bool _003CCreateOrNull_003Eb__29_0(global::System.Reflection.ConstructorInfo x)
			{
				return x.IsPublic;
			}

			internal bool _003CCreateOrNull_003Eb__29_1(global::System.Reflection.ConstructorInfo x)
			{
				return x.GetCustomAttribute<global::MessagePack.SerializationConstructorAttribute>(inherit: false) != null;
			}

			internal bool _003CCreateOrNull_003Eb__29_2(global::System.Reflection.ConstructorInfo x)
			{
				return x.IsPublic;
			}

			internal int _003CCreateOrNull_003Eb__29_3(global::System.Reflection.ConstructorInfo x)
			{
				return x.GetParameters().Length;
			}

			internal string _003CCreateOrNull_003Eb__29_6(global::System.Collections.Generic.KeyValuePair<string, global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember> x)
			{
				return x.Key;
			}

			internal global::System.Collections.Generic.KeyValuePair<string, global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember> _003CCreateOrNull_003Eb__29_7(global::System.Collections.Generic.KeyValuePair<string, global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember> x)
			{
				return x;
			}

			internal int _003CCreateOrNull_003Eb__29_4(EmittableMember x)
			{
				return x.IntKey;
			}

			internal int _003CCreateOrNull_003Eb__29_5(EmittableMember x)
			{
				return x.GetDataMemberAttribute()?.Order ?? int.MaxValue;
			}
		}

		public global::System.Type Type { get; set; }

		public bool IsIntKey { get; set; }

		public bool IsStringKey => !IsIntKey;

		public bool IsClass { get; set; }

		public bool IsStruct => !IsClass;

		public global::System.Reflection.ConstructorInfo BestmatchConstructor { get; set; }

		public EmittableMember[] ConstructorParameters { get; set; }

		public EmittableMember[] Members { get; set; }

		private ObjectSerializationInfo()
		{
		}

		public static ObjectSerializationInfo CreateOrNull(global::System.Type type, bool forceStringKey, bool contractless, bool allowPrivate)
		{
			global::System.Collections.Generic.List<global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember> list = default;
			global::System.Reflection.ConstructorInfo ctor = default;
			int num18 = default;
			global::System.Exception ex19 = default;
			bool flag7 = default;
			EmittableMember emittableMember34 = default;
			bool isWritable3 = default;
			EmittableMember emittableMember33 = default;
			bool isWritable = default;
			EmittableMember emittableMember14 = default;
			EmittableMember emittableMember10 = default;
			global::MessagePack.KeyAttribute keyAttribute = default;
			int num6 = default;
			int? num5 = default;
			bool flag3 = default;
			global::System.Reflection.TypeInfo typeInfo = type.GetTypeInfo();
			int num;
			bool flag;
			if (!typeInfo.IsClass)
			{
				if (typeInfo.IsInterface)
				{
					num = 1;
					flag = true;
				}
				else
				{
					flag = typeInfo.IsAbstract;
					num = (flag ? 1 : 0);
				}
			}
			else
			{
				num = 1;
				flag = true;
			}
			global::MessagePack.MessagePackObjectAttribute customAttribute = typeInfo.GetCustomAttribute<global::MessagePack.MessagePackObjectAttribute>();
			global::System.Runtime.Serialization.DataContractAttribute customAttribute2 = typeInfo.GetCustomAttribute<global::System.Runtime.Serialization.DataContractAttribute>();
			ObjectSerializationInfo objectSerializationInfo;
			if (customAttribute == null && customAttribute2 == null && !forceStringKey && !contractless)
			{
				objectSerializationInfo = null;
				return objectSerializationInfo;
			}
			global::System.Collections.Generic.Dictionary<int, global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember> dictionary = new global::System.Collections.Generic.Dictionary<int, global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember>();
			global::System.Collections.Generic.Dictionary<string, global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember> dictionary2 = new global::System.Collections.Generic.Dictionary<string, global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember>();
			if (forceStringKey || contractless)
			{
				goto IL_01cd;
			}
			int? num2;
			if (customAttribute != null)
			{
				if (customAttribute.KeyAsPropertyName)
				{
					goto IL_01cd;
				}
				num2 = 0;
			}
			else
			{
				num2 = 0;
			}
			IL_0e6b:
			global::System.Collections.Generic.IEnumerator<global::System.Reflection.PropertyInfo> enumerator = type.GetRuntimeProperties().GetEnumerator();
			int num3 = 0;
			bool flag2 = true;
			int? num4 = num2;
			EmittableMember emittableMember = null;
			EmittableMember emittableMember2 = null;
			EmittableMember emittableMember3 = null;
			EmittableMember emittableMember4 = null;
			global::System.Exception ex8;
			while (true)
			{
				EmittableMember emittableMember5;
				bool flag4;
				EmittableMember emittableMember7;
				bool flag5;
				try
				{
					while (true)
					{
						IL_0ebf_2:
						flag3 = true;
						num5 = num2;
						num6 = 0;
						while (true)
						{
							flag3 = flag2;
							num5 = num4;
							num6 = num3;
							if (!enumerator.MoveNext())
							{
								break;
							}
							flag3 = flag2;
							num5 = num4;
							num6 = num3;
							global::System.Reflection.PropertyInfo current = enumerator.Current;
							flag3 = flag2;
							num5 = num4;
							num6 = num3;
							if (current.GetCustomAttribute<global::MessagePack.IgnoreMemberAttribute>(inherit: true) != null)
							{
								continue;
							}
							flag3 = flag2;
							num5 = num4;
							num6 = num3;
							if (current.GetCustomAttribute<global::System.Runtime.Serialization.IgnoreDataMemberAttribute>(inherit: true) != null)
							{
								continue;
							}
							flag3 = flag2;
							num5 = num4;
							num6 = num3;
							if (current.IsIndexer())
							{
								continue;
							}
							flag3 = flag2;
							num5 = num4;
							num6 = num3;
							flag3 = flag2;
							num5 = num4;
							num6 = num3;
							global::System.Reflection.MethodInfo getMethod = current.GetGetMethod(nonPublic: true);
							flag3 = flag2;
							num5 = num4;
							num6 = num3;
							global::System.Reflection.MethodInfo setMethod = current.GetSetMethod(nonPublic: true);
							flag3 = flag2;
							num5 = num4;
							num6 = num3;
							flag3 = flag2;
							num5 = num4;
							num6 = num3;
							emittableMember5 = new EmittableMember();
							flag3 = flag2;
							num5 = num4;
							num6 = num3;
							emittableMember5.PropertyInfo = current;
							flag3 = flag2;
							num5 = num4;
							num6 = num3;
							flag3 = flag2;
							num5 = num4;
							num6 = num3;
							flag4 = getMethod != null;
							EmittableMember emittableMember6;
							bool isReadable;
							if (flag4)
							{
								if (allowPrivate)
								{
									emittableMember6 = emittableMember5;
									emittableMember7 = emittableMember5;
								}
								else
								{
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									if (!getMethod.IsPublic)
									{
										EmittableMember emittableMember8 = ((!flag4) ? emittableMember3 : emittableMember5);
										emittableMember7 = ((!flag4) ? emittableMember4 : emittableMember5);
										isReadable = false;
										emittableMember6 = emittableMember8;
										goto IL_1283;
									}
									EmittableMember emittableMember9 = ((!flag4) ? emittableMember3 : emittableMember5);
									emittableMember7 = ((!flag4) ? emittableMember4 : emittableMember5);
									emittableMember6 = emittableMember9;
								}
								flag3 = flag2;
								num5 = num4;
								num6 = num3;
								isReadable = !getMethod.IsStatic;
							}
							else
							{
								emittableMember6 = emittableMember5;
								isReadable = flag4;
								emittableMember7 = emittableMember5;
								goto IL_12bf;
							}
							IL_1283:
							flag3 = flag2;
							num5 = num4;
							num6 = num3;
							goto IL_12bf;
							IL_1b40:
							if (num4.HasValue)
							{
								int? intKey = keyAttribute.IntKey;
								flag3 = false;
								num5 = num4;
								num6 = num3;
								int key = (emittableMember10.IntKey = intKey.Value);
								flag3 = false;
								num5 = num4;
								num6 = num3;
								flag3 = false;
								num5 = num4;
								num6 = num3;
								if (!dictionary.ContainsKey(key))
								{
									int intKey2 = emittableMember10.IntKey;
									flag3 = false;
									num5 = num4;
									num6 = num3;
									dictionary.Add(intKey2, emittableMember10);
									EmittableMember emittableMember11 = ((!flag5) ? emittableMember : emittableMember7);
									EmittableMember emittableMember12 = ((!flag5) ? emittableMember2 : emittableMember7);
									EmittableMember emittableMember13 = ((!flag4) ? emittableMember3 : emittableMember5);
									emittableMember4 = ((!flag4) ? emittableMember4 : emittableMember5);
									emittableMember3 = emittableMember13;
									emittableMember2 = emittableMember12;
									emittableMember = emittableMember11;
									flag2 = false;
									goto IL_0ebf_2;
								}
								flag3 = false;
								num5 = num4;
								num6 = num3;
								flag3 = false;
								num5 = num4;
								num6 = num3;
								string fullName = type.FullName;
								flag3 = false;
								num5 = num4;
								num6 = num3;
								string name = current.Name;
								flag3 = false;
								num5 = num4;
								num6 = num3;
								flag3 = false;
								num5 = num4;
								num6 = num3;
								flag3 = false;
								num5 = num4;
								num6 = num3;
								string message = "key is duplicated, all members key must be unique. type: " + fullName + " member:" + name;
								flag3 = false;
								num5 = num4;
								num6 = num3;
								flag3 = false;
								num5 = num4;
								num6 = num3;
								flag3 = false;
								num5 = num4;
								num6 = num3;
								MessagePackDynamicObjectResolverException ex = new MessagePackDynamicObjectResolverException(message);
								flag3 = false;
								num5 = num4;
								num6 = num3;
								flag3 = false;
								num5 = num4;
								num6 = num3;
								throw ex;
							}
							emittableMember10.StringKey = keyAttribute.StringKey;
							flag3 = false;
							num5 = num4;
							num6 = num3;
							flag3 = false;
							num5 = num4;
							num6 = 0;
							if (dictionary2 == null)
							{
								throw new global::System.NullReferenceException();
							}
							string stringKey = emittableMember10.StringKey;
							flag3 = false;
							num5 = num4;
							num6 = num3;
							if (!dictionary2.ContainsKey(stringKey))
							{
								string stringKey2 = emittableMember10.StringKey;
								emittableMember10.IntKey = num3;
								flag3 = false;
								num5 = num4;
								num6 = num3 + 1;
								dictionary2.Add(stringKey2, emittableMember10);
								goto IL_2330;
							}
							flag3 = false;
							num5 = num4;
							num6 = num3;
							flag3 = false;
							num5 = num4;
							num6 = num3;
							string fullName2 = type.FullName;
							flag3 = false;
							num5 = num4;
							num6 = num3;
							string name2 = current.Name;
							flag3 = false;
							num5 = num4;
							num6 = num3;
							flag3 = false;
							num5 = num4;
							num6 = num3;
							flag3 = false;
							num5 = num4;
							num6 = num3;
							string message2 = "key is duplicated, all members key must be unique. type: " + fullName2 + " member:" + name2;
							flag3 = false;
							num5 = num4;
							num6 = num3;
							flag3 = false;
							num5 = num4;
							num6 = num3;
							flag3 = false;
							num5 = num4;
							num6 = num3;
							MessagePackDynamicObjectResolverException ex2 = new MessagePackDynamicObjectResolverException(message2);
							flag3 = false;
							num5 = num4;
							num6 = num3;
							flag3 = false;
							num5 = num4;
							num6 = num3;
							throw ex2;
							IL_1473:
							flag3 = flag2;
							num5 = num4;
							num6 = num3;
							emittableMember14.IsWritable = isWritable;
							flag3 = flag2;
							num5 = num4;
							num6 = num3;
							if (!emittableMember10.IsReadable && !emittableMember10.IsWritable)
							{
								EmittableMember emittableMember15 = ((!flag5) ? emittableMember : emittableMember7);
								EmittableMember emittableMember16 = ((!flag5) ? emittableMember2 : emittableMember7);
								EmittableMember emittableMember17 = ((!flag4) ? emittableMember3 : emittableMember5);
								emittableMember4 = ((!flag4) ? emittableMember4 : emittableMember5);
								emittableMember3 = emittableMember17;
								emittableMember2 = emittableMember16;
								emittableMember = emittableMember15;
								goto IL_0ebf_2;
							}
							if (customAttribute != null)
							{
								flag3 = flag2;
								num5 = num4;
								num6 = num3;
								keyAttribute = current.GetCustomAttribute<global::MessagePack.KeyAttribute>(inherit: true);
								if (keyAttribute == null)
								{
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									string fullName3 = type.FullName;
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									string name3 = current.Name;
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									string message3 = "all public members must mark KeyAttribute or IgnoreMemberAttribute. type: " + fullName3 + " member:" + name3;
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									MessagePackDynamicObjectResolverException ex3 = new MessagePackDynamicObjectResolverException(message3);
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									throw ex3;
								}
								if (!keyAttribute.IntKey.HasValue && keyAttribute.StringKey == null)
								{
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									string fullName4 = type.FullName;
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									string name4 = current.Name;
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									string message4 = "both IntKey and StringKey are null. type: " + fullName4 + " member:" + name4;
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									MessagePackDynamicObjectResolverException ex4 = new MessagePackDynamicObjectResolverException(message4);
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									throw ex4;
								}
							}
							else
							{
								flag3 = flag2;
								num5 = num4;
								num6 = num3;
								global::System.Runtime.Serialization.DataMemberAttribute customAttribute3 = current.GetCustomAttribute<global::System.Runtime.Serialization.DataMemberAttribute>(inherit: true);
								if (customAttribute3 == null)
								{
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									string fullName5 = type.FullName;
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									string name5 = current.Name;
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									string message5 = "all public members must mark DataMemberAttribute or IgnoreMemberAttribute. type: " + fullName5 + " member:" + name5;
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									MessagePackDynamicObjectResolverException ex5 = new MessagePackDynamicObjectResolverException(message5);
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									throw ex5;
								}
								int order = customAttribute3.Order;
								if (order != -1)
								{
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									keyAttribute = new global::MessagePack.KeyAttribute(order);
								}
								else
								{
									string name6 = customAttribute3.Name;
									if (name6 != null)
									{
										flag3 = flag2;
										num5 = num4;
										num6 = num3;
										flag3 = flag2;
										num5 = num4;
										num6 = num3;
										keyAttribute = new global::MessagePack.KeyAttribute(name6);
									}
									else
									{
										flag3 = flag2;
										num5 = num4;
										num6 = num3;
										string name7 = current.Name;
										flag3 = flag2;
										num5 = num4;
										num6 = num3;
										flag3 = flag2;
										num5 = num4;
										num6 = num3;
										keyAttribute = new global::MessagePack.KeyAttribute(name7);
									}
								}
							}
							if (flag2)
							{
								flag3 = false;
								num5 = num4;
								num6 = num3;
								num4 = keyAttribute.IntKey;
								goto IL_1b40;
							}
							if (!num4.HasValue)
							{
								flag3 = false;
								num5 = num4;
								num6 = num3;
								if (keyAttribute.StringKey != null)
								{
									goto IL_1b40;
								}
							}
							else
							{
								flag3 = false;
								num5 = num4;
								num6 = num3;
								if (keyAttribute.IntKey.HasValue)
								{
									goto IL_1b40;
								}
							}
							flag3 = false;
							num5 = num4;
							num6 = num3;
							flag3 = false;
							num5 = num4;
							num6 = num3;
							string fullName6 = type.FullName;
							flag3 = false;
							num5 = num4;
							num6 = num3;
							string name8 = current.Name;
							flag3 = false;
							num5 = num4;
							num6 = num3;
							flag3 = false;
							num5 = num4;
							num6 = num3;
							flag3 = false;
							num5 = num4;
							num6 = num3;
							string message6 = "all members key type must be same. type: " + fullName6 + " member:" + name8;
							flag3 = false;
							num5 = num4;
							num6 = num3;
							flag3 = false;
							num5 = num4;
							num6 = num3;
							flag3 = false;
							num5 = num4;
							num6 = num3;
							MessagePackDynamicObjectResolverException ex6 = new MessagePackDynamicObjectResolverException(message6);
							flag3 = false;
							num5 = num4;
							num6 = num3;
							flag3 = false;
							num5 = num4;
							num6 = num3;
							throw ex6;
							IL_12bf:
							emittableMember6.IsReadable = isReadable;
							flag3 = flag2;
							num5 = num4;
							num6 = num3;
							flag5 = setMethod != null;
							if (flag5)
							{
								if (allowPrivate)
								{
									emittableMember14 = emittableMember7;
									emittableMember10 = emittableMember7;
								}
								else
								{
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									flag3 = flag2;
									num5 = num4;
									num6 = num3;
									if (!setMethod.IsPublic)
									{
										EmittableMember emittableMember18 = ((!flag5) ? emittableMember : emittableMember7);
										emittableMember10 = ((!flag5) ? emittableMember2 : emittableMember7);
										isWritable = false;
										emittableMember14 = emittableMember18;
										goto IL_1473;
									}
									EmittableMember emittableMember19 = ((!flag5) ? emittableMember : emittableMember7);
									emittableMember10 = ((!flag5) ? emittableMember2 : emittableMember7);
									emittableMember14 = emittableMember19;
								}
								flag3 = flag2;
								num5 = num4;
								num6 = num3;
								isWritable = !setMethod.IsStatic;
							}
							else
							{
								emittableMember14 = emittableMember7;
								isWritable = flag5;
								emittableMember10 = emittableMember7;
							}
							goto IL_1473;
						}
						break;
					}
				}
				catch (global::System.Exception ex7)
				{
					ex8 = ex7;
					if (enumerator == null)
					{
						break;
					}
					goto IL_2412;
				}
				if (enumerator != null)
				{
					ex8 = null;
					flag3 = flag2;
					num5 = num4;
					num6 = num3;
					goto IL_2412;
				}
				ex8 = null;
				flag3 = flag2;
				num5 = num4;
				num6 = num3;
				break;
				IL_2330:
				int num7 = num3 + 1;
				EmittableMember emittableMember20 = ((!flag5) ? emittableMember : emittableMember7);
				EmittableMember emittableMember21 = ((!flag5) ? emittableMember2 : emittableMember7);
				EmittableMember emittableMember22 = ((!flag4) ? emittableMember3 : emittableMember5);
				emittableMember4 = ((!flag4) ? emittableMember4 : emittableMember5);
				emittableMember3 = emittableMember22;
				emittableMember2 = emittableMember21;
				emittableMember = emittableMember20;
				flag2 = false;
				num3 = num7;
				continue;
				IL_2412:
				enumerator.Dispose();
				break;
			}
			global::System.Collections.Generic.IEnumerator<global::System.Reflection.FieldInfo> enumerator2;
			int? num9 = default;
			global::System.Exception ex16;
			if (ex8 == null)
			{
				enumerator2 = type.GetRuntimeFields().GetEnumerator();
				int? num8 = num5;
				try
				{
					while (true)
					{
						IL_2464:
						num9 = num5;
						while (true)
						{
							num9 = num8;
							if (!enumerator2.MoveNext())
							{
								break;
							}
							num9 = num8;
							global::System.Reflection.FieldInfo current2 = enumerator2.Current;
							num9 = num8;
							if (current2.GetCustomAttribute<global::MessagePack.IgnoreMemberAttribute>(inherit: true) != null)
							{
								continue;
							}
							num9 = num8;
							if (current2.GetCustomAttribute<global::System.Runtime.Serialization.IgnoreDataMemberAttribute>(inherit: true) != null)
							{
								continue;
							}
							num9 = num8;
							if (current2.GetCustomAttribute<global::System.Runtime.CompilerServices.CompilerGeneratedAttribute>(inherit: true) != null)
							{
								continue;
							}
							num9 = num8;
							num9 = num8;
							if (current2.IsStatic)
							{
								continue;
							}
							num9 = num8;
							num9 = num8;
							EmittableMember emittableMember23 = new EmittableMember();
							num9 = num8;
							emittableMember23.FieldInfo = current2;
							num9 = num8;
							bool isWritable2;
							if (allowPrivate)
							{
								emittableMember23.IsReadable = true;
								isWritable2 = true;
							}
							else
							{
								num9 = num8;
								emittableMember23.IsReadable = current2.IsPublic;
								num9 = num8;
								if (current2.IsPublic)
								{
									num9 = num8;
									isWritable2 = !current2.IsInitOnly;
								}
								else
								{
									isWritable2 = false;
								}
							}
							bool isReadable2 = emittableMember23.IsReadable;
							emittableMember23.IsWritable = isWritable2;
							if (!isReadable2 && !emittableMember23.IsWritable)
							{
								goto IL_2464;
							}
							global::MessagePack.KeyAttribute keyAttribute2;
							if (customAttribute != null)
							{
								num9 = num8;
								keyAttribute2 = current2.GetCustomAttribute<global::MessagePack.KeyAttribute>(inherit: true);
								if (keyAttribute2 == null)
								{
									num9 = num8;
									num9 = num8;
									string fullName7 = type.FullName;
									num9 = num8;
									string name9 = current2.Name;
									num9 = num8;
									num9 = num8;
									num9 = num8;
									string message7 = "all public members must mark KeyAttribute or IgnoreMemberAttribute. type: " + fullName7 + " member:" + name9;
									num9 = num8;
									num9 = num8;
									num9 = num8;
									MessagePackDynamicObjectResolverException ex9 = new MessagePackDynamicObjectResolverException(message7);
									num9 = num8;
									num9 = num8;
									throw ex9;
								}
								if (!keyAttribute2.IntKey.HasValue && keyAttribute2.StringKey == null)
								{
									num9 = num8;
									num9 = num8;
									string fullName8 = type.FullName;
									num9 = num8;
									string name10 = current2.Name;
									num9 = num8;
									num9 = num8;
									num9 = num8;
									string message8 = "both IntKey and StringKey are null. type: " + fullName8 + " member:" + name10;
									num9 = num8;
									num9 = num8;
									num9 = num8;
									MessagePackDynamicObjectResolverException ex10 = new MessagePackDynamicObjectResolverException(message8);
									num9 = num8;
									num9 = num8;
									throw ex10;
								}
							}
							else
							{
								num9 = num8;
								global::System.Runtime.Serialization.DataMemberAttribute customAttribute4 = current2.GetCustomAttribute<global::System.Runtime.Serialization.DataMemberAttribute>(inherit: true);
								if (customAttribute4 == null)
								{
									num9 = num8;
									num9 = num8;
									string fullName9 = type.FullName;
									num9 = num8;
									string name11 = current2.Name;
									num9 = num8;
									num9 = num8;
									num9 = num8;
									string message9 = "all public members must mark DataMemberAttribute or IgnoreMemberAttribute. type: " + fullName9 + " member:" + name11;
									num9 = num8;
									num9 = num8;
									num9 = num8;
									MessagePackDynamicObjectResolverException ex11 = new MessagePackDynamicObjectResolverException(message9);
									num9 = num8;
									num9 = num8;
									throw ex11;
								}
								int order2 = customAttribute4.Order;
								if (order2 != -1)
								{
									num9 = num8;
									num9 = num8;
									keyAttribute2 = new global::MessagePack.KeyAttribute(order2);
								}
								else
								{
									string name12 = customAttribute4.Name;
									if (name12 != null)
									{
										num9 = num8;
										num9 = num8;
										keyAttribute2 = new global::MessagePack.KeyAttribute(name12);
									}
									else
									{
										num9 = num8;
										string name13 = current2.Name;
										num9 = num8;
										num9 = num8;
										keyAttribute2 = new global::MessagePack.KeyAttribute(name13);
									}
								}
							}
							if (flag3)
							{
								num9 = num8;
								num8 = keyAttribute2.IntKey;
							}
							else
							{
								if (!num8.HasValue)
								{
									num9 = num8;
									if (keyAttribute2.StringKey != null)
									{
										goto IL_2a8b;
									}
								}
								else
								{
									num9 = num8;
									if (keyAttribute2.IntKey.HasValue)
									{
										goto IL_2a8b;
									}
								}
								num9 = num8;
								num9 = num8;
								string fullName10 = type.FullName;
								num9 = num8;
								string name14 = current2.Name;
								num9 = num8;
								num9 = num8;
								num9 = num8;
								string message10 = "all members key type must be same. type: " + fullName10 + " member:" + name14;
								num9 = num8;
								num9 = num8;
								num9 = num8;
								MessagePackDynamicObjectResolverException ex12 = new MessagePackDynamicObjectResolverException(message10);
								num9 = num8;
								num9 = num8;
								throw ex12;
							}
							IL_2a8b:
							if (num8.HasValue)
							{
								int? intKey3 = keyAttribute2.IntKey;
								num9 = num8;
								int key2 = (emittableMember23.IntKey = intKey3.Value);
								num9 = num8;
								num9 = num8;
								if (dictionary.ContainsKey(key2))
								{
									num9 = num8;
									num9 = num8;
									string fullName11 = type.FullName;
									num9 = num8;
									string name15 = current2.Name;
									num9 = num8;
									num9 = num8;
									num9 = num8;
									string message11 = "key is duplicated, all members key must be unique. type: " + fullName11 + " member:" + name15;
									num9 = num8;
									num9 = num8;
									num9 = num8;
									MessagePackDynamicObjectResolverException ex13 = new MessagePackDynamicObjectResolverException(message11);
									num9 = num8;
									num9 = num8;
									throw ex13;
								}
								int intKey4 = emittableMember23.IntKey;
								num9 = num8;
								dictionary.Add(intKey4, emittableMember23);
								flag3 = false;
							}
							else
							{
								emittableMember23.StringKey = keyAttribute2.StringKey;
								num9 = num8;
								num9 = num8;
								string stringKey3 = emittableMember23.StringKey;
								num9 = num8;
								if (dictionary2.ContainsKey(stringKey3))
								{
									num9 = num8;
									num9 = num8;
									string fullName12 = type.FullName;
									num9 = num8;
									string name16 = current2.Name;
									num9 = num8;
									num9 = num8;
									num9 = num8;
									string message12 = "key is duplicated, all members key must be unique. type: " + fullName12 + " member:" + name16;
									num9 = num8;
									num9 = num8;
									num9 = num8;
									MessagePackDynamicObjectResolverException ex14 = new MessagePackDynamicObjectResolverException(message12);
									num9 = num8;
									num9 = num8;
									throw ex14;
								}
								string stringKey4 = emittableMember23.StringKey;
								emittableMember23.IntKey = num6;
								num9 = num8;
								dictionary2.Add(stringKey4, emittableMember23);
								flag3 = false;
								num6++;
							}
							goto IL_2464;
						}
						break;
					}
				}
				catch (global::System.Exception ex15)
				{
					ex16 = ex15;
					if (enumerator2 == null)
					{
						goto IL_2ee0;
					}
					goto IL_2ed1;
				}
				if (enumerator2 != null)
				{
					ex16 = null;
					num9 = num8;
					goto IL_2ed1;
				}
				ex16 = null;
				num9 = num8;
				goto IL_2ee0;
			}
			throw ex8;
			IL_01cd:
			int num11;
			if (customAttribute == null)
			{
				uint num10 = ((!forceStringKey) ? 1u : 0u) & 1u;
				num2 = (forceStringKey ? ((int?)null) : new int?(0));
				num11 = (int)num10;
			}
			else if (forceStringKey)
			{
				uint num12 = ((!forceStringKey) ? 1u : 0u) & 1u;
				num2 = (forceStringKey ? ((int?)null) : new int?(0));
				num11 = (int)num12;
			}
			else
			{
				bool keyAsPropertyName = customAttribute.KeyAsPropertyName;
				int num13 = (keyAsPropertyName ? 1 : 0) ^ 1;
				num2 = (((byte)(sbyte)((keyAsPropertyName ? 1 : 0) ^ 1) == (byte)0) ? ((int?)null) : new int?(0));
				num11 = num13;
			}
			global::System.Collections.Generic.IEnumerator<global::System.Reflection.PropertyInfo> enumerator3 = type.GetRuntimeProperties().GetEnumerator();
			int num14 = 0;
			EmittableMember emittableMember24 = null;
			EmittableMember emittableMember25 = null;
			EmittableMember emittableMember26 = null;
			EmittableMember emittableMember27 = null;
			int num15 = default;
			global::System.Exception ex18;
			try
			{
				while (true)
				{
					IL_031a:
					num15 = 0;
					while (true)
					{
						num15 = num14;
						if (!enumerator3.MoveNext())
						{
							break;
						}
						num15 = num14;
						global::System.Reflection.PropertyInfo current3 = enumerator3.Current;
						num15 = num14;
						if (current3.GetCustomAttribute<global::MessagePack.IgnoreMemberAttribute>(inherit: true) != null)
						{
							continue;
						}
						num15 = num14;
						if (current3.GetCustomAttribute<global::System.Runtime.Serialization.IgnoreDataMemberAttribute>(inherit: true) != null)
						{
							continue;
						}
						num15 = num14;
						if (current3.IsIndexer())
						{
							continue;
						}
						num15 = num14;
						num15 = num14;
						global::System.Reflection.MethodInfo getMethod2 = current3.GetGetMethod(nonPublic: true);
						num15 = num14;
						global::System.Reflection.MethodInfo setMethod2 = current3.GetSetMethod(nonPublic: true);
						num15 = num14;
						num15 = num14;
						EmittableMember emittableMember28 = new EmittableMember();
						num15 = num14;
						emittableMember28.PropertyInfo = current3;
						num15 = num14;
						num15 = num14;
						bool flag6 = getMethod2 != null;
						EmittableMember emittableMember29;
						EmittableMember emittableMember30;
						bool isReadable3;
						if (flag6)
						{
							if (allowPrivate)
							{
								emittableMember29 = emittableMember28;
								emittableMember30 = emittableMember28;
							}
							else
							{
								num15 = num14;
								num15 = num14;
								if (!getMethod2.IsPublic)
								{
									EmittableMember emittableMember31 = ((!flag6) ? emittableMember26 : emittableMember28);
									emittableMember30 = ((!flag6) ? emittableMember27 : emittableMember28);
									isReadable3 = false;
									emittableMember29 = emittableMember31;
									num15 = num14;
									goto IL_05f9;
								}
								EmittableMember emittableMember32 = ((!flag6) ? emittableMember26 : emittableMember28);
								emittableMember30 = ((!flag6) ? emittableMember27 : emittableMember28);
								emittableMember29 = emittableMember32;
							}
							num15 = num14;
							isReadable3 = !getMethod2.IsStatic;
							num15 = num14;
							goto IL_05f9;
						}
						emittableMember29 = emittableMember28;
						isReadable3 = flag6;
						emittableMember30 = emittableMember28;
						goto IL_05f9;
						IL_076d:
						num15 = num14;
						emittableMember33.IsWritable = isWritable3;
						num15 = num14;
						string name17 = current3.Name;
						num15 = num14;
						emittableMember34.StringKey = name17;
						num15 = num14;
						if (!emittableMember34.IsReadable && !emittableMember34.IsWritable)
						{
							EmittableMember emittableMember35 = ((!flag7) ? emittableMember24 : emittableMember30);
							EmittableMember emittableMember36 = ((!flag7) ? emittableMember25 : emittableMember30);
							EmittableMember emittableMember37 = ((!flag6) ? emittableMember26 : emittableMember28);
							emittableMember27 = ((!flag6) ? emittableMember27 : emittableMember28);
							emittableMember26 = emittableMember37;
							emittableMember25 = emittableMember36;
							emittableMember24 = emittableMember35;
						}
						else
						{
							emittableMember34.IntKey = num14;
							if (num11 != 0)
							{
								num15 = num14 + 1;
								num15 = num14 + 1;
								dictionary.Add(num14, emittableMember34);
								int num16 = num14 + 1;
								EmittableMember emittableMember38 = ((!flag7) ? emittableMember24 : emittableMember30);
								EmittableMember emittableMember39 = ((!flag7) ? emittableMember25 : emittableMember30);
								EmittableMember emittableMember40 = ((!flag6) ? emittableMember26 : emittableMember28);
								emittableMember27 = ((!flag6) ? emittableMember27 : emittableMember28);
								emittableMember26 = emittableMember40;
								emittableMember25 = emittableMember39;
								emittableMember24 = emittableMember38;
								num14 = num16;
							}
							else
							{
								num15 = num14 + 1;
								if (dictionary2 == null)
								{
									throw new global::System.NullReferenceException();
								}
								string stringKey5 = emittableMember34.StringKey;
								num15 = num14 + 1;
								dictionary2.Add(stringKey5, emittableMember34);
								int num17 = num14 + 1;
								EmittableMember emittableMember41 = ((!flag7) ? emittableMember24 : emittableMember30);
								EmittableMember emittableMember42 = ((!flag7) ? emittableMember25 : emittableMember30);
								EmittableMember emittableMember43 = ((!flag6) ? emittableMember26 : emittableMember28);
								emittableMember27 = ((!flag6) ? emittableMember27 : emittableMember28);
								emittableMember26 = emittableMember43;
								emittableMember25 = emittableMember42;
								emittableMember24 = emittableMember41;
								num14 = num17;
							}
						}
						goto IL_031a;
						IL_05f9:
						emittableMember29.IsReadable = isReadable3;
						num15 = num14;
						flag7 = setMethod2 != null;
						if (flag7)
						{
							if (allowPrivate)
							{
								emittableMember33 = emittableMember30;
								emittableMember34 = emittableMember30;
							}
							else
							{
								num15 = num14;
								num15 = num14;
								if (!setMethod2.IsPublic)
								{
									EmittableMember emittableMember44 = ((!flag7) ? emittableMember24 : emittableMember30);
									emittableMember34 = ((!flag7) ? emittableMember25 : emittableMember30);
									isWritable3 = false;
									emittableMember33 = emittableMember44;
									goto IL_076d;
								}
								EmittableMember emittableMember45 = ((!flag7) ? emittableMember24 : emittableMember30);
								emittableMember34 = ((!flag7) ? emittableMember25 : emittableMember30);
								emittableMember33 = emittableMember45;
							}
							num15 = num14;
							isWritable3 = !setMethod2.IsStatic;
						}
						else
						{
							emittableMember33 = emittableMember30;
							isWritable3 = flag7;
							emittableMember34 = emittableMember30;
						}
						goto IL_076d;
					}
					break;
				}
			}
			catch (global::System.Exception ex17)
			{
				ex18 = ex17;
				if (enumerator3 == null)
				{
					goto IL_0ab3;
				}
				goto IL_0aa4;
			}
			if (enumerator3 != null)
			{
				ex18 = null;
				num15 = num14;
				goto IL_0aa4;
			}
			ex18 = null;
			num15 = num14;
			goto IL_0ab3;
			IL_0e06:
			bool flag8;
			int num20;
			if (ex19 == null)
			{
				if (num18 != 30)
				{
					goto IL_0e6b;
				}
				uint num19 = ((num11 != 0) ? 1u : 0u) & 1u;
				flag8 = num11 != 0;
				num20 = (int)num19;
				goto IL_2f29;
			}
			throw ex19;
			IL_2ed1:
			enumerator2.Dispose();
			goto IL_2ee0;
			IL_0ab3:
			global::System.Collections.Generic.IEnumerator<global::System.Reflection.FieldInfo> enumerator4;
			if (ex18 == null)
			{
				enumerator4 = type.GetRuntimeFields().GetEnumerator();
				try
				{
					while (enumerator4.MoveNext())
					{
						global::System.Reflection.FieldInfo current4 = enumerator4.Current;
						if (current4.GetCustomAttribute<global::MessagePack.IgnoreMemberAttribute>(inherit: true) != null || current4.GetCustomAttribute<global::System.Runtime.Serialization.IgnoreDataMemberAttribute>(inherit: true) != null || current4.GetCustomAttribute<global::System.Runtime.CompilerServices.CompilerGeneratedAttribute>(inherit: true) != null || current4.IsStatic)
						{
							continue;
						}
						EmittableMember emittableMember46 = new EmittableMember();
						emittableMember46.FieldInfo = current4;
						bool isWritable4;
						if (allowPrivate)
						{
							emittableMember46.IsReadable = true;
							isWritable4 = true;
						}
						else
						{
							emittableMember46.IsReadable = current4.IsPublic;
							isWritable4 = current4.IsPublic && !current4.IsInitOnly;
						}
						emittableMember46.IsWritable = isWritable4;
						emittableMember46.StringKey = current4.Name;
						if (emittableMember46.IsReadable || emittableMember46.IsWritable)
						{
							emittableMember46.IntKey = num15;
							if (num11 != 0)
							{
								dictionary.Add(num15, emittableMember46);
								num15++;
							}
							else
							{
								dictionary2.Add(emittableMember46.StringKey, emittableMember46);
								num15++;
							}
						}
					}
				}
				catch (global::System.Exception ex20)
				{
					ex19 = ex20;
					if (enumerator4 != null)
					{
						num18 = 0;
						goto IL_0df7;
					}
					num18 = 0;
					goto IL_0e06;
				}
				if (enumerator4 != null)
				{
					ex19 = null;
					num18 = 30;
					goto IL_0df7;
				}
				ex19 = null;
				num18 = 30;
				goto IL_0e06;
			}
			throw ex18;
			IL_0aa4:
			enumerator3.Dispose();
			goto IL_0ab3;
			IL_37eb:
			global::System.Func<global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember, int> func;
			object source;
			if (num20 != 0)
			{
				global::System.Collections.Generic.Dictionary<int, global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember>.ValueCollection values = dictionary.Values;
				func = (EmittableMember x) => x.IntKey;
				source = values;
			}
			else
			{
				global::System.Collections.Generic.Dictionary<string, global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember>.ValueCollection values2 = dictionary2.Values;
				func = (EmittableMember x) => x.GetDataMemberAttribute()?.Order ?? int.MaxValue;
				source = values2;
			}
			EmittableMember[] array = ((global::System.Collections.Generic.IEnumerable<global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember>)source).OrderBy(func).ToArray();
			objectSerializationInfo = new ObjectSerializationInfo();
			objectSerializationInfo.Type = type;
			objectSerializationInfo.IsClass = flag;
			objectSerializationInfo.BestmatchConstructor = ctor;
			objectSerializationInfo.ConstructorParameters = list.ToArray();
			objectSerializationInfo.IsIntKey = flag8;
			objectSerializationInfo.Members = array;
			return objectSerializationInfo;
			IL_0df7:
			enumerator4.Dispose();
			goto IL_0e06;
			IL_2f29:
			ctor = typeInfo.DeclaredConstructors.Where((global::System.Reflection.ConstructorInfo x) => x.IsPublic).SingleOrDefault((global::System.Reflection.ConstructorInfo x) => x.GetCustomAttribute<global::MessagePack.SerializationConstructorAttribute>(inherit: false) != null);
			global::System.Collections.Generic.IEnumerator<global::System.Reflection.ConstructorInfo> enumerator5;
			if (!(ctor == null))
			{
				enumerator5 = null;
			}
			else
			{
				enumerator5 = (from x in typeInfo.DeclaredConstructors
					where x.IsPublic
					orderby x.GetParameters().Length
					select x).GetEnumerator();
				if (enumerator5.MoveNext())
				{
					ctor = enumerator5.Current;
				}
			}
			string message13;
			if ((((ctor == null) ? 1 : 0) & num) == 0)
			{
				list = new global::System.Collections.Generic.List<global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember>();
				if (!(ctor != null))
				{
					goto IL_37eb;
				}
				global::System.Linq.ILookup<string, global::System.Collections.Generic.KeyValuePair<string, global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember>> lookup = dictionary2.ToLookup((global::System.Collections.Generic.KeyValuePair<string, global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember> x) => x.Key, (global::System.Collections.Generic.KeyValuePair<string, global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember> x) => x, global::System.StringComparer.OrdinalIgnoreCase);
				while (true)
				{
					int count = list.Count;
					list.Clear();
					global::System.Reflection.ParameterInfo[] parameters = ctor.GetParameters();
					if (!(parameters.Length < 1))
					{
						long num21 = 0L;
						int num22 = 0;
						while (true)
						{
							global::System.Reflection.ParameterInfo parameterInfo = parameters[(nint)num21];
							EmittableMember item;
							string[] array2;
							string text;
							string text2;
							if (num20 != 0)
							{
								if (dictionary.TryGetValue(num22, out var value3))
								{
									if (parameterInfo.ParameterType == value3.Type && value3.IsReadable)
									{
										item = value3;
										goto IL_355a;
									}
									if (enumerator5 == null)
									{
										array2 = new string[6] { "can't find matched constructor parameter, parameterType mismatch. type:", type.FullName, " parameterIndex:", null, null, null };
										text = num22.ToString();
										goto IL_3642;
									}
								}
								else if (enumerator5 == null)
								{
									message13 = "can't find matched constructor parameter, index not found. type:" + type.FullName + " parameterIndex:" + num22;
									break;
								}
							}
							else
							{
								global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<string, global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember>> source2 = lookup[parameterInfo.Name];
								int num23 = source2.Count();
								if (num23 != 0)
								{
									if (num23 == 1)
									{
										global::System.Collections.Generic.KeyValuePair<string, global::MessagePack.Internal.ObjectSerializationInfo.EmittableMember> keyValuePair = source2.First();
										if (parameterInfo.ParameterType == keyValuePair.Value.Type && keyValuePair.Value.IsReadable)
										{
											item = keyValuePair.Value;
											goto IL_355a;
										}
										if (enumerator5 == null)
										{
											array2 = new string[6];
											text2 = "can't find matched constructor parameter, parameterType mismatch. type:";
											goto IL_35eb;
										}
									}
									else if (enumerator5 == null)
									{
										array2 = new string[6];
										text2 = "duplicate matched constructor parameter name:";
										goto IL_35eb;
									}
								}
								else if (enumerator5 == null)
								{
									message13 = "can't find matched constructor parameter, index not found. type:" + type.FullName + " parameterName:" + parameterInfo.Name;
									break;
								}
							}
							ctor = null;
							IL_3735:
							if (num21 + 1L >= parameters.Length)
							{
								goto IL_3786;
							}
							num21++;
							continue;
							IL_355a:
							list.Add(item);
							num22++;
							goto IL_3735;
							IL_35eb:
							array2[0] = text2;
							array2[1] = type.FullName;
							array2[2] = " parameterName:";
							text = parameterInfo.Name;
							IL_3642:
							array2[3] = text;
							array2[4] = " paramterType:";
							array2[5] = parameterInfo.ParameterType.Name;
							message13 = string.Concat(array2);
							break;
						}
						break;
					}
					IL_3786:
					if (!TryGetNextConstructor(enumerator5, ref ctor))
					{
						if (!(ctor == null))
						{
							goto IL_37eb;
						}
						message13 = "can't find matched constructor. type:" + type.FullName;
						throw new MessagePackDynamicObjectResolverException(message13);
					}
				}
			}
			else
			{
				message13 = "can't find public constructor. type:" + type.FullName;
			}
			throw new MessagePackDynamicObjectResolverException(message13);
			IL_2ee0:
			if (ex16 == null)
			{
				bool num24 = num9.HasValue;
				flag8 = num9.HasValue;
				num20 = (num24 ? 1 : 0);
				goto IL_2f29;
			}
			throw ex16;
		}

		private static bool TryGetNextConstructor(global::System.Collections.Generic.IEnumerator<global::System.Reflection.ConstructorInfo> ctorEnumerator, ref global::System.Reflection.ConstructorInfo ctor)
		{
			if (ctorEnumerator != null)
			{
				if (ctor != null)
				{
					return false;
				}
				if (ctorEnumerator.MoveNext())
				{
					ctor = ctorEnumerator.Current;
					return true;
				}
				ctor = null;
				return false;
			}
			return false;
		}
	}
}
