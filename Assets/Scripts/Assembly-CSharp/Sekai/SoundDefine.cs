using System;
using UnityEngine;

namespace Sekai
{
	public class SoundDefine
	{
		public enum SeCategoryType
		{
			SE_INGAME,
			SE_UI,
			SE_SCENARIO,
			SE_SL,
			SE_SL_CALL,
			SE_AREA_AMBIENT,
			VOX_SCENARIO,
			VOX_INGAME,
			BGM
		}

		public enum TitleCallValues
		{
			system_title_shuffle_2026 = 1,
			system_title_band_2026,
			system_title_night_2026,
			system_title_street_2026,
			system_title_idol_2026,
			system_title_piapro_2026,
			system_title_wonder_2026
		}

		public enum LobbyPianoNoteType
		{
			C,
			C_SHARP,
			D,
			D_SHARP,
			E,
			F,
			F_SHARP,
			G,
			G_SHARP,
			A,
			A_SHARP,
			B,
			Max
		}

		public const string SE_RESULT_BOX_OPEN = "SE_RESULT_BOX_OPEN";

		public const string SE_CANCEL = "SE_CANCEL";

		public const string SE_COUNT_DOWN = "SE_COUNT_DOWN";

		public const string SE_LIVE_COUNT_DOWN = "SE_LIVE_COUNT_DOWN";

		public const string SE_DECIDE1 = "SE_DECIDE1";

		public const string SE_DECIDE2 = "SE_DECIDE1";

		public const string SE_DIALOG_OPEN1 = "STAR_SE_DIALOG_OPEN1";

		public const string SE_DIALOG_OPEN = "SE_UI_DIALOG_OPEN";

		public const string SE_COSTUME_RESULT = "SE_UI_COSTUME_RESULT";

		public const string SE_CHOICES_DECIDE = "SE_UI_CHOICES_DECIDE";

		public const string SE_CHOICES_OPEN = "SE_UI_CHOICES_OPEN";

		public const string SE_REWARD_DIALOG_OPEN = "SE_REWARD_DIALOG_OPEN";

		public const string SE_EXP_GET = "SE_COUNTUP";

		public const string SE_PROGRAM_ERROR = "STAR_SE_PROGRAM_ERROR";

		public const string SE_RANK_UP = "SE_RANKUP";

		public const string SE_RESULT_ACHIEVEMENT = "SE_RESULT_ACHIEVEMENT";

		public const string SE_RESULT_MEMBER_LEVELUP = "SE_TRAINING_RESULT_2";

		public const string SE_RESULT_REWARD = "SE_RESULT_BOX_OPEN";

		public const string SE_TITLE_START = "SE_TITLE_ENTER";

		public const string SE_TITLE_LOGO = "SE_TITLE_LOGO";

		public const string SE_AREA_CHANGE = "SE_AREA_TRANSITION";

		public const string SE_AREA_CHANGE_SEKAI = "SE_AREA_TRANSITION_SEKAI";

		public const string SE_AREA_ITEM_INSTALLATION = "SE_AREA_PLACE";

		public const string SE_AREA_TOUCH = "SE_AREA_TOUCH";

		public const string SE_SHOP_BUY = "SE_BUY_2";

		public const string SE_PHOTO = "SE_PHOTO";

		public const string SE_COUNT_UP = "SE_COUNTUP";

		public const string SE_GAUGE_UP = "SE_GAUGE_UP";

		public const string SE_LIVE_BONUS_EFFECT = "SE_LIVE_BONUS_EFFECT";

		public const string SE_MUSIC_SCROLL = "SE_MUSIC_SCROLL";

		public const string SE_MUSIC_SHUFFLE = "SE_MUSIC_SHUFFLE";

		public const string SE_RESULT_RANK_SAD = "SE_RESULT_RANK_SAD";

		public const string SE_RESULT_RANK_HAPPY = "SE_RESULT_RANK_HAPPY";

		public const string SE_RESULT_RANK = "SE_RESULT_RANK";

		public const string SE_RESULT_TRANSITION_1 = "SE_RESULT_TRANSITION_1";

		public const string SE_RESULT_TRANSITION_2 = "SE_RESULT_TRANSITION_2";

		public const string SE_RESULT_GAUGE_UP = "SE_GAUGE_UP_2";

		public const string SE_RESULT_COMBO_COUNT_UP = "SE_RESULT_COMBO_COUNT_UP";

