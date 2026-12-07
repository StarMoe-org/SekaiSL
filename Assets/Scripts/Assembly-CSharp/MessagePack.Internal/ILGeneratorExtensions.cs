using System;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

namespace MessagePack.Internal
{
	internal static class ILGeneratorExtensions
	{
		public static void EmitLdloc(this global::System.Reflection.Emit.ILGenerator il, int index)
		{
			if ((uint)index <= 3u)
			{
				switch (index)
				{
				case 3:
					il.Emit(global::System.Reflection.Emit.OpCodes.Ldloc_3);
					break;
				case 2:
					il.Emit(global::System.Reflection.Emit.OpCodes.Ldloc_2);
					break;
				case 1:
					il.Emit(global::System.Reflection.Emit.OpCodes.Ldloc_1);
					break;
				default:
					il.Emit(global::System.Reflection.Emit.OpCodes.Ldloc_0);
					break;
				}
			}
			else if (index > 255)
			{
				il.Emit(global::System.Reflection.Emit.OpCodes.Ldloc, (short)(ushort)(index & 0xFFFF));
			}
			else
			{
				il.Emit(global::System.Reflection.Emit.OpCodes.Ldloc_S, (byte)(index & 0xFF));
			}
		}

		public static void EmitLdloc(this global::System.Reflection.Emit.ILGenerator il, global::System.Reflection.Emit.LocalBuilder local)
		{
			il.EmitLdloc(local.LocalIndex);
		}

		public static void EmitStloc(this global::System.Reflection.Emit.ILGenerator il, int index)
		{
			if ((uint)index <= 3u)
			{
				switch (index)
				{
				case 3:
					il.Emit(global::System.Reflection.Emit.OpCodes.Stloc_3);
					break;
				case 2:
					il.Emit(global::System.Reflection.Emit.OpCodes.Stloc_2);
					break;
				case 1:
					il.Emit(global::System.Reflection.Emit.OpCodes.Stloc_1);
					break;
				default:
					il.Emit(global::System.Reflection.Emit.OpCodes.Stloc_0);
					break;
				}
			}
			else if (index > 255)
			{
				il.Emit(global::System.Reflection.Emit.OpCodes.Stloc, (short)(ushort)(index & 0xFFFF));
			}
			else
			{
				il.Emit(global::System.Reflection.Emit.OpCodes.Stloc_S, (byte)(index & 0xFF));
			}
		}

		public static void EmitStloc(this global::System.Reflection.Emit.ILGenerator il, global::System.Reflection.Emit.LocalBuilder local)
		{
			il.EmitStloc(local.LocalIndex);
		}

		public static void EmitLdloca(this global::System.Reflection.Emit.ILGenerator il, int index)
		{
			if (index > 255)
			{
				il.Emit(global::System.Reflection.Emit.OpCodes.Ldloca, (short)(ushort)(index & 0xFFFF));
			}
			else
			{
				il.Emit(global::System.Reflection.Emit.OpCodes.Ldloca_S, (byte)(index & 0xFF));
			}
		}

		public static void EmitLdloca(this global::System.Reflection.Emit.ILGenerator il, global::System.Reflection.Emit.LocalBuilder local)
		{
			il.EmitLdloca(local.LocalIndex);
		}

		public static void EmitTrue(this global::System.Reflection.Emit.ILGenerator il)
		{
			il.EmitLdc_I4(1);
		}

		public static void EmitFalse(this global::System.Reflection.Emit.ILGenerator il)
		{
			il.EmitLdc_I4(0);
		}

		public static void EmitBoolean(this global::System.Reflection.Emit.ILGenerator il, bool value)
		{
			il.EmitLdc_I4(value ? 1 : 0);
		}

