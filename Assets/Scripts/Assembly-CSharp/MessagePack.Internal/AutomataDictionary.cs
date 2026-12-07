using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Text;

namespace MessagePack.Internal
{
	public class AutomataDictionary : global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<string, int>>, global::System.Collections.IEnumerable
	{
		public class AutomataNode : global::System.IComparable<global::MessagePack.Internal.AutomataDictionary.AutomataNode>
		{
			private static readonly AutomataNode[] emptyNodes = new AutomataNode[0];

			private static readonly ulong[] emptyKeys = new ulong[0];

			public ulong Key;

			public int Value;

			public string originalKey;

			private AutomataNode[] nexts;

			private ulong[] nextKeys;

			private int count;

			public bool HasChildren => count != 0;

			public AutomataNode(ulong key)
			{
				Key = key;
				Value = -1;
				nexts = emptyNodes;
				nextKeys = emptyKeys;
				originalKey = null;
				count = 0;
			}

			public AutomataNode Add(ulong key)
			{
				int num = global::System.Array.BinarySearch(nextKeys, 0, count, key);
				AutomataNode[] array = nexts;
				AutomataNode automataNode;
				if ((uint)num >> 31 << 31 == 0)
				{
					automataNode = array[num];
				}
				else
				{
					int num2 = count;
					if (num2 == array.Length)
					{
						global::System.Array.Resize(ref nexts, (num2 != 0) ? ((num2 & 0x7FFFFFFF) << 1) : 4);
						int num3 = count;
						global::System.Array.Resize(ref nextKeys, (num3 != 0) ? ((num3 & 0x7FFFFFFF) << 1) : 4);
						num2 = count;
					}
					count = num2 + 1;
					automataNode = new AutomataNode(key);
					AutomataNode[] array2 = nexts;
					if (array2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					int num4 = count;
					if (automataNode != null)
					{
						object obj = automataNode;
						if (((!array2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array2[num4 + -1] = automataNode;
					ulong[] array3 = nextKeys;
					int num5 = count;
					array3[num5 + -1] = key;
					global::System.Array.Sort(nexts, 0, num5);
					global::System.Array.Sort(nextKeys, 0, count);
				}
				return automataNode;
			}

			public AutomataNode Add(ulong key, int value, string originalKey)
			{
				AutomataNode automataNode = Add(key);
				automataNode.Value = value;
				automataNode.originalKey = originalKey;
				return automataNode;
			}

			public AutomataNode SearchNextSafe(byte[] p, ref int offset, ref int rest)
			{
				ulong keySafe = AutomataKeyGen.GetKeySafe(p, ref offset, ref rest);
				int num = count;
				if (num > 3)
				{
					int num2 = BinarySearch(nextKeys, 0, num, keySafe);
					if ((uint)num2 >> 31 << 31 == 0)
					{
						return nexts[num2];
					}
					return null;
				}
				if (num < 1)
				{
					return null;
				}
				ulong[] array = nextKeys;
				long num3 = 0L;
				int num4 = 0;
				while (array[(nint)num3] != keySafe)
				{
					if (num != num4 + 1)
					{
						num3 = (uint)(num4 + 1);
						num4++;
						continue;
					}
					return null;
				}
				return nexts[(nint)num3];
			}

			internal static int BinarySearch(ulong[] array, int index, int length, ulong value)
			{
				if (index + length + -1 >= index)
				{
					int num = index;
					int num2 = index + length + -1;
					do
					{
						int num3 = num + ((int)((uint)(num2 - num) >> 1 << 1) >> 1);
						ulong num4 = array[num3];
						if (num4 == value)
						{
							return num3;
						}
						if (num4 < value)
						{
							num = num3 + 1;
						}
						else
						{
							num2 = num3 + -1;
						}
					}
					while (num2 >= num);
					return ~num;
				}
				return ~index;
			}

			public int CompareTo(AutomataNode other)
			{
				ulong key = other.Key;
				return Key.CompareTo(key);
			}

			[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003CYieldChildren_003Ed__16))]
			public global::System.Collections.Generic.IEnumerable<global::MessagePack.Internal.AutomataDictionary.AutomataNode> YieldChildren()
			{
				_003CYieldChildren_003Ed__16 obj = new _003CYieldChildren_003Ed__16(-2);
				obj._003C_003E4__this = this;
				return obj;
			}

			public void EmitSearchNext(global::System.Reflection.Emit.ILGenerator il, global::System.Reflection.Emit.LocalBuilder p, global::System.Reflection.Emit.LocalBuilder rest, global::System.Reflection.Emit.LocalBuilder key, global::System.Action<global::System.Collections.Generic.KeyValuePair<string, int>> onFound, global::System.Action onNotFound)
			{
				il.EmitLdloca(p);
				il.EmitLdloca(rest);
				il.EmitCall(AutomataKeyGen.GetGetKeyMethod());
				il.EmitStloc(key);
				EmitSearchNextCore(il, p, rest, key, onFound, onNotFound, nexts, count);
			}

			private static void EmitSearchNextCore(global::System.Reflection.Emit.ILGenerator il, global::System.Reflection.Emit.LocalBuilder p, global::System.Reflection.Emit.LocalBuilder rest, global::System.Reflection.Emit.LocalBuilder key, global::System.Action<global::System.Collections.Generic.KeyValuePair<string, int>> onFound, global::System.Action onNotFound, AutomataNode[] nexts, int count)
			{
				if (count > 3)
				{
					if ((uint)count >> 1 >= (uint)nexts.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					ulong key2 = nexts[(uint)count >> 1].Key;
					AutomataNode[] array = nexts.Take(count).Take((int)((uint)count >> 1)).ToArray();
					AutomataNode[] array2 = nexts.Take(count).Skip((int)((uint)count >> 1)).ToArray();
					global::System.Reflection.Emit.Label label = il.DefineLabel();
					il.EmitLdloc(key);
					il.EmitULong(key2);
					il.Emit(global::System.Reflection.Emit.OpCodes.Bge, label);
					EmitSearchNextCore(il, p, rest, key, onFound, onNotFound, array, array.Length);
					il.MarkLabel(label);
					EmitSearchNextCore(il, p, rest, key, onFound, onNotFound, array2, array2.Length);
					return;
				}
				AutomataNode[] array3 = (from x in nexts.Take(count)
					where x.Value != -1
					select x).ToArray();
				AutomataNode[] array4 = (from x in nexts.Take(count)
					where x.count != 0
					select x).ToArray();
				global::System.Reflection.Emit.Label label2 = il.DefineLabel();
				global::System.Reflection.Emit.Label label3 = il.DefineLabel();
				il.EmitLdloc(rest);
				if (array4.Length != 0)
				{
					if (array3.Length != 0)
					{
						il.Emit(global::System.Reflection.Emit.OpCodes.Brtrue, label2);
					}
					else
					{
						il.Emit(global::System.Reflection.Emit.OpCodes.Brfalse, label3);
					}
				}
				else
				{
					il.Emit(global::System.Reflection.Emit.OpCodes.Brtrue, label2);
				}
				global::System.Reflection.Emit.Label[] array5 = (from _ in global::System.Linq.Enumerable.Range(0, global::System.Math.Max(array3.Length + -1, 0))
					select il.DefineLabel()).ToArray();
				global::System.Reflection.Emit.ILGenerator iLGenerator = il;
				global::System.Reflection.Emit.Label label4;
				long num3;
				int num;
				long num2;
				if (0 < array3.Length)
				{
					label4 = iLGenerator.DefineLabel();
					if (1 == 0)
					{
						num = 0;
						num2 = 0L;
						num3 = 0L;
						goto IL_07bc;
					}
					num3 = 0L;
					num = 0;
					num2 = 0L;
				}
				else
				{
					iLGenerator.MarkLabel(label2);
					goto IL_084f;
				}
				IL_0546:
				global::System.Reflection.Emit.ILGenerator iLGenerator3;
				while (true)
				{
					il.EmitLdloc(key);
					il.EmitULong(array3[(nint)num3].Key);
					il.Emit(global::System.Reflection.Emit.OpCodes.Bne_Un, label4);
					AutomataNode automataNode = array3[(nint)num3];
					string key3 = automataNode.originalKey;
					int value = automataNode.Value;
					global::System.Collections.Generic.KeyValuePair<string, int> keyValuePair = default;
					onFound(new global::System.Collections.Generic.KeyValuePair<string, int>(key3, value));
					il.MarkLabel(label4);
					if (num == array3.Length + -1)
					{
						onNotFound();
					}
					else
					{
						global::System.Reflection.Emit.ILGenerator iLGenerator2 = il;
						if ((uint)num >= (uint)array5.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						iLGenerator2.Emit(label: array5[(nint)num3], opcode: global::System.Reflection.Emit.OpCodes.Br);
					}
					iLGenerator3 = il;
					if (num + 1 >= array3.Length)
					{
						break;
					}
					label4 = iLGenerator3.DefineLabel();
					if (num + 1 == 0)
					{
						num3 = (uint)(num + 1);
						num++;
						num2++;
						continue;
					}
					num2++;
					num3 = (uint)(num + 1);
					num++;
					goto IL_07bc;
				}
				iLGenerator3.MarkLabel(label2);
				IL_084f:
				global::System.Reflection.Emit.Label[] array6 = (from _ in global::System.Linq.Enumerable.Range(0, global::System.Math.Max(array4.Length + -1, 0))
					select il.DefineLabel()).ToArray();
				global::System.Reflection.Emit.ILGenerator iLGenerator4 = il;
				global::System.Reflection.Emit.Label label5;
				long num6;
				int num4;
				long num5;
				if (0 < array4.Length)
				{
					label5 = iLGenerator4.DefineLabel();
					if (1 == 0)
					{
						num4 = 0;
						num5 = 0L;
						num6 = 0L;
						goto IL_0bb0;
					}
					num6 = 0L;
					num4 = 0;
					num5 = 0L;
					goto IL_0956;
				}
				iLGenerator4.MarkLabel(label3);
				goto IL_0c43;
				IL_0bb0:
				if ((uint)(num4 + -1) >= (uint)array6.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				il.MarkLabel(array6[(nint)(num5 + -1L)]);
				IL_0956:
				global::System.Reflection.Emit.ILGenerator iLGenerator6;
				while (true)
				{
					il.EmitLdloc(key);
					il.EmitULong(array4[(nint)num6].Key);
					il.Emit(global::System.Reflection.Emit.OpCodes.Bne_Un, label5);
					array4[(nint)num6].EmitSearchNext(il, p, rest, key, onFound, onNotFound);
					il.MarkLabel(label5);
					if (num4 == array4.Length + -1)
					{
						onNotFound();
					}
					else
					{
						global::System.Reflection.Emit.ILGenerator iLGenerator5 = il;
						if ((uint)num4 >= (uint)array6.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						iLGenerator5.Emit(label: array6[(nint)num6], opcode: global::System.Reflection.Emit.OpCodes.Br);
					}
					iLGenerator6 = il;
					if (num4 + 1 >= array4.Length)
					{
						break;
					}
					label5 = iLGenerator6.DefineLabel();
					if (num4 + 1 == 0)
					{
						num6 = (uint)(num4 + 1);
						num4++;
						num5++;
						continue;
					}
					num5++;
					num6 = (uint)(num4 + 1);
					num4++;
					goto IL_0bb0;
				}
				iLGenerator6.MarkLabel(label3);
				goto IL_0c43;
				IL_07bc:
				if ((uint)(num + -1) >= (uint)array5.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				il.MarkLabel(array5[(nint)(num2 + -1L)]);
				goto IL_0546;
				IL_0c43:
				onNotFound();
			}

			[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
			private sealed class _003CYieldChildren_003Ed__16 : global::System.Collections.Generic.IEnumerable<global::MessagePack.Internal.AutomataDictionary.AutomataNode>, global::System.Collections.IEnumerable, global::System.Collections.Generic.IEnumerator<global::MessagePack.Internal.AutomataDictionary.AutomataNode>, global::System.Collections.IEnumerator, global::System.IDisposable
			{
				internal int _003C_003E1__state;

				internal AutomataNode _003C_003E2__current;

				internal int _003C_003El__initialThreadId;

				public AutomataNode _003C_003E4__this;

				internal int _003Ci_003E5__2;

				AutomataNode global::System.Collections.Generic.IEnumerator<global::MessagePack.Internal.AutomataDictionary.AutomataNode>.Current
				{
					[global::System.Diagnostics.DebuggerHiddenAttribute]
					get
					{
						return _003C_003E2__current;
					}
				}

				object global::System.Collections.IEnumerator.Current
				{
					[global::System.Diagnostics.DebuggerHiddenAttribute]
					get
					{
						return _003C_003E2__current;
					}
				}

				[global::System.Diagnostics.DebuggerHiddenAttribute]
				public _003CYieldChildren_003Ed__16(int _003C_003E1__state)
				{
					this._003C_003E1__state = _003C_003E1__state;
					_003C_003El__initialThreadId = global::System.Environment.CurrentManagedThreadId;
				}

				[global::System.Diagnostics.DebuggerHiddenAttribute]
				void global::System.IDisposable.Dispose()
				{
				}

				public bool MoveNext()
				{
					int num = _003C_003E1__state;
					AutomataNode automataNode = _003C_003E4__this;
					long num2;
					if (num != 1)
					{
						if (num != 0)
						{
							return false;
						}
						_003C_003E1__state = -1;
						_003Ci_003E5__2 = 0;
						num2 = (uint)num;
					}
					else
					{
						int num3 = _003Ci_003E5__2;
						_003C_003E1__state = -1;
						_003Ci_003E5__2 = num3 + 1;
						num = num3 + 1;
						num2 = (uint)(num3 + 1);
					}
					if (num >= automataNode.count)
					{
						return false;
					}
					_003C_003E2__current = automataNode.nexts[(nint)num2];
					_003C_003E1__state = 1;
					return true;
				}

				[global::System.Diagnostics.DebuggerHiddenAttribute]
				void global::System.Collections.IEnumerator.Reset()
				{
					throw new global::System.NotSupportedException();
				}

				[global::System.Diagnostics.DebuggerHiddenAttribute]
				global::System.Collections.Generic.IEnumerator<global::MessagePack.Internal.AutomataDictionary.AutomataNode> global::System.Collections.Generic.IEnumerable<global::MessagePack.Internal.AutomataDictionary.AutomataNode>.GetEnumerator()
				{
					_003CYieldChildren_003Ed__16 result;
					if (_003C_003E1__state == -2)
					{
						if (_003C_003El__initialThreadId != global::System.Environment.CurrentManagedThreadId)
						{
							result = new _003CYieldChildren_003Ed__16(0)
							{
								_003C_003E4__this = _003C_003E4__this
							};
						}
						else
						{
							_003C_003E1__state = 0;
							result = this;
						}
					}
					else
					{
						result = new _003CYieldChildren_003Ed__16(0)
						{
							_003C_003E4__this = _003C_003E4__this
						};
					}
					return result;
				}

				[global::System.Diagnostics.DebuggerHiddenAttribute]
				global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
				{
					return ((global::System.Collections.Generic.IEnumerable<global::MessagePack.Internal.AutomataDictionary.AutomataNode>)this).GetEnumerator();
				}
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003CYieldCore_003Ed__8 : global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<string, int>>, global::System.Collections.IEnumerable, global::System.Collections.Generic.IEnumerator<global::System.Collections.Generic.KeyValuePair<string, int>>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal global::System.Collections.Generic.KeyValuePair<string, int> _003C_003E2__current;

			internal int _003C_003El__initialThreadId;

			internal global::System.Collections.Generic.IEnumerable<global::MessagePack.Internal.AutomataDictionary.AutomataNode> nexts;

			public global::System.Collections.Generic.IEnumerable<global::MessagePack.Internal.AutomataDictionary.AutomataNode> _003C_003E3__nexts;

			internal global::System.Collections.Generic.IEnumerator<global::MessagePack.Internal.AutomataDictionary.AutomataNode> _003C_003E7__wrap1;

			internal AutomataNode _003Citem_003E5__3;

			internal global::System.Collections.Generic.IEnumerator<global::System.Collections.Generic.KeyValuePair<string, int>> _003C_003E7__wrap3;

			global::System.Collections.Generic.KeyValuePair<string, int> global::System.Collections.Generic.IEnumerator<global::System.Collections.Generic.KeyValuePair<string, int>>.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			object global::System.Collections.IEnumerator.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public _003CYieldCore_003Ed__8(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
				_003C_003El__initialThreadId = global::System.Environment.CurrentManagedThreadId;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.IDisposable.Dispose()
			{
				int num = _003C_003E1__state;
				if ((uint)(num + 4) > 6u)
				{
					return;
				}
				switch (num + 4)
				{
				case 2:
					return;
				case 3:
					return;
				case 4:
					return;
				case 1:
				case 5:
					_003C_003Em__Finally1();
					return;
				}
				try
				{
					_003C_003Em__Finally2();
				}
				finally
				{
					_003C_003Em__Finally1();
				}
			}

			public bool MoveNext()
			{
				try
				{
					int num = _003C_003E1__state;
					AutomataNode automataNode;
					if (num != 2)
					{
						if (num != 1)
						{
							if (num != 0)
							{
								return false;
							}
							global::System.Collections.Generic.IEnumerable<global::MessagePack.Internal.AutomataDictionary.AutomataNode> enumerable = nexts;
							_003C_003E1__state = -1;
							_003C_003E7__wrap1 = enumerable.GetEnumerator();
							_003C_003E1__state = -3;
							goto IL_0158;
						}
						automataNode = _003Citem_003E5__3;
						_003C_003E1__state = -3;
						goto IL_020e;
					}
					_003C_003E1__state = -4;
					goto IL_00ee;
					IL_0158:
					if (_003C_003E7__wrap1.MoveNext())
					{
						_003Citem_003E5__3 = _003C_003E7__wrap1.Current;
						automataNode = _003Citem_003E5__3;
						int value = automataNode.Value;
						if (value == -1)
						{
							goto IL_020e;
						}
						string originalKey = automataNode.originalKey;
						global::System.Collections.Generic.KeyValuePair<string, int> keyValuePair = default;
						_003C_003E2__current = new global::System.Collections.Generic.KeyValuePair<string, int>(originalKey, value);
						_003C_003E1__state = 1;
						return true;
					}
					_003C_003Em__Finally1();
					_003C_003E7__wrap1 = null;
					return false;
					IL_00ee:
					if (!_003C_003E7__wrap3.MoveNext())
					{
						_003C_003Em__Finally2();
						_003C_003E7__wrap3 = null;
						_003Citem_003E5__3 = null;
						goto IL_0158;
					}
					_003C_003E2__current = _003C_003E7__wrap3.Current;
					_003C_003E1__state = 2;
					return true;
					IL_020e:
					_003C_003E7__wrap3 = YieldCore(automataNode.YieldChildren()).GetEnumerator();
					_003C_003E1__state = -4;
					goto IL_00ee;
				}
				catch
				{
					//try-fault
					((global::System.IDisposable)this).Dispose();
					throw;
				}
			}

			internal void _003C_003Em__Finally1()
			{
				_003C_003E1__state = -1;
				_003C_003E7__wrap1?.Dispose();
			}

			internal void _003C_003Em__Finally2()
			{
				_003C_003E1__state = -3;
				_003C_003E7__wrap3?.Dispose();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.Generic.IEnumerator<global::System.Collections.Generic.KeyValuePair<string, int>> global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<string, int>>.GetEnumerator()
			{
				_003CYieldCore_003Ed__8 obj;
				if (_003C_003E1__state == -2)
				{
					if (_003C_003El__initialThreadId != global::System.Environment.CurrentManagedThreadId)
					{
						obj = new _003CYieldCore_003Ed__8(0);
					}
					else
					{
						_003C_003E1__state = 0;
						obj = this;
					}
				}
				else
				{
					obj = new _003CYieldCore_003Ed__8(0);
				}
				obj.nexts = _003C_003E3__nexts;
				return obj;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
			{
				return ((global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<string, int>>)this).GetEnumerator();
			}
		}

		private readonly AutomataNode root;

		public AutomataDictionary()
		{
			root = new AutomataNode(0uL);
		}

		public void Add(string str, int value)
		{
			byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(str);
			int rest = bytes.Length;
			AutomataNode automataNode = root;
			if (rest != 0)
			{
				int offset = 0;
				do
				{
					ulong keySafe = AutomataKeyGen.GetKeySafe(bytes, ref offset, ref rest);
					automataNode = ((rest == 0) ? automataNode.Add(keySafe, value, str) : automataNode.Add(keySafe));
				}
				while (rest != 0);
			}
		}

		public bool TryGetValueSafe(global::System.ArraySegment<byte> key, out int value)
		{
			AutomataNode automataNode = root;
			bool flag3;
			int num;
			bool result;
			if (key.Count != 0)
			{
				bool flag = automataNode == null;
				int offset = key.Offset;
				int rest = key.Count;
				int offset2 = offset;
				bool flag2 = flag;
				while (!flag2)
				{
					automataNode = automataNode.SearchNextSafe(key.Array, ref offset2, ref rest);
					if (rest != 0)
					{
						flag2 = automataNode == null;
						continue;
					}
					flag3 = automataNode == null;
					goto IL_00c3;
				}
				num = -1;
				result = false;
				value = num;
				return result;
			}
			flag3 = automataNode == null;
			IL_00c3:
			if (flag3)
			{
				num = -1;
				result = false;
			}
			else
			{
				num = automataNode.Value;
				result = true;
			}
			value = num;
			return result;
		}

		public override string ToString()
		{
			global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
			ToStringCore(root.YieldChildren(), stringBuilder, 0);
			return stringBuilder.ToString();
		}

		private static void ToStringCore(global::System.Collections.Generic.IEnumerable<global::MessagePack.Internal.AutomataDictionary.AutomataNode> nexts, global::System.Text.StringBuilder sb, int depth)
		{
			foreach (AutomataNode next in nexts)
			{
				if (depth != 0)
				{
					global::System.Text.StringBuilder stringBuilder = sb.Append(' ', (depth & 0x7FFFFFFF) << 1);
				}
				global::System.Text.StringBuilder stringBuilder2 = sb.Append("[" + next.Key + "]");
				if (next.Value != -1)
				{
					global::System.Text.StringBuilder stringBuilder3 = sb.Append("(" + next.originalKey + ")");
					global::System.Text.StringBuilder stringBuilder4 = sb.Append(" = ");
					global::System.Text.StringBuilder stringBuilder5 = sb.Append(next.Value);
				}
				global::System.Text.StringBuilder stringBuilder6 = sb.AppendLine();
				ToStringCore(next.YieldChildren(), sb, depth + 1);
			}
		}

		global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public global::System.Collections.Generic.IEnumerator<global::System.Collections.Generic.KeyValuePair<string, int>> GetEnumerator()
		{
			return YieldCore(root.YieldChildren()).GetEnumerator();
		}

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003CYieldCore_003Ed__8))]
		private static global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<string, int>> YieldCore(global::System.Collections.Generic.IEnumerable<global::MessagePack.Internal.AutomataDictionary.AutomataNode> nexts)
		{
			//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
			_003CYieldCore_003Ed__8 obj = new _003CYieldCore_003Ed__8(-2);
			obj._003C_003E3__nexts = nexts;
			return obj;
		}

		public void EmitMatch(global::System.Reflection.Emit.ILGenerator il, global::System.Reflection.Emit.LocalBuilder p, global::System.Reflection.Emit.LocalBuilder rest, global::System.Reflection.Emit.LocalBuilder key, global::System.Action<global::System.Collections.Generic.KeyValuePair<string, int>> onFound, global::System.Action onNotFound)
		{
			root.EmitSearchNext(il, p, rest, key, onFound, onNotFound);
		}
	}
}
