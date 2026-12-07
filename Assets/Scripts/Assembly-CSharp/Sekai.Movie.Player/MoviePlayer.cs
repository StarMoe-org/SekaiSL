using CriWare;
using CriWare.CriMana;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Movie.Player
{
	public class MoviePlayer : MovieBasePlayer
	{
		public CriWare.CriMana.Player.Status Status
		{
			get
			{
				if (criManaMovieController == null)
				{
					return CriWare.CriMana.Player.Status.Error;
				}
				return criManaMovieController.player.status;
			}
		}

		public global::CriWare.CriMana.MovieInfo MovieInfo
		{
			get
			{
				if (criManaMovieController == null)
				{
					return null;
				}
				return criManaMovieController.player.movieInfo;
			}
		}

		public global::CriWare.CriMana.FrameInfo FrameInfo
		{
			get
			{
				if (criManaMovieController == null)
				{
					return null;
				}
				return criManaMovieController.player.frameInfo;
			}
		}

		public MoviePlayer(string key, global::UnityEngine.GameObject gameObject, global::Sekai.Movie.MovieData movieData, global::UnityEngine.Shader shader = null)
		{
			keyword = key;
			criManaMovieController = ((!(gameObject.GetComponent<global::CriWare.CriManaMovieController>() != null)) ? gameObject.AddComponent<global::CriWare.CriManaMovieController>() : gameObject.GetComponent<global::CriWare.CriManaMovieController>());
			if (shader != null)
			{
				criManaMovieController.player.SetShaderDispatchCallback((global::CriWare.CriMana.MovieInfo movieInfo, bool additiveMode) => shader);
			}
			data = movieData;
			Initialize();
		}

		private void Initialize()
		{
			SetMovieFile(data.FilePathDatas[0], CriWare.CriMana.Player.SetMode.New);
		}

		public void SetSeekPosition(int frameNumber)
		{
			criManaMovieController.player.SetSeekPosition(frameNumber);
		}

		public void Play(bool isLoop)
		{
			global::CriWare.CriManaMovieController criManaMovieController = base.criManaMovieController;
			isPlayLoop = isLoop;
			criManaMovieController.player.Loop(isLoop);
			base.criManaMovieController.Play();
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> Prepare()
		{
			bool result;
			if (IsCriStatusUpdatable)
			{
				criManaMovieController.player.Prepare();
				result = await WaitStatus(CriWare.CriMana.Player.Status.Ready, 10f);
			}
			else
			{
				result = false;
			}
			return result;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> PrepareForRendering()
		{
			bool result;
			if (IsCriStatusUpdatable)
			{
				criManaMovieController.player.PrepareForRendering();
				result = await WaitStatus(CriWare.CriMana.Player.Status.ReadyForRendering, 10f);
			}
			else
			{
				result = false;
			}
			return result;
		}

		public async global::Cysharp.Threading.Tasks.UniTask WaitEnd()
		{
			await WaitStatus(CriWare.CriMana.Player.Status.PlayEnd);
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> Stop()
		{
			bool result;
			if (!(criManaMovieController == null))
			{
				criManaMovieController.Stop();
				result = await WaitStatus(CriWare.CriMana.Player.Status.Stop, 5f);
			}
			else
			{
				result = true;
			}
			return result;
		}

		public void Pause()
		{
			if (!criManaMovieController.player.IsPaused())
			{
				criManaMovieController.Pause(sw: true);
			}
		}

		public void Resume()
		{
			if (criManaMovieController.player.IsPaused())
			{
				criManaMovieController.Pause(sw: false);
			}
		}

		public void Dispose()
		{
			if (!(criManaMovieController == null))
			{
				criManaMovieController.player.Dispose();
			}
		}
	}
}
