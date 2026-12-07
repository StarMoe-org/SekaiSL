using System;
using System.Collections.Generic;
using CP;

using UnityEngine;
using uPalette.Generated;
using uPalette.Runtime.Core;

namespace Sekai
{
	public static class ColorUtility
	{
		public enum RGBA
		{
			R,
			G,
			B,
			A
		}

		public const string FONT_COLOR_CODE_ORANGE_LITE = "#ffffee";

		public const string FONT_COLOR_CODE_GRAY = "#b0bdc8";

		public const string FONT_COLOR_CODE_DARK_GRAY = "#7e7e7e";

		public const string FONT_COLOR_CODE_DISABLE = "#7f7f90";

		public const string FONT_COLOR_CODE_DISABLE_MUSIC_SELECT = "#ccccdd";

		public const string FONT_COLOR_CODE_ORANGE = "#ffbb00";

		public const string COLOR_CODE_NAVY = "#444466";

		public const string COLOR_CODE_PINK = "#ff55AA";

		public const string COLOR_CODE_GREEN = "#00CCBB";

		public const string COLOR_CODE_GRAY = "#8888AA";

		public const string COLOR_CODE_FAST = "#55AAFF";

		public const string COLOR_CODE_LATE = "#FF5588";

		public const string INGAME_COLOR_CODE_GREEN = "#11DD88";

		public const string INGAME_COLOR_CODE_PURPLE = "#CCCCEE";

		public const string INGAME_COLOR_CODE_BLACK = "#444466";

		public const string INGAME_COLOR_CODE_WHITE = "#ffffff";

		public const string INGAME_COLOR_CODE_CLEAR = "#ffffff00";

		public const string RANK_LIVE_NOT_READY_COLOR_CODE = "#8888AA";

		public const string RANK_LIVE_MUSIC_ANNOUNCE_DIFFICULTY_DEFAULT = "#91A2AF";

		public const string CHALLENGE_LIVE_GAUGE_COLOR_NORMAL = "#00CCBB";

		public const string CHALLENGE_LIVE_GAUGE_COLOR_EX = "#FFBB00";

		public const string NORMAL_CHARACTER_MISSION_GAUGE_COLOR_CODE = "#00CCBB";

		public const string EX_CHARACTER_MISSION_GAUGE_COLOR_CODE = "#FFBB00";

		public const string NORMAL_CHARACTER_MISSION_PROGRESS_TEXT_COLOR_CODE = "#00CCBB";

		public const string EX_CHARACTER_MISSION_PROGRESS_TEXT_COLOR_CODE = "#FFAE00";

		public const string VIRTUAL_LIVE_FONT_COLOR_CODE_OWN_NAME = "#ffdd55";

		public const string VIRTUAL_LIVE_FONT_COLOR_CODE_OTHER_NAME = "#ddddee";

		public static readonly string VIRTUAL_LIVE_AVATOR_FONT_COLOR_MINE = PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.text_gn);

