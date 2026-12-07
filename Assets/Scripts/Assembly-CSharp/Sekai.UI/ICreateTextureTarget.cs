using UnityEngine;

namespace Sekai.UI
{
	public interface ICreateTextureTarget
	{
		global::UnityEngine.Transform Transform { get; }

		void OnPreCreateTexture();
	}
}
