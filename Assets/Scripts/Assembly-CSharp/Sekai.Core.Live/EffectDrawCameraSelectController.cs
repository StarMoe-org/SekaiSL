using UnityEngine;

namespace Sekai.Core.Live
{
	[global::UnityEngine.ExecuteAlways]
	public class EffectDrawCameraSelectController : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private DisplayCameraLayerKinds _displayCameraLayerKind = DisplayCameraLayerKinds.Both;

		private DisplayCameraLayerKinds _currentDisplayCameraLayerKind;

		private void Start()
		{
			_currentDisplayCameraLayerKind = _displayCameraLayerKind;
		}

		private void Update()
		{
			DisplayCameraLayerKinds displayCameraLayerKind = _displayCameraLayerKind;
			if (_currentDisplayCameraLayerKind != displayCameraLayerKind)
			{
				ObjectDisplayCameraLayerUtility.SetLayer(displayCameraLayerKind, gameObject);
				_currentDisplayCameraLayerKind = _displayCameraLayerKind;
			}
		}
	}
}
