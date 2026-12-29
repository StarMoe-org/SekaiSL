using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;
using ReSekai;
using Sekai.Live;
using G = ReSekai.ReSekaiGui;
using Key = UnityEngine.InputSystem.Key;

namespace Sekai.SLPlayer
{
	/// <summary>
	/// 演奏设置: the few settings changed from song to song on the song's page, and all of them on a page of their own, in
	/// the groups of the game's option dialog (OptionLiveSetting, OptionNoteSetting, OptionVolumeSetting).
	/// </summary>
	public partial class SLBootDashboard
	{
		private const int PageNotes = 0, PageLook = 1, PageVolume = 2, PageDeck = 3, PageMore = 4;
		private static readonly string[] SettingPages = { "音符", "画面", "音量", "卡组", "其他" };

		private bool settingsOpen;
		private int settingsPage;
		private Vector2 settingsScroll;
		private float settingsHeight;

		private void OpenSettings(int page)
		{
			settingsOpen = true;
			settingsPage = page;
			settingsScroll = Vector2.zero;
			bindSlot = -1;
			bindNote = null;
			GUIUtility.keyboardControl = 0;
		}

		private void CloseSettings()
		{
			settingsOpen = false;
			SaveVolumes();
			GUIUtility.keyboardControl = 0;
		}

		// ------------------------------------------------------------------ the song's page

		/// <summary>What is changed most often, and the way to the rest.</summary>
		private void DrawQuickSettings(ref G.Column col)
		{
			if (settings == null) settings = LiveSettingData.LoadFromStorage();
			Rect head = col.Take(30f, 10f);
			float all = G.ButtonWidth("全部设置", ReSekaiIcon.None, 13, head.height, null, ReSekaiIcon.ChevronRight);
			Heading(new Rect(head.x, head.y, head.width - all - 8f, head.height), "演奏设置", null);
			if (G.Button(new Rect(head.xMax - all, head.y, all, head.height), "全部设置", ReSekaiIcon.None, G.Look.Outline, false, "音符造型、画面、音量、卡组等", null, 13, ReSekaiIcon.ChevronRight)) OpenSettings(PageNotes);
			bool changed = DrawNoteSpeed(ref col);
			changed |= DrawTiming(ref col);
			changed |= SwitchRow(col.Take(40f, 6f), "镜像谱面", settings.IsMirror, v => settings.IsMirror = v);
			if (changed) SaveSettings();
			DrawPlaySpeed(col.Take(44f, 2f));
			if (!Mathf.Approximately(SLLaunch.SpeedSetting, 1f)) G.Line(col.Take(18f, 4f), "此速度下的成绩仅计入统计，不计入最高纪录", 12, G.TextFaint);
			col.Space(6f);
			Rect deck = col.Take(44f, 8f);
			int power = SLDeck.Current.Power > 0 ? Mathf.Clamp(SLDeck.Current.Power, SLDeck.MinPower, SLDeck.MaxPower) : SLMock.DeckPower;
			if (G.Button(deck, "卡组 · 综合力 " + power.ToString("N0"), ReSekaiIcon.None, G.Look.Panel, false, "综合力和五个技能", null, 14, ReSekaiIcon.ChevronRight)) OpenSettings(PageDeck);
		}

		// ------------------------------------------------------------------ the settings' page

