using UnityEngine;

namespace Sekai
{
	public class ScreenLayerData : global::UnityEngine.ScriptableObject
	{
		public MenuScreenType ScreenType;

		public DisplayLayerType DisplayLayer;

		public ScreenInAnimType StartAnimationType;

		public global::UnityEngine.Texture2D MaskInTexture;

		public global::UnityEngine.Rect MaskInUV;

		public bool MaskInHaveDirection;

		public ScreenOutAnimType ExitAnimationType;

		public global::UnityEngine.Texture2D MaskOutTexture;

		public global::UnityEngine.Rect MaskOutUV;

		public bool MaskOutHaveDirection;

		public HeaderDisplay DisplayHeader;

		public HeaderCategory DisplayCategory = HeaderCategory.Default;

		public HeaderDisplay DisplayPlayerInfo;

		public HeaderDisplay DisplayBackUIScreen;

		public bool EnableBackUIScreen;

		public HeaderDisplay DisplayScreenName;

		public string ScreenName;

		public string ScreenSubName;

		public bool EnableTapScreenAnimation;

		public bool IncludeChildCanvasForAlphaTransiton;

		public bool hasLayerCamera;

		public int layerCameraPriority;

		public ScreenLayerBgmType bgmType;

		public ScreenLayerBackgroundType BackgroundType;

		public global::UnityEngine.GameObject LoadScreenLayerPrefab()
		{
			return global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("Screen/Prefabs/" + name);
		}
	}
}
