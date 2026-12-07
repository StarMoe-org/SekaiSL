#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
namespace CriWare
{
	public class CriFsInstallRequest : CriFsRequest
	{
		public string sourcePath { get; protected set; }

		public string destinationPath { get; protected set; }

		public float progress { get; protected internal set; }
	}
}

#endif
