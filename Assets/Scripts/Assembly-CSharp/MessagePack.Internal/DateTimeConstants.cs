using System;

namespace MessagePack.Internal
{
	internal static class DateTimeConstants
	{
		internal static readonly global::System.DateTime UnixEpoch;

		internal const long BclSecondsAtUnixEpoch = 62135596800L;

		internal const int NanosecondsPerTick = 100;

		static DateTimeConstants()
		{
			global::System.DateTime dateTime = default;
			UnixEpoch = new global::System.DateTime(1970, 1, 1, 0, 0, 0, global::System.DateTimeKind.Utc);
		}
	}
}