		private void DrawSettingsPage(Rect body)
		{
			if (settings == null) settings = LiveSettingData.LoadFromStorage();
			G.Panel(body);
			bool compact = launcher.Compact;
			float pad = compact ? 12f : 24f;
			float rightPad = Mathf.Max(pad, 20f); // a scroll bar has room in it
			Rect content;
			if (body.width < 620f)
			{
				// A narrow window: the groups over the settings.
				const float topHeight = G.ControlHeight;
				var top = new G.Row(new Rect(body.x + pad, body.y + pad, body.width - pad * 2f, topHeight), 8f);
				if (G.Button(top.Left(topHeight), null, ReSekaiIcon.Back, G.Look.Line, false, "返回")) CloseSettings();
				int page = G.Segmented(top.Rest(), SettingPages, settingsPage, 13);
				if (page >= 0 && page != settingsPage) OpenSettings(page);
				content = new Rect(body.x + pad, body.y + pad + topHeight + 12f, body.width - pad - rightPad, body.height - pad - topHeight - 12f);
			}
			else
			{
				float navWidth = compact ? 128f : 188f;
				var nav = new G.Column(body.x + pad, body.y + pad, navWidth);
				if (G.Button(nav.Take(G.ControlHeight, compact ? 10f : 16f), "返回", ReSekaiIcon.Back, G.Look.Line, false, null, null, 14)) CloseSettings();
				for (int i = 0; i < SettingPages.Length; i++)
				{
					Rect row = nav.Take(G.ListRowMinHeight, 4f);
					bool on = i == settingsPage;
					if (G.ListRow(row, on, 0x5E70 + i) && !on) OpenSettings(i);
					G.Text(new Rect(row.x + 16f, row.y, row.width - 20f, row.height), SettingPages[i], 15, on ? G.TextColor : G.TextDim, on);
				}
				float line = body.x + pad + navWidth + pad * 0.75f;
				G.Fill(new Rect(line, body.y + 1f, 1f, body.height - 2f), G.Hairline);
				content = new Rect(line + pad, body.y + 1f, body.xMax - line - pad - rightPad, body.height - 2f);
			}

			bool was = GUI.enabled;
			GUI.enabled = was && ready && !launcher.Busy;
			Rect view = new Rect(content.x, content.y, content.width + rightPad - 8f, content.height);
			float width = Mathf.Min(G.BeginScroll(22, view, ref settingsScroll, settingsHeight), content.width);
			float up = compact ? 12f : 24f;
			float gap = compact ? 28f : 44f;
			bool two = width >= 600f;
			float columnWidth = two ? Mathf.Min(Mathf.Round((width - gap) / 2f), 560f) : Mathf.Min(width, 640f);
			var a = new G.Column(0f, up, columnWidth);
			var b = new G.Column(two ? columnWidth + gap : 0f, up, columnWidth);
			bool changed = false;
			// The second group beside the first, or under it.
			void Then(ref G.Column from, ref G.Column to)
			{
				if (!two) to.Y = from.Y + 18f;
			}
			switch (settingsPage)
			{
			case PageNotes:
				changed |= DrawNoteFall(ref a);
				Then(ref a, ref b);
				changed |= DrawNoteLook(ref b);
				break;
			case PageLook:
				changed |= DrawLiveLook(ref a);
				Then(ref a, ref b);
				changed |= DrawLiveAssist(ref b);
				break;
			case PageVolume:
				DrawLiveVolume(ref a);
				Then(ref a, ref b);
				DrawPanelVolume(ref b);
				break;
			case PageDeck:
				b = new G.Column(0f, up, Mathf.Min(width, 640f));
				a = b;
				DrawDeck(ref a);
				break;
			case PageMore:
				DrawMore(ref a);
				Then(ref a, ref b);
				if (!Application.isMobilePlatform) DrawKeys(ref b);
				break;
			}
			if (changed) SaveSettings();
			if (Event.current.type == EventType.Repaint) settingsHeight = Mathf.Max(a.Y, b.Y) + 16f;
			G.EndScroll();
			GUI.enabled = was;
		}

		// ------------------------------------------------------------------ 音符

		private bool DrawNoteFall(ref G.Column col)
		{
			Heading(col.Take(24f, 10f), "速度和时机", null);
			bool changed = DrawNoteSpeed(ref col);
			changed |= DrawTiming(ref col);
			// The game's ノーツの開始位置 (OptionLiveSetting): how much of the lane's far end shows no notes.
			float hidden = Mathf.Round((1f - settings.NoteShowRate) * 100f);
			if (FineStepper(ref col, "上方隐藏 %", ref hidden, 0f, 100f, HiddenSteps, "F0"))
			{
				settings.SetNoteShowRate(hidden);
				changed = true;
			}
			G.Line(col.Take(18f, 8f), "隐藏轨道上方的音符：0 为不隐藏，数值越大出现得越晚", 12, G.TextFaint);
			return changed;
		}

		private bool DrawNoteSpeed(ref G.Column col)
		{
			float speed = settings.NoteSpeed;
			if (!FineStepper(ref col, "音符速度", ref speed, 1f, 12f, FineSteps, "F2")) return false;
			settings.NoteSpeed = speed;
			return true;
		}

		private bool DrawTiming(ref G.Column col)
		{
			float timing = settings.TimingAdjustData;
			if (!FineStepper(ref col, "判定时机", ref timing, -20f, 20f, FineSteps, "+0.00;-0.00;0.00")) return false;
			settings.TimingAdjustData = timing;
			return true;
		}

		private bool DrawNoteLook(ref G.Column col)
		{
			bool changed = false;
			Heading(col.Take(24f, 10f), "造型和音效", null);
			int skin = Picker(col.Take(44f, 8f), "音符造型", settings.NoteSkinIndex, Mathf.Max(1, ClientConfig.Live.CustomNoteSkinCount));
			if (skin != settings.NoteSkinIndex)
			{
				settings.NoteSkinIndex = skin;
				changed = true;
			}
			LoadSkinPreview(settings.NoteSkinIndex);
			DrawSkinPreview(col.Take(72f, 10f));
			float note = Mathf.Round(settings.GetNoteAlpha() * 100f);
			if (Stepper(col.Take(44f, 8f), "长条不透明度 %", ref note, 10f, 100f, 5f, "F0"))
			{
				settings.NoteAlpha = note / 100f;
				changed = true;
			}
			float guide = Mathf.Round(settings.GetGuideAlpha() * 100f);
			if (Stepper(col.Take(44f, 8f), "导引条不透明度 %", ref guide, 10f, 100f, 5f, "F0"))
			{
				settings.GuideAlpha = guide / 100f;
				changed = true;
			}
			Rect pair = col.Take(64f, 14f);
			float half = (pair.width - 8f) / 2f;
			DrawLinePreview(new Rect(pair.x, pair.y, half, pair.height), "长条", longPreview, note / 100f);
			DrawLinePreview(new Rect(pair.x + half + 8f, pair.y, half, pair.height), "导引条", guidePreview, guide / 100f);

			int se = Picker(col.Take(44f, 8f), "打击音效", settings.NoteSeIndex, Mathf.Max(1, ClientConfig.Live.CustomNoteSeCount));
			if (se != settings.NoteSeIndex)
			{
				settings.NoteSeIndex = se;
				changed = true;
			}
			DrawTapTest(col.Take(40f, 8f));
			return changed;
		}