		public static readonly string VIRTUAL_LIVE_AVATOR_FONT_COLOR_FRIEND = PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.base_pk);

		public static readonly string VIRTUAL_LIVE_AVATOR_FONT_COLOR_OTHER = PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.text_wh);

		public const string VIRTUAL_LIVE_CHEER_GAUGE_NORMAL_COLOR = "#00ccbb";

		public const string VIRTUAL_LIVE_CHEER_GAUGE_MAX_COLOR = "#ffbb00";

		public const string GENDER_MALE_COLOR_CODE = "#4d9bf5";

		public const string GENDER_FEMALE_COLOR_CODE = "#ffa2c1";

		public static readonly global::UnityEngine.Color FONT_COLOR_PINK = Create(PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.text_pk));

		public static readonly global::UnityEngine.Color FONT_COLOR_PINK2 = Create(PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.text_rd));

		public static readonly global::UnityEngine.Color FONT_COLOR_BLACK = Create(PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.text_dbl));

		public static readonly global::UnityEngine.Color FONT_COLOR_WHITE = Create(PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.text_wh));

		public static readonly global::UnityEngine.Color FONT_COLOR_DGR_ALPHA_50 = Create(PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.text_dgr_a50));

		public static readonly global::UnityEngine.Color FONT_COLOR_WHITE_ALPHA_30 = Create(PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.text_wh_a30));

		public static readonly global::UnityEngine.Color FONT_COLOR_DISABLE = Create("#7f7f90");

		public static readonly global::UnityEngine.Color FONT_COLOR_DISABLE_MUSIC_SELECT = Create("#ccccdd");

		public static readonly global::UnityEngine.Color FONT_COLOR_GRAY = Create("#b0bdc8");

		public static readonly global::UnityEngine.Color FONT_COLOR_DARK_GRAY = Create("#7e7e7e");

		public static readonly global::UnityEngine.Color BLACK_ALPHA_0 = default;

		public static readonly global::UnityEngine.Color BLACK_ALPHA_HALF = new global::UnityEngine.Color
		{
			a = 0.5f
		};

		public static readonly global::UnityEngine.Color BLACK_ALPHA_1 = new global::UnityEngine.Color
		{
			a = 1f
		};

		public static readonly global::UnityEngine.Color WHITE_ALPHA_0 = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f
		};

		public static readonly global::UnityEngine.Color WHITE_ALPHA_HALF = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 0.5f
		};

		public static readonly global::UnityEngine.Color WHITE_ALPHA_1 = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		public static readonly global::UnityEngine.Color SEKAI_BLACK_ALPHA_0 = new global::UnityEngine.Color
		{
			r = 0.2666667f,
			g = 0.2666667f,
			b = 0.4f
		};

		public static readonly global::UnityEngine.Color SEKAI_BLACK_ALPHA_HALF = new global::UnityEngine.Color
		{
			r = 0.2666667f,
			g = 0.2666667f,
			b = 0.4f,
			a = 0.5f
		};

		public static readonly global::UnityEngine.Color SEKAI_BLACK_ALPHA_1 = new global::UnityEngine.Color
		{
			r = 0.2666667f,
			g = 0.2666667f,
			b = 0.4f,
			a = 1f
		};

		public static readonly global::UnityEngine.Color COLOR_BASE_WH = Create(PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.base_wh));

		public static readonly global::UnityEngine.Color COLOR_BASE_DBL = Create(PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.base_dbl));

		public static readonly global::UnityEngine.Color COLOR_BASE_DBL_ALPHA_50 = Create(PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.base_dbl_a50));

		public static readonly global::UnityEngine.Color COLOR_BASE_DBL_ALPHA_30 = Create(PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.base_dbl_a30));

		public static readonly global::UnityEngine.Color COLOR_BASE_LGR = Create(PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.base_lgr));

		public static readonly global::UnityEngine.Color COLOR_BASE_BGR = Create(PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.base_bgr));

		public static readonly global::UnityEngine.Color COLOR_BASE_GN = Create(PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.base_gn));

		public static readonly global::UnityEngine.Color COLOR_BASE_PK = Create(PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.base_pk));

		public static readonly global::UnityEngine.Color COLOR_TAP_WH_1 = Create(PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.tap_wh_1));

		public static readonly global::UnityEngine.Color COLOR_TAP_GN_1 = Create(PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.tap_gn_1));

		public static readonly global::UnityEngine.Color COLOR_TAP_GN_2 = Create(PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.tap_gn_2));

		public static readonly global::UnityEngine.Color COLOR_TAP_GN_3 = Create(PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.tap_gn_3));

		public static readonly global::UnityEngine.Color COLOR_TAP_GN_4 = Create(PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.tap_gn_4));

		public static readonly global::UnityEngine.Color COLOR_DISABLE_ALPHA_50 = Create(PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.disable_a50));

		public static readonly global::UnityEngine.Color COLOR_NAVY = Create("#444466");

		public static readonly global::UnityEngine.Color COLOR_PINK = Create("#ff55AA");

		public static readonly global::UnityEngine.Color COLOR_GREEN = Create("#00CCBB");

		public static readonly global::UnityEngine.Color COLOR_GRAY = Create("#8888AA");

		public static readonly global::UnityEngine.Color COLOR_FAST = Create("#55AAFF");

		public static readonly global::UnityEngine.Color COLOR_LATE = Create("#FF5588");

		public static readonly global::UnityEngine.Color COLOR_GRAY_NOT_READY = Create("#8888AA");

		public static readonly global::UnityEngine.Color RANK_LIVE_MUSIC_ANNOUNCE_DIFFICULTY_DEFAULT_COLOR = Create("#91A2AF");

		public static readonly global::UnityEngine.Color CHALLENGE_LIVE_GAUGE_NORMAL = Create("#00CCBB");

		public static readonly global::UnityEngine.Color CHALLENGE_LIVE_GAUGE_EX = Create("#FFBB00");

		public static readonly global::UnityEngine.Color VIRTUAL_LIVE_CHEER_GAUGE_NORMAL = Create("#00ccbb");

		public static readonly global::UnityEngine.Color VIRTUAL_LIVE_CHEER_GAUGE_MAX = Create("#ffbb00");

		public static readonly global::UnityEngine.Color NORMAL_CHARACTER_MISSION_GAUGE_COLOR = Create("#00CCBB");

		public static readonly global::UnityEngine.Color EX_CHARACTER_MISSION_GAUGE_COLOR = Create("#FFBB00");

		public static readonly global::UnityEngine.Color NORMAL_CHARACTER_MISSION_PROGRESS_TEXT_COLOR = Create("#00CCBB");

		public static readonly global::UnityEngine.Color EX_CHARACTER_MISSION_PROGRESS_TEXT_COLOR = Create("#FFAE00");

		public static readonly global::UnityEngine.Color INVITE_COLOR_MULTI_LIVE = Create("#FF77CC");

		public static readonly global::UnityEngine.Color INVITE_COLOR_CHEERFUL_LIVE = Create("#FFA48F");

		public static readonly global::UnityEngine.Color INVITE_COLOR_VIRTUAL_LIVE = Create("#FBDD8A");

		public static readonly global::UnityEngine.Color INVITE_COLOR_CONNECT_LIVE = Create("#FBDD8A");

		public static readonly global::UnityEngine.Color RANK_COLOR_D = Create("#73ffcc");

		public static readonly global::UnityEngine.Color RANK_COLOR_C = Create("#55fdf7");

		public static readonly global::UnityEngine.Color RANK_COLOR_B = Create("#78adff");

		public static readonly global::UnityEngine.Color RANK_COLOR_A = Create("#e18aff");

		public static readonly global::UnityEngine.Color RANK_COLOR_S = Create("#FF8ec6");

		public static readonly global::UnityEngine.Color COLORFUL_PASS_VIRTUAL_LIVE_BASE = Create("#FFFFCC");

		public static readonly global::UnityEngine.Color GENDER_MALE_COLOR = Create("#4d9bf5");

		public static readonly global::UnityEngine.Color GENDER_FEMALE_COLOR = Create("#ffa2c1");

		public static readonly global::UnityEngine.Color CHARACTER_SELECT_CELL_DISABLE = Create("#8C8CA2");

		public static readonly global::UnityEngine.Color POSITIVE_VALUE_COLOR = Create(PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.text_pk));

		public static readonly global::UnityEngine.Color NEGATIVE_VALUE_COLOR = Create(PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.text_lbl));

		private static readonly global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Color> CHARACTER_COLORS = new global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Color>
		{
			{
				1,
				Create("#33aaee")
			},
			{
				2,
				Create("#ffdd44")
			},
			{
				3,
				Create("#ee6666")
			},
			{
				4,
				Create("#bbdd22")
			},
			{
				5,
				Create("#ffccaa")
			},
			{
				6,
				Create("#99ccff")
			},
			{
				7,
				Create("#ffaacc")
			},
			{
				8,
				Create("#99eedd")
			},
			{
				9,
				Create("#ff6699")
			},
			{
				10,
				Create("#00bbdd")
			},
			{
				11,
				Create("#ff7722")
			},
			{
				12,
				Create("#0077dd")
			},
			{
				13,
				Create("#ffbb00")
			},
			{
				14,
				Create("#ff66bb")
			},
			{
				15,
				Create("#33dd99")
			},
			{
				16,
				Create("#bb88ee")
			},
			{
				17,
				Create("#bb6688")
			},
			{
				18,
				Create("#8888cc")
			},
			{
				19,
				Create("#ccaa88")
			},
			{
				20,
				Create("#ddaacc")
			},
			{
				21,
				Create("#33ccbb")
			},
			{
				22,
				Create("#ffcc11")
			},
			{
				23,
				Create("#ffee11")
			},
			{
				24,
				Create("#ffbbcc")
			},
			{
				25,
				Create("#dd4444")
			},
			{
				26,
				Create("#3366cc")
			}
		};

		public static readonly global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, global::UnityEngine.Color> UNIT_SHADOW_COLORS = new global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, global::UnityEngine.Color>
		{
			{
				UnitType.light_sound,
				Create("#4455DD")
			},
			{
				UnitType.idol,
				Create("#88DD44")
			},
			{
				UnitType.street,
				Create("#EE1166")
			},
			{
				UnitType.theme_park,
				Create("#FF9900")
			},
			{
				UnitType.school_refusal,
				Create("#884499")
			},
			{
				UnitType.piapro,
				Create("#AAAAAA")
			}
		};

		private const int STAGE_FIRST_START = 1;

		private const int STAGE_SECOND_START = 11;

		private const int STAGE_THIRD_START = 16;

		private const int STAGE_FOURTH_START = 21;

		private const int STAGE_FIFTH_START = 101;

		public static global::UnityEngine.Color Create(int r, int g, int b, int a = 255)
		{
			return new global::UnityEngine.Color
			{
				r = (float)r / 255f,
				g = (float)g / 255f,
				b = (float)b / 255f,
				a = (float)a / 255f
			};
		}

		public static global::UnityEngine.Color Create(string code)
		{
			if (!UnityEngine.ColorUtility.TryParseHtmlString(code, out var color))
			{
				global::CP.LogUtility.LogError("Unknown color code... " + code);
			}
			return color;
		}

		public static global::UnityEngine.Color Create(string code, float alpha)
		{
			if (!UnityEngine.ColorUtility.TryParseHtmlString(code, out var color))
			{
				global::CP.LogUtility.LogError("Unknown color code... " + code);
			}
			return new global::UnityEngine.Color
			{
				r = color.r,
				g = color.g,
				b = color.b,
				a = alpha
			};
		}

		public static string ToColorCode(int r, int g, int b, int a = 255)
		{
			return "#" + UnityEngine.ColorUtility.ToHtmlStringRGBA(new global::UnityEngine.Color
			{
				r = (float)r / 255f,
				g = (float)g / 255f,
				b = (float)b / 255f,
				a = (float)a / 255f
			});
		}

		public static string ToColorCode(global::UnityEngine.Color color)
		{
			return "#" + UnityEngine.ColorUtility.ToHtmlStringRGBA(color);
		}

		public static global::UnityEngine.Color GetDifficultyColor(MusicDifficulty difficulty)
		{
			return GetDifficultyColor(MusicUtility.GetDifficultyString(difficulty));
		}

		public static global::UnityEngine.Color GetDifficultyColor(string difficulty)
		{
			if (global::uPalette.Runtime.Core.PaletteStore.Instance is null)
			{
				throw new global::System.NullReferenceException();
			}
			string text = difficulty.ToUpper();
			uint num = _003CPrivateImplementationDetails_003E.ComputeStringHash(text);
			global::uPalette.Generated.ColorEntry entry;
			if (num <= 1009949074)
			{
				if (num != 182292129)
				{
					if (num != 571838684)
					{
						if (num != 1009949074 || !(text == "NORMAL"))
						{
							entry = global::uPalette.Generated.ColorEntry.base_wh;
							return PaletteUtility.GetColor(entry);
						}
						entry = global::uPalette.Generated.ColorEntry.difficulty_normal;
					}
					else
					{
						if (!(text == "HARD"))
						{
							entry = global::uPalette.Generated.ColorEntry.base_wh;
							return PaletteUtility.GetColor(entry);
						}
						entry = global::uPalette.Generated.ColorEntry.difficulty_hard;
					}
				}
				else
				{
					if (!(text == "APPEND"))
					{
						entry = global::uPalette.Generated.ColorEntry.base_wh;
						return PaletteUtility.GetColor(entry);
					}
					entry = global::uPalette.Generated.ColorEntry.difficulty_append;
				}
			}
			else if (num <= 1932136219)
			{
				if (num != 1212145585)
				{
					if (num != 1932136219 || !(text == "NONE"))
					{
						entry = global::uPalette.Generated.ColorEntry.base_wh;
						return PaletteUtility.GetColor(entry);
					}
					entry = global::uPalette.Generated.ColorEntry.difficulty_none;
				}
				else
				{
					if (!(text == "EXPERT"))
					{
						entry = global::uPalette.Generated.ColorEntry.base_wh;
						return PaletteUtility.GetColor(entry);
					}
					entry = global::uPalette.Generated.ColorEntry.difficulty_expert;
				}
			}
			else if (num != 2926532507u)
			{
				if (num != 1981283059 || !(text == "MASTER"))
				{
					entry = global::uPalette.Generated.ColorEntry.base_wh;
					return PaletteUtility.GetColor(entry);
				}
				entry = global::uPalette.Generated.ColorEntry.difficulty_master;
			}
			else
			{
				if (!(text == "EASY"))
				{
					entry = global::uPalette.Generated.ColorEntry.base_wh;
					return PaletteUtility.GetColor(entry);
				}
				entry = global::uPalette.Generated.ColorEntry.difficulty_easy;
			}
			return PaletteUtility.GetColor(entry);
		}

		

		public static global::UnityEngine.Color GetMultiLivePanelPlayerColor(int index)
		{
			return GetMultiLivePlayerColor(index, thumnailFlag: false);
		}

		

		public static global::UnityEngine.Color GetRankLiveThumbnailPlayerColor(long userId)
		{
			return PaletteUtility.GetColor((global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.userId == userId) ? global::uPalette.Generated.ColorEntry.live_you : global::uPalette.Generated.ColorEntry.live_rival);
		}

		public static global::UnityEngine.Color GetRankLiveThumbnailPlayerColor(bool own)
		{
			return PaletteUtility.GetColor(own ? global::uPalette.Generated.ColorEntry.live_you : global::uPalette.Generated.ColorEntry.live_rival);
		}

		public static global::UnityEngine.Color GetMultiLiveThumbnailPlayerColor(int playerIndex)
		{
			int index;
			bool thumnailFlag;
			if ((uint)playerIndex >> 31 << 31 != 0)
			{
				index = -1;
				thumnailFlag = false;
			}
			else
			{
				index = playerIndex;
				thumnailFlag = true;
			}
			return GetMultiLivePlayerColor(index, thumnailFlag);
		}

		public static global::UnityEngine.Color GetMultiLivePlayerColor(int index, bool thumnailFlag = true)
		{
			if (global::uPalette.Runtime.Core.PaletteStore.Instance is null)
			{
				throw new global::System.NullReferenceException();
			}
			return PaletteUtility.GetColor(((uint)index < 5u) ? ((global::uPalette.Generated.ColorEntry)(index + 22)) : ((!thumnailFlag) ? global::uPalette.Generated.ColorEntry.text_dbl : global::uPalette.Generated.ColorEntry.player_none));
		}

		public static global::UnityEngine.Color[] GetPlayerColorList()
		{
			return new global::UnityEngine.Color[5]
			{
				PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.player_1),
				PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.player_2),
				PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.player_3),
				PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.player_4),
				PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.player_5)
			};
		}

		public static global::UnityEngine.Color GetScoreRankColor(ScoreRank rank)
		{
			return GetScoreRankColor((int)rank);
		}

		public static global::UnityEngine.Color GetScoreRankColor(int index)
		{
			float r;
			float g;
			float b;
			float a;
			if ((uint)index <= 4u)
			{
				switch (index)
				{
				case 4:
					r = RANK_COLOR_D.r;
					g = RANK_COLOR_D.g;
					b = RANK_COLOR_D.b;
					a = RANK_COLOR_D.a;
					break;
				case 3:
					r = RANK_COLOR_C.r;
					g = RANK_COLOR_C.g;
					b = RANK_COLOR_C.b;
					a = RANK_COLOR_C.a;
					break;
				case 2:
					r = RANK_COLOR_B.r;
					g = RANK_COLOR_B.g;
					b = RANK_COLOR_B.b;
					a = RANK_COLOR_B.a;
					break;
				case 1:
					r = RANK_COLOR_A.r;
					g = RANK_COLOR_A.g;
					b = RANK_COLOR_A.b;
					a = RANK_COLOR_A.a;
					break;
				default:
					r = RANK_COLOR_S.r;
					g = RANK_COLOR_S.g;
					b = RANK_COLOR_S.b;
					a = RANK_COLOR_S.a;
					break;
				}
			}
			else
			{
				r = 1f;
				g = 1f;
				b = 1f;
				a = 1f;
			}
			return new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			};
		}

		public static global::UnityEngine.Color GetCharacterColor(int characterId)
		{
			bool flag = CHARACTER_COLORS.TryGetValue(characterId, out var value);
			return value;
		}

		public static global::UnityEngine.Color GetExchangeTextColor(int haveCount, int totalCost)
		{
			return GetExchangeTextColor(haveCount >= totalCost);
		}

		public static global::UnityEngine.Color GetExchangeTextColor(bool canExchange)
		{
			global::UnityEngine.Color cOLOR_NAVY = COLOR_NAVY;
			global::UnityEngine.Color fONT_COLOR_PINK = FONT_COLOR_PINK2;
			return (!canExchange) ? fONT_COLOR_PINK : cOLOR_NAVY;
		}

		public static global::UnityEngine.Color SetColor(global::UnityEngine.Color color, RGBA rgba, float value)
		{
			if ((uint)rgba <= 3u)
			{
				float a;
				float r2;
				switch (rgba)
				{
				default:
					a = color.a;
					r2 = value;
					break;
				case RGBA.R:
					a = color.a;
					r2 = value;
					break;
				case RGBA.A:
				{
					float r = color.r;
					a = value;
					r2 = r;
					break;
				}
				case RGBA.B:
					return new global::UnityEngine.Color
					{
						r = color.r,
						g = color.g,
						b = value,
						a = color.a
					};
				case RGBA.G:
					return new global::UnityEngine.Color
					{
						r = color.r,
						g = value,
						b = color.b,
						a = color.a
					};
				}
				return new global::UnityEngine.Color
				{
					r = r2,
					g = color.g,
					b = color.b,
					a = a
				};
			}
			return color;
		}

		public static global::UnityEngine.Color GetChallengeStageColor(int stage, bool isEx = false)
		{
			return PaletteUtility.GetColor(isEx ? global::uPalette.Generated.ColorEntry.challengeStage_6 : (((uint)(stage + -1) < 10u) ? global::uPalette.Generated.ColorEntry.challengeStage_1 : (((uint)(stage + -11) < 5u) ? global::uPalette.Generated.ColorEntry.challengeStage_2 : (((uint)(stage + -16) < 5u) ? global::uPalette.Generated.ColorEntry.challengeStage_3 : (((uint)(stage + -21) < 80u) ? global::uPalette.Generated.ColorEntry.challengeStage_4 : ((stage >= 101) ? global::uPalette.Generated.ColorEntry.challengeStage_5 : global::uPalette.Generated.ColorEntry.challengeStage_1))))));
		}

		public static global::UnityEngine.Color ColorCodeToColor(string colorCode)
		{
			float a;
			float b2;
			float g2;
			float r2;
			if (UnityEngine.ColorUtility.TryParseHtmlString(colorCode, out var color))
			{
				float r = color.r;
				float g = color.g;
				float b = color.b;
				a = color.a;
				b2 = b;
				g2 = g;
				r2 = r;
			}
			else
			{
				r2 = FONT_COLOR_WHITE.r;
				g2 = FONT_COLOR_WHITE.g;
				b2 = FONT_COLOR_WHITE.b;
				a = FONT_COLOR_WHITE.a;
			}
			return new global::UnityEngine.Color
			{
				r = r2,
				g = g2,
				b = b2,
				a = a
			};
		}

		public static global::UnityEngine.Color GetChangedValueTextColor(int current, int changed)
		{
			return GetChangedValueTextColor(current, changed, FONT_COLOR_WHITE);
		}

		public static global::UnityEngine.Color GetChangedValueTextColor(int current, int changed, global::UnityEngine.Color defaultColor)
		{
			float a;
			float b2;
			float g2;
			float r2;
			if (current == changed)
			{
				float r = defaultColor.r;
				float g = defaultColor.g;
				float b = defaultColor.b;
				a = defaultColor.a;
				b2 = b;
				g2 = g;
				r2 = r;
			}
			else if (current < changed)
			{
				r2 = POSITIVE_VALUE_COLOR.r;
				g2 = POSITIVE_VALUE_COLOR.g;
				b2 = POSITIVE_VALUE_COLOR.b;
				a = POSITIVE_VALUE_COLOR.a;
			}
			else
			{
				if (changed >= current)
				{
					_003CPrivateImplementationDetails_003E.ThrowSwitchExpressionException(current);
					throw null;
				}
				r2 = NEGATIVE_VALUE_COLOR.r;
				g2 = NEGATIVE_VALUE_COLOR.g;
				b2 = NEGATIVE_VALUE_COLOR.b;
				a = NEGATIVE_VALUE_COLOR.a;
			}
			return new global::UnityEngine.Color
			{
				r = r2,
				g = g2,
				b = b2,
				a = a
			};
		}

		public static global::UnityEngine.Color GetChangedValueTextColor(float current, float changed, global::UnityEngine.Color defaultColor)
		{
			float r;
			float g;
			float b;
			float a;
			if (current < changed)
			{
				r = POSITIVE_VALUE_COLOR.r;
				g = POSITIVE_VALUE_COLOR.g;
				b = POSITIVE_VALUE_COLOR.b;
				a = POSITIVE_VALUE_COLOR.a;
			}
			else if (!(changed < current))
			{
				float r2 = defaultColor.r;
				float g2 = defaultColor.g;
				float b2 = defaultColor.b;
				a = defaultColor.a;
				b = b2;
				g = g2;
				r = r2;
			}
			else
			{
				r = NEGATIVE_VALUE_COLOR.r;
				g = NEGATIVE_VALUE_COLOR.g;
				b = NEGATIVE_VALUE_COLOR.b;
				a = NEGATIVE_VALUE_COLOR.a;
			}
			return new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			};
		}
	}
}
