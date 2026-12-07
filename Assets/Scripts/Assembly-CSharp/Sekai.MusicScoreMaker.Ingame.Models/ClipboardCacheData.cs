using System;
using System.Collections.Generic;
using MessagePack;

namespace Sekai.MusicScoreMaker.Ingame.Models
{
	[global::System.SerializableAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class ClipboardCacheData
	{
		[global::MessagePack.KeyAttribute(0)]
		public string Id { get; set; }

		[global::MessagePack.KeyAttribute(1)]
		public global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> CopiedNoteList { get; set; }

		[global::MessagePack.KeyAttribute(2)]
		public global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> CopiedEventDataList { get; set; }

		[global::MessagePack.KeyAttribute(3)]
		public string CreatedAt { get; set; }

		public ClipboardCacheData()
		{
			Id = global::System.Guid.NewGuid().ToString();
			CopiedNoteList = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();
			CopiedEventDataList = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>();
			CreatedAt = global::Sekai.TimeUtility.GetCurrentTime().ToString("yyyy/MM/dd HH:mm:ss");
		}

		public ClipboardCacheData(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> copiedNoteList, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> copiedEventDataList)
		{
			string paramName;
			if (copiedNoteList != null)
			{
				if (copiedEventDataList != null)
				{
					Id = global::System.Guid.NewGuid().ToString();
					CopiedNoteList = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>(copiedNoteList.Count);
					if (copiedNoteList.Count >= 1)
					{
						int num = 0;
						while (true)
						{
							CopiedNoteList.Add(copiedNoteList[num].Clone());
							if (num + 1 >= copiedNoteList.Count)
							{
								break;
							}
							num++;
						}
					}
					CopiedEventDataList = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>(copiedEventDataList.Count);
					if (copiedEventDataList.Count >= 1)
					{
						int num2 = 0;
						while (true)
						{
							CopiedEventDataList.Add(copiedEventDataList[num2].Clone());
							if (num2 + 1 >= copiedEventDataList.Count)
							{
								break;
							}
							num2++;
						}
						CreatedAt = global::Sekai.TimeUtility.GetCurrentTime().ToString("yyyy/MM/dd HH:mm:ss");
					}
					else
					{
						CreatedAt = global::Sekai.TimeUtility.GetCurrentTime().ToString("yyyy/MM/dd HH:mm:ss");
					}
					return;
				}
				paramName = "copiedEventDataList";
			}
			else
			{
				paramName = "copiedNoteList";
			}
			throw new global::System.ArgumentNullException(paramName);
		}
	}
}
