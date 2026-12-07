using CP;
using UnityEngine;

namespace Sekai.Core.Live
{
	public static class ObjectDisplayCameraLayerUtility
	{
		public static void SetLayer(DisplayCameraLayerKinds displayCameraLayerKind, global::UnityEngine.GameObject gameObject)
		{
			int layerIndex;
			switch (displayCameraLayerKind)
			{
			default:
				return;
			case DisplayCameraLayerKinds.MainCameraOnly:
				layerIndex = global::Sekai.LayerID.MainCamera;
				break;
			case DisplayCameraLayerKinds.SubCameraOnly:
				layerIndex = global::Sekai.LayerID.SubCamera;
				break;
			case DisplayCameraLayerKinds.Both:
				layerIndex = global::Sekai.LayerID.LiveMV;
				break;
			}
			global::CP.GameObjectUtility.ChangeLayer(gameObject, layerIndex, includeChildren: true);
		}
	}
}
