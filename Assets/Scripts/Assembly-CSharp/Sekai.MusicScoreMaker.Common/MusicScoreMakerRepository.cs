using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using Beebyte.Obfuscator;
using CP;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Sekai.MusicScoreMaker.Ingame.Models;
using Sekai.MusicScoreMaker.Ingame.Utilities;

using UnityEngine;

namespace Sekai.MusicScoreMaker.Common
{
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class MusicScoreMakerRepository
	{
		public const string AutoSaveFilePrefix = "autosave_";

		private static readonly string AutoSavePattern = "autosave_*";

		private static readonly string SavePathBase = global::System.IO.Path.Combine(global::UnityEngine.Application.persistentDataPath, "inappcache");

		private const string TimestampFormat = "yyyyMMdd_HHmmss_fff";

		public global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData MusicScoreMakerData { get; set; }

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public string BaseMusicScoreId { get; set; }

		public int BaseMusicDifficultyId { get; set; }

		public MusicScoreMakerRepository()
		{
			MusicScoreMakerData = null;
			BaseMusicScoreId = null;
			BaseMusicDifficultyId = -1;
		}

		public static MusicScoreMakerRepository LoadFromStorage(string fileName)
		{
			MusicScoreMakerRepository musicScoreMakerRepository;
			if (string.IsNullOrEmpty(fileName))
			{
				global::CP.LogUtility.LogError("LoadFromStorage: fileName is null or empty");
				musicScoreMakerRepository = new MusicScoreMakerRepository();
			}
			else
			{
				string text = global::Sekai.PersistentDataUtility.LoadJson<MusicScoreMakerRepository>(fileName);
				if (string.IsNullOrEmpty(text))
				{
					musicScoreMakerRepository = new MusicScoreMakerRepository();
				}
				else
				{
					musicScoreMakerRepository = global::Sekai.MusicScoreMaker.Ingame.Utilities.DeepCopyHelper.FromJson<MusicScoreMakerRepository>(text);
					if (musicScoreMakerRepository == null)
					{
						musicScoreMakerRepository = new MusicScoreMakerRepository();
					}
				}
			}
			return musicScoreMakerRepository;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public static void SaveToStorage(MusicScoreMakerRepository data, string fileName)
		{
			object[] args;
			string formatMessage;
			if (data != null)
			{
				if (!string.IsNullOrEmpty(fileName))
				{
					global::Sekai.PersistentDataUtility.SaveJson<MusicScoreMakerRepository>(global::Sekai.MusicScoreMaker.Ingame.Utilities.DeepCopyHelper.ToJsonString(data), fileName);
					if (fileName.StartsWith("autosave_"))
					{
						
					}
					return;
				}
				args = global::System.Array.Empty<object>();
				formatMessage = "SaveToStorage: fileName is null or empty";
			}
			else
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "SaveToStorage: data is null";
			}
			global::CP.LogUtility.LogError(formatMessage, args);
		}

		public static void Delete(string fileName)
		{
			if (string.IsNullOrEmpty(fileName))
			{
				global::CP.LogUtility.LogError("Delete: fileName is null or empty");
			}
			else
			{
				global::Sekai.PersistentDataUtility.DeleteJson<MusicScoreMakerRepository>(fileName);
			}
		}

		public static async global::Cysharp.Threading.Tasks.UniTask<int> DeleteAllAsync(global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			return await global::Sekai.PersistentDataUtility.DeleteJsonAllAsync<MusicScoreMakerRepository>(AutoSavePattern, cancellationToken);
		}

		public static string GenerateAutoSaveFileName()
		{
			return "autosave_" + global::System.DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
		}

		public static (string fileName, global::System.DateTime lastWriteTime)[] GetFileInfos(string pattern = "*")
		{
			(string, global::System.DateTime)[] array;
			if (string.IsNullOrEmpty(pattern))
			{
				global::CP.LogUtility.LogError("GetFileInfos: pattern is null or empty");
			}
			else
			{
				try
				{
					string[] jsonFileNames = global::Sekai.PersistentDataUtility.GetJsonFileNames<MusicScoreMakerRepository>(pattern);
					int num = jsonFileNames.Length;
					if (num != 0)
					{
						array = new (string, global::System.DateTime)[num];
						if (jsonFileNames.Length >= 1)
						{
							long num2 = 4L;
							long num3 = 0L;
							while (true)
							{
								int num4 = jsonFileNames.Length;
								string path = jsonFileNames[(nint)(num2 + -4L)];
								string savePathBase = SavePathBase;
								global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::System.IO.Path).TypeHandle);
								global::System.DateTime lastWriteTime = global::System.IO.File.GetLastWriteTime(global::System.IO.Path.Combine(savePathBase, path));
								string item = jsonFileNames[(nint)(num2 + -4L)];
								(string, global::System.DateTime) tuple = default;
								tuple = (item, lastWriteTime);
								if ((uint)(num2 + -4L) >= (uint)array.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								array[(nint)num3] = tuple;
								if (num2 + -3L >= jsonFileNames.Length)
								{
									break;
								}
								num2++;
								num3++;
							}
						}
						global::System.Array.Sort(array, ((string fileName, global::System.DateTime lastWriteTime) a, (string fileName, global::System.DateTime lastWriteTime) b) => ((global::System.DateTime)b.lastWriteTime).CompareTo(a.lastWriteTime));
						return array;
					}
				}
				catch (global::System.Exception ex)
				{
					global::CP.LogUtility.LogError("譜面データ一覧の取得に失敗しました: " + ex.Message);
				}
			}
			array = global::System.Array.Empty<(string, global::System.DateTime)>();
			return array;
		}
	}
}
