using Coffee.UIExtensions;
using UnityEngine;

namespace Sekai.UI
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.ParticleSystem))]
	public sealed class CustomUIParticle : global::Coffee.UIExtensions.UIParticle
	{
		public void SetScale(float scale)
		{
			base.scale = scale;
		}
	}
}
