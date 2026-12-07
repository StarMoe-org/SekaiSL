namespace UnityEngine.Rendering
{
	public struct ProbeVolumeSystemParameters
	{
		public ProbeVolumeTextureMemoryBudget memoryBudget;

		public ProbeVolumeBlendingTextureMemoryBudget blendingMemoryBudget;

		public global::UnityEngine.Mesh probeDebugMesh;

		public global::UnityEngine.Shader probeDebugShader;

		public global::UnityEngine.Mesh offsetDebugMesh;

		public global::UnityEngine.Shader offsetDebugShader;

		public global::UnityEngine.ComputeShader scenarioBlendingShader;

		public ProbeVolumeSceneData sceneData;

		public ProbeVolumeSHBands shBands;

		public bool supportsRuntimeDebug;

		public bool supportStreaming;
	}
}
