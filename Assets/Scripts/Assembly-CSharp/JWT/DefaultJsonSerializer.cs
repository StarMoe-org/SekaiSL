using UnityEngine;

namespace JWT
{
	public class DefaultJsonSerializer : IJsonSerializer
	{
		public string Serialize(object obj)
		{
			return global::UnityEngine.JsonUtility.ToJson(obj);
		}

		public T Deserialize<T>(string json)
		{
			return global::UnityEngine.JsonUtility.FromJson<T>(json);
		}
	}
}
