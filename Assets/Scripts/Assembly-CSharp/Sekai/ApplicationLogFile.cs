using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;

namespace Sekai
{
	public sealed class ApplicationLogFile
	{
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003CReadAsc_003Ed__2 : global::System.Collections.Generic.IEnumerable<byte[]>, global::System.Collections.IEnumerable, global::System.Collections.Generic.IEnumerator<byte[]>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal byte[] _003C_003E2__current;

			internal int _003C_003El__initialThreadId;

			public ApplicationLogFile _003C_003E4__this;

			internal global::System.IO.FileStream _003CfileStream_003E5__2;

			internal global::System.IO.BinaryReader _003Creader_003E5__3;

			internal int _003CreadByteCountTotal_003E5__4;

			byte[] global::System.Collections.Generic.IEnumerator<byte[]>.Current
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
			public _003CReadAsc_003Ed__2(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
				_003C_003El__initialThreadId = global::System.Environment.CurrentManagedThreadId;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.IDisposable.Dispose()
			{
				int num = _003C_003E1__state;
				if ((uint)num >> 1 << 1 == 4294967292u)
				{
					if (num != -4)
					{
						_003C_003Em__Finally1();
						return;
					}
				}
				else if (num != 1)
				{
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
					if (num != 1)
					{
						if (num != 0)
						{
							return false;
						}
						ApplicationLogFile applicationLogFile = _003C_003E4__this;
						_003C_003E1__state = -1;
						_003CfileStream_003E5__2 = new global::System.IO.FileStream(applicationLogFile._logFilePath, global::System.IO.FileMode.Open, global::System.IO.FileAccess.Read, global::System.IO.FileShare.Read);
						global::System.IO.FileStream fileStream = _003CfileStream_003E5__2;
						_003C_003E1__state = -3;
						long num2 = fileStream.Seek(0L, global::System.IO.SeekOrigin.Begin);
						_003Creader_003E5__3 = new global::System.IO.BinaryReader(_003CfileStream_003E5__2);
						_003C_003E1__state = -4;
						_003CreadByteCountTotal_003E5__4 = 0;
					}
					else
					{
						_003C_003E1__state = -4;
					}
					if (_003Creader_003E5__3.BaseStream.Position < _003Creader_003E5__3.BaseStream.Length)
					{
						int num3 = _003Creader_003E5__3.ReadInt32();
						int num4 = _003CreadByteCountTotal_003E5__4;
						global::System.IO.BinaryReader binaryReader = _003Creader_003E5__3;
						_003CreadByteCountTotal_003E5__4 = num4 + num3;
						_003C_003E2__current = binaryReader.ReadBytes(num3);
						_003C_003E1__state = 1;
						return true;
					}
					_003C_003Em__Finally2();
					_003C_003Em__Finally1();
					return false;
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
				((global::System.IDisposable)_003CfileStream_003E5__2)?.Dispose();
			}

			internal void _003C_003Em__Finally2()
			{
				_003C_003E1__state = -3;
				((global::System.IDisposable)_003Creader_003E5__3)?.Dispose();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.Generic.IEnumerator<byte[]> global::System.Collections.Generic.IEnumerable<byte[]>.GetEnumerator()
			{
				_003CReadAsc_003Ed__2 result;
				if (_003C_003E1__state == -2)
				{
					if (_003C_003El__initialThreadId != global::System.Environment.CurrentManagedThreadId)
					{
						result = new _003CReadAsc_003Ed__2(0)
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
					result = new _003CReadAsc_003Ed__2(0)
					{
						_003C_003E4__this = _003C_003E4__this
					};
				}
				return result;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
			{
				return ((global::System.Collections.Generic.IEnumerable<byte[]>)this).GetEnumerator();
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003CReadDesc_003Ed__3 : global::System.Collections.Generic.IEnumerable<byte[]>, global::System.Collections.IEnumerable, global::System.Collections.Generic.IEnumerator<byte[]>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal byte[] _003C_003E2__current;

			internal int _003C_003El__initialThreadId;

			public ApplicationLogFile _003C_003E4__this;

			internal global::System.IO.FileStream _003CfileStream_003E5__2;

			internal global::System.IO.BinaryReader _003Creader_003E5__3;

			internal global::System.Collections.Generic.List<byte[]> _003CreadBytes_003E5__4;

			internal int _003Ci_003E5__5;

			byte[] global::System.Collections.Generic.IEnumerator<byte[]>.Current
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
			public _003CReadDesc_003Ed__3(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
				_003C_003El__initialThreadId = global::System.Environment.CurrentManagedThreadId;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.IDisposable.Dispose()
			{
				int num = _003C_003E1__state;
				if ((uint)num >> 1 << 1 == 4294967292u)
				{
					if (num != -4)
					{
						_003C_003Em__Finally1();
						return;
					}
				}
				else if (num != 1)
				{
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
					int num3;
					if (num != 1)
					{
						if (num != 0)
						{
							return false;
						}
						ApplicationLogFile applicationLogFile = _003C_003E4__this;
						_003C_003E1__state = -1;
						_003CfileStream_003E5__2 = new global::System.IO.FileStream(applicationLogFile._logFilePath, global::System.IO.FileMode.Open, global::System.IO.FileAccess.Read, global::System.IO.FileShare.Read);
						global::System.IO.FileStream fileStream = _003CfileStream_003E5__2;
						_003C_003E1__state = -3;
						long num2 = fileStream.Seek(0L, global::System.IO.SeekOrigin.Begin);
						_003Creader_003E5__3 = new global::System.IO.BinaryReader(_003CfileStream_003E5__2);
						_003C_003E1__state = -4;
						_003CreadBytes_003E5__4 = new global::System.Collections.Generic.List<byte[]>();
						global::System.IO.BinaryReader binaryReader = _003Creader_003E5__3;
						while (binaryReader.BaseStream.Position < _003Creader_003E5__3.BaseStream.Length)
						{
							int count = _003Creader_003E5__3.ReadInt32();
							global::System.IO.BinaryReader binaryReader2 = _003Creader_003E5__3;
							_003CreadBytes_003E5__4.Add(binaryReader2.ReadBytes(count));
							binaryReader = _003Creader_003E5__3;
						}
						num3 = _003CreadBytes_003E5__4.Count;
					}
					else
					{
						num3 = _003Ci_003E5__5;
						_003C_003E1__state = -4;
					}
					_003Ci_003E5__5 = num3 + -1;
					if ((uint)(num3 + -1) >> 31 << 31 == 0)
					{
						_003C_003E2__current = _003CreadBytes_003E5__4[num3 + -1];
						_003C_003E1__state = 1;
						return true;
					}
					_003C_003Em__Finally2();
					_003C_003Em__Finally1();
					return false;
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
				((global::System.IDisposable)_003CfileStream_003E5__2)?.Dispose();
			}

			internal void _003C_003Em__Finally2()
			{
				_003C_003E1__state = -3;
				((global::System.IDisposable)_003Creader_003E5__3)?.Dispose();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.Generic.IEnumerator<byte[]> global::System.Collections.Generic.IEnumerable<byte[]>.GetEnumerator()
			{
				_003CReadDesc_003Ed__3 result;
				if (_003C_003E1__state == -2)
				{
					if (_003C_003El__initialThreadId != global::System.Environment.CurrentManagedThreadId)
					{
						result = new _003CReadDesc_003Ed__3(0)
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
					result = new _003CReadDesc_003Ed__3(0)
					{
						_003C_003E4__this = _003C_003E4__this
					};
				}
				return result;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
			{
				return ((global::System.Collections.Generic.IEnumerable<byte[]>)this).GetEnumerator();
			}
		}

		private readonly string _logFilePath;

		public ApplicationLogFile(string logFilePath)
		{
			_logFilePath = logFilePath;
		}

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003CReadAsc_003Ed__2))]
		public global::System.Collections.Generic.IEnumerable<byte[]> ReadAsc()
		{
			//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
			_003CReadAsc_003Ed__2 obj = new _003CReadAsc_003Ed__2(-2);
			obj._003C_003E4__this = this;
			return obj;
		}

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003CReadDesc_003Ed__3))]
		public global::System.Collections.Generic.IEnumerable<byte[]> ReadDesc()
		{
			//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
			_003CReadDesc_003Ed__3 obj = new _003CReadDesc_003Ed__3(-2);
			obj._003C_003E4__this = this;
			return obj;
		}

		public void Write(byte[] data)
		{
			using (global::System.IO.FileStream fileStream = new global::System.IO.FileStream(_logFilePath, global::System.IO.FileMode.OpenOrCreate, global::System.IO.FileAccess.ReadWrite, global::System.IO.FileShare.ReadWrite))
			{
				long num = fileStream.Seek(0L, global::System.IO.SeekOrigin.End);
				global::System.IO.BinaryWriter binaryWriter = new global::System.IO.BinaryWriter(fileStream);
				global::System.Exception ex2;
				try
				{
					binaryWriter.Write(data.Length);
					binaryWriter.Write(data);
					binaryWriter.Close();
				}
				catch (global::System.Exception ex)
				{
					ex2 = ex;
					if (binaryWriter == null)
					{
						goto IL_00cc;
					}
					goto IL_00bd;
				}
				ex2 = null;
				goto IL_00bd;
				IL_00cc:
				if (ex2 == null)
				{
					return;
				}
				throw ex2;
				IL_00bd:
				((global::System.IDisposable)binaryWriter).Dispose();
				goto IL_00cc;
			}
		}
	}
}
