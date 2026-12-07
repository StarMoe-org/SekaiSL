using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace SGE.SSS
{
	internal static class Util
	{
		[MethodImpl((MethodImplOptions)256)]
		public static global::UnityEngine.AndroidJavaObject GetUnityActivity()
		{
			global::UnityEngine.AndroidJavaClass androidJavaClass = new global::UnityEngine.AndroidJavaClass("com.unity3d.player.UnityPlayer");
			global::UnityEngine.AndroidJavaObject result;
			global::System.Exception ex2;
			try
			{
				result = androidJavaClass.GetStatic<global::UnityEngine.AndroidJavaObject>("currentActivity");
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (androidJavaClass != null)
				{
					result = null;
					goto IL_0066;
				}
				result = null;
				goto IL_0075;
			}
			ex2 = null;
			goto IL_0066;
			IL_0075:
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
			IL_0066:
			((global::System.IDisposable)androidJavaClass).Dispose();
			goto IL_0075;
		}
	}
}
