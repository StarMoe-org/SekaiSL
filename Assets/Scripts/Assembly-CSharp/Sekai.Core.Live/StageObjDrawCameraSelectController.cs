using UnityEngine;

namespace Sekai.Core.Live
{
	public class StageObjDrawCameraSelectController : global::UnityEngine.MonoBehaviour
	{
		public void SetLayer(DisplayCameraLayerKinds displayCameraLayerKind)
		{
			ObjectDisplayCameraLayerUtility.SetLayer(displayCameraLayerKind, gameObject);
		}
	}
}
