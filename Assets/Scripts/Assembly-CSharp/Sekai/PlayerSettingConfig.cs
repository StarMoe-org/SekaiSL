using System;
using UnityEngine;

namespace Sekai
{
	[global::System.SerializableAttribute]
	public class PlayerSettingConfig : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SpaceAttribute(10f)]
		[global::UnityEngine.TextAreaAttribute(3, 8)]
		[global::UnityEngine.SerializeField]
		private string memo = string.Empty;

		[global::UnityEngine.HeaderAttribute("[クライアント Version]")]
		[global::UnityEngine.SerializeField]
		private string clientMajorVersion = "0";

		[global::UnityEngine.SerializeField]
		private string clientMinorVersion = "0";

		[global::UnityEngine.SerializeField]
		private string clientBuildVersion = "0";

		[global::UnityEngine.SerializeField]
		private string snapshot = "0";

		[global::UnityEngine.SerializeField]
		private string clientVersionSuffix = string.Empty;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("[クライアント Data Version]")]
		private string clientDataMajorVersion = "0";

		[global::UnityEngine.SerializeField]
		private string clientDataMinorVersion = "0";

		[global::UnityEngine.SerializeField]
		private string clientDataBuildVersion = "0";

		[global::UnityEngine.SerializeField]
		private string clientDataRevision = "0";

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("[Player Settings]")]
		private string companyName = string.Empty;

		[global::UnityEngine.SerializeField]
		private string productName = string.Empty;

		[global::UnityEngine.SerializeField]
		private string bundleIdentifier = string.Empty;

		[global::UnityEngine.SerializeField]
		private string bundleVersion = string.Empty;

		[global::UnityEngine.SerializeField]
		private string assetHash = string.Empty;

		[global::UnityEngine.SerializeField]
		private string clientAppHash = string.Empty;

		[global::UnityEngine.SerializeField]
		private string adMobAppId = string.Empty;

		public string Memo
		{
			get
			{
				return memo;
			}
			set
			{
				memo = value;
			}
		}

		public string ClientMajorVersion
		{
			get
			{
				return clientMajorVersion;
			}
			set
			{
				clientMajorVersion = value;
			}
		}

		public string ClientMinorVersion
		{
			get
			{
				return clientMinorVersion;
			}
			set
			{
				clientMinorVersion = value;
			}
		}

		public string ClientBuildVersion
		{
			get
			{
				return clientBuildVersion;
			}
			set
			{
				clientBuildVersion = value;
			}
		}

		public string Snapshot
		{
			get
			{
				return snapshot;
			}
			set
			{
				snapshot = value;
			}
		}

		public string AssetHash
		{
			get
			{
				return assetHash;
			}
			set
			{
				assetHash = value;
			}
		}

		public string ClientAppHash
		{
			get
			{
				return clientAppHash;
			}
			set
			{
				clientAppHash = value;
			}
		}

		public string ClientVersionSuffix
		{
			get
			{
				return clientVersionSuffix;
			}
			set
			{
				clientVersionSuffix = value;
			}
		}

		public string ClientDataMajorVersion
		{
			get
			{
				return clientDataMajorVersion;
			}
			set
			{
				clientDataMajorVersion = value;
			}
		}

		public string ClientDataMinorVersion
		{
			get
			{
				return clientDataMinorVersion;
			}
			set
			{
				clientDataMinorVersion = value;
			}
		}

		public string ClientDataBuildVersion
		{
			get
			{
				return clientDataBuildVersion;
			}
			set
			{
				clientDataBuildVersion = value;
			}
		}

		public string ClientDataRevision
		{
			get
			{
				return clientDataRevision;
			}
			set
			{
				clientDataRevision = value;
			}
		}

		public string CompanyName
		{
			get
			{
				return companyName;
			}
			set
			{
				companyName = value;
			}
		}

		public string ProductName
		{
			get
			{
				return productName;
			}
			set
			{
				productName = value;
			}
		}

		public string BundleIdentifier
		{
			get
			{
				return bundleIdentifier;
			}
			set
			{
				bundleIdentifier = value;
			}
		}

		public string BundleVersion
		{
			get
			{
				return bundleVersion;
			}
			set
			{
				bundleVersion = value;
			}
		}

		public string AdMobAppId
		{
			get
			{
				return adMobAppId;
			}
			set
			{
				adMobAppId = value;
			}
		}
	}
}
