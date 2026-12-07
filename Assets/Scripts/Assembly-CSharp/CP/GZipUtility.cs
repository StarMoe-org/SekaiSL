using System;
using System.IO;
using System.IO.Compression;

namespace CP
{
	public static class GZipUtility
	{
		private const int DECOMPRESS_BUFFER_DEFAULT_LENGTH = 1024;

		public static byte[] Compress(byte[] src, int srcOffset, int srcLength)
		{
			global::System.IO.MemoryStream memoryStream = new global::System.IO.MemoryStream();
			byte[] result;
			global::System.Exception ex4;
			try
			{
				global::System.IO.Compression.GZipStream gZipStream = new global::System.IO.Compression.GZipStream(memoryStream, global::System.IO.Compression.CompressionLevel.Optimal);
				global::System.Exception ex2;
				try
				{
					gZipStream.Write(src, srcOffset, srcLength);
				}
				catch (global::System.Exception ex)
				{
					ex2 = ex;
					if (gZipStream == null)
					{
						goto IL_0081;
					}
					goto IL_0072;
				}
				ex2 = null;
				goto IL_0072;
				IL_0081:
				if (ex2 != null)
				{
					throw ex2;
				}
				result = memoryStream.ToArray();
				goto end_IL_000f;
				IL_0072:
				((global::System.IDisposable)gZipStream).Dispose();
				goto IL_0081;
				end_IL_000f:;
			}
			catch (global::System.Exception ex3)
			{
				ex4 = ex3;
				if (memoryStream != null)
				{
					result = null;
					goto IL_00ef;
				}
				result = null;
				goto IL_00fe;
			}
			ex4 = null;
			goto IL_00ef;
			IL_00fe:
			if (ex4 == null)
			{
				return result;
			}
			throw ex4;
			IL_00ef:
			((global::System.IDisposable)memoryStream).Dispose();
			goto IL_00fe;
		}

		public static int Compress(byte[] src, int srcOffset, int srcLength, byte[] dst)
		{
			global::System.IO.MemoryStream memoryStream = new global::System.IO.MemoryStream(dst);
			uint result = default;
			global::System.Exception ex3;
			try
			{
				result = 0u;
				result = 0u;
				global::System.IO.Compression.GZipStream gZipStream = new global::System.IO.Compression.GZipStream(memoryStream, global::System.IO.Compression.CompressionLevel.Optimal, leaveOpen: true);
				global::System.Exception ex2;
				try
				{
					gZipStream.Write(src, srcOffset, srcLength);
				}
				catch (global::System.Exception ex)
				{
					ex2 = ex;
					if (gZipStream == null)
					{
						goto IL_00a5;
					}
					goto IL_008d;
				}
				ex2 = null;
				goto IL_008d;
				IL_00a5:
				if (ex2 != null)
				{
					result = 0u;
					throw ex2;
				}
				result = 0u;
				result = 0u;
				long position = memoryStream.Position;
				result = (uint)(position & 0xFFFFFFFFL);
				memoryStream.Dispose();
				ex3 = null;
				result = (uint)(position & 0xFFFFFFFFL);
				goto end_IL_0013;
				IL_008d:
				result = 0u;
				((global::System.IDisposable)gZipStream).Dispose();
				goto IL_00a5;
				end_IL_0013:;
			}
			catch (global::System.Exception ex4)
			{
				ex3 = ex4;
				if (memoryStream == null)
				{
					goto IL_0164;
				}
			}
			((global::System.IDisposable)memoryStream).Dispose();
			IL_0164:
			if (ex3 == null)
			{
				return (int)result;
			}
			throw ex3;
		}

		public static int Compress(byte[] src, int srcOffset, int srcLength, global::System.IO.Stream dst)
		{
			dst.Position = 0L;
			global::System.IO.Compression.GZipStream gZipStream = new global::System.IO.Compression.GZipStream(dst, global::System.IO.Compression.CompressionLevel.Optimal, leaveOpen: true);
			global::System.Exception ex2;
			try
			{
				gZipStream.Write(src, srcOffset, srcLength);
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (gZipStream == null)
				{
					goto IL_0089;
				}
				goto IL_007a;
			}
			ex2 = null;
			goto IL_007a;
			IL_0089:
			if (ex2 == null)
			{
				return (int)(dst.Position & 0xFFFFFFFFL);
			}
			throw ex2;
			IL_007a:
			((global::System.IDisposable)gZipStream).Dispose();
			goto IL_0089;
		}

