using System;
using UnityEngine;

namespace CP
{
	[global::System.SerializableAttribute]
	public class CloudBuildManifest
	{
		private static readonly string JsonPath = "UnityCloudBuildManifest.json";

		[global::UnityEngine.SerializeField]
		private string scmCommitId;

		[global::UnityEngine.SerializeField]
		private string scmBranch;

		[global::UnityEngine.SerializeField]
		private string buildNumber;

		[global::UnityEngine.SerializeField]
		private string buildStartTime;

		[global::UnityEngine.SerializeField]
		private string bundleId;

		[global::UnityEngine.SerializeField]
		private string cloudBuildTargetName;

		public string ScmCommitId => scmCommitId;

		public string ScmBranch => scmBranch;

		public string BuildNumber => buildNumber;

		public string BuildStartTime => buildStartTime;

		public string BundleId => bundleId;

		public string CloudBuildTargetName => cloudBuildTargetName;

		public static CloudBuildManifest Load()
		{
			global::UnityEngine.TextAsset textAsset = global::UnityEngine.Resources.Load<global::UnityEngine.TextAsset>(JsonPath);
			if (textAsset == null)
			{
				return null;
			}
			return global::UnityEngine.JsonUtility.FromJson<CloudBuildManifest>(textAsset.text);
		}
	}
}
