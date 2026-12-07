using System;
using UnityEngine;

namespace Sekai
{
	[global::System.SerializableAttribute]
	public class SoundBundleData
	{
		public enum FormatType
		{
			Normal,
			Split
		}

		[global::UnityEngine.SerializeField]
		private FormatType formatType;

		[global::UnityEngine.SerializeField]
		private string assetBundleFileName;

		[global::UnityEngine.SerializeField]
		private string cueSheetName;

		[global::UnityEngine.SerializeField]
		private int spilitFileNum;

		public FormatType Format
		{
			get
			{
				return formatType;
			}
			set
			{
				formatType = value;
			}
		}

		public string AssetBundleFileName
		{
			get
			{
				return assetBundleFileName;
			}
			set
			{
				assetBundleFileName = value;
			}
		}

		public string CueSheetName
		{
			get
			{
				return cueSheetName;
			}
			set
			{
				cueSheetName = value;
			}
		}

		public int SpilitFileNum
		{
			get
			{
				return spilitFileNum;
			}
			set
			{
				spilitFileNum = value;
			}
		}
	}
}
