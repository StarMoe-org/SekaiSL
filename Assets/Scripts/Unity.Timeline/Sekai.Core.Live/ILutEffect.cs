using UnityEngine;

namespace Sekai.Core.Live
{
	public interface ILutEffect
	{
		void SetFrontLutTex(global::UnityEngine.Texture3D frontLut);

		void SetBackLutTex(global::UnityEngine.Texture3D backLut);

		void SetFrontLutBlend(float frontLutBlend);

		void SetBackLutBlend(float backLutBlend);

		void SetFrontLutPoint(global::UnityEngine.Vector2 frontLutPoint);

		void SetFrontNonLutPoint(global::UnityEngine.Vector2 frontNonLutPoint);

		void SetBackLutPoint(global::UnityEngine.Vector2 backLutPoint);

		void SetBackNonLutPoint(global::UnityEngine.Vector2 backNonLutPoint);
	}
}
