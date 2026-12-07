using System;
using System.Reflection;
using System.Reflection.Emit;
using System.Threading;

namespace MessagePack.Internal
{
	internal class DynamicAssembly
	{
		private readonly global::System.Reflection.Emit.AssemblyBuilder assemblyBuilder;

		private readonly global::System.Reflection.Emit.ModuleBuilder moduleBuilder;

		private readonly object gate = new object();

		public DynamicAssembly(string moduleName)
		{
			global::System.Reflection.Emit.AssemblyBuilder assemblyBuilder = global::System.AppDomain.CurrentDomain.DefineDynamicAssembly(new global::System.Reflection.AssemblyName(moduleName), (global::System.Reflection.Emit.AssemblyBuilderAccess)0);
		}

		public global::System.Reflection.Emit.TypeBuilder DefineType(string name, global::System.Reflection.TypeAttributes attr)
		{
			object obj = gate;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(obj, ref lockTaken);
				global::System.Reflection.Emit.TypeBuilder typeBuilder = moduleBuilder.DefineType(name, attr);
				throw null;
			}
			catch (global::System.Exception ex)
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(obj);
				}
				if (ex == null)
				{
					return null;
				}
				throw;
			}
		}

		public global::System.Reflection.Emit.TypeBuilder DefineType(string name, global::System.Reflection.TypeAttributes attr, global::System.Type parent)
		{
			object obj = gate;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(obj, ref lockTaken);
				global::System.Reflection.Emit.TypeBuilder typeBuilder = moduleBuilder.DefineType(name, attr, parent);
				throw null;
			}
			catch (global::System.Exception ex)
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(obj);
				}
				if (ex == null)
				{
					return null;
				}
				throw;
			}
		}

		public global::System.Reflection.Emit.TypeBuilder DefineType(string name, global::System.Reflection.TypeAttributes attr, global::System.Type parent, global::System.Type[] interfaces)
		{
			object obj = gate;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(obj, ref lockTaken);
				global::System.Reflection.Emit.TypeBuilder typeBuilder = moduleBuilder.DefineType(name, attr, parent, interfaces);
				throw null;
			}
			catch (global::System.Exception ex)
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(obj);
				}
				if (ex == null)
				{
					return null;
				}
				throw;
			}
		}
	}
}
