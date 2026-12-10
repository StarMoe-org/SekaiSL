using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore;
using UnityEngine.TextCore.LowLevel;

namespace Sekai.SLPlayer
{
	/// <summary>
	/// The game's fonts have the Japanese characters only. What players type (song titles, names of charts and their makers)
	/// also needs the Chinese ones: they come from a font of the system, added behind the game's fonts when a text needs it.
	/// </summary>
	internal static class SLFonts
	{
		/// <summary>File names of fonts with Chinese characters (how they start), the better ones first.</summary>
		private static readonly string[] Names =
		{
			"msyhbd", "msyh", "NotoSansCJK", "NotoSansSC", "NotoSansHans", "SourceHanSans", "HarmonyOS_Sans_SC", "MiSans", "DroidSansFallback", "Deng", "simhei", "simsun"
		};

		private static readonly List<TMP_FontAsset> added = new List<TMP_FontAsset>();
		private static List<string> untried;

		/// <summary>Makes the game's text able to show these.</summary>
		public static void Cover(params string[] texts)
		{
			if (ReSekai.ReSekaiWeb.Active) return;
			try
			{
				var game = Resources.Load<TMP_FontAsset>("Font/FOT-RodinNTLGPro-EB SDF_Dynamic");
				List<char> missing = string.Concat(texts).Distinct()
					.Where(c => c > 0x7F && !char.IsSurrogate(c) && !char.IsWhiteSpace(c) && !Has(game, c) && !added.Any(f => Has(f, c))).ToList();
				untried = untried ?? Files();
				while (missing.Count > 0 && untried.Count > 0)
				{
					string path = untried[0];
					untried.RemoveAt(0);
					TMP_FontAsset font = TMP_FontAsset.CreateFontAsset(new Font(path), 45, 5, GlyphRenderMode.SDFAA, 1024, 1024);
					if (font == null || missing.RemoveAll(c => Has(font, c)) == 0) continue;
					// Lines as high as the game's: texts that size themselves to their box would shrink.
					FaceInfo face = font.faceInfo, own = game.faceInfo;
					float k = (float)face.pointSize / own.pointSize;
					face.ascentLine = own.ascentLine * k;
					face.descentLine = own.descentLine * k;
					face.lineHeight = own.lineHeight * k;
					font.faceInfo = face;
					font.name = Path.GetFileNameWithoutExtension(path);
					added.Add(font);
					TMP_Settings.fallbackFontAssets.Add(font);
					Debug.Log("[SekaiSL] font for the game's text: " + path);
				}
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
		}

		private static bool Has(TMP_FontAsset font, char c) => font != null && font.HasCharacter(c, false, true);

		private static List<string> Files()
		{
			string[] all = Font.GetPathsToOSFonts();
			return Names.SelectMany(n => all.Where(p => Path.GetFileName(p).StartsWith(n, StringComparison.OrdinalIgnoreCase)).OrderBy(p => p.Length)).Distinct().ToList();
		}
	}
}
