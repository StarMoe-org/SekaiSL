using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace JWT
{
	public static class JsonWebToken
	{
		private static readonly global::System.Collections.Generic.IDictionary<global::JWT.JwtHashAlgorithm, global::System.Func<byte[], byte[], byte[]>> HashAlgorithms;

		public static IJsonSerializer JsonSerializer;

		private static readonly global::System.DateTime UnixEpoch;

		static JsonWebToken()
		{
			JsonSerializer = new DefaultJsonSerializer();
			global::System.DateTime dateTime = default;
			UnixEpoch = new global::System.DateTime(1970, 1, 1, 0, 0, 0, 0, global::System.DateTimeKind.Utc);
			HashAlgorithms = new global::System.Collections.Generic.Dictionary<global::JWT.JwtHashAlgorithm, global::System.Func<byte[], byte[], byte[]>>
			{
				{
					JwtHashAlgorithm.HS256,
					(byte[] key, byte[] value) =>
					{
						global::System.Security.Cryptography.HMACSHA256 hMACSHA = default;
						hMACSHA = new global::System.Security.Cryptography.HMACSHA256(key);
						byte[] result;
						global::System.Exception ex2;
						try
						{
							result = hMACSHA.ComputeHash(value);
						}
						catch (global::System.Exception ex)
						{
							ex2 = ex;
							if (hMACSHA != null)
							{
								result = null;
								goto IL_0064;
							}
							result = null;
							goto IL_0073;
						}
						ex2 = null;
						goto IL_0064;
						IL_0073:
						if (ex2 == null)
						{
							return result;
						}
						throw ex2;
						IL_0064:
						((global::System.IDisposable)hMACSHA).Dispose();
						goto IL_0073;
					}
				},
				{
					JwtHashAlgorithm.HS384,
					(byte[] key, byte[] value) =>
					{
						global::System.Security.Cryptography.HMACSHA384 hMACSHALocal2 = default;
						hMACSHALocal2 = new global::System.Security.Cryptography.HMACSHA384(key);
						byte[] result;
						global::System.Exception ex2;
						try
						{
							result = hMACSHALocal2.ComputeHash(value);
						}
						catch (global::System.Exception ex)
						{
							ex2 = ex;
							if (hMACSHALocal2 != null)
							{
								result = null;
								goto IL_0064;
							}
							result = null;
							goto IL_0073;
						}
						ex2 = null;
						goto IL_0064;
						IL_0073:
						if (ex2 == null)
						{
							return result;
						}
						throw ex2;
						IL_0064:
						((global::System.IDisposable)hMACSHALocal2).Dispose();
						goto IL_0073;
					}
				},
				{
					JwtHashAlgorithm.HS512,
					(byte[] key, byte[] value) =>
					{
						global::System.Security.Cryptography.HMACSHA512 hMACSHALocal3 = default;
						hMACSHALocal3 = new global::System.Security.Cryptography.HMACSHA512(key);
						byte[] result;
						global::System.Exception ex2;
						try
						{
							result = hMACSHALocal3.ComputeHash(value);
						}
						catch (global::System.Exception ex)
						{
							ex2 = ex;
							if (hMACSHALocal3 != null)
							{
								result = null;
								goto IL_0064;
							}
							result = null;
							goto IL_0073;
						}
						ex2 = null;
						goto IL_0064;
						IL_0073:
						if (ex2 == null)
						{
							return result;
						}
						throw ex2;
						IL_0064:
						((global::System.IDisposable)hMACSHALocal3).Dispose();
						goto IL_0073;
					}
				}
			};
		}

		public static string Encode(global::System.Collections.Generic.IDictionary<string, object> extraHeaders, object payload, byte[] key, JwtHashAlgorithm algorithm)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			global::System.Collections.Generic.Dictionary<string, object> dictionary = new global::System.Collections.Generic.Dictionary<string, object>(extraHeaders);
			dictionary.Add("typ", "JWT");
			dictionary.Add("alg", algorithm.ToString());
			byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(JsonSerializer.Serialize(dictionary));
			byte[] bytes2 = global::System.Text.Encoding.UTF8.GetBytes(JsonSerializer.Serialize(payload));
			list.Add(Base64UrlEncode(bytes));
			list.Add(Base64UrlEncode(bytes2));
			string s = string.Join(".", list.ToArray());
			byte[] bytes3 = global::System.Text.Encoding.UTF8.GetBytes(s);
			list.Add(Base64UrlEncode(HashAlgorithms[algorithm](key, bytes3)));
			return string.Join(".", list.ToArray());
		}

		public static string Encode(object payload, byte[] key, JwtHashAlgorithm algorithm)
		{
			return Encode(new global::System.Collections.Generic.Dictionary<string, object>(), payload, key, algorithm);
		}

		public static string Encode(global::System.Collections.Generic.IDictionary<string, object> extraHeaders, object payload, string key, JwtHashAlgorithm algorithm)
		{
			return Encode(extraHeaders, payload, global::System.Text.Encoding.UTF8.GetBytes(key), algorithm);
		}

		public static string Encode(object payload, string key, JwtHashAlgorithm algorithm)
		{
			return Encode(new global::System.Collections.Generic.Dictionary<string, object>(), payload, global::System.Text.Encoding.UTF8.GetBytes(key), algorithm);
		}

		public static string Decode(string token, byte[] key, bool verify = true)
		{
			string[] array = token.Split('.');
			if (array.Length == 3)
			{
				int num = array.Length;
				switch (num)
				{
				case 0:
					throw new global::System.IndexOutOfRangeException();
				case 1:
					throw new global::System.IndexOutOfRangeException();
				default:
				{
					if (2u >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					string text = array[0];
					string text2 = array[1];
					byte[] inArray = Base64UrlDecode(array[2]);
					string text3 = global::System.Text.Encoding.UTF8.GetString(Base64UrlDecode(text));
					string text4 = global::System.Text.Encoding.UTF8.GetString(Base64UrlDecode(text2));
					global::System.Collections.Generic.Dictionary<string, object> dictionary = JsonSerializer.Deserialize<global::System.Collections.Generic.Dictionary<string, object>>(text3);
					global::UnityEngine.Debug.Log("header:" + text3);
					global::UnityEngine.Debug.Log("payloadJson:" + text4);
					if (verify)
					{
						byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(text + "." + text2);
						object obj = dictionary["alg"];
						if (obj != null && !(obj is string))
						{
							throw new global::System.InvalidCastException();
						}
						Verify(global::System.Convert.ToBase64String(inArray), global::System.Convert.ToBase64String(HashAlgorithms[GetHashAlgorithm(obj as string)](key, bytes)), text4);
					}
					return text4;
				}
				}
			}
			throw new global::System.ArgumentException("Token must consist from 3 delimited by dot parts");
		}

		private static void Verify(string decodedCrypto, string decodedSignature, string payloadJson)
		{
			if (!(decodedCrypto != decodedSignature))
			{
				global::System.Collections.Generic.Dictionary<string, object> dictionary = JsonSerializer.Deserialize<global::System.Collections.Generic.Dictionary<string, object>>(payloadJson);
				if (!dictionary.ContainsKey("exp") || dictionary["exp"] == null)
				{
					return;
				}
				int num;
				string message;
				try
				{
					num = global::System.Convert.ToInt32(dictionary["exp"]);
				}
				catch (global::System.Exception)
				{
					message = "Claim 'exp' must be an integer.";
					throw new SignatureVerificationException(message);
				}
				double totalSeconds = (global::System.DateTime.UtcNow - UnixEpoch).TotalSeconds;
				double num4;
				if (!(totalSeconds >= 0.0))
				{
					if (((totalSeconds != global::System.Math.Truncate(totalSeconds)) ? (totalSeconds - global::System.Math.Truncate(totalSeconds)) : ((totalSeconds == 0.0) ? totalSeconds : ((!(totalSeconds < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num2 = -1.0;
						double num3 = global::System.Math.Truncate(totalSeconds);
						num4 = (((((num3 != num3) ? 0L : ((!(num3 < 9.223372036854776E+18)) ? long.MaxValue : ((num3 > -9.223372036854776E+18) ? ((long)num3) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(totalSeconds) + num2) : global::System.Math.Truncate(totalSeconds));
					}
					else
					{
						num4 = global::System.Math.Ceiling(totalSeconds + -0.5);
					}
				}
				else if (((totalSeconds != global::System.Math.Truncate(totalSeconds)) ? (totalSeconds - global::System.Math.Truncate(totalSeconds)) : ((totalSeconds == 0.0) ? totalSeconds : ((!(totalSeconds < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num2 = 1.0;
					double num5 = global::System.Math.Truncate(totalSeconds);
					num4 = (((((num5 != num5) ? 0L : ((!(num5 < 9.223372036854776E+18)) ? long.MaxValue : ((num5 > -9.223372036854776E+18) ? ((long)num5) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(totalSeconds) + num2) : global::System.Math.Truncate(totalSeconds));
				}
				else
				{
					num4 = global::System.Math.Floor(totalSeconds + 0.5);
				}
				if (!(num4 >= (double)num))
				{
					return;
				}
				message = "Token has expired.";
				throw new SignatureVerificationException(message);
			}
			throw new SignatureVerificationException($"Invalid signature. Expected {decodedCrypto} got {decodedSignature}");
		}

		public static string Decode(string token, string key, bool verify = true)
		{
			return Decode(token, global::System.Text.Encoding.UTF8.GetBytes(key), verify);
		}

		public static object DecodeToObject(string token, byte[] key, bool verify = true)
		{
			string json = Decode(token, key, verify);
			return JsonSerializer.Deserialize<global::System.Collections.Generic.Dictionary<string, object>>(json);
		}

		public static object DecodeToObject(string token, string key, bool verify = true)
		{
			return DecodeToObject(token, global::System.Text.Encoding.UTF8.GetBytes(key), verify);
		}

		public static T DecodeToObject<T>(string token, byte[] key, bool verify = true)
		{
			string json = Decode(token, key, verify);
			return JsonSerializer.Deserialize<T>(json);
		}

		public static T DecodeToObject<T>(string token, string key, bool verify = true)
		{
			byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(key);
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(JsonWebToken).TypeHandle);
			return DecodeToObject<T>(token, bytes, verify);
		}

		private static JwtHashAlgorithm GetHashAlgorithm(string algorithm)
		{
			return algorithm switch
			{
				"HS256" => JwtHashAlgorithm.HS256, 
				"HS384" => JwtHashAlgorithm.HS384, 
				"HS512" => JwtHashAlgorithm.HS512, 
				_ => throw new SignatureVerificationException("Algorithm not supported."), 
			};
		}

		public static string Base64UrlEncode(byte[] input)
		{
			return global::System.Convert.ToBase64String(input).Split('=')[0].Replace('+', '-').Replace('/', '_');
		}

		public static byte[] Base64UrlDecode(string input)
		{
			string text = input.Replace('-', '+').Replace('_', '/');
			int length = text.Length;
			if (length != (int)((uint)((length >= 0) ? length : (length + 3)) >> 2 << 2))
			{
				string text2;
				if (length - (int)((uint)((length >= 0) ? length : (length + 3)) >> 2 << 2) != 2)
				{
					if (length - (int)((uint)((length >= 0) ? length : (length + 3)) >> 2 << 2) != 3)
					{
						throw new global::System.Exception("Illegal base64url string!");
					}
					text2 = "=";
				}
				else
				{
					text2 = "==";
				}
				text += text2;
			}
			return global::System.Convert.FromBase64String(text);
		}
	}
}
