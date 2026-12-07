using System;
using UnityEngine;

namespace Sekai.PluginBridge
{
	public class AndroidMailerLaunchPlugin
	{
		public bool LaunchMailer(string toAddress, string subject, string body, string attachmentFilePath)
		{
			global::UnityEngine.AndroidJavaObject androidJavaObject = new global::UnityEngine.AndroidJavaObject("com.colorfulpalette.mailerlauncher.MailerLauncher");
			bool result;
			global::System.Exception ex2;
			try
			{
				result = androidJavaObject.Call<bool>("Launch", new object[4] { toAddress, subject, body, attachmentFilePath });
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (androidJavaObject != null)
				{
					result = false;
					goto IL_0205;
				}
				result = false;
				goto IL_0214;
			}
			ex2 = null;
			goto IL_0205;
			IL_0214:
			if (ex2 == null)
			{
				return result;
			}
			throw ex2;
			IL_0205:
			((global::System.IDisposable)androidJavaObject).Dispose();
			goto IL_0214;
		}
	}
}
