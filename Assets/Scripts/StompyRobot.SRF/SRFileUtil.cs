using System;
using System.IO;
using System.Threading;

public static class SRFileUtil
{
	public static void DeleteDirectory(string path)
	{
		try
		{
			global::System.IO.Directory.Delete(path, recursive: true);
		}
		catch (global::System.Exception ex)
		{
			if (ex is global::System.IO.IOException)
			{
				global::System.Threading.Thread.Sleep(0);
				global::System.IO.Directory.Delete(path, recursive: true);
				return;
			}
			throw ex;
		}
	}

	public static string GetBytesReadable(long i)
	{
		if (i < 1152921504606846976L)
		{
			if (i < 1125899906842624L)
			{
				if (i < 1099511627776L)
				{
					if (i < 1073741824L)
					{
						if (i < 1048576L)
						{
							if (i <= 1023L)
							{
								return ((long)i).ToString(((i >= 0L) ? "" : "-") + "0 B");
							}
							return string.Concat(str0: (i >= 0L) ? "" : "-", str1: ((double)i * (1.0 / 1024.0)).ToString("0.### "), str2: "KB");
						}
						ulong num = (ulong)i >> 10;
						return string.Concat(str0: (i >= 0L) ? "" : "-", str1: ((double)(long)num * (1.0 / 1024.0)).ToString("0.### "), str2: "MB");
					}
					ulong num2 = (ulong)i >> 20;
					return string.Concat(str0: (i >= 0L) ? "" : "-", str1: ((double)(long)num2 * (1.0 / 1024.0)).ToString("0.### "), str2: "GB");
				}
				ulong num3 = (ulong)i >> 30;
				return string.Concat(str0: (i >= 0L) ? "" : "-", str1: ((double)(long)num3 * (1.0 / 1024.0)).ToString("0.### "), str2: "TB");
			}
			ulong num4 = (ulong)i >> 40;
			return string.Concat(str0: (i >= 0L) ? "" : "-", str1: ((double)(long)num4 * (1.0 / 1024.0)).ToString("0.### "), str2: "PB");
		}
		ulong num5 = (ulong)i >> 50;
		return string.Concat(str0: (i >= 0L) ? "" : "-", str1: ((double)(long)num5 * (1.0 / 1024.0)).ToString("0.### "), str2: "EB");
	}
}