		// ------------------------------------------------------------------ 画面

		private bool DrawLiveLook(ref G.Column col)
		{
			bool changed = false;
			Heading(col.Take(24f, 10f), "画面", null);
			float brightness = settings.Brightness * 100f;
			if (Stepper(col.Take(44f, 8f), "背景亮度 %", ref brightness, 50f, 100f, 10f, "F0"))
			{
				settings.Brightness = brightness / 100f;
				changed = true;
			}
			float lane = settings.LaneTransparent * 100f;
			if (Stepper(col.Take(44f, 8f), "轨道不透明度 %", ref lane, 0f, 100f, 10f, "F0"))
			{
				settings.LaneTransparent = lane / 100f;
				changed = true;
			}
			// The game's タップエフェクト (OptionLiveSetting): 標準 0, 控えめ 1.
			int effect = Choice(col.Take(44f, 8f), "音符特效", settings.NoteEffect, NoteEffects);
			if (effect != settings.NoteEffect)
			{
				settings.NoteEffect = effect;
				changed = true;
			}
			changed |= SwitchRow(col.Take(40f, 2f), "AP 特效", settings.UseAllPerfectEffect, v => settings.UseAllPerfectEffect = v);
			G.Line(col.Take(18f, 8f), "截至当前全部为 PERFECT 时，连击数显示为彩色", 12, G.TextFaint);
			changed |= SwitchRow(col.Take(40f, 2f), "技能提示", !settings.HiddenSkillAndPraise, v => settings.HiddenSkillAndPraise = !v);
			G.Line(col.Take(18f, 8f), "发动技能时显示的文字", 12, G.TextFaint);
			if (Application.isMobilePlatform)
			{
				// The game's own option (LiveSettingData.Use120FPS, FramerateUtility.SetFrameRate at the live's start). A press is
				// judged at the song time of the frame that reads it, so 120 frames halve that step. On a computer vsync sets the rate.
				changed |= SwitchRow(col.Take(40f, 2f), "120 帧", settings.Use120FPS, v => settings.Use120FPS = v);
				if (refresh120 < 0f) refresh120 = SLAndroidFiles.RefreshRate(120f, false);
				string note = refresh120 > 0f ? $"按帧判定，120 帧可将每帧约 17 ms 的间隔减半；演奏时请求 {refresh120:0} Hz（部分系统仅对白名单应用开放高刷新率，此时仍为 60 Hz）"
					: "此设备当前没有 120 Hz 的屏幕模式（见系统设置中的刷新率），开启后仍为 60 帧";
				G.Paragraph(col.Take(G.ParagraphHeight(note, 12, col.W), 8f), note, 12, G.TextFaint);
			}
			return changed;
		}

		private bool DrawLiveAssist(ref G.Column col)
		{
			Heading(col.Take(24f, 10f), "辅助", null);
			bool changed = SwitchRow(col.Take(40f, 6f), "双押线", settings.UseSimultaneousPushingLine, v => settings.UseSimultaneousPushingLine = v);
			changed |= SwitchRow(col.Take(40f, 6f), "LATE/FAST/FLICK", settings.IsFastLateFlick, v => settings.IsFastLateFlick = v);
			changed |= SwitchRow(col.Take(40f, 6f), "镜像谱面", settings.IsMirror, v => settings.IsMirror = v);
			SwitchRow(col.Take(40f, 2f), "实时偏差面板", SLLiveHud.On, v => SLLiveHud.On = v);
			if (SLLiveHud.On)
			{
				Rect sideRow = col.Take(36f, 6f);
				G.Text(new Rect(sideRow.x, sideRow.y, sideRow.width * 0.45f, sideRow.height), "位置", 13, G.TextDim);
				int pickedSide = G.Segmented(new Rect(sideRow.xMax - Mathf.Min(200f, sideRow.width * 0.55f), sideRow.y + 2f, Mathf.Min(200f, sideRow.width * 0.55f), sideRow.height - 4f),
					new[] { "左下", "右下" }, SLLiveHud.Side, 13);
				if (pickedSide >= 0 && pickedSide != SLLiveHud.Side) SLLiveHud.Side = pickedSide;
			}
			G.Line(col.Take(18f, 8f), "演奏时在角落显示最近音符的偏差；整体偏早时边框变蓝，偏晚时变橙", 12, G.TextFaint);
			return changed;
		}

		// ------------------------------------------------------------------ 音量

		/// <summary>The volumes as they are being changed; saved when they have been left alone for a moment.</summary>
		private ApplicationLocalSettings volumes;
		private float volumeChanged = -1f;
		private bool tapVolumeChanged;

		private ApplicationLocalSettings Volumes
		{
			get
			{
				if (volumes == null)
				{
					volumes = ApplicationLocalSettings.LoadFromStorage();
					if (volumes.LiveVolume == null) volumes.LiveVolume = volumes.SetupLiveVolume();
					if (volumes.SystemVolume == null) volumes.SystemVolume = volumes.SetupSystemVolume();
				}
				return volumes;
			}
		}

