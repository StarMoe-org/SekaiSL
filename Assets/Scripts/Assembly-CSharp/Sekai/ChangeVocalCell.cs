using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class ChangeVocalCell : global::Sekai.UI.ListViewItem
	{
		public class ViewData
		{
			public MasterMusicVocalModel MasterData { get; set; }

			public UserMusicVocal UserData { get; set; }
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomToggle radioButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject lockObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh vocalName;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh vocalMember;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton lockButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsReleaseConditionsBalloon balloon;

		private ViewData viewData;

		private int pageSize = 1;

		private int currentPageIndex;

		private int onePagesize = 9;

		private float iconWidth = 94f;

		private int characterInstanceSize;

		private global::System.Collections.Generic.List<global::Sekai.UIPartsCharacterIcon> characterIcons;

		public global::System.Action<global::Sekai.ChangeVocalCell> OnClick { get; set; }

		public global::System.Action<int> OnTransition { get; set; }

		public bool IsOn
		{
			get
			{
				return radioButton.isOn;
			}
			set
			{
				radioButton.isOn = value;
			}
		}

		public void Setup(ViewData viewData)
		{
			this.viewData = viewData;
			global::Sekai.UI.CustomButton customButton;
			bool flag;
			if (viewData.UserData == null && viewData.MasterData.SpecialSeasonId <= 0)
			{
				MasterReleaseCondition rc = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterReleaseCondition(viewData.MasterData.ReleaseConditionId);
				balloon.Initialize();
				lockButton.RemoveAllAndAddListener(() =>
				{
					OnClickLock(rc);
				});
				balloon.gameObject.SetActive(value: false);
				lockObject.SetActive(value: true);
				customButton = button;
				flag = false;
			}
			else
			{
				button.RemoveAllAndAddListener(() =>
				{
					global::CP.SystemUtility.SafeCallback(OnClick, this);
				});
				lockObject.SetActive(value: false);
				customButton = button;
				flag = true;
			}
			customButton.enabled = flag;
			MasterMusicVocalModel masterData = viewData.MasterData;
			vocalName.SetText(masterData.Caption);
			string value = ConvertNamesTextToMultiLineText(MusicUtility.GetVocalOrHyphenText(viewData.MasterData));
			vocalMember.SetText(value);
		}

		private void OnClickLock(MasterReleaseCondition releaseCondition)
		{
			balloon.gameObject.SetActive(value: true);
			global::Sekai.UI.UIPartsReleaseConditionsBalloon.ViewData viewData = new global::Sekai.UI.UIPartsReleaseConditionsBalloon.ViewData(releaseCondition.sentence, CreateTransitionCallback());
			balloon.Setup(viewData);
		}

		private global::System.Action CreateTransitionCallback()
		{
			global::System.Action<int> onTransition = OnTransition;
			if (onTransition != null)
			{
				int musicVocalId = viewData.MasterData.Id;
				return () =>
				{
					onTransition(musicVocalId);
				};
			}
			return null;
		}

		public void UpdateCharacterIconPage()
		{
			global::System.Collections.Generic.List<global::Sekai.MasterMusicVocalCharacterModel> characters = viewData.MasterData.Characters;
			int num = currentPageIndex;
			int num2 = onePagesize;
			int count = characters.Count;
			MasterMusicVocalCharacterModel[] array = characters.OrderBy((MasterMusicVocalCharacterModel chara) => chara.Seq).ToArray();
			int num5;
			if (((num2 * num + num2 >= 0) ? ((num2 * num + num2 <= count) ? (num2 * num + num2) : count) : 0) > num2 * num)
			{
				int num3 = 0;
				long num4 = 0L;
				while (true)
				{
					if (num3 < characterInstanceSize)
					{
						UIPartsCharacterIcon uIPartsCharacterIcon = characterIcons[num3];
						if ((uint)(num2 * num + num3) >= (uint)array.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						uIPartsCharacterIcon.Setup(array[(nint)(((num2 * num) & 0x1FFFFFFFFFFFFFFFL) + (num4 & 0x1FFFFFFFFFFFFFFFL))].CharacterId, UIPartsCharacterIcon.Size.M);
						uIPartsCharacterIcon.gameObject.SetActive(value: true);
					}
					if (0 - ((num2 * num + num2 >= 0) ? ((num2 * num + num2 <= count) ? (num2 * num + num2) : count) : 0) + num2 * num + (num3 + 1) == 0)
					{
						break;
					}
					num3++;
					num4++;
				}
				num5 = ((num2 * num + num2 >= 0) ? ((num2 * num + num2 <= count) ? (num2 * num + num2) : count) : 0) - num2 * num;
			}
			else
			{
				num5 = 0;
			}
			if (num5 < onePagesize)
			{
				int num6;
				int num7;
				while (true)
				{
					if (num5 >= characterInstanceSize)
					{
						num6 = pageSize;
						num7 = currentPageIndex;
						int num8 = num7 + 1;
						int num9 = num7 + 1;
						int num10 = num6;
						int num11 = num9;
						currentPageIndex = num8 - num10 switch
						{
							0 => 0, 
							-1 => -num11, 
							_ => num11 / num10, 
						} * num6;
						return;
					}
					characterIcons[num5].gameObject.SetActive(value: false);
					if (num5 + 1 >= onePagesize)
					{
						break;
					}
					num5++;
				}
				num6 = pageSize;
				num7 = currentPageIndex;
				int num12 = num7 + 1;
				int num13 = num7 + 1;
				int num14 = num6;
				int num15 = num13;
				currentPageIndex = num12 - num14 switch
				{
					0 => 0, 
					-1 => -num15, 
					_ => num15 / num14, 
				} * num6;
			}
			else
			{
				int num6 = pageSize;
				int num7 = currentPageIndex;
				int num16 = num7 + 1;
				int num17 = num7 + 1;
				int num18 = num6;
				int num19 = num17;
				currentPageIndex = num16 - num18 switch
				{
					0 => 0, 
					-1 => -num19, 
					_ => num19 / num18, 
				} * num6;
			}
		}

		private string ConvertNamesTextToMultiLineText(string namesStr)
		{
			global::Sekai.UI.CustomTextMesh customTextMesh = vocalMember;
			int length = namesStr.Length;
			if (!(customTextMesh.FontSize * (float)length <= vocalMember.rectTransform.rect.width))
			{
				return MusicUtility.ConvertNamesTextToMultiLineText(namesStr);
			}
			return namesStr;
		}
	}
}
