using System;

namespace Sekai
{
	[global::System.SerializableAttribute]
	public class ActionSetBalloon
	{
		public enum EmoteType
		{
			None,
			Announce,
			AnnounceBig,
			Thinking,
			Cry,
			CryBig
		}

		public string Message;

		public EmoteType Emote;

		public string VoiceId;

		public float DelayTick;

		public float ShowTick;

		public bool IsSame(string message, string voiceId, float delayTick, float showTick)
		{
			if (!(Message != message))
			{
				if (VoiceId != voiceId)
				{
					return false;
				}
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

		public bool IsSame(ActionSetBalloon balloon)
		{
			if (!(Message != balloon.Message))
			{
				if (VoiceId != balloon.VoiceId)
				{
					return false;
				}
				if (DelayTick != balloon.DelayTick)
				{
					return false;
				}
				if (ShowTick != balloon.ShowTick)
				{
					return false;
				}
				return true;
			}
			return false;
		}
	}
}
