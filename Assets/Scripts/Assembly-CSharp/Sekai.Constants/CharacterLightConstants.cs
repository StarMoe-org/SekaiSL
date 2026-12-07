using UnityEngine;

namespace Sekai.Constants
{
	public static class CharacterLightConstants
	{
		public static readonly global::UnityEngine.Vector3 DIRECTIONAL_LIGHT_ROTATION = new global::UnityEngine.Vector3
		{
			x = -15f,
			y = 50f
		};

		public static readonly global::UnityEngine.Vector3 CHARACTER_RIM_LIGHT_ROTATION = new global::UnityEngine.Vector3
		{
			x = 20f,
			y = -60f
		};

		public static readonly global::UnityEngine.Color CHARACTER_RIM_LIGHT_COLOR = new global::UnityEngine.Color
		{
			r = 0.5f,
			g = 0.5f,
			b = 0.5f,
			a = 1f
		};

		public static readonly float CHARACTER_RIM_LIGHT_RANGE = 7f;

		public static readonly global::UnityEngine.Color CHARACTER_AMBIENT_LIGHT_COLOR;

		static CharacterLightConstants()
		{
			CHARACTER_AMBIENT_LIGHT_COLOR.r = 0.5f;
			CHARACTER_AMBIENT_LIGHT_COLOR.g = 0.5f;
			CHARACTER_AMBIENT_LIGHT_COLOR.b = 0.5f;
			CHARACTER_AMBIENT_LIGHT_COLOR.a = 1f;
		}
	}
}
