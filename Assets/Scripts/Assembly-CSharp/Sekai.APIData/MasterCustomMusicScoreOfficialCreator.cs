using System;
using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterCustomMusicScoreOfficialCreator : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("scoreId")]
		public string scoreId;

		[global::MessagePack.KeyAttribute("customMusicScoreOfficialCreatorProfileId")]
		public int customMusicScoreOfficialCreatorProfileId;

		[global::MessagePack.KeyAttribute("musicId")]
		public int musicId;

		[global::MessagePack.KeyAttribute("musicDifficultyType")]
		public string musicDifficultyType;

		[global::MessagePack.KeyAttribute("playLevel")]
		public int playLevel;

		[global::MessagePack.KeyAttribute("title")]
		public string title;

		[global::MessagePack.KeyAttribute("description")]
		public string description;

		[global::MessagePack.KeyAttribute("tagId1")]
		public int tagId1;

		[global::MessagePack.KeyAttribute("tagId2")]
		public int tagId2;

		[global::MessagePack.KeyAttribute("tagId3")]
		public int tagId3;

		[global::MessagePack.KeyAttribute("isDerivativeAllowed")]
		public bool isDerivativeAllowed;

		[global::MessagePack.KeyAttribute("previewStartTimeSec")]
		public float previewStartTimeSec;

		[global::MessagePack.KeyAttribute("publishedStartAt")]
		public long publishedStartAt;

		[global::MessagePack.KeyAttribute("publishedEndAt")]
		public long publishedEndAt;

		[global::MessagePack.IgnoreMemberAttribute]
		public int[] TagIds { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.MusicDifficulty Difficulty { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>(3);
			int num = tagId1;
			if (num != 0)
			{
				list.Add(num);
			}
			int num2 = tagId2;
			if (num2 != 0)
			{
				list.Add(num2);
			}
			int num3 = tagId3;
			if (num3 != 0)
			{
				list.Add(num3);
			}
			TagIds = list.ToArray();
			Difficulty = (global::System.Enum.TryParse<global::Sekai.MusicDifficulty>(musicDifficultyType, out var result) ? result : global::Sekai.MusicDifficulty.none);
		}
	}
}
