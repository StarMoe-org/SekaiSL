#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
namespace CriWare.CriMana
{
	public struct AudioInfo
	{
		public uint samplingRate;

		public uint numChannels;

		public uint totalSamples;
	}
}

#endif
