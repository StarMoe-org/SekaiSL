using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCustomMusicScorePublishRequest
	{
		[global::MessagePack.KeyAttribute("musicId")]
		public int musicId;

		[global::MessagePack.KeyAttribute("customMusicScoreTagIds")]
		public global::System.Collections.Generic.List<int> customMusicScoreTagIds;

		[global::MessagePack.KeyAttribute("musicDifficultyType")]
		public string musicDifficultyType;

		[global::MessagePack.KeyAttribute("playLevel")]
		public int playLevel;

		[global::MessagePack.KeyAttribute("title")]
		public string title;

		[global::MessagePack.KeyAttribute("description")]
		public string description;

		[global::MessagePack.KeyAttribute("userCustomMusicScoreJsonGzipBase64")]
		public string userCustomMusicScoreJsonGzipBase64;

		[global::MessagePack.KeyAttribute("userCustomMusicScorePreviewJsonGzipBase64")]
		public string userCustomMusicScorePreviewJsonGzipBase64;

		[global::MessagePack.KeyAttribute("baseMusicScoreId")]
		public string baseMusicScoreId;

		[global::MessagePack.KeyAttribute("isDerivativeAllowed")]
		public bool isDerivativeAllowed;

		[global::MessagePack.KeyAttribute("previewStartTimeSec")]
		public float previewStartTimeSec;

		[global::MessagePack.KeyAttribute("totalNoteCount")]
		public int totalNoteCount;
	}
}
