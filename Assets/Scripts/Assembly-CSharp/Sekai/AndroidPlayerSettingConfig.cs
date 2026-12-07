using UnityEngine;

namespace Sekai
{
	public class AndroidPlayerSettingConfig : PlayerSettingConfig
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("[Android Player Settings]")]
		private int bundleVersionCode;

		public int BundleVersionCode
		{
			get
			{
				return bundleVersionCode;
			}
			set
			{
				bundleVersionCode = value;
			}
		}
	}
}
