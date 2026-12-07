using UnityEngine;

namespace Sekai
{
	public class SoundBundleBuildData : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		private string acfFile;

		[global::UnityEngine.SerializeField]
		private SoundBundleData[] acbFiles;

		public string AcfFile
		{
			get
			{
				return acfFile;
			}
			set
			{
				acfFile = value;
			}
		}

		public SoundBundleData[] AcbFiles
		{
			get
			{
				return acbFiles;
			}
			set
			{
				acbFiles = value;
			}
		}
	}
}