		public static void EmitLdc_I4(this global::System.Reflection.Emit.ILGenerator il, int value)
		{
			if ((uint)(value + 1) <= 9u)
			{
				switch (value + 1)
				{
				case 9:
					il.Emit(global::System.Reflection.Emit.OpCodes.Ldc_I4_8);
					break;
				case 8:
					il.Emit(global::System.Reflection.Emit.OpCodes.Ldc_I4_7);
					break;
				case 7:
					il.Emit(global::System.Reflection.Emit.OpCodes.Ldc_I4_6);
					break;
				case 6:
					il.Emit(global::System.Reflection.Emit.OpCodes.Ldc_I4_5);
					break;
				case 5:
					il.Emit(global::System.Reflection.Emit.OpCodes.Ldc_I4_4);
					break;
				case 4:
					il.Emit(global::System.Reflection.Emit.OpCodes.Ldc_I4_3);
					break;
				case 3:
					il.Emit(global::System.Reflection.Emit.OpCodes.Ldc_I4_2);
					break;
				case 2:
					il.Emit(global::System.Reflection.Emit.OpCodes.Ldc_I4_1);
					break;
				case 1:
					il.Emit(global::System.Reflection.Emit.OpCodes.Ldc_I4_0);
					break;
				default:
					il.Emit(global::System.Reflection.Emit.OpCodes.Ldc_I4_M1);
					break;
				}
			}
			else if ((uint)(value + 128) > 255u)
			{
				il.Emit(global::System.Reflection.Emit.OpCodes.Ldc_I4, value);
			}
			else
			{
				il.Emit(global::System.Reflection.Emit.OpCodes.Ldc_I4_S, (sbyte)0);
			}
		}

		public static void EmitUnboxOrCast(this global::System.Reflection.Emit.ILGenerator il, global::System.Type type)
		{
			if (type.GetTypeInfo().IsValueType)
			{
				il.Emit(global::System.Reflection.Emit.OpCodes.Unbox_Any, type);
			}
			else
			{
				il.Emit(global::System.Reflection.Emit.OpCodes.Castclass, type);
			}
		}

		public static void EmitBoxOrDoNothing(this global::System.Reflection.Emit.ILGenerator il, global::System.Type type)
		{
			if (type.GetTypeInfo().IsValueType)
			{
				il.Emit(global::System.Reflection.Emit.OpCodes.Box, type);
			}
		}

		public static void EmitLdarg(this global::System.Reflection.Emit.ILGenerator il, int index)
		{
			if ((uint)index <= 3u)
			{
				switch (index)
				{
				case 3:
					il.Emit(global::System.Reflection.Emit.OpCodes.Ldarg_3);
					break;
				case 2:
					il.Emit(global::System.Reflection.Emit.OpCodes.Ldarg_2);
					break;
				case 1:
					il.Emit(global::System.Reflection.Emit.OpCodes.Ldarg_1);
					break;
				default:
					il.Emit(global::System.Reflection.Emit.OpCodes.Ldarg_0);
					break;
				}
			}
			else if (index > 255)
			{
				il.Emit(global::System.Reflection.Emit.OpCodes.Ldarg, index);
			}
			else
			{
				il.Emit(global::System.Reflection.Emit.OpCodes.Ldarg_S, (byte)(index & 0xFF));
			}
		}

		public static void EmitLoadThis(this global::System.Reflection.Emit.ILGenerator il)
		{
			il.EmitLdarg(0);
		}

		public static void EmitLdarga(this global::System.Reflection.Emit.ILGenerator il, int index)
		{
			if (index > 255)
			{
				il.Emit(global::System.Reflection.Emit.OpCodes.Ldarga, index);
			}
			else
			{
				il.Emit(global::System.Reflection.Emit.OpCodes.Ldarga_S, (byte)(index & 0xFF));
			}
		}

		public static void EmitStarg(this global::System.Reflection.Emit.ILGenerator il, int index)
		{
			if (index > 255)
			{
				il.Emit(global::System.Reflection.Emit.OpCodes.Starg, index);
			}
			else
			{
				il.Emit(global::System.Reflection.Emit.OpCodes.Starg_S, (byte)(index & 0xFF));
			}
		}

