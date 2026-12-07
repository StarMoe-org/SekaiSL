using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterIngameNotes : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		public const string INGAME_NOTE_TYPE_NORMAL = "normal";

		public const string INGAME_NOTE_TYPE_LONG = "long";

		public const string INGAME_NOTE_TYPE_LONG_MID = "long_mid";

		public const string INGAME_NOTE_TYPE_LONG_COMBO_AUTO = "long_combo_auto";

		public const string INGAME_NOTE_TYPE_FLICK = "flick";

		public const string INGAME_NOTE_TYPE_NORMAL_CRITICAL = "normal_critical";

		public const string INGAME_NOTE_TYPE_LONG_CRITICAL = "long_critical";

		public const string INGAME_NOTE_TYPE_LONG_MID_CRITICAL = "long_mid_critical";

		public const string INGAME_NOTE_TYPE_FLICK_CRITICAL = "flick_critical";

		public const string INGAME_NOTE_TYPE_FRICTION = "friction";

		public const string INGAME_NOTE_TYPE_FRICTION_CRITICAL = "friction_critical";

		public const string INGAME_NOTE_TYPE_FRICTION_FLICK = "friction_flick";

		public const string INGAME_NOTE_TYPE_FRICTION_FLICK_CRITICAL = "friction_flick_critical";

		public const string INGAME_NOTE_TYPE_FRICTION_LONG = "friction_long";

		public const string INGAME_NOTE_TYPE_FRICTION_LONG_CRITICAL = "friction_long_critical";

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("ingameNoteType")]
		public string ingameNoteType;

		[global::MessagePack.KeyAttribute("scoreCoefficient")]
		public float scoreCoefficient;

		[global::MessagePack.KeyAttribute("damageBad")]
		public int damageBad;

		[global::MessagePack.KeyAttribute("damageMiss")]
		public int damageMiss;

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
