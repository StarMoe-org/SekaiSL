using System;
using UnityEngine;

namespace SGE.SSS
{
	public static class Anatomia
	{
		public enum BooleanType
		{
			e,
			r,
			d,
			ds,
			p
		}

		public enum StringType
		{
			s
		}

		public static readonly string CName = "jp.co.cyberagent.sge.sss.Anatomia";

		public static bool GetBoolean(string className, BooleanType type)
		{
			int num = default;
			try
			{
				global::UnityEngine.AndroidJavaClass androidJavaClass = new global::UnityEngine.AndroidJavaClass(className);
				bool flag2;
				global::System.Exception ex4;
				try
				{
					num = 0;
					global::UnityEngine.AndroidJavaObject unityActivity = Util.GetUnityActivity();
					bool flag;
					global::System.Exception ex2;
					try
					{
						flag = androidJavaClass.CallStatic<bool>(type.ToString() + "Type", new object[1] { unityActivity });
					}
					catch (global::System.Exception ex)
					{
						ex2 = ex;
						if (unityActivity != null)
						{
							flag2 = true;
							num = 0;
							((global::System.IDisposable)unityActivity).Dispose();
							goto IL_0184;
						}
						flag2 = true;
						num = 0;
						goto IL_0184;
					}
					if (unityActivity != null)
					{
						ex2 = null;
						flag2 = false;
						num = (flag ? 1 : 0);
						((global::System.IDisposable)unityActivity).Dispose();
					}
					else
					{
						ex2 = null;
						flag2 = false;
						num = (flag ? 1 : 0);
					}
					IL_0184:
					if (ex2 != null)
					{
						throw ex2;
					}
				}
				catch (global::System.Exception ex3)
				{
					ex4 = ex3;
					goto IL_01d7;
				}
				ex4 = ((!flag2) ? null : null);
				IL_01d7:
				((global::System.IDisposable)androidJavaClass)?.Dispose();
				if (ex4 != null)
				{
					throw ex4;
				}
			}
			catch (global::System.Exception ex5)
			{
				if (ex5 is global::UnityEngine.AndroidJavaException)
				{
					global::UnityEngine.Debug.LogException(ex5);
					return false;
				}
				throw ex5;
			}
			return num != 0;
		}

		public static string GetString(string className, StringType type)
		{
			string result;
			try
			{
				using (global::UnityEngine.AndroidJavaClass androidJavaClass = new global::UnityEngine.AndroidJavaClass(className))
				{
					result = null;
					global::UnityEngine.AndroidJavaObject unityActivity = Util.GetUnityActivity();
					global::System.Exception ex2;
					bool flag;
					try
					{
						result = androidJavaClass.CallStatic<string>(type.ToString() + "Type", new object[1] { unityActivity });
					}
					catch (global::System.Exception ex)
					{
						ex2 = ex;
						if (unityActivity != null)
						{
							flag = true;
							result = null;
							((global::System.IDisposable)unityActivity).Dispose();
							goto IL_0164;
						}
						flag = true;
						result = null;
						goto IL_0164;
					}
					if (unityActivity != null)
					{
						ex2 = null;
						flag = false;
						((global::System.IDisposable)unityActivity).Dispose();
					}
					else
					{
						ex2 = null;
						flag = false;
					}
					IL_0164:
					if (ex2 != null)
					{
						throw ex2;
					}
					if (!flag)
					{
					}
				}
			}
			catch (global::System.Exception ex3)
			{
				if (!(ex3 is global::UnityEngine.AndroidJavaException))
				{
					throw ex3;
				}
				global::UnityEngine.Debug.LogException(ex3);
				result = "";
			}
			return result;
		}
	}
}