		public static int Decompress(byte[] src, int srcOffset, int srcLength, byte[] dst)
		{
			using (global::System.IO.MemoryStream stream = new global::System.IO.MemoryStream(src, srcOffset, srcLength))
			{
				global::System.IO.MemoryStream memoryStream = new global::System.IO.MemoryStream(dst);
				global::System.IO.Compression.GZipStream gZipStream = new global::System.IO.Compression.GZipStream(stream, global::System.IO.Compression.CompressionMode.Decompress);
				long position;
				global::System.Exception ex2;
				uint result;
				try
				{
					byte[] array = new byte[1024];
					while (true)
					{
						int num = gZipStream.Read(array, 0, array.Length);
						if (num <= 0)
						{
							break;
						}
						memoryStream.Write(array, 0, num);
					}
					position = memoryStream.Position;
				}
				catch (global::System.Exception ex)
				{
					ex2 = ex;
					if (gZipStream != null)
					{
						result = 0u;
						goto IL_011f;
					}
					result = 0u;
					goto IL_012e;
				}
				ex2 = null;
				result = (uint)(position & 0xFFFFFFFFL);
				goto IL_011f;
				IL_012e:
				if (ex2 != null)
				{
					throw ex2;
				}
				return (int)result;
				IL_011f:
				((global::System.IDisposable)gZipStream).Dispose();
				goto IL_012e;
			}
		}

		public static byte[] Decompress(byte[] bytes)
		{
			byte[] array;
			int num;
			using (global::System.IO.MemoryStream inStream = new global::System.IO.MemoryStream(bytes))
			{
				array = null;
				global::System.IO.MemoryStream memoryStream = Decompress(inStream);
				if (memoryStream == null)
				{
					num = 4;
					array = null;
				}
				else
				{
					try
					{
						array = memoryStream.ToArray();
						num = 3;
					}
					finally
					{
						((global::System.IDisposable)memoryStream).Dispose();
					}
				}
			}
			return (num != 3) ? null : array;
		}

		public static global::System.IO.MemoryStream Decompress(global::System.IO.Stream inStream)
		{
			global::System.IO.MemoryStream memoryStream = new global::System.IO.MemoryStream((int)(inStream.Length & 0xFFFFFFFFL));
			global::System.IO.Compression.GZipStream gZipStream = new global::System.IO.Compression.GZipStream(inStream, global::System.IO.Compression.CompressionMode.Decompress);
			global::System.Exception ex2;
			try
			{
				byte[] array = new byte[1024];
				while (true)
				{
					int num = gZipStream.Read(array, 0, array.Length);
					if (num <= 0)
					{
						break;
					}
					memoryStream.Write(array, 0, num);
				}
				memoryStream.Position = 0L;
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (gZipStream == null)
				{
					goto IL_010b;
				}
				goto IL_00fc;
			}
			ex2 = null;
			goto IL_00fc;
			IL_010b:
			if (ex2 == null)
			{
				return memoryStream;
			}
			throw ex2;
			IL_00fc:
			((global::System.IDisposable)gZipStream).Dispose();
			goto IL_010b;
		}

		public static int Decompress(global::System.IO.Stream inStream, global::System.IO.MemoryStream outStream)
		{
			global::System.IO.Compression.GZipStream gZipStream = new global::System.IO.Compression.GZipStream(inStream, global::System.IO.Compression.CompressionMode.Decompress, leaveOpen: true);
			uint result = default;
			global::System.Exception ex;
			try
			{
				result = 0u;
				byte[] array = new byte[1024];
				result = 0u;
				result = 0u;
				while (true)
				{
					int count = array.Length;
					result = 0u;
					int num = gZipStream.Read(array, 0, count);
					if (num <= 0)
					{
						break;
					}
					result = 0u;
					result = 0u;
					outStream.Write(array, 0, num);
				}
				result = 0u;
				result = 0u;
				long position = outStream.Position;
				result = (uint)(position & 0xFFFFFFFFL);
				outStream.Position = 0L;
				ex = null;
				result = (uint)(position & 0xFFFFFFFFL);
			}
			catch (global::System.Exception ex2)
			{
				ex = ex2;
				if (gZipStream == null)
				{
					goto IL_0164;
				}
			}
			((global::System.IDisposable)gZipStream).Dispose();
			IL_0164:
			if (ex == null)
			{
				return (int)result;
			}
			throw ex;
		}
	}
}