		private void DrawLiveVolume(ref G.Column col)
		{
			VolumeSettingData live = Volumes.LiveVolume;
			Heading(col.Take(24f, 10f), "演奏音量", null);
			VolumeRow(ref col, "歌曲", ref live.Bgm);
			if (VolumeRow(ref col, "打击音效", ref live.Se)) tapVolumeChanged = true;
			VolumeRow(ref col, "语音", ref live.Voice);
			G.Line(col.Take(18f, 8f), "调整打击音效后会试听一次；语音为 FULL COMBO、ALL PERFECT 的喊声", 12, G.TextFaint);
		}

		private void DrawPanelVolume(ref G.Column col)
		{
			VolumeSettingData system = Volumes.SystemVolume;
			Heading(col.Take(24f, 10f), "界面音量", null);
			if (VolumeRow(ref col, "试听", ref system.Bgm)) CP.SingletonMonoBehaviour<SoundManager>.Instance.SetBGMVolume(system.Bgm);
			VolumeRow(ref col, "编辑器音效", ref system.Se);
			SwitchRow(col.Take(40f, 2f), "选歌时播放试听", SLPreview.On, v => SLPreview.On = v);
		}

		/// <summary>A volume of 0–1 as a slider in percent; true when it was moved.</summary>
		private bool VolumeRow(ref G.Column col, string label, ref float volume)
		{
			Rect r = col.Take(44f, 6f);
			float labelWidth = Mathf.Min(120f, r.width * 0.3f);
			FitLabel(new Rect(r.x, r.y, labelWidth - 6f, r.height), label, 14, G.TextColor);
			int before = Mathf.RoundToInt(volume * 100f);
			int now = Mathf.RoundToInt(G.Slider(new Rect(r.x + labelWidth, r.center.y - 12f, r.width - labelWidth - 56f, 24f), before, 0f, 100f));
			G.Text(new Rect(r.xMax - 48f, r.y, 48f, r.height), now.ToString(), 15, G.TextColor, true, TextAnchor.MiddleRight, false, ReSekaiFont.Mono);
			if (now == before) return false;
			volume = now / 100f;
			volumeChanged = Time.unscaledTime;
			return true;
		}

		private void TickVolumes()
		{
			if (tapSoundEnd > 0f && Time.unscaledTime >= tapSoundEnd) StopTapSound();
			// The game's own wait before it plays the changed volume (OptionVolumeSetting).
			if (volumeChanged < 0f || Time.unscaledTime - volumeChanged < 0.15f || GUIUtility.hotControl != 0) return;
			SaveVolumes();
			if (tapVolumeChanged) PlayTapSoundAsync(LiveSoundDefine.SE_LIVE_PERFECT, false).Forget();
			tapVolumeChanged = false;
		}

		private void SaveVolumes()
		{
			if (volumeChanged < 0f) return;
			volumeChanged = -1f;
			ApplicationLocalSettings.SaveToStorage(volumes);
			volumes = null; // saving drops the game's copy: both read the file again
		}

		/// <summary>Remote control: the live's volumes (0–100, null = as it is), through the open panel's copy when there is one.</summary>
		public static VolumeSettingData SetLiveVolume(SLBootDashboard panel, int? song, int? tap, int? voice)
		{
			ApplicationLocalSettings local = panel != null ? panel.Volumes : ApplicationLocalSettings.LoadFromStorage();
			VolumeSettingData live = local.LiveVolume ?? (local.LiveVolume = local.SetupLiveVolume());
			if (song == null && tap == null && voice == null) return live;
			live.Bgm = Mathf.Clamp(song ?? Mathf.RoundToInt(live.Bgm * 100f), 0, 100) / 100f;
			live.Se = Mathf.Clamp(tap ?? Mathf.RoundToInt(live.Se * 100f), 0, 100) / 100f;
			live.Voice = Mathf.Clamp(voice ?? Mathf.RoundToInt(live.Voice * 100f), 0, 100) / 100f;
			ApplicationLocalSettings.SaveToStorage(local);
			if (panel != null) panel.volumes = null;
			return live;
		}

		// ------------------------------------------------------------------ 打击音效

		private string tapSoundBundle;
		private bool tapSoundLoading;
		private uint tapSoundId;
		private float tapSoundEnd;

		/// <summary>The game's four test buttons (OptionNoteSetting: タップ, フリック, ロング, トレース).</summary>
		private void DrawTapTest(Rect r)
		{
			// ButtonRow shares its width out evenly; a button shows its name whole with 12 to spare.
			float widest = 0f;
			foreach (string t in TapTests) widest = Mathf.Max(widest, G.Measure(t, 13));
			float labelWidth = LabelColumn(r.width, "试听音效", TapTests.Length * (widest + 12f) + 6f * (TapTests.Length - 1));
			FitLabel(new Rect(r.x, r.y, labelWidth - 6f, r.height), "试听音效", 14, G.TextColor);
			switch (G.ButtonRow(new Rect(r.x + labelWidth, r.y + 2f, r.width - labelWidth, r.height - 4f), TapTests))
			{
			case 0:
				PlayTapSoundAsync(LiveSoundDefine.SE_LIVE_PERFECT, false).Forget();
				break;
			case 1:
				PlayTapSoundAsync(LiveSoundDefine.SE_LIVE_FLICK, false).Forget();
				break;
			case 2:
				PlayTapSoundAsync(LiveSoundDefine.SE_LIVE_LONG, true).Forget();
				break;
			case 3:
				PlayTapSoundAsync(LiveSoundDefine.SE_LIVE_TRACE, false).Forget();
				break;
			}
		}

