using System;
using CP;
using CriWare.CriMana;
using Cysharp.Threading.Tasks;
using Sekai.Core.Live;
using Sekai.Extensions;
using Sekai.Movie;
using UnityEngine;

namespace Sekai.Live
{
	public class Background2DView : global::Sekai.Core.Live.LiveViewBase
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Camera movieCamera;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Camera jacketCamera;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject jacketModeRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject movieModeRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer backgroundRenderer;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer movieRenderer;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer[] jackets;

		private global::Sekai.Core.Live.BaseLiveController baseController;

		private string movieAssetBundleName;

		public override void Setup(global::Sekai.Core.Live.BaseLiveController baseController)
		{
			this.baseController = baseController;
			global::Sekai.MusicCategory musicCategory = baseController.BootData.MusicCategory;
			((musicCategory == global::Sekai.MusicCategory.original || musicCategory == global::Sekai.MusicCategory.mv_2d) ? movieCamera : jacketCamera).targetTexture = baseController.BackgroundTexture;
			jackets?.ForEach((global::UnityEngine.SpriteRenderer x, int y) =>
			{
				x?.gameObject.SetActive(value: false);
			});
			movieRenderer?.gameObject.SetActive(value: false);
		}

		public override void OnLoad()
		{
			global::Sekai.LiveBootDataBase bootData = baseController.BootData;
			global::Sekai.LiveMusicData musicData = bootData.MusicData;
			if (musicData.Music == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Sekai.MusicCategory musicCategory = bootData.MusicCategory;
			if (musicCategory != global::Sekai.MusicCategory.original && musicCategory != global::Sekai.MusicCategory.mv_2d)
			{
				SetupJacket();
			}
			else
			{
				SetupMovie(musicData, musicCategory);
			}
			global::CP.GameObjectUtility.ChangeLayer(gameObject, gameObject.layer, includeChildren: true);
		}

		private void SetupJacket()
		{
			global::UnityEngine.Sprite sprite = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Sprite>(global::Sekai.AssetBundleNames.GetLive2dModeBackGroundAssetBundleName("default"), "default");
			backgroundRenderer.sprite = sprite;
			(string, string) jacketResourceInfo = global::Sekai.MusicUtility.GetJacketResourceInfo(new global::Sekai.MasterMusicAllModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(baseController.BootData.MusicData.Music.id)));
			global::UnityEngine.Texture2D texture2D = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>(jacketResourceInfo.Item1, jacketResourceInfo.Item2);
			global::UnityEngine.SpriteRenderer[] array = jackets;
			long num = 4L;
			while (num + -4L < array.Length)
			{
				if (texture2D != null)
				{
					global::UnityEngine.SpriteRenderer[] array2 = jackets;
					if ((uint)(num + -4L) >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array2[(nint)(num + -4L)].sprite = global::UnityEngine.Sprite.Create(texture2D, new global::UnityEngine.Rect(0f, 0f, texture2D.width, texture2D.height), new global::UnityEngine.Vector2
					{
						x = 0.5f,
						y = 0.5f
					});
					jackets[(nint)(num + -4L)].gameObject.SetActive(value: true);
				}
				array = jackets;
				num++;
			}
			jacketCamera.Render();
			gameObject.SetActive(value: false);
		}

		private async void SetupMovie(global::Sekai.LiveMusicData musicData, global::Sekai.MusicCategory category)
		{
			global::Sekai.MusicCategory musicCategory = category;
			if (musicCategory == global::Sekai.MusicCategory.mv_2d)
			{
				movieAssetBundleName = global::Sekai.AssetBundleNames.Get2DModeSekaiMVAssetBundleNameByMusicData(musicData);
				musicCategory = category;
			}
			if (musicCategory == global::Sekai.MusicCategory.original)
			{
				movieAssetBundleName = global::Sekai.AssetBundleNames.Get2DModeOriginalMVAssetBundleName(musicData.Music.id.ToString("0000"));
			}
			movieRenderer?.gameObject.SetActive(value: true);
			if (await global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.PreLoad(movieAssetBundleName, movieRenderer.gameObject, global::UnityEngine.Shader.Find("Sekai/Movie/Grid/AndroidSofdecPrimeYuv")) != global::Sekai.Movie.MovieLoadResult.Success)
			{
				movieAssetBundleName = string.Empty;
				movieRenderer?.gameObject.SetActive(value: false);
				movieCamera.gameObject.SetActive(value: false);
				global::Sekai.Core.Live.BaseLiveController baseLiveController = baseController;
				jacketCamera.targetTexture = baseLiveController.BackgroundTexture;
				SetupJacket();
			}
			else
			{
				await global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.Prepare(movieAssetBundleName);
				jacketModeRoot.SetActive(value: false);
			}
		}

		public override void MusicStart(float time)
		{
			if (!string.IsNullOrEmpty(movieAssetBundleName))
			{
				long startMusicTimeMs = baseController.BootData.MusicData.StartMusicTimeMs;
				if (startMusicTimeMs >= 1L)
				{
					SeekAndPlayMovieAsync(startMusicTimeMs).Forget();
				}
				else
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.Play(movieAssetBundleName);
				}
				if (movieRenderer.material.HasProperty("_Filter"))
				{
					global::Sekai.LiveBootDataBase bootData = baseController.BootData;
					global::UnityEngine.SpriteRenderer spriteRenderer = movieRenderer;
					global::Sekai.LivePlayMode livePlayMode = bootData.LivePlayMode;
					spriteRenderer.material.SetFloat("_Filter", (livePlayMode != global::Sekai.LivePlayMode.MusicVideo) ? 0.75f : 0.95f);
				}
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid SeekAndPlayMovieAsync(long startMusicTimeMs)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.Play(movieAssetBundleName);
			global::CriWare.CriMana.FrameInfo frameInfo = global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.GetFrameInfo(movieAssetBundleName);
			if (frameInfo != null)
			{
				uint framerateN = frameInfo.framerateN;
				if ((float)framerateN / 1000f * ((float)startMusicTimeMs / 1000f) != float.PositiveInfinity)
				{
					float num = (float)framerateN / 1000f * ((float)startMusicTimeMs / 1000f);
					if (num == num && num < 2.1474836E+09f && num > -2.1474836E+09f)
					{
					}
				}
				uint totalFramesPerFile = frameInfo.totalFramesPerFile;
				int num2;
				if ((float)framerateN / 1000f * ((float)startMusicTimeMs / 1000f) == float.PositiveInfinity)
				{
					num2 = int.MinValue;
				}
				else
				{
					float num3 = (float)framerateN / 1000f * ((float)startMusicTimeMs / 1000f);
					num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
				}
				int num4;
				if (num2 > totalFramesPerFile)
				{
					num4 = (int)totalFramesPerFile;
				}
				else if ((float)framerateN / 1000f * ((float)startMusicTimeMs / 1000f) == float.PositiveInfinity)
				{
					num4 = int.MinValue;
				}
				else
				{
					float num5 = (float)framerateN / 1000f * ((float)startMusicTimeMs / 1000f);
					num4 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
				}
				int startFrameNumber = num4;
				int num6;
				if ((float)framerateN / 1000f * ((float)startMusicTimeMs / 1000f) == float.PositiveInfinity)
				{
					num6 = int.MinValue;
				}
				else
				{
					float num7 = (float)framerateN / 1000f * ((float)startMusicTimeMs / 1000f);
					num6 = ((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0);
				}
				int num8;
				if (num6 > totalFramesPerFile)
				{
					num8 = (int)totalFramesPerFile;
				}
				else if ((float)framerateN / 1000f * ((float)startMusicTimeMs / 1000f) == float.PositiveInfinity)
				{
					num8 = int.MinValue;
				}
				else
				{
					float num9 = (float)framerateN / 1000f * ((float)startMusicTimeMs / 1000f);
					num8 = ((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) : 0);
				}
				if (num8 >= 1)
				{
					await global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.Stop(movieAssetBundleName);
					global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.SetSeekPosition(movieAssetBundleName, startFrameNumber);
				}
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.Play(movieAssetBundleName);
		}

		public override void Pause(float time)
		{
			if (!string.IsNullOrEmpty(movieAssetBundleName))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.Pause(movieAssetBundleName);
			}
		}

		public override void Resume(float time)
		{
			if (!string.IsNullOrEmpty(movieAssetBundleName))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.Resume(movieAssetBundleName);
			}
		}

		public override void Retry()
		{
			if (!string.IsNullOrEmpty(movieAssetBundleName))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.Stop(movieAssetBundleName);
			}
		}

		public override void OnFailure(float time)
		{
			Pause(time);
		}
	}
}
