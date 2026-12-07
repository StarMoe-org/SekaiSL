internal static class FastAESAlgorithmFactory
{
	public static IFastAESAlgorithm Create()
	{
#if UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN)
		return new FastAESAlgorithmDotnet();
#else
		if (FastAESAlgorithmNeon.IsCpuSupported)
		{
			return new FastAESAlgorithmNeon();
		}
		if (!FastAESAlgorithmUniversal.IsSupported)
		{
			return new FastAESAlgorithmDotnet();
		}
		return new FastAESAlgorithmUniversal();
#endif
	}
}
