using UnityEngine;

namespace Sekai
{
	public interface IUIPartsHonor
	{
		int Id { get; }

		

		bool Enabled { get; set; }

		bool IsLoading { get; }

		global::UnityEngine.Vector2 SizeDelta { get; }

		

		void SetScale(UIPartsHonorImage.Size sizeType);

		void Release();

		void KillIfLoading();

		void SetActive(bool active);
	}
}
