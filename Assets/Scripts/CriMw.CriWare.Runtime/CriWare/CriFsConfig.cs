#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;

namespace CriWare
{
	[global::System.SerializableAttribute]
	public class CriFsConfig
	{
		public const int defaultAndroidDeviceReadBitrate = 50000000;

		public int numberOfLoaders = 16;

		public int numberOfBinders = 8;

		public int numberOfInstallers = 2;

		public int installBufferSize;

		public int maxPath;

		public string userAgentString;

		public bool minimizeFileDescriptorUsage;

		public bool enableCrcCheck;

		public int androidDeviceReadBitrate;

		public CriFsConfig()
		{
			int defaultInstallBufferSize = CriFsPlugin.defaultInstallBufferSize;
			installBufferSize = (int)((uint)((defaultInstallBufferSize >= 0) ? defaultInstallBufferSize : (defaultInstallBufferSize + 1023)) >> 10 << 10) >> 10;
			maxPath = 256;
			userAgentString = "";
			androidDeviceReadBitrate = 50000000;
		}
	}
}

#endif