		public const string SE_RESULT_MVP = "SE_RESULT_MVP";

		public const string SE_RESULT_SUPERSTAR = "SE_RESULT_SUPERSTAR";

		public const string SE_TRAINING_EFFECT = "SE_TRAINING_EFFECT";

		public const string SE_TRAINING_AFTER = "SE_TRAINING_AFTER";

		public const string SE_TRAINING_PREPARE = "SE_TRAINING_PREPARE";

		public const string SE_RESULT_RECORD = "SE_RESULT_RECORD";

		public const string SE_OPEN_PLAYLIST = "SE_OPEN_PLAYLIST";

		public const string SE_AREA_TRANSITION_REAL = "SE_AREA_TRANSITION_REAL";

		public const string SE_CHANGE_COSTUME = "SE_CHANGE_COSTUME";

		public const string SE_TRAINING_RESULT = "SE_TRAINING_RESULT";

		public const string SE_MULTILIVE_MEMBER_DECIDE = "SE_MULTILIVE_MEMBER_DECIDE";

		public const string SE_AREA_EXP_A = "SE_AREA_EXP_A";

		public const string SE_AREA_EXP_B = "SE_AREA_EXP_B";

		public const string SE_AREA_EXP_C = "SE_AREA_EXP_C";

		public const string SE_MUSIC_SHUFFLE_RESULT = "SE_MUSIC_SHUFFLE_RESULT";

		public const string SE_MUSIC_SHUFFLE_SELECT = "SE_MUSIC_SHUFFLE_SELECT";

		public const string SE_COMMON_STAMP = "SE_COMMON_STAMP";

		public const string SE_TRAINING_RESULT_EFFECT = "SE_TRAINING_RESULT_2";

		public const string SE_SP_TRAINING_RESULT_EFFECT = "SE_SP_TRAINING_RESULT_EFFECT2";

		public const string SE_MASTER_RANK_RESULT_EFFECT = "SE_MASTER_RANK_RESULT_EFFECT2";

		public const string SE_SCENARIO_ANSWER = "SE_CHOICE_DECIDE";

		public const string SE_CHARA_EXP_GET = "SE_CHARA_EXP_GET";

		public const string SE_RANK_EXP = "SE_RANK_EXP";

		public const string SE_UI_GAUGE_SLIDER_DOWN = "SE_UI_GAUGE_SLIDER_DOWN";

		public const string SE_UI_GAUGE_SLIDER_UP = "SE_UI_GAUGE_SLIDER_UP";

		public const string SE_UI_STAMP_COMPLETE = "SE_UI_STAMP_COMPLETE";

		public const string BGM_TITLE = "BGM_TITLE";

		public const string BGM_TITLE_2026 = "BGM_TITLE_2026";

		public const string BGM_AREA = "BGM_AREA_2";

		public const string BGM_GACHA = "BGM_GACHA";

		public const string BGM_GACHA1 = "BGM_GACHA1";

		public const string BGM_GACHA2 = "BGM_GACHA2";

		public const string BGM_GACHA_2ND_ANV = "BGM_GACHA_2ND_ANV";

		public const string BGM_GACHA_SCENE_3RD_ANV = "BGM_GACHA_SCENE_3RD_ANV";

		public const string BGM_MULTI_LIVE_MATCHING = "BGM_MULTI_LIVE";

		public const string BGM_MATCH = "BGM_MATCH";

		public const string BGM_LIVE_RESULT = "BGM_LIVE_RESULT_2";

		public const string BGM_VIRTUAL_LIVE_LOBBY = "BGM_VIRTUAL_LIVE_LOBBY";

		public const string BGM_SVL_LOBBY = "bgm_vl_001";

		public const string BGM_LOGIN_BONUS = "BGM_LOGIN_BONUS";

		public const string BGM_CUSTOM_PROFILE = "BGM_CUSTOM";

		public const string BGM_RANK_LIVE_TOP = "BGM_RANK_TOP";

		public const string BGM_RANK_LIVE_FIX_MATCH = "BGM_RANK_MATCHING";

		public const string BGM_STAMP_MISSION = "BGM_STAMP_MISSION";

		public const string SE_RESULT_SCORE_GAUGE_UP = "SE_RESULT_SCORE_GAUGE_UP";

		public const string SE_UI_SWIPE = "SE_UI_SWIPE";

		public const string SE_UI_DOWNLOAD_END = "SE_UI_DOWNLOAD_END_2";

