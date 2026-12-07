using UnityEngine;

namespace CP
{
	public class JenkinsBuildManifest : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		public string scmBranch;

		[global::UnityEngine.SerializeField]
		public string buildNumber;

		[global::UnityEngine.SerializeField]
		public string jenkinsBuildTargetName;

		[global::UnityEngine.SerializeField]
		public string operationSystem;
	}
}
