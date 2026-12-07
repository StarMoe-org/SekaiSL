using System;
using System.Text.RegularExpressions;
using JsonFx.Json;
using MessagePack;
using UnityEngine;

namespace CP
{
	public static class JsonSerializer
	{
		public static string ToJson(object data)
		{
			return global::JsonFx.Json.JsonWriter.Serialize(data);
		}

		public static string ToJsonWithUnicodeDecode(object data)
		{
			return global::System.Text.RegularExpressions.Regex.Replace(global::JsonFx.Json.JsonWriter.Serialize(data), "\\\\u([0-9A-Fa-f]{4})", (global::System.Text.RegularExpressions.Match match) => ((char)(global::System.Convert.ToInt32(match.Groups[1].Value, 16) & 0xFFFF)).ToString());
		}

		public static T FromJson<T>(string json)
		{
			if (string.IsNullOrEmpty(json))
			{
				return default;
			}
			return global::JsonFx.Json.JsonReader.Deserialize<T>(json);
		}

		public static string ToJsonUseMessagePack<T>(T data)
		{
			return global::MessagePack.MessagePackSerializer.ToJson(data);
		}

		public static string ToJsonUseMessagePack(byte[] data)
		{
			return global::MessagePack.MessagePackSerializer.ToJson(data);
		}

		public static string ToJsonUseJsonUtility(object data)
		{
			return global::UnityEngine.JsonUtility.ToJson(data);
		}

		public static T FromJsonUseJsonUtility<T>(string json)
		{
			T val = default;
			if (string.IsNullOrEmpty(json))
			{
				return default;
			}
			return global::UnityEngine.JsonUtility.FromJson<T>(json);
		}
	}
}
