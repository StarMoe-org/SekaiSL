using System;
using System.IO;
using UnityEngine;

namespace Sekai.SLPlayer
{
	/// <summary>
	/// Chart files on Android, where an app cannot open a folder for the user (Plugins/Android/SLAndroidFiles.java, same as
	/// SekaiCP's CPAndroidFiles): imports come in through the system file picker; from Android 10 exports go to the shared
	/// Download/SekaiSL folder, on Android 9 and older they stay in the app's folder. In the browser the same calls use the
	/// page: the browser's file chooser brings files in, exports leave as downloads. Elsewhere <see cref="Active"/> is false
	/// and the Windows file dialog or the import / export folders are used as before.
	/// </summary>
	internal static class SLAndroidFiles
	{
		public const string ExportFolder = "Download/SekaiSL";

		/// <summary>SekaiMV's application id (看 MV).</summary>
		public const string MvPackage = "com.metamiku.resekai.musicvideo";

#if UNITY_ANDROID && !UNITY_EDITOR
		private static AndroidJavaClass java;
		private static int sdk;

		public static bool Active => true;

		/// <summary>Exports go to the shared folder (Android 10+).</summary>
		public static bool Shared
		{
			get
			{
				if (sdk == 0)
				{
					using (var version = new AndroidJavaClass("android.os.Build$VERSION")) sdk = version.GetStatic<int>("SDK_INT");
				}
				return sdk >= 29;
			}
		}

		private static AndroidJavaClass Java => java ?? (java = new AndroidJavaClass("com.resekai.sololive.SLAndroidFiles"));

		private static AndroidJavaObject Activity()
		{
			using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer")) return player.GetStatic<AndroidJavaObject>("currentActivity");
		}

		/// <summary>Moves a file written in the app's folder into a shared folder; returns where it is now.</summary>
		public static string Publish(string path, string folder, string mime)
		{
			string shown;
			using (AndroidJavaObject activity = Activity()) shown = Java.CallStatic<string>("publish", activity, path, folder, mime);
			if (shown == null) return path;
			File.Delete(path);
			return shown;
		}

		/// <summary>Like <see cref="Publish"/>, then opens the system share sheet with the published file.</summary>
		public static string Share(string path, string folder, string mime, string title = "分享成绩")
		{
			string shown;
			using (AndroidJavaObject activity = Activity()) shown = Java.CallStatic<string>("share", activity, path, folder, mime, title);
			if (shown == null) return path;
			File.Delete(path);
			return shown;
		}

		/// <summary>Opens the system file picker; the chosen file is copied into folder (see <see cref="TakePicked"/>).</summary>
		public static void Pick(string folder)
		{
			Directory.CreateDirectory(folder);
			using (AndroidJavaObject activity = Activity()) Java.CallStatic("pick", activity, folder);
		}

		public static bool CanOpenMv => true;

		/// <summary>
		/// Opens SekaiMV on a song (its launch arguments <c>-music id [-vocal musicVocalId]</c>, agreed with SekaiMV): an
		/// explicit intent with FLAG_ACTIVITY_NEW_TASK only; when SekaiMV already runs it comes to the front and reads the new
		/// intent itself (CLEAR_TASK would kill its Unity process). No package query needed: startActivity does not depend on
		/// package visibility. Returns null when it started, else what to tell the player.
		/// </summary>
		public static string OpenMv(int musicId, int vocalId)
		{
			const int FlagActivityNewTask = 0x10000000;
			string args = "-music " + musicId + (vocalId != 0 ? " -vocal " + vocalId : string.Empty);
			try
			{
				using (AndroidJavaObject activity = Activity())
				using (var intent = new AndroidJavaObject("android.content.Intent"))
				{
					intent.Call<AndroidJavaObject>("setClassName", MvPackage, "com.unity3d.player.UnityPlayerActivity").Dispose();
					intent.Call<AndroidJavaObject>("putExtra", "unity", args).Dispose();
					intent.Call<AndroidJavaObject>("addFlags", FlagActivityNewTask).Dispose();
					activity.Call("startActivity", intent);
				}
				return null;
			}
			catch (AndroidJavaException ex) when (ex.Message.Contains("ActivityNotFoundException"))
			{
				return "未找到 SekaiMV：观看 MV 需先安装 SekaiMV";
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				return "无法打开 SekaiMV：" + SLCharts.Reason(ex);
			}
		}

		/// <summary>The picker's answer once: null while it is open, "" when cancelled, the copied file, or "!" + an error.</summary>
		public static string TakePicked() => Java.CallStatic<string>("takePicked");

		/// <summary>
		/// The display rate a live at <paramref name="hz"/> frames a second gets (0 = no such mode at this size); with
		/// <paramref name="apply"/> the window asks for it, and 0 gives the choice back to the system.
		/// </summary>
		public static float RefreshRate(float hz, bool apply)
		{
			try
			{
				using (AndroidJavaObject activity = Activity()) return Java.CallStatic<float>("refreshRate", activity, hz, apply);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				return 0f;
			}
		}
#elif UNITY_WEBGL && !UNITY_EDITOR
		private static string pickFolder;

		public static bool Active => true;

		public static bool Shared => true;

		/// <summary>Hands the file to the browser as a download; the page keeps no copy.</summary>
		public static string Publish(string path, string folder, string mime)
		{
			string name = Path.GetFileName(path);
			ReSekai.ReSekaiWeb.Download(name, File.ReadAllBytes(path), mime);
			File.Delete(path);
			return name + "（浏览器下载）";
		}

		public static string Share(string path, string folder, string mime, string title = null) => Publish(path, folder, mime);

		public static bool CanOpenMv => false;

		public static string OpenMv(int musicId, int vocalId) => throw new PlatformNotSupportedException();

		public static float RefreshRate(float hz, bool apply) => 0f;

		public static void Pick(string folder)
		{
			Directory.CreateDirectory(folder);
			pickFolder = folder;
			ReSekai.ReSekaiWeb.Pick(string.Empty);
		}

		public static string TakePicked()
		{
			(string name, byte[] data)? picked = ReSekai.ReSekaiWeb.TakePicked();
			if (picked == null) return null;
			if (picked.Value.data == null) return string.Empty;
			try
			{
				string path = Path.Combine(pickFolder, Path.GetFileName(picked.Value.name));
				File.WriteAllBytes(path, picked.Value.data);
				ReSekai.ReSekaiWeb.SyncFiles();
				return path;
			}
			catch (Exception ex)
			{
				return "!" + ex.Message;
			}
		}
#else
		public static bool Active => false;

		public static bool Shared => false;

		public static string Publish(string path, string folder, string mime) => path;

		public static string Share(string path, string folder, string mime, string title = null) => path;

		/// <summary>看 MV is Android only (SekaiMV on the same phone or tablet).</summary>
		public static bool CanOpenMv => false;

		public static string OpenMv(int musicId, int vocalId) => throw new PlatformNotSupportedException();

		public static void Pick(string folder) => throw new PlatformNotSupportedException();

		public static string TakePicked() => null;

		public static float RefreshRate(float hz, bool apply) => 0f;
#endif

		/// <summary>The MIME type MediaStore keeps the file name with (it appends an extension that fits a known type).</summary>
		public static string Mime(SLCharts.Format format)
		{
			switch (format)
			{
			case SLCharts.Format.Json: return "application/json";
			case SLCharts.Format.Server: return "text/plain";
			case SLCharts.Format.Zip: return "application/zip";
			default: return "application/octet-stream";
			}
		}
	}
}
