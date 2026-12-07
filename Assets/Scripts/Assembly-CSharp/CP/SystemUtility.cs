using System;
using System.Collections;
using System.Reflection;
using UnityEngine;

namespace CP
{
	public static class SystemUtility
	{
		public static void GCCollect(int iteration = 8)
		{
			if (iteration < 1)
			{
				return;
			}
			int num = iteration;
			while (true)
			{
				global::System.GC.Collect();
				if (num == 1)
				{
					break;
				}
				num += -1;
			}
		}

		public static void SafeCallback(global::System.Action action)
		{
			action?.Invoke();
		}

		public static void SafeCallback<T>(global::System.Action<T> action, T param1)
		{
			//IL_002b: Expected VT, but got Obj
			action?.Invoke(param1);
		}

		public static void SafeCallback<T, T2>(global::System.Action<T, T2> action, T param1, T2 param2)
		{
			action?.Invoke(param1, param2);
		}

		public static void SafeCallback<T, T2, T3>(global::System.Action<T, T2, T3> action, T param1, T2 param2, T3 param3)
		{
			action?.Invoke(param1, param2, param3);
		}

		public static void SafeCallback<T, T2, T3, T4>(global::System.Action<T, T2, T3, T4> action, T param1, T2 param2, T3 param3, T4 param4)
		{
			action?.Invoke(param1, param2, param3, param4);
		}

		public static T2 SafeCallback<T, T2>(global::System.Func<T, T2> action, T param1)
		{
			T2 val = default;
			if (action != null)
			{
				return action(param1);
			}
			return default;
		}

		public static global::System.Type GetTypeByClassName(string className)
		{
			global::System.Reflection.Assembly[] assemblies = global::System.AppDomain.CurrentDomain.GetAssemblies();
			global::System.Type type;
			if (assemblies.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::System.Type[] types = assemblies[(nint)num].GetTypes();
					if (!(types.Length < 1))
					{
						long num3 = 0L;
						int num4 = 0;
						while (true)
						{
							type = types[(nint)num3];
							if (type.Name == className)
							{
								break;
							}
							if (num4 + 1 >= types.Length)
							{
								goto IL_0150;
							}
							num3 = (uint)(num4 + 1);
							num4++;
						}
						break;
					}
					IL_0150:
					if (num2 + 1 < assemblies.Length)
					{
						num = (uint)(num2 + 1);
						num2++;
						continue;
					}
					type = null;
					break;
				}
			}
			else
			{
				type = null;
			}
			return type;
		}

		public static void StopCoroutine(global::UnityEngine.MonoBehaviour executor, global::System.Collections.IEnumerator coroutine)
		{
			if (coroutine != null)
			{
				executor.StopCoroutine(coroutine);
			}
		}

		public static void StopRefCoroutine(global::UnityEngine.MonoBehaviour executor, ref global::System.Collections.IEnumerator coroutine)
		{
			global::System.Collections.IEnumerator enumerator = coroutine;
			if (enumerator != null)
			{
				executor.StopCoroutine(enumerator);
				coroutine = null;
			}
		}

		public static global::System.Collections.IEnumerator WaitForSeconds(float duration)
		{
			float num = 0f;
			while (num < duration)
			{
				float time = num + global::UnityEngine.Time.deltaTime;
				yield return null;
				num = time;
			}
		}

		public static global::System.Collections.IEnumerator DelayCall(global::UnityEngine.MonoBehaviour executer, global::System.Action callback, float delay)
		{
			global::System.Collections.IEnumerator enumerator = DelayCallCore(executer, callback, delay);
			global::UnityEngine.Coroutine coroutine = executer.StartCoroutine(enumerator);
			return enumerator;
		}

		private static global::System.Collections.IEnumerator DelayCallCore(global::UnityEngine.MonoBehaviour executer, global::System.Action callback, float delay)
		{
			yield return executer.StartCoroutine(WaitForSeconds(delay));
			callback?.Invoke();
		}

		public static void DelayInboke(float delay, global::System.Action callback)
		{
			SingletonMonoBehaviour<SingletonManager>.Instance.StartCoroutine(WaitForSecondsCore(delay, callback));
		}

		public static void DelayInboke(int frameCount, global::System.Action callback)
		{
			SingletonMonoBehaviour<SingletonManager>.Instance.StartCoroutine(WaitForSecondsCore(frameCount, callback));
		}

		private static global::System.Collections.IEnumerator WaitForSecondsCore(float delay, global::System.Action callback)
		{
			yield return SingletonMonoBehaviour<SingletonManager>.Instance.StartCoroutine(WaitForSeconds(delay));
			callback?.Invoke();
		}

		private static global::System.Collections.IEnumerator WaitForSecondsCore(int frameCount, global::System.Action callback)
		{
			int i = 0;
			int num = default;
			while (num < frameCount)
			{
				yield return null;
				int num2 = i;
				i = num2 + 1;
				num = num2 + 1;
			}
			callback?.Invoke();
		}

		public unsafe static void InvertedBytes(ref byte[] bytes, int bufferSize)
		{
			//The blocks IL_0077, IL_0093, IL_00a2, IL_00df are reachable both inside and outside the pinned region starting at IL_003b. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
			byte[] array = bytes;
			nint num2;
			if (array == null)
			{
				byte* ptr = null;
				if (bufferSize < 1)
				{
					return;
				}
				int num = 0;
				while (true)
				{
					*(long*)ptr = ~(*(long*)ptr);
					if (num + 8 >= bufferSize)
					{
						break;
					}
					num2 = (nint)(ptr + 8L);
					num += 8;
					ptr = (byte*)num2;
				}
				return;
			}
			int num3 = array.Length;
			fixed (byte* ptr2 = array)
			{
				byte* ptr = ptr2;
				if (bufferSize < 1)
				{
					return;
				}
				int num = 0;
				while (true)
				{
					*(long*)ptr = ~(*(long*)ptr);
					if (num + 8 >= bufferSize)
					{
						break;
					}
					num2 = (nint)(ptr + 8L);
					num += 8;
					ptr = (byte*)num2;
				}
			}
		}

		public unsafe static void InvertedBytesAB(ref byte[] bytes, int bufferSize, int offset = 0)
		{
			//The blocks IL_0095, IL_009b are reachable both inside and outside the pinned region starting at IL_00ed. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
			byte[] array = bytes;
			if (array == null || array.Length != 0)
			{
			}
			if (bufferSize < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			byte[] array2 = array;
			ulong num3;
			byte[] array3;
			fixed (byte* ptr = array2)
			{
				num3 = *(ulong*)(ptr + (offset + num));
				array3 = array;
			}
			while (true)
			{
				fixed (byte* ptr2 = array3)
				{
					*(ulong*)(ptr2 + (offset + num)) = num3 ^ 0xFFFFFFFFFFL;
					if (num2 + 8 >= bufferSize)
					{
						break;
					}
					num += 8L;
					num2 += 8;
					array2 = array;
					fixed (byte* ptr = array2)
					{
						num3 = *(ulong*)(ptr + (offset + num));
						array3 = array;
					}
				}
			}
		}

		public static void ApplicationQuit()
		{
			global::UnityEngine.Application.Quit();
		}

		public static string ToDebugString<T>(this T target, global::System.Reflection.BindingFlags bindingFlags = global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public)
		{
			return "このメソッドはDevelop/Debugのみで使用可能です";
		}
	}
}