		private static readonly string[] TapTests = { "点按", "滑键", "长条", "追踪" };

		/// <summary>One of the picked set's tap sounds, as loud as in a live; a long one stops after two seconds, as in the game.</summary>
		private async UniTaskVoid PlayTapSoundAsync(string cue, bool isLong)
		{
			if (tapSoundLoading || !ready || settings == null) return;
			tapSoundLoading = true;
			try
			{
				SoundManager sound = CP.SingletonMonoBehaviour<SoundManager>.Instance;
				string bundle = AssetBundleNames.GetLiveNoteSeAssetPathName(LiveConfig.GetNoteSeName(settings.NoteSeIndex));
				if (tapSoundBundle != bundle)
				{
					UnloadTapSound();
					List<string> missing = SLCdn.GetMissingBundles(new List<string> { bundle });
					if (missing.Count > 0) await SLCdn.DownloadBundlesAsync(missing, null, this.GetCancellationTokenOnDestroy());
					if (this == null) return;
					bool done = false, loaded = false;
					sound.LoadSoundBundleAsync(bundle, ok =>
					{
						loaded = ok;
						done = true;
					});
					await UniTask.WaitUntil(() => done);
					if (!loaded || this == null)
					{
						if (loaded) sound.UnloadSoundBundle(bundle);
						return;
					}
					tapSoundBundle = bundle;
				}
				StopTapSound();
				tapSoundId = sound.SamplePlaySE(cue, Volumes.LiveVolume.Se);
				tapSoundEnd = isLong ? Time.unscaledTime + 2f : -1f;
			}
			catch (OperationCanceledException)
			{
			}
			catch (Exception ex)
			{
				Debug.LogWarning($"[SekaiSL] tap sound {cue}: {ex.Message}");
				if (this != null) launcher.Say("打击音效载入失败：" + SLCharts.Reason(ex));
			}
			finally
			{
				tapSoundLoading = false;
			}
		}

		private void StopTapSound()
		{
			tapSoundEnd = -1f;
			if (tapSoundId == 0) return;
			CP.SingletonMonoBehaviour<SoundManager>.Instance.Stop(tapSoundId, false);
			tapSoundId = 0;
		}

		private void UnloadTapSound()
		{
			if (tapSoundBundle == null || !CP.SingletonMonoBehaviour<SoundManager>.ExistsInstance) return;
			StopTapSound();
			CP.SingletonMonoBehaviour<SoundManager>.Instance.UnloadSoundBundle(tapSoundBundle);
			tapSoundBundle = null;
		}

		// ------------------------------------------------------------------ 其他

		private void DrawMore(ref G.Column col)
		{
			Heading(col.Take(24f, 10f), "演奏", null);
			DrawPlaySpeed(col.Take(44f, 2f));
			G.Line(col.Take(18f, 8f), Mathf.Approximately(SLLaunch.SpeedSetting, 1f) ? "变速不变调；速度不为 1.00 时成绩不计入最高纪录" : "变速不变调；此速度下的成绩仅计入统计，不计入最高纪录", 12, G.TextFaint);
			SwitchRow(col.Take(40f, 2f), "音符流速随变速调整", SLLaunch.NoteSpeedFollows, v => SLLaunch.NoteSpeedFollows = v);
			G.Line(col.Take(18f, 8f), "开启：变速时音符下落快慢与 1.00 倍速相同", 12, G.TextFaint);
			// The game's デフォルト楽曲 (OptionSystemSetting): which version a song starts on.
			int version = Choice(col.Take(44f, 2f), "默认版本", Mathf.Clamp(Volumes.DefaultMusicVer, 0, 1), DefaultVersions);
			if (version != Volumes.DefaultMusicVer)
			{
				Volumes.DefaultMusicVer = version;
				volumeChanged = Time.unscaledTime;
				SaveVolumes();
				vocalId = 0;
				EnsureVocal();
				SavePicks();
			}
			G.Line(col.Take(18f, 8f), "选择歌曲时默认使用的演唱版本", 12, G.TextFaint);
		}

		private static readonly string[] DefaultVersions = { "SEKAI ver.", "虚拟歌手 ver." };

		private static void DrawPlaySpeed(Rect r)
		{
			float speed = SLLaunch.SpeedSetting;
			if (Stepper(r, "演奏速度 ×", ref speed, BGMPlayer.MinStretchSpeed, BGMPlayer.MaxStretchSpeed, 0.05f, "F2")) SLLaunch.SpeedSetting = speed;
		}

		// The lane key being changed (SLKeys' slots), or −1; the frame the keys were last drawn in.
		private int bindSlot = -1;
		private int bindDrawn;
		private string bindNote;

		/// <summary>The settings page waits for a key.</summary>
		public bool BindingKey => bindSlot >= 0;

		private static string SlotName(int slot) => (slot < SLKeys.Lanes ? "点按 " : "滑键 ") + (slot % SLKeys.Lanes + 1);

