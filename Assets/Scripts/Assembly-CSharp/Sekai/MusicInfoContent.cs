using System.Runtime.CompilerServices;
using CP.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class MusicInfoContent : global::UnityEngine.MonoBehaviour
	{
		public sealed class ViewData
		{
			public string MusicTitle { get; }

			public string MusicVocalName { get; }

			public string MusicArtistName { get; }

			public ViewData(string musicTitle, string musicArtistName, string musicVocalName)
			{
				MusicTitle = musicTitle;
				MusicVocalName = musicVocalName;
				MusicArtistName = musicArtistName;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh musicTitle;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsMarquee musicTitleMarquee;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh musicVocalName;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsMarquee musicVocalNameMarquee;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _artistName;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsMarquee _artistNameMarquee;

		private void Awake()
		{
			musicTitleMarquee.GetMarqueeTargetWidthHandler = GetMarqueeTargetWidthOverwrite;
			musicVocalNameMarquee.GetMarqueeTargetWidthHandler = GetMarqueeTargetWidthOverwrite;
			_artistNameMarquee.GetMarqueeTargetWidthHandler = GetMarqueeTargetWidthOverwrite;
		}

		private float GetMarqueeTargetWidthOverwrite(global::UnityEngine.RectTransform marqueeTarget)
		{
			global::Sekai.UI.CustomTextMesh component = marqueeTarget.GetComponent<global::Sekai.UI.CustomTextMesh>();
			if (component == null)
			{
				return 0f;
			}
			return component.preferredWidth;
		}

		public void Setup(MasterMusicAll musicAll, int vocalId)
		{
			SetMusicData(musicAll, vocalId);
		}

		public void SetMusicData(MasterMusicAll musicAll, int vocalId)
		{
			SetupMusicInfo(vocalName: MusicUtility.GetVocalText(new MasterMusicVocalModel(musicAll.musicVocals.FirstOrDefault((MasterMusicVocal x) => x.id == vocalId))), title: musicAll.music.title, artistName: musicAll.ArtistName);
		}

		public void Setup(ViewData viewData)
		{
			SetupMusicInfo(viewData.MusicTitle, viewData.MusicVocalName, viewData.MusicArtistName);
			musicTitleMarquee.gameObject.SetActive(!viewData.MusicTitle.IsNullOrEmpty());
			musicVocalNameMarquee.gameObject.SetActive(!viewData.MusicVocalName.IsNullOrEmpty());
			_artistNameMarquee.gameObject.SetActive(!viewData.MusicArtistName.IsNullOrEmpty());
		}

		private void SetupMusicInfo(string title, string vocalName, string artistName)
		{
			musicTitle.SetText(title);
			musicVocalName.SetText(vocalName);
			_artistName.SetText(artistName);
			global::UnityEngine.Transform transform = base.transform;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.UI.LayoutRebuilder).TypeHandle);
			global::UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate((transform is not null) ? (transform as global::UnityEngine.RectTransform) : null);
			musicTitleMarquee.Init();
			musicVocalNameMarquee.Init();
			_artistNameMarquee.Init();
		}

		public void SetupEmpty()
		{
			string empty = string.Empty;
			SetupMusicInfo(empty, empty, empty);
		}
	}
}
