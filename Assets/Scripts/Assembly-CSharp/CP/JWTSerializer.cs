using System.Collections.Generic;
using JWT;
using JsonFx.Json;

namespace CP
{
	public static class JWTSerializer
	{
		public class MyJsonSerializer : global::JWT.IJsonSerializer
		{
			public string Serialize(object obj)
			{
				return global::JsonFx.Json.JsonWriter.Serialize(obj);
			}

			public T Deserialize<T>(string json)
			{
				return JsonSerializer.FromJson<T>(json);
			}
		}

		public static void Initialize()
		{
			global::JWT.JsonWebToken.JsonSerializer = new MyJsonSerializer();
		}

		public static string Encode(global::System.Collections.Generic.Dictionary<string, object> payload, string key, global::JWT.JwtHashAlgorithm algorithm)
		{
			return global::JWT.JsonWebToken.Encode(payload, key, global::JWT.JwtHashAlgorithm.HS256);
		}

		public static string Decode(string token, string key)
		{
			return global::JWT.JsonWebToken.Decode(token, key);
		}
	}
}