		/// <summary>The player's lane keys, as they lie on the keyboard: the flicks above the taps. Click one, then press its new key.</summary>
		private void DrawKeys(ref G.Column col)
		{
			bindDrawn = Time.frameCount;
			if (bindSlot >= 0) ReSekaiInput.NoteTyping(); // the arrows, Return and Esc belong to the key being set
			Rect head = col.Take(24f, 12f);
			float reset = SLKeys.IsDefault ? 0f : G.ButtonWidth("恢复默认", ReSekaiIcon.None, 13, 30f);
			Heading(new Rect(head.x, head.y, head.width - reset - 8f, head.height), "按键", "点击要修改的键，再按下新的键");
			if (reset > 0f && G.Button(new Rect(head.xMax - reset, head.y - 3f, reset, 30f), "恢复默认", ReSekaiIcon.None, G.Look.Line, false, "点按 S D F J K L，滑键 W E R U I O", null, 13))
			{
				SLKeys.ResetKeys();
				bindSlot = -1;
				bindNote = null;
			}
			// The same width for both names, so the keys of a lane stand over each other; in a narrow column the names go above the keys.
			const string flicks = "滑键", taps = "点按、长条";
			const float need = SLKeys.Lanes * (50f + KeyGap) - KeyGap;
			float labelWidth = LabelColumn(col.W, taps, need);
			if (col.W - labelWidth < need) labelWidth = 0f;
			KeyCaps(ref col, flicks, SLKeys.Lanes, labelWidth);
			KeyCaps(ref col, taps, 0, labelWidth);
			string note = bindNote ?? (bindSlot >= 0 ? $"按下「{SlotName(bindSlot)}」的新键，Esc 取消" : "从左到右依次为第 1–6 条轨道，Esc 暂停\n也可用鼠标演奏：点击为点按，按住为长条，拖动为滑键");
			G.Paragraph(col.Take(G.ParagraphHeight(note, 12, col.W), 8f), note, 12, bindSlot >= 0 || bindNote != null ? G.TextColor : G.TextFaint);
		}

		private const float KeyGap = 6f;

		/// <summary>Six keys beside their name (a label width of 0: under it).</summary>
		private void KeyCaps(ref G.Column col, string label, int first, float labelWidth)
		{
			if (labelWidth <= 0f) FitLabel(col.Take(20f, 4f), label, 13, G.TextDim);
			Rect r = col.Take(G.ControlHeight, 8f);
			if (labelWidth > 0f) FitLabel(new Rect(r.x, r.y, labelWidth - 6f, r.height), label, 14, G.TextColor);
			float w = (r.width - labelWidth - KeyGap * (SLKeys.Lanes - 1)) / SLKeys.Lanes;
			for (int i = 0; i < SLKeys.Lanes; i++)
			{
				int slot = first + i;
				bool waiting = slot == bindSlot;
				var cap = new Rect(r.x + labelWidth + i * (w + KeyGap), r.y, w, r.height);
				if (G.Button(cap, waiting ? "…" : null, ReSekaiIcon.None, G.Look.Panel, waiting, SlotName(slot), null, 18))
				{
					bindSlot = waiting ? -1 : slot;
					bindNote = null;
				}
				if (!waiting) KeyCapText(cap, SLKeys.Label(SLKeys.KeyAt(slot)));
			}
		}

		/// <summary>A key's name, whole in any cap: smaller the longer it is. Punctuation is drawn larger, as on a keyboard.</summary>
		private static void KeyCapText(Rect cap, string text)
		{
			if (Event.current.type != EventType.Repaint) return;
			bool sign = text.Length == 1 && (char.IsPunctuation(text[0]) || char.IsSymbol(text[0])) && text[0] < 0x80;
			int size = sign ? 20 : 15;
			while (size > 10 && G.Measure(text, size, sign) > cap.width - 12f) size--;
			G.Text(cap, text, size, G.TextColor, sign, TextAnchor.MiddleCenter);
		}

		/// <summary>Takes the key pressed for the picked slot.</summary>
		private void TickKeyBinding()
		{
			if (bindSlot < 0) return;
			if (Time.frameCount - bindDrawn > 2)
			{
				bindSlot = -1; // the page is gone
				return;
			}
			Key key = SLKeys.PressedKey;
			if (key == Key.None) return;
			if (key == Key.Escape)
			{
				bindSlot = -1;
				bindNote = null;
				return;
			}
			if (!SLKeys.Bindable(key))
			{
				bindNote = $"{SLKeys.Label(key)} 不能用于演奏，请换一个键；Esc 取消";
				return;
			}
			int other = SLKeys.Bind(bindSlot, key);
			bindNote = other >= 0 ? $"{SLKeys.Label(key)} 原为「{SlotName(other)}」，两个键已互换" : null;
			bindSlot = -1;
		}

		// ------------------------------------------------------------------ controls

		private static bool SwitchRow(Rect r, string label, bool value, Action<bool> set)
		{
			FitLabel(new Rect(r.x, r.y, r.width - 60f, r.height), label, 14, G.TextColor);
			bool now = G.Switch(new Rect(r.xMax - 44f, r.center.y - 12f, 44f, 24f), value, label.GetHashCode());
			if (now == value) return false;
			set(now);
			return true;
		}

