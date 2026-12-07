using System;
using UnityEngine;

namespace Sekai.Core
{
	[global::System.SerializableAttribute]
	public struct PostEffectInfo
	{
		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private bool enableMeshFlarePara;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		public SaturationBlurType SaturationBlurType;

		public bool EnableMeshFlarePara => enableMeshFlarePara;

		public PostEffectInfo(bool enableMeshFlarePara, SaturationBlurType saturationBlurType)
		{
			this.enableMeshFlarePara = enableMeshFlarePara;
			SaturationBlurType = saturationBlurType;
		}
	}
}
