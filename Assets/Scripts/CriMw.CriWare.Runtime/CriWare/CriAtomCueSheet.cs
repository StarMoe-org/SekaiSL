#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;

namespace CriWare
{
	[global::System.SerializableAttribute]
	public class CriAtomCueSheet
	{
		public string name = "";

		public string acbFile = "";

		public string awbFile = "";

		public CriAtomExAcb acb;

		public CriAtomExAcbLoader.Status loaderStatus;

		public bool IsLoading => loaderStatus == CriAtomExAcbLoader.Status.Loading;

		public bool IsError => loaderStatus switch
		{
			CriAtomExAcbLoader.Status.Error => true, 
			CriAtomExAcbLoader.Status.Loading => false, 
			_ => acb == null, 
		};
	}
}

#endif
