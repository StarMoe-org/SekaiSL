#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
namespace CriWare.CriTimeline.Atom
{
	public struct CriAtomClipPlayConfig
	{
		public CriAtomClipBase clip;

		public long startTimeMs;

		public double speedRate;

		public bool loop;

		public CriAtomClipPlayConfig(CriAtomClipBase clip, long startTimeMs, double speedRate, bool loop)
		{
			this.clip = clip;
			this.startTimeMs = startTimeMs;
			this.speedRate = speedRate;
			this.loop = loop;
		}
	}
}

#endif
