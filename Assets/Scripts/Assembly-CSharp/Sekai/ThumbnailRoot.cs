using SRF;
using Sekai.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.UI.LayoutGroup))]
	public class ThumbnailRoot : global::UnityEngine.MonoBehaviour
	{
		public class UserResourceData
		{
			public UserResource Resource { get; }

			public UserResourceFactory.ResourceSetting.Setting Setting { get; }

			public UserResourceData(UserResource resource, UserResourceFactory.ResourceSetting.Setting setting = default(UserResourceFactory.ResourceSetting.Setting))
			{
				Resource = resource;
				Setting = setting;
			}
		}

		[global::UnityEngine.SerializeField]
		private float thumbnailSize;

		private global::UnityEngine.UI.LayoutGroup layoutGroup;

		private void Awake()
		{
			layoutGroup = GetComponent<global::UnityEngine.UI.LayoutGroup>();
		}

		public void SetThumbnail(UserResourceData[] resourceDatas, bool visibleInnerText = true)
		{
			transform.DestroyChildren();
			if (resourceDatas.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					UserResourceData userResourceData = resourceDatas[(nint)num];
					UIPartsThumbnail uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(userResourceData.Resource, transform, UIPartsThumbnail.Size.Manual, userResourceData.Setting);
					global::UnityEngine.UI.LayoutElement layoutElement = uIPartsThumbnail.gameObject.AddComponent<global::UnityEngine.UI.LayoutElement>();
					layoutElement.preferredWidth = thumbnailSize;
					layoutElement.preferredHeight = thumbnailSize;
					uIPartsThumbnail.VisibleInnerText = visibleInnerText;
					if (num2 + 1 >= resourceDatas.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				SetLayout();
			}
			else
			{
				SetLayout();
			}
		}

		private void SetLayout()
		{
			layoutGroup.CalculateLayoutInputVertical();
			layoutGroup.CalculateLayoutInputHorizontal();
			layoutGroup.SetLayoutVertical();
			layoutGroup.SetLayoutHorizontal();
		}
	}
}
