using UnityEngine.Rendering;

namespace Sekai.Rendering.Components
{
	public class SekaiVolumeComponent : global::UnityEngine.Rendering.VolumeComponent
	{
		protected bool isActive;

		public virtual bool IsActive()
		{
			return isActive;
		}
	}
}
