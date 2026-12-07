using System.Globalization;
using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterIngameJudgeFrame : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("ingameNoteType")]
		public string ingameNoteType;

		[global::MessagePack.KeyAttribute("perfectBefore")]
		public float perfectBefore;

		[global::MessagePack.KeyAttribute("perfectAfter")]
		public float perfectAfter;

		[global::MessagePack.KeyAttribute("greatBefore")]
		public float greatBefore;

		[global::MessagePack.KeyAttribute("greatAfter")]
		public float greatAfter;

		[global::MessagePack.KeyAttribute("goodBefore")]
		public float goodBefore;

		[global::MessagePack.KeyAttribute("goodAfter")]
		public float goodAfter;

		[global::MessagePack.KeyAttribute("badBefore")]
		public float badBefore;

		[global::MessagePack.KeyAttribute("badAfter")]
		public float badAfter;

		[global::MessagePack.IgnoreMemberAttribute]
		public JudgeFrameType NoteType { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public float PerfectBeforeJudgeTime { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public float PerfectAfterJudgeTime { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public float GreatBeforeJudgeTime { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public float GreatAfterJudgeTime { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public float GoodBeforeJudgeTime { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public float GoodAfterJudgeTime { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public float BadBeforeJudgeTime { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public float BadAfterJudgeTime { get; private set; }

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			JudgeFrameType judgeFrameType = global::System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(ingameNoteType).TryGetEnum<JudgeFrameType>();
			float num = perfectBefore;
			float num2 = perfectAfter;
			float num3 = greatBefore;
			float num4 = greatAfter;
			float num5 = goodBefore;
			float num6 = goodAfter;
			float num7 = badBefore;
			float num8 = badAfter;
			NoteType = judgeFrameType;
			PerfectBeforeJudgeTime = num * (1f / 60f);
			PerfectAfterJudgeTime = num2 * (1f / 60f);
			GreatBeforeJudgeTime = num3 * (1f / 60f);
			GreatAfterJudgeTime = num4 * (1f / 60f);
			GoodBeforeJudgeTime = num5 * (1f / 60f);
			GoodAfterJudgeTime = num6 * (1f / 60f);
			BadBeforeJudgeTime = num7 * (1f / 60f);
			BadAfterJudgeTime = num8 * (1f / 60f);
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
