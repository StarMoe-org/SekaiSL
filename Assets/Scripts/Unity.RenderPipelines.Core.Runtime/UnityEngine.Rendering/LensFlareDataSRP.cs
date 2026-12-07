using System;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	public sealed class LensFlareDataSRP : global::UnityEngine.ScriptableObject
	{
		public LensFlareDataElementSRP[] elements;

		public LensFlareDataSRP()
		{
			elements = null;
		}
	}
}
