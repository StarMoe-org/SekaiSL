using System;
using System.IO;
using System.Text;
using CP;
using UnityEngine;

namespace Sekai
{
	public class TemporaryCacheDataUtility
	{
		private static readonly byte[] ccdata = new byte[16]
		{
			80, 117, 116, 105, 75, 57, 115, 76, 109, 100,
			116, 57, 109, 109, 98, 87
		};

		private static readonly byte[] intervaldata = new byte[16]
		{
			98, 114, 122, 101, 67, 117, 82, 56, 107, 112,
			116, 77, 103, 112, 71, 72
		};

		private static readonly string SAVE_PATH_BASE = $"{(global::UnityEngine.Application.temporaryCachePath)}/inappcache";

		private static global::CP.FastAESCrypt crypt = new global::CP.FastAESCrypt(ccdata, intervaldata);

		public static bool Save<T>(T data)
		{
			try
			{
				CheckDirectory();
				string filePathName = GetFilePathName(typeof(T));
				byte[] plainBytes = global::CP.BinarySerializer.Serialize(data);
				global::CP.FileUtility.WriteAllBytes(filePathName, crypt.Encrypt(plainBytes));
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return false;
			}
			return true;
		}

		public static T Load<T>()
		{
			try
			{
				CheckDirectory();
				string filePathName = GetFilePathName(typeof(T));
				if (global::System.IO.File.Exists(filePathName))
				{
					byte[] cipherTextBytes = global::CP.FileUtility.ReadAllBytes(filePathName);
					return global::CP.BinarySerializer.Deserialize<T>(crypt.DecryptBytes(cipherTextBytes));
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
			return default;
		}

		public static bool Exists<T>()
		{
			bool flag;
			try
			{
				CheckDirectory();
				flag = global::System.IO.File.Exists(GetFilePathName(typeof(T)));
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return false;
			}
			if (!flag)
			{
				return false;
			}
			return true;
		}

		public static bool Delete<T>()
		{
			try
			{
				CheckDirectory();
				string filePathName = GetFilePathName(typeof(T));
				if (global::System.IO.File.Exists(filePathName))
				{
					global::CP.FileUtility.DeleteFile(filePathName);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return false;
			}
			return true;
		}

		public static void DeleteAllData()
		{
			string sAVE_PATH_BASE = SAVE_PATH_BASE;
			try
			{
				if (global::System.IO.Directory.Exists(sAVE_PATH_BASE))
				{
					global::CP.FileUtility.DeleteDirectoryAll(SAVE_PATH_BASE, deleteMine: false);
				}
				CheckDirectory();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private static void CheckDirectory()
		{
			if (!global::System.IO.Directory.Exists(SAVE_PATH_BASE))
			{
				global::System.IO.Directory.CreateDirectory(SAVE_PATH_BASE);
			}
		}

		private static string GetFileName(global::System.Type type)
		{
			return global::CP.Base64Utility.Encode(global::CP.TextUtility.StringToByteArray(type.Name, global::System.Text.Encoding.UTF8));
		}

		private static string GetFilePathName(global::System.Type type)
		{
			return string.Format(arg1: global::CP.Base64Utility.UrlSafeEncode(global::CP.TextUtility.StringToByteArray(type.Name, global::System.Text.Encoding.UTF8)), format: "{0}/{1}", arg0: SAVE_PATH_BASE);
		}
	}
}
