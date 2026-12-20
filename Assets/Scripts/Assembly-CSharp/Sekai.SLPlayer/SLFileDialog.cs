using System;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Sekai.SLPlayer
{
	/// <summary>
	/// The system's open and save file dialogs (Windows: comdlg32; macOS: ReSekaiMac). Elsewhere Supported is false and the panel offers the
	/// import folder instead. The dialog is modal: the game waits until it closes.
	/// </summary>
	public static class SLFileDialog
	{
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		private struct OpenFileName
		{
			public int lStructSize;
			public IntPtr hwndOwner;
			public IntPtr hInstance;
			public string lpstrFilter;
			public string lpstrCustomFilter;
			public int nMaxCustFilter;
			public int nFilterIndex;
			public IntPtr lpstrFile;
			public int nMaxFile;
			public string lpstrFileTitle;
			public int nMaxFileTitle;
			public string lpstrInitialDir;
			public string lpstrTitle;
			public int Flags;
			public short nFileOffset;
			public short nFileExtension;
			public string lpstrDefExt;
			public IntPtr lCustData;
			public IntPtr lpfnHook;
			public string lpTemplateName;
			public IntPtr pvReserved;
			public int dwReserved;
			public int FlagsEx;
		}

		[DllImport("comdlg32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		private static extern bool GetOpenFileNameW(ref OpenFileName ofn);

		[DllImport("comdlg32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		private static extern bool GetSaveFileNameW(ref OpenFileName ofn);

		[DllImport("user32.dll")]
		private static extern IntPtr GetActiveWindow();

		private const int OFN_OVERWRITEPROMPT = 0x2, OFN_NOCHANGEDIR = 0x8, OFN_PATHMUSTEXIST = 0x800, OFN_FILEMUSTEXIST = 0x1000, OFN_EXPLORER = 0x80000;

		public static bool Supported => true;

		private static string Show(bool save, string title, string filter, string initialDir, string fileName, string defExt)
		{
			const int max = 4096;
			IntPtr buffer = Marshal.AllocHGlobal(max * 2);
			try
			{
				char[] init = new char[max];
				(fileName ?? string.Empty).CopyTo(0, init, 0, Math.Min((fileName ?? string.Empty).Length, max - 1));
				Marshal.Copy(init, 0, buffer, max);
				var ofn = new OpenFileName
				{
					lStructSize = Marshal.SizeOf(typeof(OpenFileName)),
					hwndOwner = GetActiveWindow(),
					lpstrFilter = filter.Replace('|', '\0') + "\0",
					lpstrFile = buffer,
					nMaxFile = max,
					lpstrInitialDir = initialDir,
					lpstrTitle = title,
					lpstrDefExt = defExt,
					Flags = OFN_EXPLORER | OFN_NOCHANGEDIR | OFN_PATHMUSTEXIST | (save ? OFN_OVERWRITEPROMPT : OFN_FILEMUSTEXIST)
				};
				bool ok = save ? GetSaveFileNameW(ref ofn) : GetOpenFileNameW(ref ofn);
				return ok ? Marshal.PtrToStringUni(buffer) : null;
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				return null;
			}
			finally
			{
				Marshal.FreeHGlobal(buffer);
			}
		}
#elif UNITY_STANDALONE_OSX && !UNITY_EDITOR
		public static bool Supported => true;

		/// <summary>The filter's patterns as extensions: "名称|*.a;*.b|…". A Mac panel has no list of filters, so the first one counts.</summary>
		private static string Show(bool save, string title, string filter, string initialDir, string fileName, string defExt)
		{
			try
			{
				if (save) return ReSekai.ReSekaiMac.SaveFile(title, fileName, defExt);
				return ReSekai.ReSekaiMac.OpenFile(title, filter.Split('|')[1].Replace("*.", string.Empty).Split(';'));
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				return null;
			}
		}
#else
		public static bool Supported => false;

		private static string Show(bool save, string title, string filter, string initialDir, string fileName, string defExt) => null;
#endif

		private const string Filter = "谱面和歌曲包（*.json; *.sus; *.usc; *.zip; *.sekai）|*.json;*.txt;*.sus;*.usc;*.zip;*.sekai|所有文件|*.*|";

		/// <summary>A chart file to import, or null when cancelled.</summary>
		public static string OpenChart() => Show(false, "导入谱面", Filter, Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), null, "json");

		/// <summary>A song file, or null when cancelled.</summary>
		public static string OpenAudio() => Show(false, "选择音频", "音频（*.mp3; *.ogg; *.wav）|*.mp3;*.ogg;*.wav|", Environment.GetFolderPath(Environment.SpecialFolder.MyMusic), null, "mp3");

		/// <summary>A jacket, or null when cancelled.</summary>
		public static string OpenPicture() => Show(false, "选择封面", "图片（*.png; *.jpg）|*.png;*.jpg;*.jpeg|", Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), null, "png");

		/// <summary>Where to export a chart, or null when cancelled.</summary>
		public static string SaveChart(string fileName, SLCharts.Format format)
		{
			string ext = SLCharts.Extension(format).TrimStart('.');
			string kind = format == SLCharts.Format.Server ? "游戏服务器格式" : format == SLCharts.Format.Sus ? "SUS" : format == SLCharts.Format.Usc ? "USC"
				: format == SLCharts.Format.Zip ? "OpenSekai 歌曲包" : format == SLCharts.Format.Sekai ? "UniPjsk 工程" : "谱面 JSON";
			return Show(true, "导出谱面", $"{kind}（*.{ext}）|*.{ext}|", Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), fileName, ext);
		}

		/// <summary>Where to save a share card (a PNG picture), in the Pictures folder.</summary>
		public static string SavePng(string fileName) =>
			Show(true, "保存成绩图", "PNG 图片（*.png）|*.png|", Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), fileName, "png");

		/// <summary>Where to save the 统计 export (a JSON file).</summary>
		public static string SaveJson(string fileName, string title) =>
			Show(true, title, "JSON（*.json）|*.json|", Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), fileName, "json");

		/// <summary>Opens a folder in the system's file manager.</summary>
		public static void OpenFolder(string path)
		{
			Directory.CreateDirectory(path);
#if UNITY_STANDALONE_OSX && !UNITY_EDITOR
			Application.OpenURL(new Uri(path).AbsoluteUri); // the folder is in "Application Support": macOS opens no address with a space in it
#else
			Application.OpenURL("file:///" + path.Replace('\\', '/'));
#endif
		}
	}
}
