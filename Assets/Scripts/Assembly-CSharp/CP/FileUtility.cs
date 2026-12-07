using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using Beebyte.Obfuscator;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Networking;

namespace CP
{
	public class FileUtility
	{
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003CReadAllBytesAsync_003Ed__13 : global::System.Collections.Generic.IEnumerator<object>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal object _003C_003E2__current;

			public string path;

			public int readBufferSize;

			public global::System.Action<byte[]> onFinish;

			internal global::System.IO.FileStream _003Cstream_003E5__2;

			internal long _003CfileSize_003E5__3;

			internal long _003CtotalReadSize_003E5__4;

			internal byte[] _003Cbuffer_003E5__5;

			object global::System.Collections.Generic.IEnumerator<object>.Current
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
			public _003CReadAllBytesAsync_003Ed__13(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.IDisposable.Dispose()
			{
				int num = _003C_003E1__state;
				if (num == 1 || num == -3)
				{
					_003C_003Em__Finally1();
				}
			}

			public bool MoveNext()
			{
				try
				{
					switch (_003C_003E1__state)
					{
					default:
						goto end_IL_0006;
					case 0:
					{
						_003C_003E1__state = -1;
						_003Cstream_003E5__2 = new global::System.IO.FileStream(path, global::System.IO.FileMode.Open, global::System.IO.FileAccess.Read);
						global::System.IO.FileStream fileStream = _003Cstream_003E5__2;
						_003C_003E1__state = -3;
						long num = (_003CfileSize_003E5__3 = fileStream.Length);
						_003CtotalReadSize_003E5__4 = 0L;
						_003Cbuffer_003E5__5 = new byte[(int)(num & 0xFFFFFFFFL)];
						break;
					}
					case 1:
						_003C_003E1__state = -3;
						break;
					}
					long num2 = _003CfileSize_003E5__3;
					long num3 = _003CtotalReadSize_003E5__4;
					if (num2 > num3)
					{
						global::System.IO.FileStream fileStream2 = _003Cstream_003E5__2;
						int num4 = readBufferSize;
						int num5 = fileStream2.Read(_003Cbuffer_003E5__5, (int)(num3 & 0xFFFFFFFFL), (num2 - num3 <= num4) ? ((int)(num2 & 0xFFFFFFFFL) - (int)(num3 & 0xFFFFFFFFL)) : num4);
						_003C_003E2__current = null;
						_003CtotalReadSize_003E5__4 += num5;
						_003C_003E1__state = 1;
						return true;
					}
					onFinish(_003Cbuffer_003E5__5);
					_003Cbuffer_003E5__5 = null;
					_003C_003Em__Finally1();
					_003Cstream_003E5__2 = null;
					end_IL_0006:;
				}
				catch (global::System.Exception ex)
				{
					if (ex != null)
					{
						int num6 = _003C_003E1__state;
						if (num6 == 1 || num6 == -3)
						{
							_003C_003Em__Finally1();
						}
						throw;
					}
				}
				return false;
			}

			internal void _003C_003Em__Finally1()
			{
				_003C_003E1__state = -1;
				((global::System.IDisposable)_003Cstream_003E5__2)?.Dispose();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003CWriteAllBytesAsync_003Ed__11 : global::System.Collections.Generic.IEnumerator<object>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal object _003C_003E2__current;

			public string path;

			public int writeBufferSize;

			public byte[] data;

			internal global::System.IO.FileStream _003Cstream_003E5__2;

			internal long _003CfileSize_003E5__3;

			internal long _003CtotalWriteSize_003E5__4;

			object global::System.Collections.Generic.IEnumerator<object>.Current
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
			public _003CWriteAllBytesAsync_003Ed__11(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.IDisposable.Dispose()
			{
				int num = _003C_003E1__state;
				if (num == 1 || num == -3)
				{
					_003C_003Em__Finally1();
				}
			}

			public bool MoveNext()
			{
				try
				{
					long num;
					long num2;
					uint num3;
					switch (_003C_003E1__state)
					{
					default:
						goto end_IL_0006;
					case 0:
					{
						_003C_003E1__state = -1;
						_003Cstream_003E5__2 = new global::System.IO.FileStream(path, global::System.IO.FileMode.Create, global::System.IO.FileAccess.Write);
						global::System.IO.FileStream fileStream = _003Cstream_003E5__2;
						_003C_003E1__state = -3;
						num = (_003CfileSize_003E5__3 = fileStream.Length);
						_003CtotalWriteSize_003E5__4 = 0L;
						num2 = 0L;
						num3 = 0u;
						break;
					}
					case 1:
						num = _003CfileSize_003E5__3;
						num2 = _003CtotalWriteSize_003E5__4;
						_003C_003E1__state = -3;
						num3 = (uint)(num2 & 0xFFFFFFFFL);
						break;
					}
					if (num > num2)
					{
						int num4;
						try
						{
							num4 = writeBufferSize;
							_003Cstream_003E5__2.Write(data, (int)num3, (num - num2 <= num4) ? ((int)(num & 0xFFFFFFFFL) - (int)num3) : num4);
						}
						catch (global::System.Exception ex)
						{
							throw ex;
						}
						_003C_003E2__current = null;
						_003CtotalWriteSize_003E5__4 += ((num - num2 <= num4) ? ((int)(num & 0xFFFFFFFFL) - (int)num3) : num4);
						_003C_003E1__state = 1;
						return true;
					}
					_003C_003Em__Finally1();
					_003Cstream_003E5__2 = null;
					end_IL_0006:;
				}
				catch (global::System.Exception ex2)
				{
					if (ex2 != null)
					{
						int num5 = _003C_003E1__state;
						if (num5 == 1 || num5 == -3)
						{
							_003C_003Em__Finally1();
						}
						throw;
					}
				}
				return false;
			}

			internal void _003C_003Em__Finally1()
			{
				_003C_003E1__state = -1;
				((global::System.IDisposable)_003Cstream_003E5__2)?.Dispose();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}
		}

		public static bool Exists(string path)
		{
			if (global::System.IO.File.Exists(path))
			{
				return true;
			}
			return global::System.IO.Directory.Exists(path);
		}

		public static void CreateDirectory(string path)
		{
			try
			{
				global::System.IO.DirectoryInfo directoryInfo = global::System.IO.Directory.CreateDirectory(path);
			}
			catch (global::System.Exception ex)
			{
				throw ex;
			}
		}

		public static void CreateFile(string path)
		{
			if (!global::System.IO.File.Exists(path) && !global::System.IO.Directory.Exists(path))
			{
				global::System.IO.File.Create(path);
			}
		}

		public static void CreateBaseDirectory(string path)
		{
			string directoryName = global::System.IO.Path.GetDirectoryName(path);
			if (!string.IsNullOrEmpty(directoryName) && !global::System.IO.Directory.Exists(directoryName))
			{
				CreateDirectory(directoryName);
			}
		}

		public static void DeleteFile(string path)
		{
			try
			{
				global::System.IO.File.Delete(path);
			}
			catch (global::System.Exception ex)
			{
				throw ex;
			}
		}

		public static void DeleteDirectory(string path, bool sw = false)
		{
			try
			{
				global::System.IO.Directory.Delete(path, sw);
			}
			catch (global::System.Exception ex)
			{
				throw ex;
			}
		}

		public static void Copy(string src, string dest, bool overwrite = true)
		{
			try
			{
				global::System.IO.File.Copy(src, dest, overwrite);
			}
			catch (global::System.Exception ex)
			{
				throw ex;
			}
		}

		public static void DeleteDirectoryAll(string targetDirectoryPath, bool deleteMine)
		{
			if (!global::System.IO.Directory.Exists(targetDirectoryPath))
			{
				return;
			}
			string[] files = global::System.IO.Directory.GetFiles(targetDirectoryPath);
			if (files.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					string path = files[(nint)num];
					global::System.IO.File.SetAttributes(path, global::System.IO.FileAttributes.Normal);
					global::System.IO.File.Delete(path);
					if (num + 1L >= files.Length)
					{
						break;
					}
					num++;
				}
			}
			string[] directories = global::System.IO.Directory.GetDirectories(targetDirectoryPath);
			if (directories.Length >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					DeleteDirectoryAll(directories[(nint)num2], deleteMine: true);
					if (num2 + 1L >= directories.Length)
					{
						break;
					}
					num2++;
				}
			}
			if (deleteMine)
			{
				global::System.IO.Directory.Delete(targetDirectoryPath, recursive: false);
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public static void WriteAllBytes(string path, byte[] data, bool isiCloudBackup = false)
		{
			try
			{
				global::System.IO.File.WriteAllBytes(path, data);
			}
			catch (global::System.Exception ex)
			{
				throw ex;
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public static void WriteAllBytesNative(string path, global::Unity.Collections.NativeArray<byte> data, int bufferSize = 1)
		{
			global::System.IO.FileStream fileStream = new global::System.IO.FileStream(path, global::System.IO.FileMode.Create, global::System.IO.FileAccess.Write, global::System.IO.FileShare.ReadWrite, bufferSize, useAsync: false);
			global::System.Exception ex2;
			try
			{
				fileStream.Write(((global::Unity.Collections.NativeArray<byte>)data).AsReadOnlySpan());
				fileStream.Flush();
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (fileStream == null)
				{
					goto IL_009b;
				}
				goto IL_008c;
			}
			ex2 = null;
			goto IL_008c;
			IL_009b:
			if (ex2 == null)
			{
				return;
			}
			throw ex2;
			IL_008c:
			((global::System.IDisposable)fileStream).Dispose();
			goto IL_009b;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public static void WriteBytes(string path, byte[] data, int offset, int length, bool isCloudBackup = false)
		{
			try
			{
				global::System.IO.FileStream fileStream = new global::System.IO.FileStream(path, global::System.IO.FileMode.OpenOrCreate);
				global::System.Exception ex2;
				try
				{
					fileStream.Write(data, offset, length);
				}
				catch (global::System.Exception ex)
				{
					ex2 = ex;
					if (fileStream == null)
					{
						goto IL_0078;
					}
					goto IL_0069;
				}
				ex2 = null;
				goto IL_0069;
				IL_0078:
				if (ex2 == null)
				{
					return;
				}
				throw ex2;
				IL_0069:
				((global::System.IDisposable)fileStream).Dispose();
				goto IL_0078;
			}
			catch (global::System.Exception ex3)
			{
				throw ex3;
			}
		}

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003CWriteAllBytesAsync_003Ed__11))]
		public static global::System.Collections.IEnumerator WriteAllBytesAsync(string path, byte[] data, int writeBufferSize = 262144)
		{
			_003CWriteAllBytesAsync_003Ed__11 obj = new _003CWriteAllBytesAsync_003Ed__11(0);
			obj.path = path;
			obj.data = data;
			obj.writeBufferSize = writeBufferSize;
			return obj;
		}

		public static byte[] ReadAllBytes(string path)
		{
			try
			{
				return global::System.IO.File.ReadAllBytes(path);
			}
			catch (global::System.Exception ex)
			{
				throw ex;
			}
		}

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003CReadAllBytesAsync_003Ed__13))]
		public static global::System.Collections.IEnumerator ReadAllBytesAsync(string path, global::System.Action<byte[]> onFinish, int readBufferSize = 262144)
		{
			_003CReadAllBytesAsync_003Ed__13 obj = new _003CReadAllBytesAsync_003Ed__13(0);
			obj.path = path;
			obj.onFinish = onFinish;
			obj.readBufferSize = readBufferSize;
			return obj;
		}

