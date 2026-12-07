using CP;
using Sekai.Constants;
using UnityEngine;

namespace Sekai.UI
{
	public class ResourceIconLoader : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private CustomImage imageIcon;

		[global::UnityEngine.SerializeField]
		private CustomRawImage rawImageIcon;

		public void Load(global::Sekai.Constants.ResourceType resourceType, int resourceId)
		{
			imageIcon.gameObject.SetActive(value: false);
			rawImageIcon.gameObject.SetActive(value: false);
			if (resourceType > global::Sekai.Constants.ResourceType.paid_jewel)
			{
				switch (resourceType)
				{
				case global::Sekai.Constants.ResourceType.none:
					return;
				case global::Sekai.Constants.ResourceType.gacha_ticket:
					rawImageIcon.gameObject.SetActive(value: true);
					
					return;
				}
			}
			else
			{
				CustomImage customImage;
				string spriteName;
				if (resourceType == global::Sekai.Constants.ResourceType.virtual_coin)
				{
					imageIcon.gameObject.SetActive(value: true);
					customImage = imageIcon;
					spriteName = "icon_virtualCoin";
				}
				else
				{
					if ((uint)resourceType >> 1 << 1 != 6)
					{
						goto IL_01db;
					}
					imageIcon.gameObject.SetActive(value: true);
					customImage = imageIcon;
					spriteName = "icon_crystal";
				}
				customImage.SpriteName = spriteName;
				return;
			}
			IL_01db:
			global::CP.LogUtility.LogError($"{resourceType}に対するロード方法が未実装のため画像をロードできません");
		}
	}
}
