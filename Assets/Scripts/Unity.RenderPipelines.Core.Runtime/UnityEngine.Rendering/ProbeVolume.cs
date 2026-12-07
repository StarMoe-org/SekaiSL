using System;

namespace UnityEngine.Rendering
{
	[global::UnityEngine.AddComponentMenu("Rendering/Probe Volume")]
	[global::UnityEngine.ExecuteAlways]
	public class ProbeVolume : global::UnityEngine.MonoBehaviour
	{
		public enum Mode
		{
			Global,
			Scene,
			Local
		}

		private enum Version
		{
			Initial,
			LocalMode,
			Count
		}

		[global::UnityEngine.TooltipAttribute("When set to Global this Probe Volume considers all renderers with Contribute Global Illumination enabled. Local only considers renderers in the scene.\nThis list updates every time the Scene is saved or the lighting is baked.")]
		public Mode mode = Mode.Scene;

		public global::UnityEngine.Vector3 size = new global::UnityEngine.Vector3
		{
			x = 10f,
			y = 10f,
			z = 10f
		};

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.MinAttribute(0f)]
		public bool overrideRendererFilters;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.MinAttribute(0f)]
		public float minRendererVolumeSize = 0.1f;

		public global::UnityEngine.LayerMask objectLayerMask = -1;

		[global::UnityEngine.HideInInspector]
		public int lowestSubdivLevelOverride;

		[global::UnityEngine.HideInInspector]
		public int highestSubdivLevelOverride = -1;

		[global::UnityEngine.HideInInspector]
		public bool overridesSubdivLevels;

		[global::UnityEngine.SerializeField]
		internal bool mightNeedRebaking;

		[global::UnityEngine.SerializeField]
		internal global::UnityEngine.Matrix4x4 cachedTransform;

		[global::UnityEngine.SerializeField]
		internal int cachedHashCode;

		[global::UnityEngine.TooltipAttribute("Whether spaces with no renderers need to be filled with bricks at lowest subdivision level.")]
		[global::UnityEngine.HideInInspector]
		public bool fillEmptySpaces;

		[global::UnityEngine.SerializeField]
		private Version version;

		[global::UnityEngine.SerializeField]
		[global::System.ObsoleteAttribute("Use mode instead")]
		public bool globalVolume;

		private void Awake()
		{
			if (version == Version.Initial)
			{
				bool flag = globalVolume;
				version = Version.LocalMode;
				mode = (flag ? Mode.Scene : Mode.Local);
			}
		}
	}
}
