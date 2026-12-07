using System;
using System.Runtime.CompilerServices;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class MusicDifficultyUnlockSubWindowDialog : SubWindowDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage jacket;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh unlockMessageText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage difficultyImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh difficultyText;

		public override void OpenFromChain()
		{
			base.Open();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Open()
		{
		}

		public void Setup(MasterMusicDifficulty masterMusicDifficulty)
		{
			Setup(new MasterMusicAllModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(masterMusicDifficulty.musicId)), masterMusicDifficulty.MusicDifficulty);
		}

		public void Setup(MasterMusicAllModel masterMusic, MusicDifficulty difficulty)
		{
			try
			{
				string text = difficulty.ToString().ToUpper();
				difficultyImage.color = ColorUtility.GetDifficultyColor(text);
				difficultyText.SetText(text);
				string text2 = UnityEngine.ColorUtility.ToHtmlStringRGB(ColorUtility.GetDifficultyColor(difficulty));
				string text3 = "<color=#" + text2 + ">" + text + "</color>";
				unlockMessageText.SetWordingText("MSG_MUSIC_DIFFICULTY_UNLOCK", masterMusic.Music.Title, text3);
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
				(string, string) jacketResourceInfo = MusicUtility.GetJacketResourceInfo(masterMusic);
				jacket.texture = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle<global::UnityEngine.Texture>(jacketResourceInfo.Item1, jacketResourceInfo.Item2);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
			if (!IsChain)
			{
				base.Open();
			}
		}

		public void Setup(MasterMusicDifficulty masterMusicDifficulty, OpenSE se)
		{
			openSE = se;
			Setup(masterMusicDifficulty);
		}
	}
}
