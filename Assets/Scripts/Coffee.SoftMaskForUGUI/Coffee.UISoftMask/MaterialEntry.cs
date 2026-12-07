using UnityEngine;

namespace Coffee.UISoftMask
{
	internal class MaterialEntry
	{
		public global::UnityEngine.Material material;

		public int referenceCount;

		public void Release()
		{
			if ((bool)material)
			{
				global::UnityEngine.Object.Destroy(material);
			}
			material = null;
		}
	}
}