		/// <summary>How wide a stepper's value box is: its longest value (at <paramref name="min"/> or <paramref name="max"/>) and margins, at least <paramref name="least"/>.</summary>
		private static float ValueWidth(float min, float max, string format, float least) =>
			Mathf.Max(least, Mathf.Ceil(Mathf.Max(G.Measure(min.ToString(format), 15, false, ReSekaiFont.Mono), G.Measure(max.ToString(format), 15, false, ReSekaiFont.Mono))) + 20f);

		/// <summary>A value with − and + buttons (the game's numeric selectors work the same way).</summary>
		private static bool Stepper(Rect r, string label, ref float value, float min, float max, float step, string format)
		{
			var row = new G.Row(r, 6f);
			float h = Mathf.Min(G.ControlHeight, r.height);
			Rect plus = row.FromRight(44f, h);
			Rect text = row.FromRight(ValueWidth(min, max, format, 70f), h);
			Rect minus = row.FromRight(44f, h);
			FitLabel(row.Rest(), label, 14, G.TextColor);
			G.Round(text, 10f, G.Raised);
			G.Text(text, value.ToString(format), 15, G.TextColor, true, TextAnchor.MiddleCenter, false, ReSekaiFont.Mono);
			float before = value;
			if (G.Button(minus, "−", ReSekaiIcon.None, G.Look.Panel, false, null, null, 16)) value = Mathf.Max(min, Mathf.Round((value - step) / step) * step);
			if (G.Button(plus, "+", ReSekaiIcon.None, G.Look.Panel, false, null, null, 16)) value = Mathf.Min(max, Mathf.Round((value + step) / step) * step);
			return !Mathf.Approximately(before, value);
		}

		/// <summary>The steps of the game's note speed and timing dialog, and of its ノーツの開始位置.</summary>
		private static readonly float[] FineSteps = { 1f, 0.1f, 0.01f };
		private static readonly float[] HiddenSteps = { 10f, 1f };

		/// <summary>
		/// A value with − and + buttons for each step size, as the game's numeric dialogs have them: on one line when the column
		/// is wide enough, else the buttons on a line below, else (a phone's narrow column) the − buttons on one line and the
		/// + buttons on the next. Every button is at least as wide as its widest label needs (−0.01).
		/// </summary>
		private static bool FineStepper(ref G.Column col, string label, ref float value, float min, float max, float[] steps, string format)
		{
			const float gap = 6f;
			float h = G.ControlHeight;
			int k = steps.Length, n = k * 2;
			float valueWidth = ValueWidth(min, max, format, 78f);
			float smallest = 0f;
			foreach (float s in steps)
			{
				string digits = s.ToString("0.##");
				smallest = Mathf.Max(smallest, G.ButtonWidth("−" + digits, ReSekaiIcon.None, 13, h, null, ReSekaiIcon.None, null, false, 8f),
					G.ButtonWidth("+" + digits, ReSekaiIcon.None, 13, h, null, ReSekaiIcon.None, null, false, 8f));
			}
			bool oneLine = col.W >= G.Measure(label, 14) + 12f + valueWidth + n * (smallest + gap);
			bool split = !oneLine && (col.W - gap * (n - 1)) / n < smallest;
			Rect head = col.Take(oneLine ? 44f : h, oneLine ? 8f : 6f);
			FitLabel(new Rect(head.x, head.y, oneLine ? head.width : head.width - valueWidth - 8f, head.height), label, 14, G.TextColor);
			Rect buttons = oneLine ? new Rect(head.xMax - valueWidth - n * (smallest + gap), head.y + (head.height - h) / 2f, n * (smallest + gap) + valueWidth, h)
				: col.Take(h, split ? gap : 10f);
			Rect plusLine = split ? col.Take(h, 10f) : buttons;
			int perLine = split ? k : n;
			float width = oneLine ? smallest : (buttons.width - gap * (perLine - 1)) / perLine;
			Rect text = oneLine ? new Rect(buttons.x + k * (smallest + gap), buttons.y, valueWidth, buttons.height) : new Rect(head.xMax - valueWidth, head.y + 2f, valueWidth, head.height - 4f);
			G.Round(text, 10f, G.Raised);
			G.Text(text, value.ToString(format), 15, G.TextColor, true, TextAnchor.MiddleCenter, false, ReSekaiFont.Mono);
			float now = value;
			for (int i = 0; i < n; i++)
			{
				// Largest to smallest, then smallest to largest: −1 −0.1 −0.01 +0.01 +0.1 +1.
				bool minus = i < k;
				float step = steps[minus ? i : n - 1 - i];
				Rect line = split && !minus ? plusLine : buttons;
				int at = split && !minus ? i - k : i;
				float x = line.x + at * (width + gap) + (oneLine && !minus ? valueWidth + gap : 0f);
				if (G.Button(new Rect(x, line.y, width, line.height), (minus ? "−" : "+") + step.ToString("0.##"), ReSekaiIcon.None, G.Look.Panel, false, null, null, 13))
				{
					now = Mathf.Clamp(Mathf.Round((value + (minus ? -step : step)) * 100f) / 100f, min, max);
				}
			}
			if (Mathf.Approximately(now, value)) return false;
			value = now;
			return true;
		}

		// ------------------------------------------------------------------ pictures of the note skin

