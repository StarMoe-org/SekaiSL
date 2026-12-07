using System;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace Sekai.MusicScoreMaker.Common
{
	public static class GZipJsonHelper
	{
		public static string CompressJsonToString(string json)
		{
			string result;
			global::System.Exception ex4;
			if (!string.IsNullOrEmpty(json))
			{
				byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(json);
				global::System.IO.MemoryStream memoryStream = new global::System.IO.MemoryStream();
				try
				{
					global::System.IO.Compression.GZipStream gZipStream = new global::System.IO.Compression.GZipStream(memoryStream, global::System.IO.Compression.CompressionLevel.Optimal, leaveOpen: true);
					global::System.Exception ex2;
					try
					{
						gZipStream.Write(bytes, 0, bytes.Length);
					}
					catch (global::System.Exception ex)
					{
						ex2 = ex;
						if (gZipStream == null)
						{
							goto IL_00cd;
						}
						goto IL_00be;
					}
					ex2 = null;
					goto IL_00be;
					IL_00cd:
					if (ex2 != null)
					{
						throw ex2;
					}
					byte[] array = memoryStream.ToArray();
					NormalizeGZipHeader(array);
					result = global::System.Convert.ToBase64String(array);
					goto end_IL_004b;
					IL_00be:
					((global::System.IDisposable)gZipStream).Dispose();
					goto IL_00cd;
					end_IL_004b:;
				}
				catch (global::System.Exception ex3)
				{
					ex4 = ex3;
					if (memoryStream != null)
					{
						result = null;
						((global::System.IDisposable)memoryStream).Dispose();
						goto IL_0157;
					}
					result = null;
					goto IL_0157;
				}
				ex4 = null;
				((global::System.IDisposable)memoryStream).Dispose();
			}
			else
			{
				throw new global::System.ArgumentException("Input JSON string cannot be null or empty.", "json");
			}
			IL_0157:
			if (ex4 == null)
			{
				return result;
			}
			throw ex4;
		}

		private static void NormalizeGZipHeader(byte[] gzipBytes)
		{
			if (gzipBytes.Length >= 10 && gzipBytes[0] == 31 && gzipBytes[1] == 139)
			{
				gzipBytes[4] = 0;
				gzipBytes[5] = 0;
				gzipBytes[6] = 0;
				gzipBytes[7] = 0;
				gzipBytes[9] = byte.MaxValue;
			}
		}

		public static string DecompressStringToJson(string compressedBase64)
		{
			if (string.IsNullOrEmpty(compressedBase64))
			{
				return compressedBase64;
			}
			using (global::System.IO.MemoryStream stream = new global::System.IO.MemoryStream(global::System.Convert.FromBase64String(compressedBase64)))
			{
				string text = null;
				text = null;
				global::System.IO.Compression.GZipStream gZipStream = new global::System.IO.Compression.GZipStream(stream, global::System.IO.Compression.CompressionMode.Decompress);
				global::System.Exception ex4;
				try
				{
					text = null;
					text = null;
					global::System.IO.MemoryStream memoryStream = new global::System.IO.MemoryStream();
					global::System.Exception ex2;
					try
					{
						gZipStream.CopyTo(memoryStream);
						byte[] bytes = memoryStream.ToArray();
						text = global::System.Text.Encoding.UTF8.GetString(bytes);
					}
					catch (global::System.Exception ex)
					{
						ex2 = ex;
						if (memoryStream != null)
						{
							text = null;
							goto IL_00f9;
						}
						text = null;
						goto IL_0108;
					}
					ex2 = null;
					goto IL_00f9;
					IL_0108:
					if (ex2 != null)
					{
						throw ex2;
					}
					goto end_IL_006c;
					IL_00f9:
					((global::System.IDisposable)memoryStream).Dispose();
					goto IL_0108;
					end_IL_006c:;
				}
				catch (global::System.Exception ex3)
				{
					ex4 = ex3;
					goto IL_013e;
				}
				ex4 = null;
				IL_013e:
				((global::System.IDisposable)gZipStream)?.Dispose();
				if (ex4 != null)
				{
					throw ex4;
				}
				return text;
			}
		}
	}
}