		public const string SE_UI_RECOVERY = "SE_UI_RECOVERY";

		public const string SE_UI_DIALOG_OPEN_SIDE = "SE_UI_DIALOG_OPEN_SIDE";

		public const string SE_SUBWINDOW_OPEN = "SE_SUBWINDOW_OPEN";

		public const string SE_SUBWINDOW_CLOSE = "SE_SUBWINDOW_CLOSE";

		public const string SE_AREA_CRYSTAL = "SE_AREA_CRYSTAL";

		public const string SE_STORY_RELEASE = "SE_STORY_RELEASE";

		public const string SE_UI_SCROLL = "SE_UI_SCROLL";

		public const string SE_VOLCHANGE_SE_UI = "SE_VOLCHANGE_SE_UI";

		public const string SE_VOLCHANGE_VOX_SCENARIO = "SE_VOLCHANGE_VOX_SCENARIO";

		public const string SE_VOLCHANGE_VOX_INGAME = "SE_VOLCHANGE_VOX_INGAME";

		public const string SE_VOLCHANGE_SE_INGAME = "SE_VOLCHANGE_SE_INGAME";

		public const string LOGIN_BONUS_TRANSITION = "LOGIN_BONUS_TRANSITION";

		public const string SE_CHALLENGE_UNLOCK = "SE_CHALLENGE_UNLOCK";

		public const string AISAC_LOBBY_AREA_CENTER = "BGM_ZONE_A";

		public const string AISAC_LOBBY_AREA_NORTH = "BGM_ZONE_B";

		public const string AISAC_LOBBY_AREA_NORTH_SCREEN = "BGM_ZONE_B_SCREEN";

		public const string AISAC_LOBBY_AREA_EAST = "BGM_ZONE_C";

		public const string AISAC_LOBBY_AREA_SOUTH_EAST = "BGM_ZONE_D";

		public const string AISAC_LOBBY_AREA_SOUTH_WEST = "BGM_ZONE_E";

		public const string AISAC_LOBBY_AREA_WEST = "BGM_ZONE_F";

		public const string SE_VL_FOUNTAIN_WALK = "SE_VL_FOUNTAIN_WALK";

		public const string SE_VL_FOUNTAIN_BIG = "SE_VL_FOUNTAIN_BIG";

		public const string SE_VL_FOUNTAIN_SMALL = "SE_VL_FOUNTAIN_SMALL";

		public const string SE_VL_JUMP = "SE_VL_JUMP";

		public const string SE_VL_CLOCK_MINUTE = "SE_VL_CLOCK_MINUTE";

		public const string SE_VL_CLOCK_HOUR = "SE_VL_CLOCK_HOUR";

		public const string SE_UI_MATCH_START = "SE_UI_MATCH_START";

		public const string SE_UI_MATCH_BONUS = "SE_UI_MATCH_BONUS";

		public const string SE_UI_MATCH_DECIDED_01 = "SE_UI_MATCH_DECIDED_01";

		public const string SE_UI_MATCH_DECIDED_02 = "SE_UI_MATCH_DECIDED_02";

		public const string SE_UI_MATCH_DECIDED_03 = "SE_UI_MATCH_DECIDED_03";

		public const string SE_UI_MATCH_SPECIAL_01 = "SE_UI_MATCH_SPECIAL_01";

		public const string SE_UI_MATCH_SPECIAL_02 = "SE_UI_MATCH_SPECIAL_02";

		public const string SE_UI_MATCH_TEAMNAME = "SE_UI_MATCH_TEAMNAME";

		public const string SE_UI_MATCH_RESULT_MEMBERS = "SE_UI_MATCH_RESULT_MEMBERS";

		public const string SE_UI_MATCH_RESULT_LOSE = "SE_UI_MATCH_RESULT_LOSE_2";

		public const string SE_UI_MATCH_RESULT_WIN = "SE_UI_MATCH_RESULT_WIN_2";

		public const string SE_UI_MATCH_RESULT_DRAW = "SE_UI_MATCH_RESULT_DRAW_2";

		public const string SE_UI_RANK_CLASS_APPEAR = "SE_UI_RANK_CLASS_APPEAR";

		public const string SE_UI_MATCH_RESULT_POINT = "SE_UI_MATCH_RESULT_POINT";

		public const string SE_UI_MATCH_RESULT_GAGEUP = "SE_UI_MATCH_RESULT_GAGEUP_2";

