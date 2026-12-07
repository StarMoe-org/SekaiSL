namespace UnityEngine.Timeline
{
	internal static class TimelineClipCapsExtensions
	{
		public static bool SupportsLooping(this TimelineClip clip)
		{
			if (clip == null)
			{
				return false;
			}
			return (clip.clipCaps & ClipCaps.Looping) != 0;
		}

		public static bool SupportsExtrapolation(this TimelineClip clip)
		{
			if (clip == null)
			{
				return false;
			}
			return (((uint)clip.clipCaps >> 1) & 1) != 0;
		}

		public static bool SupportsClipIn(this TimelineClip clip)
		{
			if (clip == null)
			{
				return false;
			}
			return (((uint)clip.clipCaps >> 2) & 1) != 0;
		}

		public static bool SupportsSpeedMultiplier(this TimelineClip clip)
		{
			if (clip == null)
			{
				return false;
			}
			return (((uint)clip.clipCaps >> 3) & 1) != 0;
		}

		public static bool SupportsBlending(this TimelineClip clip)
		{
			if (clip == null)
			{
				return false;
			}
			return (((uint)clip.clipCaps >> 4) & 1) != 0;
		}

		public static bool HasAll(this ClipCaps caps, ClipCaps flags)
		{
			return (flags & ~caps) == 0;
		}

		public static bool HasAny(this ClipCaps caps, ClipCaps flags)
		{
			return (flags & caps) != 0;
		}
	}
}