		public static void EmitPop(this global::System.Reflection.Emit.ILGenerator il, int count)
		{
			if (count < 1)
			{
				return;
			}
			int num = count;
			while (true)
			{
				il.Emit(global::System.Reflection.Emit.OpCodes.Pop);
				if (num == 1)
				{
					break;
				}
				num += -1;
			}
		}

		public static void EmitCall(this global::System.Reflection.Emit.ILGenerator il, global::System.Reflection.MethodInfo methodInfo)
		{
			if (!methodInfo.IsFinal)
			{
				if (!methodInfo.IsVirtual)
				{
					il.Emit(global::System.Reflection.Emit.OpCodes.Call, methodInfo);
				}
				else
				{
					il.Emit(global::System.Reflection.Emit.OpCodes.Callvirt, methodInfo);
				}
			}
			else
			{
				il.Emit(global::System.Reflection.Emit.OpCodes.Call, methodInfo);
			}
		}

		public static void EmitLdfld(this global::System.Reflection.Emit.ILGenerator il, global::System.Reflection.FieldInfo fieldInfo)
		{
			il.Emit(global::System.Reflection.Emit.OpCodes.Ldfld, fieldInfo);
		}

		public static void EmitLdsfld(this global::System.Reflection.Emit.ILGenerator il, global::System.Reflection.FieldInfo fieldInfo)
		{
			il.Emit(global::System.Reflection.Emit.OpCodes.Ldsfld, fieldInfo);
		}

		public static void EmitRet(this global::System.Reflection.Emit.ILGenerator il)
		{
			il.Emit(global::System.Reflection.Emit.OpCodes.Ret);
		}

		public static void EmitIntZeroReturn(this global::System.Reflection.Emit.ILGenerator il)
		{
			il.EmitLdc_I4(0);
			il.Emit(global::System.Reflection.Emit.OpCodes.Ret);
		}

		public static void EmitNullReturn(this global::System.Reflection.Emit.ILGenerator il)
		{
			il.Emit(global::System.Reflection.Emit.OpCodes.Ldnull);
			il.Emit(global::System.Reflection.Emit.OpCodes.Ret);
		}

		public static void EmitULong(this global::System.Reflection.Emit.ILGenerator il, ulong value)
		{
			il.Emit(global::System.Reflection.Emit.OpCodes.Ldc_I8, (long)value);
		}

		public static void EmitThrowNotimplemented(this global::System.Reflection.Emit.ILGenerator il)
		{
			il.Emit(global::System.Reflection.Emit.OpCodes.Newobj, typeof(global::System.NotImplementedException).GetTypeInfo().DeclaredConstructors.First((global::System.Reflection.ConstructorInfo x) => x.GetParameters().Length == 0));
			il.Emit(global::System.Reflection.Emit.OpCodes.Throw);
		}

		public static void EmitIncrementFor(this global::System.Reflection.Emit.ILGenerator il, global::System.Reflection.Emit.LocalBuilder conditionGreater, global::System.Action<global::System.Reflection.Emit.LocalBuilder> emitBody)
		{
			global::System.Reflection.Emit.Label label = il.DefineLabel();
			global::System.Reflection.Emit.Label label2 = il.DefineLabel();
			global::System.Reflection.Emit.LocalBuilder localBuilder = il.DeclareLocal(typeof(int));
			il.EmitLdc_I4(0);
			il.EmitStloc(localBuilder);
			il.Emit(global::System.Reflection.Emit.OpCodes.Br, label2);
			il.MarkLabel(label);
			emitBody(localBuilder);
			il.EmitLdloc(localBuilder);
			il.EmitLdc_I4(1);
			il.Emit(global::System.Reflection.Emit.OpCodes.Add);
			il.EmitStloc(localBuilder);
			il.MarkLabel(label2);
			il.EmitLdloc(localBuilder);
			il.EmitLdloc(conditionGreater);
			il.Emit(global::System.Reflection.Emit.OpCodes.Blt, label);
		}
	}
}
