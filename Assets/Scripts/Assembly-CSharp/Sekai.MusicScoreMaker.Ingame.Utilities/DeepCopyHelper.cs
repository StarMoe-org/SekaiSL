using System;
using CP;
using Newtonsoft.Json;

namespace Sekai.MusicScoreMaker.Ingame.Utilities
{
	public static class DeepCopyHelper
	{
		private static readonly global::Newtonsoft.Json.JsonSerializerSettings Settings = new global::Newtonsoft.Json.JsonSerializerSettings
		{
			PreserveReferencesHandling = global::Newtonsoft.Json.PreserveReferencesHandling.Objects,
			TypeNameHandling = global::Newtonsoft.Json.TypeNameHandling.Auto,
			ReferenceLoopHandling = global::Newtonsoft.Json.ReferenceLoopHandling.Serialize
		};

		public static T DeepCopy<T>(T obj)
		{
			return global::Newtonsoft.Json.JsonConvert.DeserializeObject<T>(global::Newtonsoft.Json.JsonConvert.SerializeObject(obj, Settings), Settings);
		}

		public static T FromJson<T>(string json)
		{
			return global::Newtonsoft.Json.JsonConvert.DeserializeObject<T>(json, Settings);
		}

		public static string ToJsonString<T>(T obj)
		{
			return global::Newtonsoft.Json.JsonConvert.SerializeObject(obj, Settings);
		}

		public static bool IsEqual<T>(T a, T b)
		{
			string text = global::Newtonsoft.Json.JsonConvert.SerializeObject(a, Settings);
			string text2 = global::Newtonsoft.Json.JsonConvert.SerializeObject(b, Settings);
			if (text != text2)
			{
				string[] array = text.Split('\n');
				string[] array2 = text2.Split('\n');
				int num = array.Length;
				if (num >= 1)
				{
					string text3 = "";
					int num2 = 0;
					uint num3 = (uint)num;
					long num4 = 0L;
					while (true)
					{
						if ((uint)num4 >= num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)num4 >= (uint)array2.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (array[(nint)num4] != array2[(nint)num4])
						{
							object arg = num2;
							if ((uint)num4 >= (uint)array.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if ((uint)num4 >= (uint)array2.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							text3 += $"[{arg}] {array[(nint)num4]} != {array2[(nint)num4]}\n";
						}
						int num5 = array.Length;
						if (num4 + 1L >= num5)
						{
							break;
						}
						num4++;
						num3 = (uint)num5;
						num2++;
					}
					global::CP.LogUtility.LogError(text3);
				}
				else
				{
					global::CP.LogUtility.LogError("");
				}
			}
			return text == text2;
		}
	}
}
