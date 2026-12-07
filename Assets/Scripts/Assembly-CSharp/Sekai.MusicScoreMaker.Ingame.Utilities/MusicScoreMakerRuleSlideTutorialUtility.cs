namespace Sekai.MusicScoreMaker.Ingame.Utilities
{
	public static class MusicScoreMakerRuleSlideTutorialUtility
	{
		public static bool TryShowTutorialSlideIfFirstTime(string topicKey)
		{
			string ruleSlideType = GetRuleSlideType(topicKey);
			if (string.IsNullOrEmpty(ruleSlideType))
			{
				return false;
			}
			return global::Sekai.TutorialUtility.ShowTutorialSlideByType(ruleSlideType, null);
		}

		public static string GetRuleSlideType(string topicKey)
		{
			object result;
			switch (topicKey)
			{
			case "enter":
				return "MUSIC_SCORE_MAKER_INGAME_ENTER";
			case "long":
				return "MUSIC_SCORE_MAKER_INGAME_LONG";
			case "copy":
				return "MUSIC_SCORE_MAKER_INGAME_COPY";
			case "bpm":
				return "MUSIC_SCORE_MAKER_INGAME_BPM";
			case "error":
				result = "MUSIC_SCORE_MAKER_INGAME_ERROR";
				break;
			default:
				result = null;
				break;
			}
			return (string)result;
		}
	}
}
