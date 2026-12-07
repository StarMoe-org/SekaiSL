using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

namespace Sekai
{
	public static class PlayerPrefsUtility
	{
		public static void SaveList<T>(string key, global::System.Collections.Generic.List<T> value)
		{
			global::UnityEngine.PlayerPrefs.SetString(key, Serialize(value));
		}

		public static void SaveDict<Key, Value>(string key, global::System.Collections.Generic.Dictionary<Key, Value> value)
		{
			global::UnityEngine.PlayerPrefs.SetString(key, Serialize(value));
		}

		public static global::System.Collections.Generic.List<T> LoadList<T>(string key)
		{
			if (global::UnityEngine.PlayerPrefs.HasKey(key))
			{
				return Deserialize<global::System.Collections.Generic.List<T>>(global::UnityEngine.PlayerPrefs.GetString(key));
			}
			return new global::System.Collections.Generic.List<T>();
		}

		public static global::System.Collections.Generic.Dictionary<Key, Value> LoadDict<Key, Value>(string key)
		{
			if (global::UnityEngine.PlayerPrefs.HasKey(key))
			{
				return Deserialize<global::System.Collections.Generic.Dictionary<Key, Value>>(global::UnityEngine.PlayerPrefs.GetString(key));
			}
			return new global::System.Collections.Generic.Dictionary<Key, Value>();
		}

		private static string Serialize<T>(T obj)
		{
			global::System.Runtime.Serialization.Formatters.Binary.BinaryFormatter binaryFormatter = new global::System.Runtime.Serialization.Formatters.Binary.BinaryFormatter();
			global::System.IO.MemoryStream memoryStream = new global::System.IO.MemoryStream();
			binaryFormatter.Serialize(memoryStream, obj);
			return global::System.Convert.ToBase64String(memoryStream.GetBuffer());
		}

		private static T Deserialize<T>(string str)
		{
			return (T)new global::System.Runtime.Serialization.Formatters.Binary.BinaryFormatter().Deserialize(new global::System.IO.MemoryStream(global::System.Convert.FromBase64String(str)));
		}
	}
}