		public const string SE_UI_MATCH_RECORD_DRAW = "SE_UI_MATCH_RECORD_DRAW";

		public const string SE_UI_MATCH_RECORD_DRAW_SKIP = "SE_UI_MATCH_RECORD_DRAW_SKIP";

		public const string SE_UI_MATCH_RECORD_WIN = "SE_UI_CHEERFUL_RESULT_INTERIM_1";

		public const string SE_UI_MATCH_RECORD_WIN_SKIP = "SE_UI_CHEERFUL_RESULT_INTERIM_2";

		public const string SE_UI_MATCH_RECORD_FINAL = "SE_UI_CHEERFUL_RESULT_FINAL_1";

		public const string SE_UI_MATCH_RECORD_FINAL_SKIP = "SE_UI_CHEERFUL_RESULT_FINAL_2";

		public const string SE_UI_LAYER_ADD = "SE_UI_LAYER_ADD";

		public const string SE_UI_LAYER_DELETE = "SE_UI_LAYER_DELETE";

		public const string SE_UI_BLANK = "SE_UI_BLANK";

		public const string CATEGORY_SE_UI = "SE_UI";

		public const string CATEGORY_SE_SL = "SE_SL";

		public const string CATEGORY_SE_SL_CALL = "SE_SL_CALL";

		public const string SE_UI_COLLECTION_BOX = "SE_UI_COLLECTION_BOX";

		public const string SE_UI_COLLECTION_SINGLE = "SE_UI_COLLECTION_SINGLE";

		public const string SE_UI_COLLECTION_10SHOTS = "SE_UI_COLLECTION_10SHOTS";

		public const string SE_UI_COLLECTION_10SHOTS_SKIP = "SE_UI_COLLECTION_10SHOTS_SKIP";

		public const string SE_UI_RANK_MATCHUP = "SE_UI_RANK_MATCHUP";

		public const string SE_UI_RANK_CLASSPOINT_UP = "SE_UI_RANK_CLASSPOINT_UP";

		public const string SE_UI_RANK_CLASSPOINT_DOWN = "SE_UI_RANK_CLASSPOINT_DOWN";

		public const string SE_UI_RANK_CLASS_UP = "SE_UI_RANK_CLASS_UP";

		public const string SE_UI_RANK_CLASS_DOWN = "SE_UI_RANK_CLASS_DOWN";

		public const string SE_UI_RANK_RANK_DOWN = "SE_UI_RANK_RANK_DOWN";

		public const string SE_UI_RANK_GAUGE_DOWN = "SE_UI_RANK_GAUGE_DOWN";

		public const string SE_UI_RANK_GAUGE_MAX = "SE_UI_RANK_GAUGE_MAX";

		public const string SE_UI_RANK_RESULT_START_01 = "SE_UI_RANK_RESULT_START_01";

		public const string SE_UI_RANK_RESULT_START_02 = "SE_UI_RANK_RESULT_START_02";

		public const string SE_UI_RANK_RESULT_COUNT_START = "SE_UI_RANK_RESULT_COUNT_START";

		public const string SE_UI_RANK_RESULT_COUNT_STOP = "SE_UI_RANK_RESULT_COUNT_STOP";

		public const string SE_UI_RANK_RESULT_DETAIL = "SE_UI_RANK_RESULT_DETAIL";

		public const string SE_UI_RANK_RANK_UP = "SE_UI_RANK_RANK_UP";

		public const string SE_UI_RANK_STARTRANK = "SE_UI_RANK_STARTRANK";

		public const string SE_UI_RANK_RESULT_START = "SE_UI_RANK_RESULT_START";

		public const string SE_UI_MATCH_RESULT_WIN_2 = "SE_UI_MATCH_RESULT_WIN_2";

		public const string SE_UI_MATCH_RESULT_LOSE_2 = "SE_UI_MATCH_RESULT_LOSE_2";

		public const string SE_UI_MATCH_RESULT_DRAW_2 = "SE_UI_MATCH_RESULT_DRAW_2";

		public const string SE_UI_RANK_RESULT_DETAIL_01 = "SE_UI_RANK_RESULT_DETAIL_01";

		public const string SE_UI_RANK_RESULT_DETAIL_02 = "SE_UI_RANK_RESULT_DETAIL_02";

		public const string BGM_GACHA_CONTROL_NAME = "VOL_BGM_GACHA";