		public static string ReadTextFile(string path)
		{
			string result = string.Empty;
			global::System.IO.StreamReader streamReader = new global::System.IO.StreamReader(path, global::System.Text.Encoding.GetEncoding("UTF-8"));
			global::System.Exception ex2;
			try
			{
				result = streamReader.ReadToEnd();
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (streamReader == null)
				{
					goto IL_0080;
				}
				goto IL_0071;
			}
			ex2 = null;
			goto IL_0071;
			IL_0080:
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
			IL_0071:
			((global::System.IDisposable)streamReader).Dispose();
			goto IL_0080;
		}

		public static byte[] ReadAllBytesFromStreamingAssets(string path)
		{
			global::UnityEngine.Networking.UnityWebRequest unityWebRequest = global::UnityEngine.Networking.UnityWebRequest.Get(path);
			global::UnityEngine.Networking.UnityWebRequestAsyncOperation unityWebRequestAsyncOperation = unityWebRequest.SendWebRequest();
			float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
			byte[] data;
			while (!unityWebRequest.isDone)
			{
				if (!(global::UnityEngine.Time.realtimeSinceStartup - realtimeSinceStartup >= 5f))
				{
					continue;
				}
				data = unityWebRequest.downloadHandler.data;
				unityWebRequest.Dispose();
				return data;
			}
			data = unityWebRequest.downloadHandler.data;
			unityWebRequest.Dispose();
			return data;
		}