		private int previewSkin = -1;
		private Texture skinPreview, longPreview, guidePreview, lineBackground;
		private bool skinPreviewLoading;

		private void LoadSkinPreview(int index)
		{
			if (previewSkin != index && !skinPreviewLoading && ready) LoadSkinPreviewAsync(index).Forget();
		}

		/// <summary>The skin's notes, as the game's note settings show them.</summary>
		private void DrawSkinPreview(Rect r)
		{
			if (Event.current.type != EventType.Repaint) return;
			float labelWidth = Mathf.Min(120f, r.width * 0.4f);
			Rect box = new Rect(r.x + labelWidth, r.y, r.width - labelWidth, r.height);
			G.Round(box, 12f, G.Raised);
			if (skinPreview != null) GUI.DrawTexture(new Rect(box.x + 8f, box.y + 6f, box.width - 16f, box.height - 12f), skinPreview, UnityEngine.ScaleMode.ScaleToFit);
			else G.Text(box, skinPreviewLoading ? "正在载入预览…" : "暂无预览", 12, G.TextFaint, false, TextAnchor.MiddleCenter);
		}

		/// <summary>A long note or a guide at the picked opacity, over the game's piece of lane.</summary>
		private void DrawLinePreview(Rect r, string label, Texture line, float alpha)
		{
			if (Event.current.type != EventType.Repaint) return;
			G.Round(r, 12f, G.Raised);
			bool picture = line != null && lineBackground != null;
			if (line != null)
			{
				Rect inner = new Rect(r.x + 1f, r.y + 1f, r.width - 2f, r.height - 2f);
				if (lineBackground != null) GUI.DrawTexture(inner, lineBackground, UnityEngine.ScaleMode.ScaleAndCrop, true, 0f, G.Tint(Color.white), 0f, 11f);
				GUI.DrawTexture(inner, line, UnityEngine.ScaleMode.ScaleToFit, true, 0f, G.Tint(new Color(1f, 1f, 1f, alpha)), 0f, 0f);
			}
			// On the game's piece of lane the name is white with the kit's shade (it reads on any picture).
			Rect name = new Rect(r.x + 10f, r.y + 4f, r.width - 20f, 20f);
			if (picture) G.ShadowText(name, label, 12, Color.white);
			else G.Text(name, label, 12, G.TextDim);
		}

		/// <summary>
		/// The pictures of the game's note settings (OptionNoteSetting): the skin's in live/note_preview/customNN, the lane in
		/// live/note_preview/dialog. Downloaded the first time a skin is shown.
		/// </summary>
		private async UniTaskVoid LoadSkinPreviewAsync(int index)
		{
			skinPreviewLoading = true;
			previewSkin = index;
			try
			{
				string bundle = LiveConfig.GetNotePreviewBundleName(index);
				List<string> missing = SLCdn.GetMissingBundles(new List<string> { bundle, LiveConfig.NotePreviewDialogBundleName });
				if (missing.Count > 0) await SLCdn.DownloadBundlesAsync(missing, null, this.GetCancellationTokenOnDestroy());
				if (this == null) return;
				AssetManager assets = CP.SingletonMonoBehaviour<AssetManager>.Instance;
				skinPreview = assets.LoadAssetBundle<Texture>(bundle, "notes_skinPreview.png");
				longPreview = assets.LoadAssetBundle<Texture>(bundle, "notes_long_skinPreview.png");
				guidePreview = assets.LoadAssetBundle<Texture>(bundle, "tracenotes_guide_skinPreview.png");
				if (lineBackground == null) lineBackground = assets.LoadAssetBundle<Texture>(LiveConfig.NotePreviewDialogBundleName, "bg_notes_long_preview.png");
			}
			catch (Exception ex)
			{
				Debug.LogWarning($"[SekaiSL] note skin preview {index}: {ex.Message}");
				skinPreview = longPreview = guidePreview = null;
			}
			finally
			{
				skinPreviewLoading = false;
			}
		}

		private static int Picker(Rect r, string label, int value, int count) => Choice(r, label, value, Enumerable.Range(1, count).Select(i => i.ToString()).ToArray());

		private static readonly string[] NoteEffects = { "标准", "小巧" };

		/// <summary>
		/// The label column of a settings row: the usual one (rows line up) unless that leaves the control less than it
		/// needs; then the label gives way, down to its own measured width.
		/// </summary>
		private static float LabelColumn(float rowWidth, string label, float controlNeed)
		{
			float usual = Mathf.Min(120f, rowWidth * 0.4f);
			if (rowWidth - usual >= controlNeed) return usual;
			return Mathf.Clamp(rowWidth - controlNeed, Mathf.Min(G.Measure(label, 14) + 12f, usual), usual);
		}

		private static int Choice(Rect r, string label, int value, string[] labels)
		{
			float labelWidth = LabelColumn(r.width, label, SegmentedNeed(labels, 14));
			FitLabel(new Rect(r.x, r.y, labelWidth - 6f, r.height), label, 14, G.TextColor);
			Rect seg = new Rect(r.x + labelWidth, r.y + 2f, r.width - labelWidth, r.height - 4f);
			int picked = G.Segmented(seg, labels, Mathf.Clamp(value, 0, labels.Length - 1), 14);
			return picked >= 0 ? picked : value;
		}
	}
}
