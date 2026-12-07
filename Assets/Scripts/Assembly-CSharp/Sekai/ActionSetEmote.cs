using System;

namespace Sekai
{
	[global::System.SerializableAttribute]
	public class ActionSetEmote
	{
		public enum EmoteType
		{
			None,
			Talk,
			Joy,
			Shy,
			DarkAura,
			Heart,
			Balloon,
			Star,
			Onpu,
			Loud,
			Guiter,
			Drum,
			Question,
			Sweat,
			Depressed
		}

		public enum EmotePlayType
		{
			Tick,
			Infinity
		}

		public EmoteType Emote;

		public EmotePlayType PlayType;

		public float DelayTick;

		public float ShowTick;

		public bool IsSame(EmoteType emoteType, float delayTick, float showTick)
		{
			if (Emote == emoteType)
			{
				if (DelayTick != delayTick)
				{
					return false;
				}
				if (ShowTick != showTick)
				{
					return false;
				}
				return true;
			}
			return false;
		}

		public bool IsSame(ActionSetEmote emote)
		{
			if (Emote == emote.Emote)
			{
				if (DelayTick != emote.DelayTick)
				{
					return false;
				}
				if (ShowTick != emote.ShowTick)
				{
					return false;
				}
				return true;
			}
			return false;
		}
	}
}
