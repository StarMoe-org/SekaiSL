using UnityEngine;

namespace Sekai
{
	public class IOSPlayerSettingConfig : PlayerSettingConfig
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("[iOS Player Settings]")]
		private string applicationDisplayName = string.Empty;

		[global::UnityEngine.SerializeField]
		private string buildNumber = string.Empty;

		public string ApplicationDisplayName => applicationDisplayName;

		public string BuildNumber
		{
			get
			{
				return buildNumber;
			}
			set
			{
				buildNumber = value;
			}
		}
	}
}
