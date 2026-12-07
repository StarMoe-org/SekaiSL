using Beebyte.Obfuscator;
using MessagePack;
using Sekai.SUS;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class LiveSettingData
	{
		public enum LiveModeType
		{
			High3D,
			Default3D,
			Mode2D,
			Low,
			OriginalMV
		}

		[global::MessagePack.KeyAttribute("NoteSpeed")]
		public float NoteSpeed { get; set; }

		[global::MessagePack.KeyAttribute("TimingAdjustData")]
		public float TimingAdjustData { get; set; }

		[global::MessagePack.KeyAttribute("Brightness")]
		public float Brightness { get; set; }

		[global::MessagePack.KeyAttribute("LaneTransparent")]
		public float LaneTransparent { get; set; }

		[global::MessagePack.KeyAttribute("UseCutIn")]
		public bool UseCutIn { get; set; }

		[global::MessagePack.KeyAttribute("HiddenSkillAndPraise")]
		public bool HiddenSkillAndPraise { get; set; }

		[global::MessagePack.KeyAttribute("UseSimultaneousPushingLine")]
		public bool UseSimultaneousPushingLine { get; set; }

		[global::MessagePack.KeyAttribute("UseVibration")]
		public bool UseVibration { get; set; }

		[global::MessagePack.KeyAttribute("UseAllPerfectEffect")]
		public bool UseAllPerfectEffect { get; set; }

		[global::MessagePack.KeyAttribute("LiveMode")]
		public LiveModeType LiveMode { get; set; }

		[global::MessagePack.KeyAttribute("NoteAlpha")]
		public float NoteAlpha { get; set; } = 1f;

		[global::MessagePack.KeyAttribute("GuideAlpha")]
		public float GuideAlpha { get; set; } = 0.6f;

		[global::MessagePack.KeyAttribute("NoteSkinIndex")]
		public int NoteSkinIndex { get; set; }

		[global::MessagePack.KeyAttribute("NoteSeIndex")]
		public int NoteSeIndex { get; set; }

		[global::MessagePack.KeyAttribute("IsMirror")]
		public bool IsMirror { get; set; }

		[global::MessagePack.KeyAttribute("QualityType")]
		public MVQualityType QualityType { get; set; }

		[global::MessagePack.KeyAttribute("IsFastLateFlick")]
		public bool IsFastLateFlick { get; set; }

		[global::MessagePack.KeyAttribute("Use120FPS")]
		public bool Use120FPS { get; set; }

		[global::MessagePack.KeyAttribute("UsedVSync")]
		public bool? UseVSync { get; set; }

		[global::MessagePack.KeyAttribute("NoteEffect")]
		public int NoteEffect { get; set; }

		[global::MessagePack.KeyAttribute("_noteShowRate")]
		public float _noteShowRate { get; set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public float NoteShowRate
		{
			get
			{
				return 1f - _noteShowRate;
			}
			set
			{
				_noteShowRate = 1f - value;
			}
		}

		[global::MessagePack.KeyAttribute("FeverEffectTypeIndex")]
		public int FeverEffectTypeIndex { get; set; }

		[global::MessagePack.KeyAttribute("TotalPowerUpperLimit")]
		public int? TotalPowerUpperLimit { get; set; }

		[global::MessagePack.KeyAttribute("TotalPowerLowerLimit")]
		public int? TotalPowerLowerLimit { get; set; }

		[global::MessagePack.KeyAttribute("CustomRoomTotalPowerUpperLimit")]
		public int? CustomRoomTotalPowerUpperLimit { get; set; }

		[global::MessagePack.KeyAttribute("CustomRoomTotalPowerLowerLimit")]
		public int? CustomRoomTotalPowerLowerLimit { get; set; }

		[global::MessagePack.KeyAttribute("ShowsRoomId")]
		public bool ShowsRoomId { get; set; } = true;

		[global::MessagePack.KeyAttribute("CustomRoomScoreSettingIndex")]
		public int CustomRoomScoreSettingIndex { get; set; }

		[global::MessagePack.KeyAttribute("CustomRoomIsDisplayPlayerInfo")]
		public bool CustomRoomIsDisplayPlayerInfo { get; set; } = true;

		[global::MessagePack.KeyAttribute("CustomRoomSelectedDifficulties")]
		public int[] CustomRoomSelectedDifficulties { get; set; }

		[global::MessagePack.KeyAttribute("CustomRoomSelectedMusicType")]
		public int CustomRoomSelectedMusicType { get; set; }

		[global::MessagePack.KeyAttribute("ScoreSelectType")]
		public int ScoreSelectType { get; set; }

		public LiveSettingData()
		{
			UseCutIn = true;
			LiveMode = LiveModeType.Default3D;
			UseAllPerfectEffect = true;
			QualityType = MVQualityType.Default;
			Use120FPS = false;
			NoteEffect = 0;
			_noteShowRate = 0f;
			FeverEffectTypeIndex = 0;
			UseSimultaneousPushingLine = true;
			UseVibration = true;
			NoteSpeed = 6f;
			TimingAdjustData = 0f;
			Brightness = 1f;
			LaneTransparent = 1f;
			GuideAlpha = 0.6f;
		}

		public static LiveSettingData LoadFromStorage()
		{
			LiveSettingData liveSettingData = PersistentDataUtility.Load<LiveSettingData>();
			if (liveSettingData == null)
			{
				liveSettingData = new LiveSettingData();
			}
			global::Sekai.SLPlayer.SLReplay.Apply(liveSettingData); // SekaiSL: a replay plays on its recorded settings
			return liveSettingData;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public static void SaveToStorage(LiveSettingData data)
		{
			bool flag = PersistentDataUtility.Save(data);
			global::Sekai.SUS.Converter.InvalidateLiveSettingCache();
		}

		public static string GetLiveModeTextKey(LiveModeType mode)
		{
			if ((uint)mode <= 4u)
			{
				return mode switch
				{
					LiveModeType.High3D => "WORD_3DMV", 
					LiveModeType.Default3D => "WORD_3DMV", 
					LiveModeType.Mode2D => "WORD_2DMV", 
					LiveModeType.Low => "WORD_2D", 
					_ => "WORD_ORIGINAL_MV", 
				};
			}
			return "WORD_2D";
		}

		public float GetNoteAlpha()
		{
			if (((float)NoteAlpha).Equals(0f))
			{
				return 1f;
			}
			return NoteAlpha;
		}

		public float GetGuideAlpha()
		{
			if (((float)GuideAlpha).Equals(0f))
			{
				return 0.6f;
			}
			return GuideAlpha;
		}

		public void SetNoteShowRate(float optionValue)
		{
			_noteShowRate = optionValue / 100f + -1f + 1f;
		}

		public static float CalculateNoteShowRate(float optionValue)
		{
			return optionValue / -100f + 1f;
		}
	}
}