		public static global::System.Collections.IEnumerator ReadAllBytesFromStreamingAssetsAsync(global::UnityEngine.MonoBehaviour executor, string path, global::System.Action<byte[]> onFinish)
		{
			global::UnityEngine.Networking.UnityWebRequest www = global::UnityEngine.Networking.UnityWebRequest.Get(path);
			www.SendWebRequest();
			float timeoutSec = 0f;
			float beforeProgress = 0f;
			while (true)
			{
				if (www.isDone)
				{
					www.Dispose();
					onFinish(www.downloadHandler.data);
					yield return null;
					yield break;
				}
				float num;
				if (beforeProgress == www.downloadProgress)
				{
					num = timeoutSec;
				}
				else
				{
					beforeProgress = www.downloadProgress;
					num = 0f;
				}
				float deltaTime = global::UnityEngine.Time.deltaTime;
				timeoutSec = num + deltaTime;
				if (num + deltaTime >= 5f)
				{
					break;
				}
				yield return null;
			}
			www.Dispose();
			onFinish(www.downloadHandler.data);
		}

		public static string ReadTextFileFromStreamingAssets(string path)
		{
			global::UnityEngine.Networking.UnityWebRequest unityWebRequest = global::UnityEngine.Networking.UnityWebRequest.Get(path);
			global::UnityEngine.Networking.UnityWebRequestAsyncOperation unityWebRequestAsyncOperation = unityWebRequest.SendWebRequest();
			float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
			string text;
			while (!unityWebRequest.isDone)
			{
				if (!(global::UnityEngine.Time.realtimeSinceStartup - realtimeSinceStartup >= 5f))
				{
					continue;
				}
				text = unityWebRequest.downloadHandler.text;
				unityWebRequest.Dispose();
				return text;
			}
			text = unityWebRequest.downloadHandler.text;
			unityWebRequest.Dispose();
			return text;
		}

