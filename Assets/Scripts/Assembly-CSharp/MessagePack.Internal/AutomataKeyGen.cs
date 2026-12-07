using System;
using System.Reflection;
using System.Threading;

namespace MessagePack.Internal
{
	public static class AutomataKeyGen
	{
		public delegate ulong PointerDelegate<T>(ref T p, ref int rest);

		private static global::System.Reflection.MethodInfo dynamicGetKeyMethod;

		private static readonly object gate = new object();

		private static DynamicAssembly dynamicAssembly;

		public static global::System.Reflection.MethodInfo GetGetKeyMethod()
		{
			if (dynamicGetKeyMethod == null)
			{
				object obj = gate;
				bool lockTaken = default;
				try
				{
					lockTaken = false;
					global::System.Threading.Monitor.Enter(obj, ref lockTaken);
					if (dynamicGetKeyMethod == null)
					{
						DynamicAssembly dynamicAssembly = new DynamicAssembly("AutomataKeyGenHelper");
						throw null;
					}
				}
				finally
				{
					if (lockTaken)
					{
						global::System.Threading.Monitor.Exit(obj);
					}
				}
				return dynamicGetKeyMethod;
			}
			return dynamicGetKeyMethod;
		}

		public static ulong GetKeySafe(byte[] bytes, ref int offset, ref int rest)
		{
			int num = rest;
			int num2;
			int num3;
			ulong result;
			if (num < 8)
			{
				if ((uint)(num + -1) > 6u)
				{
					throw new global::System.InvalidOperationException("Not Supported Length");
				}
				switch (num + -1)
				{
				case 6:
				{
					num2 = offset;
					int num5 = bytes.Length;
					if ((uint)num2 >= (uint)num5)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num2 + 1) >= (uint)num5)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num2 + 2) >= (uint)num5)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num2 + 3) >= (uint)num5)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num2 + 4) >= (uint)num5)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num2 + 5) >= (uint)num5)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num2 + 6) >= (uint)num5)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					byte b4 = bytes[num2 + 1];
					byte b5 = bytes[num2];
					byte b6 = bytes[num2 + 2];
					byte b7 = bytes[num2 + 3];
					byte b8 = bytes[num2 + 4];
					byte b9 = bytes[num2 + 5];
					byte b10 = bytes[num2 + 6];
					num3 = 7;
					result = b5 | ((ulong)b4 << 8) | ((ulong)b6 << 16) | ((ulong)b7 << 24) | ((ulong)b8 << 32) | ((ulong)b9 << 40) | ((ulong)b10 << 48);
					break;
				}
				case 5:
				{
					num2 = offset;
					int num8 = bytes.Length;
					if ((uint)num2 >= (uint)num8)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num2 + 1) >= (uint)num8)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num2 + 2) >= (uint)num8)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num2 + 3) >= (uint)num8)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num2 + 4) >= (uint)num8)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num2 + 5) >= (uint)num8)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					byte b20 = bytes[num2 + 1];
					byte b21 = bytes[num2];
					byte b22 = bytes[num2 + 2];
					byte b23 = bytes[num2 + 3];
					byte b24 = bytes[num2 + 4];
					byte b25 = bytes[num2 + 5];
					num3 = 6;
					result = b21 | ((ulong)b20 << 8) | ((ulong)b22 << 16) | ((ulong)b23 << 24) | ((ulong)b24 << 32) | ((ulong)b25 << 40);
					break;
				}
				case 4:
				{
					num2 = offset;
					int num6 = bytes.Length;
					if ((uint)num2 >= (uint)num6)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num2 + 1) >= (uint)num6)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num2 + 2) >= (uint)num6)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num2 + 3) >= (uint)num6)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num2 + 4) >= (uint)num6)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					byte b11 = bytes[num2 + 1];
					byte b12 = bytes[num2];
					byte b13 = bytes[num2 + 2];
					byte b14 = bytes[num2 + 3];
					byte b15 = bytes[num2 + 4];
					num3 = 5;
					result = b12 | ((ulong)b11 << 8) | ((ulong)b13 << 16) | ((ulong)b14 << 24) | ((ulong)b15 << 32);
					break;
				}
				case 3:
				{
					num2 = offset;
					int num7 = bytes.Length;
					if ((uint)num2 >= (uint)num7)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num2 + 1) >= (uint)num7)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num2 + 2) >= (uint)num7)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num2 + 3) >= (uint)num7)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					byte b16 = bytes[num2 + 1];
					byte b17 = bytes[num2];
					byte b18 = bytes[num2 + 2];
					byte b19 = bytes[num2 + 3];
					num3 = 4;
					result = b17 | ((ulong)b16 << 8) | ((ulong)b18 << 16) | ((ulong)b19 << 24);
					break;
				}
				case 2:
				{
					num2 = offset;
					int num9 = bytes.Length;
					if ((uint)num2 >= (uint)num9)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num2 + 1) >= (uint)num9)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num2 + 2) >= (uint)num9)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					byte b26 = bytes[num2 + 1];
					byte b27 = bytes[num2];
					byte b28 = bytes[num2 + 2];
					num3 = 3;
					result = b27 | ((ulong)b26 << 8) | ((ulong)b28 << 16);
					break;
				}
				case 1:
				{
					num2 = offset;
					int num4 = bytes.Length;
					if ((uint)num2 >= (uint)num4)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num2 + 1) >= (uint)num4)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					byte b2 = bytes[num2];
					byte b3 = bytes[num2 + 1];
					num3 = 2;
					result = b2 | ((ulong)b3 << 8);
					break;
				}
				default:
				{
					num2 = offset;
					byte b = bytes[num2];
					num3 = 1;
					result = b;
					break;
				}
				}
			}
			else
			{
				num2 = offset;
				int num10 = bytes.Length;
				if ((uint)num2 >= (uint)num10)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)(num2 + 1) >= (uint)num10)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)(num2 + 2) >= (uint)num10)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)(num2 + 3) >= (uint)num10)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)(num2 + 4) >= (uint)num10)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)(num2 + 5) >= (uint)num10)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)(num2 + 6) >= (uint)num10)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)(num2 + 7) >= (uint)num10)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				byte b29 = bytes[num2 + 1];
				byte b30 = bytes[num2];
				byte b31 = bytes[num2 + 2];
				byte b32 = bytes[num2 + 3];
				byte b33 = bytes[num2 + 4];
				byte b34 = bytes[num2 + 5];
				byte b35 = bytes[num2 + 6];
				byte b36 = bytes[num2 + 7];
				num3 = 8;
				result = b30 | ((ulong)b29 << 8) | ((ulong)b31 << 16) | ((ulong)b32 << 24) | ((ulong)b33 << 32) | ((ulong)b34 << 40) | ((ulong)b35 << 48) | ((ulong)b36 << 56);
			}
			offset = num2 + num3;
			rest -= num3;
			return result;
		}
	}
}
