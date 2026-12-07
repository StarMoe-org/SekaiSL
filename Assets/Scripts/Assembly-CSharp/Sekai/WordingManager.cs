using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public static class WordingManager
	{
		private const string REPLACE_CODE_COMMMA = "_x_COMMA_x_";

		private static global::System.Collections.Generic.Dictionary<string, string> dictionary = new global::System.Collections.Generic.Dictionary<string, string>();

		private static bool dispKeyFlag = false;

		private static bool initFlag = true;

		public static bool DispKeyFlag => dispKeyFlag;

		public static global::System.Collections.Generic.List<string> ValueList => dictionary.Values.ToList();

		public static void Init()
		{
			if (initFlag)
			{
				ForceInit();
			}
		}

		public static void ForceInit()
		{
			WordingManager.dictionary.Clear();
			global::UnityEngine.TextAsset textAsset = global::UnityEngine.Resources.Load<global::UnityEngine.TextAsset>("Wording/wording");
			if (textAsset == null)
			{
				global::CP.LogUtility.LogError("wordingファイルの読み込みに失敗しました");
			}
			else
			{
				global::System.IO.StringReader stringReader = new global::System.IO.StringReader(textAsset.text);
				if ((uint)stringReader.Peek() >> 31 << 31 == 0)
				{
					int num = 1;
					while (true)
					{
						string text = stringReader.ReadLine();
						string[] array = text.Split(',');
						object[] array2;
						string formatMessage;
						if (array.Length == 2)
						{
							if (array[0] == string.Empty)
							{
								array2 = new object[2];
								object obj = num;
								if (obj != null && !(obj is object))
								{
									throw new global::System.ArrayTypeMismatchException();
								}
								array2[0] = obj;
								if (!(text is object))
								{
									throw new global::System.ArrayTypeMismatchException();
								}
								array2[1] = text;
								formatMessage = "{0}行目のデータ\"{1}\"にキーが入力されていません";
							}
							else
							{
								if (array.Length == 0)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								global::System.Collections.Generic.Dictionary<string, string> dictionary = WordingManager.dictionary;
								if (dictionary == null)
								{
									throw new global::System.NullReferenceException();
								}
								if (!dictionary.ContainsKey(array[0]))
								{
									if (array.Length == 0)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									string text2 = array[1];
									if (text2 == null)
									{
										throw new global::System.NullReferenceException();
									}
									string key = array[0];
									WordingManager.dictionary.Add(key, text2.Replace("_x_COMMA_x_", ",").Replace("\\n", "\n"));
									goto IL_0512;
								}
								array2 = new object[2];
								object obj3 = num;
								if (obj3 != null && !(obj3 is object))
								{
									throw new global::System.ArrayTypeMismatchException();
								}
								array2[0] = obj3;
								if (!(text is object))
								{
									throw new global::System.ArrayTypeMismatchException();
								}
								array2[1] = text;
								formatMessage = "{0}行目のデータ\"{1}\"のキーは既に存在しています";
							}
						}
						else
						{
							array2 = new object[2];
							object obj5 = num;
							if (obj5 != null && !(obj5 is object))
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							array2[0] = obj5;
							if (!(text is object))
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							array2[1] = text;
							formatMessage = "{0}行目のデータ\"{1}\"が想定のcsvと異なります";
						}
						global::CP.LogUtility.LogError(formatMessage, array2);
						IL_0512:
						if ((uint)stringReader.Peek() >> 31 << 31 != 0)
						{
							break;
						}
						num++;
					}
				}
			}
			initFlag = false;
		}

		public static void AddMasterWording()
		{
			if (dictionary == null)
			{
				return;
			}
			foreach (MasterWording wording in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetWordings())
			{
				if (dictionary.ContainsKey(wording.wordingKey))
				{
					dictionary[wording.wordingKey] = wording.value;
				}
				else
				{
					dictionary.Add(wording.wordingKey, wording.value);
				}
			}
		}

		public static void DisplayLog(bool separate)
		{
		}

		public static string[] GetKeyAll()
		{
			try
			{
				return dictionary.Keys.ToArray();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return new string[0];
			}
		}

		public static string Get(string key)
		{
			bool flag = dictionary.TryGetValue(key, out var value);
			return value;
		}

		public static string GetFormat(string key, params object[] args)
		{
			return string.Format(Get(key), args);
		}

		public static void SetDispKey(bool flag)
		{
			if (dispKeyFlag == flag)
			{
				return;
			}
			dispKeyFlag = flag;
			global::Sekai.UI.CustomText[] array = UnityEngine.Object.FindObjectsOfType<global::Sekai.UI.CustomText>();
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				array[(nint)num].UpdateWordingText();
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}
	}
}
