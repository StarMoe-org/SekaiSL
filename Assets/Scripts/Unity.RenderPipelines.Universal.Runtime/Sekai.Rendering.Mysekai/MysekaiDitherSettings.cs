using UnityEngine;

namespace Sekai.Rendering.Mysekai
{
	public class MysekaiDitherSettings
	{
		public static float DitherStartDistance { get; set; } = 2f;

		public static float DitherLength { get; set; } = 1f;

		public static global::UnityEngine.Vector3 DitherAvatarViewPosition { get; set; } = default;

		public static float CircleDitherSize { get; set; } = float.MaxValue;
	}
}
