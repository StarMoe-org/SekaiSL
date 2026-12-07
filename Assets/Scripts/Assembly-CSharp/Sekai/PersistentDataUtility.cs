using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using Beebyte.Obfuscator;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai
{
	public class PersistentDataUtility
	{
		private static readonly byte[] carddata = new byte[16]
		{
			51, 65, 103, 105, 116, 102, 54, 114, 80, 102,
			103, 90, 71, 121, 86, 72
		};

		private static readonly byte[] charadata = new byte[16]
		{
			77, 81, 97, 115, 78, 88, 83, 65, 116, 55,
			86, 70, 105, 54, 71, 53
		};

		private const string SAVE_PATH_FOLDER = "inappcache";

		private static readonly string SAVE_PATH_BASE = string.Format("{0}/{1}", global::UnityEngine.Application.persistentDataPath, "inappcache");

		private static readonly string TEMP_PATH_BASE = global::System.IO.Path.Combine(global::UnityEngine.Application.persistentDataPath, "inappcache_tmp");

		private static global::CP.FastAESCrypt crypt = new global::CP.FastAESCrypt(carddata, charadata);

		private static readonly global::System.Text.Encoding Utf8Encoding = global::System.Text.Encoding.UTF8;

		[global::Beebyte.Obfuscator.SkipAttribute]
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

		[global::Beebyte.Obfuscator.SkipAttribute]
		public static bool SaveToCustomPath<T>(T data, string path)
		{
			try
			{
				CheckDirectory(path);
				string filePathNameCustom = GetFilePathNameCustom(typeof(T), path);
				byte[] plainBytes = global::CP.BinarySerializer.Serialize(data);
				global::CP.FileUtility.WriteAllBytes(filePathNameCustom, crypt.Encrypt(plainBytes));
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return false;
			}
			return true;
		}

		public static bool SaveIntoNewDirectory<T>(T data, string dirName, string fileName)
		{
			try
			{
				CheckSpecifiedDirectory(dirName);
				string filePathName = GetFilePathName(dirName, fileName);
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

		public static T LoadFromCustomPath<T>(string path)
		{
			try
			{
				CheckDirectory(path);
				string filePathNameCustom = GetFilePathNameCustom(typeof(T), path);
				if (global::System.IO.File.Exists(filePathNameCustom))
				{
					byte[] cipherTextBytes = global::CP.FileUtility.ReadAllBytes(filePathNameCustom);
					return global::CP.BinarySerializer.Deserialize<T>(crypt.DecryptBytes(cipherTextBytes));
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
			return default;
		}

		public static T LoadSpecifiedFile<T>(string dirName, string fileName)
		{
			try
			{
				CheckSpecifiedDirectory(dirName);
				string filePathName = GetFilePathName(dirName, fileName);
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

		public static void Delete<T>()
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
			}
		}

		public static void DeleteFromCustomPath<T>(string path)
		{
			try
			{
				CheckDirectory(path);
				string filePathNameCustom = GetFilePathNameCustom(typeof(T), path);
				if (global::System.IO.File.Exists(filePathNameCustom))
				{
					global::CP.FileUtility.DeleteFile(filePathNameCustom);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public static void DeleteSpecifiedFile<T>(string dirName, string fileName)
		{
			try
			{
				CheckSpecifiedDirectory(dirName);
				string filePathName = GetFilePathName(dirName, fileName);
				if (global::System.IO.File.Exists(filePathName))
				{
					global::CP.FileUtility.DeleteFile(filePathName);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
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

		public static void DeleteAllDataWithIgnore(global::System.Collections.Generic.List<global::System.Type> typeList)
		{
			try
			{
				CheckAndCreateTempDirectory();
				foreach (global::System.Type type in typeList)
				{
					global::CP.FileUtility.Copy(GetFilePathName(type), GetTempFilePathName(type));
				}
				DeleteAllData();
				CheckDirectory();
				foreach (global::System.Type type2 in typeList)
				{
					global::CP.FileUtility.Copy(GetTempFilePathName(type2), GetFilePathName(type2));
				}
				DeleteTemporary();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public static void DeleteTemporary()
		{
			string tEMP_PATH_BASE = TEMP_PATH_BASE;
			try
			{
				if (global::System.IO.Directory.Exists(tEMP_PATH_BASE))
				{
					global::CP.FileUtility.DeleteDirectoryAll(TEMP_PATH_BASE, deleteMine: false);
				}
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

		private static void CheckDirectory(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				global::UnityEngine.Debug.LogError("Path cannot be null or empty.");
			}
			else if (!global::System.IO.Directory.Exists(path))
			{
				global::System.IO.Directory.CreateDirectory(path);
			}
		}

		private static void CheckAndCreateTempDirectory()
		{
			if (!global::System.IO.Directory.Exists(TEMP_PATH_BASE))
			{
				global::System.IO.Directory.CreateDirectory(TEMP_PATH_BASE);
			}
		}

		private static void CheckSpecifiedDirectory(string dirName)
		{
			if (!global::System.IO.Directory.Exists(global::System.IO.Path.Combine(SAVE_PATH_BASE, dirName)))
			{
				global::System.IO.Directory.CreateDirectory(global::System.IO.Path.Combine(SAVE_PATH_BASE, dirName));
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

		private static string GetFilePathNameCustom(global::System.Type type, string pathName)
		{
			return $"{pathName}/{(global::CP.Base64Utility.UrlSafeEncode(global::CP.TextUtility.StringToByteArray(type.Name, global::System.Text.Encoding.UTF8)))}";
		}

		private static string GetFilePathName(string dirName, string fileName)
		{
			return global::System.IO.Path.Combine(path2: global::CP.Base64Utility.Encode(global::CP.TextUtility.StringToByteArray(fileName, global::System.Text.Encoding.UTF8)), path1: global::System.IO.Path.Combine(SAVE_PATH_BASE, dirName));
		}

		private static string GetTempFilePathName(global::System.Type type)
		{
			return string.Format(arg1: global::CP.Base64Utility.UrlSafeEncode(global::CP.TextUtility.StringToByteArray(type.Name, global::System.Text.Encoding.UTF8)), format: "{0}/{1}", arg0: TEMP_PATH_BASE);
		}

		public static void SaveJson<T>(string json, string fileName)
		{
			object[] args;
			string formatMessage;
			if (string.IsNullOrEmpty(json))
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "SaveJson: JSON string is null or empty";
			}
			else
			{
				if (!string.IsNullOrEmpty(fileName))
				{
					try
					{
						CheckDirectory();
						string path = BuildFilePath(fileName);
						byte[] bytes = Utf8Encoding.GetBytes(json);
						global::System.IO.File.WriteAllBytes(path, crypt.Encrypt(bytes));
						return;
					}
					catch (global::System.Exception exception)
					{
						global::CP.LogUtility.LogException(exception);
						return;
					}
				}
				args = global::System.Array.Empty<object>();
				formatMessage = "SaveJson: fileName is null or empty";
			}
			global::CP.LogUtility.LogError(formatMessage, args);
		}

		public static string LoadJson<T>(string fileName)
		{
			if (string.IsNullOrEmpty(fileName))
			{
				global::CP.LogUtility.LogError("LoadJson: fileName is null or empty");
			}
			else
			{
				try
				{
					CheckDirectory();
					string path = BuildFilePath(fileName);
					if (global::System.IO.File.Exists(path))
					{
						byte[] cipherTextBytes = global::System.IO.File.ReadAllBytes(path);
						byte[] bytes = crypt.DecryptBytes(cipherTextBytes);
						return Utf8Encoding.GetString(bytes);
					}
				}
				catch (global::System.Exception exception)
				{
					global::CP.LogUtility.LogException(exception);
				}
			}
			return null;
		}

		public static void DeleteJson<T>(string fileName)
		{
			if (string.IsNullOrEmpty(fileName))
			{
				global::CP.LogUtility.LogError("DeleteJson: fileName is null or empty");
				return;
			}
			try
			{
				CheckDirectory();
				string path = BuildFilePath(fileName);
				if (global::System.IO.File.Exists(path))
				{
					global::CP.FileUtility.DeleteFile(path);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<int> DeleteJsonAllAsync<T>(string pattern, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			int result;
			if (string.IsNullOrEmpty(pattern))
			{
				global::CP.LogUtility.LogError("DeleteJsonAllAsync: pattern is null or empty");
			}
			else
			{
				try
				{
					CheckDirectory();
					string[] files = global::System.IO.Directory.GetFiles(SAVE_PATH_BASE, pattern);
					if (files.Length != 0)
					{
						string[] array = files;
						int deleteCount = 0;
						int num = 0;
						int num2 = 0;
						long num3 = 0L;
						while (true)
						{
							string[] array2 = array;
							if (num2 >= array2.Length)
							{
								break;
							}
							string path = array2[(nint)num3];
							if (ct.IsCancellationRequested)
							{
								break;
							}
							if (global::System.IO.File.Exists(path))
							{
								global::CP.FileUtility.DeleteFile(path);
								int num4 = deleteCount;
								global::System.Threading.CancellationToken cancellationToken = ct;
								deleteCount = num4 + 1;
								await global::Cysharp.Threading.Tasks.UniTask.Yield(cancellationToken);
							}
							int num5 = num;
							num = num5 + 1;
							num2 = num5 + 1;
							num3 = (uint)(num5 + 1);
						}
						result = deleteCount;
						return result;
					}
				}
				catch (global::System.Exception ex)
				{
					bool flag = ex is global::System.OperationCanceledException;
					if (!flag)
					{
					}
					if (!flag)
					{
						global::CP.LogUtility.LogException(ex);
					}
				}
			}
			result = 0;
			return result;
		}

		public static string[] GetJsonFileNames<T>(string pattern)
		{
			string[] array;
			if (string.IsNullOrEmpty(pattern))
			{
				global::CP.LogUtility.LogError("GetJsonFileNames: pattern is null or empty");
			}
			else
			{
				try
				{
					CheckDirectory();
					string[] files = global::System.IO.Directory.GetFiles(SAVE_PATH_BASE, pattern);
					int num = files.Length;
					if (num != 0)
					{
						array = new string[num];
						if (files.Length >= 1)
						{
							long num2 = 0L;
							while (true)
							{
								string path = files[(nint)num2];
								global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::System.IO.Path).TypeHandle);
								array[(nint)num2] = global::System.IO.Path.GetFileName(path);
								if (num2 + 1L >= files.Length)
								{
									break;
								}
								num2++;
							}
						}
						return array;
					}
				}
				catch (global::System.Exception exception)
				{
					global::CP.LogUtility.LogException(exception);
				}
			}
			array = global::System.Array.Empty<string>();
			return array;
		}

		public static void DeleteOldestJsonFiles<T>(string pattern, int keepCount)
		{
			object[] args;
			string formatMessage;
			if (string.IsNullOrEmpty(pattern))
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "DeleteOldestJsonFiles: pattern is null or empty";
			}
			else
			{
				if ((uint)keepCount >> 31 << 31 == 0)
				{
					try
					{
						CheckDirectory();
						string[] files = global::System.IO.Directory.GetFiles(SAVE_PATH_BASE, pattern);
						int num = files.Length;
						if (num - keepCount <= 0)
						{
							return;
						}
						(string, global::System.DateTime)[] array = new (string, global::System.DateTime)[num];
						if (files.Length >= 1)
						{
							long num2 = 4L;
							long num3 = 0L;
							while (true)
							{
								string text = files[(nint)(num2 + -4L)];
								global::System.DateTime lastWriteTime = global::System.IO.File.GetLastWriteTime(text);
								(string, global::System.DateTime) tuple = default;
								tuple = (text, lastWriteTime);
								if ((uint)(num2 + -4L) >= (uint)array.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								array[(nint)num3] = tuple;
								if (num2 + -3L >= files.Length)
								{
									break;
								}
								num2++;
								num3++;
							}
						}
						global::System.Array.Sort(array, ((string path, global::System.DateTime time) a, (string path, global::System.DateTime time) b) => ((global::System.DateTime)a.time).CompareTo(b.time));
						long num4 = 0L;
						while (true)
						{
							global::CP.FileUtility.DeleteFile(array[(nint)num4].Item1);
							if ((uint)(num - keepCount) == num4 + 1L)
							{
								break;
							}
							num4++;
						}
						return;
					}
					catch (global::System.Exception exception)
					{
						global::CP.LogUtility.LogException(exception);
						return;
					}
				}
				args = global::System.Array.Empty<object>();
				formatMessage = "DeleteOldestJsonFiles: keepCount must be non-negative";
			}
			global::CP.LogUtility.LogError(formatMessage, args);
		}

		private static string BuildFilePath(string fileName)
		{
			return global::System.IO.Path.Combine(SAVE_PATH_BASE, fileName);
		}
	}
}
