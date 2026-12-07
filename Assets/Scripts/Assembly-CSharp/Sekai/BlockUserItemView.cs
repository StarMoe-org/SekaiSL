using System;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class BlockUserItemView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private UIPartsCardThumbnail cardThumbnail;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh nameText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform[] honorParents;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh commentText;

		[global::UnityEngine.SerializeField]
		private PlayerFrameListCell _playerFrame;

		private IUIPartsHonor[] honorImages;

		public void Setup(BlockUserViewData data)
		{
			nameText.SetText(data.Name);
			if (commentText != null)
			{
				commentText.SetText(data.Comment);
			}
			CardThumbnailViewDataBase leaderCardInfo = data.LeaderCardInfo;
			if (leaderCardInfo != null)
			{
				cardThumbnail.Setup(leaderCardInfo, null);
			}
			IUIPartsHonor[] array = honorImages;
			if (array == null)
			{
				honorImages = new IUIPartsHonor[honorParents.Length];
				array = honorImages;
			}
			int num = array.Length;
			for (long num2 = 0L; num2 < num; num2++)
			{
				if ((uint)num2 >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				IUIPartsHonor iUIPartsHonor = array[(nint)num2];
				if (iUIPartsHonor != null)
				{
					iUIPartsHonor.KillIfLoading();
					honorImages[(nint)num2].Release();
					honorImages[(nint)num2] = null;
					array = honorImages;
				}
				num = array.Length;
			}
			UserProfileHonor[] honorInfoes = data.HonorInfoes;
			long num3 = 4L;
			while (true)
			{
				if (num3 + -4L < honorInfoes.Length)
				{
					UserProfileHonor userProfileHonor = honorInfoes[(nint)(num3 + -4L)];
					if (userProfileHonor != null)
					{
						int seq = userProfileHonor.seq;
						
						UserProfileHonor[] honorInfoes2 = data.HonorInfoes;
						if ((uint)(num3 + -4L) >= (uint)honorInfoes2.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.RectTransform[] array2 = honorParents;
						if ((uint)(seq + -1) >= (uint)array2.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						UserProfileHonor profileHonor = honorInfoes2[(nint)(num3 + -4L)];
						global::UnityEngine.RectTransform rectTransform = array2[seq + -1];
						IUIPartsHonor[] array3 = honorImages;
						
						if (array3 == null)
						{
							throw new global::System.NullReferenceException();
						}
						
						
						honorInfoes = data.HonorInfoes;
					}
					num3++;
					continue;
				}
				IUIPartsHonor[] array4 = honorImages;
				long num4 = 4L;
				int num5 = 4;
				while (num4 + -4L < array4.Length)
				{
					if (array4[(nint)(num4 + -4L)] == null)
					{
						
						
						
						array4 = honorImages;
					}
					num4++;
					num5++;
				}
				_playerFrame.Setup(data.PlayerFrameModel, PlayerFrameListCell.PlayerFrameListCellType.friend);
				return;
			}
			throw new global::System.ArrayTypeMismatchException();
		}
	}
}