		public static void WriteTextFile(string path, string data)
		{
			try
			{
				global::System.IO.StreamWriter streamWriter = new global::System.IO.StreamWriter(path, append: false);
				global::System.Exception ex2;
				try
				{
					streamWriter.Write(data);
				}
				catch (global::System.Exception ex)
				{
					ex2 = ex;
					if (streamWriter == null)
					{
						goto IL_0070;
					}
					goto IL_0061;
				}
				ex2 = null;
				goto IL_0061;
				IL_0070:
				if (ex2 == null)
				{
					return;
				}
				throw ex2;
				IL_0061:
				((global::System.IDisposable)streamWriter).Dispose();
				goto IL_0070;
			}
			catch (global::System.Exception ex3)
			{
				throw ex3;
			}
		}

		public static string GetFileName(string path)
		{
			return global::System.IO.Path.GetFileName(path);
		}

		public static string GetExtension(string path)
		{
			return global::System.IO.Path.GetExtension(path);
		}

		public static string GetFileNameWithoutExtension(string path)
		{
			return global::System.IO.Path.GetFileNameWithoutExtension(path);
		}

		public static string GetDirectoryName(string path)
		{
			return global::System.IO.Path.GetDirectoryName(path);
		}

		public static global::System.IO.FileInfo[] GetFileInfoList(string path)
		{
			return new global::System.IO.DirectoryInfo(path).GetFiles();
		}

		public static string[] GetFilePaths(string path, string searchPattern = "*")
		{
			return global::System.IO.Directory.GetFiles(path, searchPattern);
		}

		public static bool IsDirectory(string path)
		{
			global::System.IO.FileAttributes attributes;
			try
			{
				attributes = global::System.IO.File.GetAttributes(path);
			}
			catch (global::System.Exception exception)
			{
				LogUtility.LogException(exception);
				return false;
			}
			return (((uint)attributes >> 4) & 1) != 0;
		}
	}
}
