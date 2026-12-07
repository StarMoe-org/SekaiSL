using System.Collections.Generic;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MusicSettingData
	{
		[global::MessagePack.IgnoreMemberAttribute]
		public const int EMPTY_VOCAL_ID = 0;

		[global::MessagePack.IgnoreMemberAttribute]
		public const string EMPTY_CUSTOM_MUSIC_SCORE_ID = "";

		[global::MessagePack.KeyAttribute("VocalId")]
		public int VocalId { get; set; }

		[global::MessagePack.KeyAttribute("CustomMusicScoreIds")]
		public global::System.Collections.Generic.Dictionary<int, string> CustomMusicScoreIds { get; set; }

		public void Init()
		{
			VocalId = 0;
			CustomMusicScoreIds = new global::System.Collections.Generic.Dictionary<int, string>();
		}

		public string GetCustomMusicScoreId(MusicDifficulty difficulty)
		{
			global::System.Collections.Generic.Dictionary<int, string> dictionary = CustomMusicScoreIds;
			if (dictionary != null)
			{
				return dictionary.GetValueOrDefault((int)difficulty, "");
			}
			CustomMusicScoreIds = new global::System.Collections.Generic.Dictionary<int, string>();
			return "";
		}

		public void SetCustomMusicScoreId(MusicDifficulty difficulty, string customMusicScoreId)
		{
			if (CustomMusicScoreIds == null)
			{
				CustomMusicScoreIds = new global::System.Collections.Generic.Dictionary<int, string>();
			}
			bool flag = string.IsNullOrEmpty(customMusicScoreId);
			global::System.Collections.Generic.Dictionary<int, string> dictionary = CustomMusicScoreIds;
			if (flag)
			{
				dictionary.Remove((int)difficulty);
			}
			else
			{
				dictionary[(int)difficulty] = customMusicScoreId;
			}
		}
	}
}
