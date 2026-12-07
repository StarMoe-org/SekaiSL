using System;
using Beebyte.Obfuscator;
using CP;
using Sekai.Constants;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class CommonRewardSubWindowDialog : SubWindowDialog
	{
		public const int NON_SCROLL_MAX_COUNT = 5;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform thumbnailRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject messageObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject thumbnailWithBalloonPrefab;

		private int startIndex;

		private int endIndex;

		public override void OpenFromChain()
		{
			base.Open();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Open()
		{
		}

		private void Setup(UserResource[] resources, int offset, string mainTextKey, bool isForceShowInnerText = false)
		{
			startIndex = offset;
			int num = resources.Length;
			endIndex = ((offset + 5 >= 0) ? ((offset + 5 <= num) ? (offset + 5) : num) : 0);
			messageBodyText.text = WordingManager.Get(mainTextKey);
			int num2 = startIndex;
			if (num2 < endIndex)
			{
				long num3 = (uint)num2;
				while (true)
				{
					global::Sekai.UI.UIPartsThumbnailWithBalloon uIPartsThumbnailWithBalloon = global::CP.GameObjectUtility.Instantiate<global::Sekai.UI.UIPartsThumbnailWithBalloon>(thumbnailWithBalloonPrefab, thumbnailRoot);
					global::Sekai.Constants.ResourceType resourceType = resources[(nint)num3].ResourceType;
					float num4;
					if (resourceType == global::Sekai.Constants.ResourceType.area_item)
					{
						if ((uint)num2 >= (uint)resources.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (uIPartsThumbnailWithBalloon is null)
						{
							throw new global::System.NullReferenceException();
						}
						uIPartsThumbnailWithBalloon.Setup(resources[(nint)num3], isForceShowInnerText);
						num4 = 210f;
					}
					else
					{
						int num5 = resources.Length;
						if ((uint)resourceType >> 1 << 1 != 4)
						{
							UserResource userResource = resources[(nint)num3];
							if (resourceType == global::Sekai.Constants.ResourceType.challenge_slot)
							{
								uIPartsThumbnailWithBalloon.Setup(userResource, AssetBundleNames.GetCommonMaterialThumbnailName(), "slot");
							}
							else
							{
								uIPartsThumbnailWithBalloon.Setup(userResource, isForceShowInnerText);
							}
							goto IL_02f4;
						}
						if ((uint)num2 >= (uint)num5)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (uIPartsThumbnailWithBalloon is null)
						{
							throw new global::System.NullReferenceException();
						}
						uIPartsThumbnailWithBalloon.Setup(resources[(nint)num3], isForceShowInnerText);
						num4 = 200f;
					}
					uIPartsThumbnailWithBalloon.SetSizeDelta(new global::UnityEngine.Vector2
					{
						x = num4,
						y = num4
					});
					IL_02f4:
					if (num2 + 1 >= endIndex)
					{
						break;
					}
					num3 = (uint)(num2 + 1);
					num2++;
				}
			}
			if (!IsChain)
			{
				base.Open();
			}
		}

		public void Setup(UserResource[] resources, int offset, OpenSE se, string mainTextKey = "MSG_RECEIVED_REWARD", bool isForceShowInnerText = false)
		{
			openSE = se;
			Setup(resources, offset, mainTextKey, isForceShowInnerText);
		}

		public void UpdateMessageText(string text)
		{
			messageBodyText.UseWordingKey = false;
			SetMessageBodyText(text);
			messageObj.SetActive(!IsMessageEmpty);
		}
	}
}
