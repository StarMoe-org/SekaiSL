using System;
using System.Reflection;
using System.Reflection.Emit;

namespace MessagePack.Internal
{
	internal struct ArgumentField
	{
		internal readonly int i;

		private bool @ref;

		internal readonly global::System.Reflection.Emit.ILGenerator il;

		public ArgumentField(global::System.Reflection.Emit.ILGenerator il, int i, bool @ref = false)
		{
			this.il = il;
			this.i = i;
			this.@ref = @ref;
		}

		public ArgumentField(global::System.Reflection.Emit.ILGenerator il, int i, global::System.Type type)
		{
			this = default;
			this.il = il;
			this.i = i;
			global::System.Reflection.TypeInfo typeInfo = type.GetTypeInfo();
			if (typeInfo.IsClass)
			{
				@ref = false;
			}
			else if (typeInfo.IsInterface)
			{
				@ref = false;
			}
			else if (typeInfo.IsAbstract)
			{
				@ref = false;
			}
			else
			{
				@ref = true;
			}
		}

		public void EmitLoad()
		{
			bool flag = @ref;
			global::System.Reflection.Emit.ILGenerator iLGenerator = il;
			int index = i;
			if (flag)
			{
				iLGenerator.EmitLdarga(index);
			}
			else
			{
				iLGenerator.EmitLdarg(index);
			}
		}

		public void EmitLdarg()
		{
			il.EmitLdarg(i);
		}

		public void EmitLdarga()
		{
			il.EmitLdarga(i);
		}

		public void EmitStore()
		{
			il.EmitStarg(i);
		}
	}
}
