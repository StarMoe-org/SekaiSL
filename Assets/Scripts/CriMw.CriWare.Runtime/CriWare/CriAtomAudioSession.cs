namespace CriWare
{
	public static class CriAtomAudioSession
	{
		private static class NativeMethods
		{
			internal static void criAtomAudioSession_SetPreferredIOBufferDuration(double duration)
			{
			}

			internal static double criAtomAudioSession_GetPreferredIOBufferDuration()
			{
				return 0.0;
			}

			internal static double criAtomAudioSession_GetCurrentIOBufferDuration()
			{
				return 0.0;
			}
		}

		public static void SetPreferredIOBufferDuration(double duration)
		{
		}

		public static double GetPreferredIOBufferDuration()
		{
			return 0.0;
		}

		public static double GetCurrentIOBufferDuration()
		{
			return 0.0;
		}
	}
}
