using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class UIPartsEmptyHonorImage : global::UnityEngine.MonoBehaviour, IUIPartsHonor
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText bodyText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Image[] images;

		public int Id => 0;

		

		public global::UnityEngine.GameObject Obj => gameObject;

		public bool Enabled { get; set; }

		public global::Sekai.UI.CustomText BodyText => bodyText;

		public bool IsLoading => false;

		public global::UnityEngine.Vector2 SizeDelta => (transform as global::UnityEngine.RectTransform).sizeDelta;

		

		public void SetScale(UIPartsHonorImage.Size sizeType)
		{
			global::UnityEngine.Transform transform = base.transform;
			float x = global::UnityEngine.Vector3.one.x;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			
			
		}

		public void Release()
		{
			global::UnityEngine.Object.Destroy(gameObject);
		}

		public void KillIfLoading()
		{
		}

		public void SetActive(bool acitve)
		{
			if (gameObject.activeSelf != acitve)
			{
				gameObject.SetActive(acitve);
			}
		}
	}
}