		public const string BGM_GACHA_SCENE_CONTROL_NAME = "BGM_GACHA_SCENE";

		public const string SE_MUSIC_DECIDE = "SE_MUSIC_DECIDE";

		public const string SE_MUSIC_TRANSITION = "SE_MUSIC_TRANSITION";

		public const string SE_ID_NUMBER_BASE = "SE_ID_NUMBER_";

		public const string SE_ID_NUMBER_BACK = "SE_ID_NUMBER_BACK";

		public const string SE_AREA_TRANSITION_MEMORY = "SE_AREA_TRANSITION_MEMORY";

		public static string SE_GAUGE_COUNT = "SE_GAUGE_COUNT";

		public static string SE_AREA_SELECT_OPEN = "SE_AREA_SELECT_OPEN";

		public static string SE_AREA_SELECT_CLOSE = "SE_AREA_SELECT_CLOSE";

		public static string SE_AREA_SELECT_UNLOCK = "SE_AREA_SELECT_UNLOCK";

		public const string BGM_VERTICAL = "BGM_VERTICAL";

		public const string SE_STAMP = "SE_STAMP";

		public const string SE_STAMP_ITEMGET = "SE_STAMP_ITEMGET";

		private const int MAX_LOBBY_PIANO_OCTAVES = 3;

		private const string SE_LOBBY_PIANO = "SE_VL_PIANO_{0}_{1}";

		private static readonly string[,] SeLobbyPianos = InitializeSeLobbyPianos();

		public const string BGM_SCORE_MAKER = "BGM_SCORE_MAKER";

		public const string SE_SCORE_NOTES_SET = "SE_SCORE_NOTES_SET";

		public const string SE_SCORE_NOTES_MOVE = "SE_SCORE_NOTES_MOVE";

		public const string SE_SCORE_NOTES_EXTEND = "SE_SCORE_NOTES_EXTEND";

		public const string SE_SCORE_NOTES_SHRINK = "SE_SCORE_NOTES_SHRINK";

		public const string SE_SCORE_NOTES_DELETE = "SE_SCORE_NOTES_DELETE";

		public const string SE_SCORE_MAKER_TRANSITION_TO_INGAME = "SE_OPEN_PLAYLIST";

		public const string SE_SCORE_NOTES_CHOICE = "SE_SCORE_NOTES_CHOICE";

		public const string BGM_ASSET_BUNDLE_NAME_SCORE_MAKER = "bgm_score_maker";

		public const string SE_SCORE_BOOKMARK = "SE_SCORE_FAVO";

		public const string SE_SCORE_REVIEW = "SE_SCORE_GOOD";

		public static TitleCallValues DefaultTitleCallValue => TitleCallValues.system_title_shuffle_2026;

		public static string GetRoomIdNumberSEName(string number)
		{
			return "SE_ID_NUMBER_" + number;
		}

		private static string[,] InitializeSeLobbyPianos()
		{
			string[,] array = new string[3, 12];
			if (array.GetLength(0) >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					if (array.GetLength(1) >= 1)
					{
						int num3 = 0;
						long num4 = 0L;
						while (true)
						{
							string text = $"SE_VL_PIANO_{num + 1}_{(LobbyPianoNoteType)num3}";
							if ((uint)num2 >= (uint)array.GetLength(0))
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if ((uint)num4 >= (uint)array.GetLength(1))
							{
								throw new global::System.IndexOutOfRangeException();
							}
							array[num, num3] = text;
							if (num4 + 1L >= array.GetLength(1))
							{
								break;
							}
							num3++;
							num4++;
						}
					}
					if (num2 + 1L >= array.GetLength(0))
					{
						break;
					}
					num++;
					num2++;
				}
				return array;
			}
			return array;
		}

		public static string GetLobbyPianoSE(int octave, LobbyPianoNoteType type)
		{
			if (octave + -1 >= 0)
			{
				if (octave + -1 >= SeLobbyPianos.GetLength(0))
				{
					global::UnityEngine.Debug.LogError("未定義のオクターブが指定されました");
					return string.Empty;
				}
				return SeLobbyPianos[octave + -1, (int)type];
			}
			global::UnityEngine.Debug.LogError("未定義のオクターブが指定されました");
			return string.Empty;
		}

		public static string GetLobbyScreenMusicCueName(string baseCueName)
		{
			return baseCueName + "_SCREEN";
		}
	}
}
