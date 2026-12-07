using System.Collections.Generic;
using CP;
using CriWare;
using CriWare.CriMana;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Movie.Player
{
	public abstract class MovieBasePlayer
	{
		public const int MOVIE_MAX_ENTRIES = 3;

		protected string keyword;

		protected global::CriWare.CriManaMovieController criManaMovieController;

		protected global::Sekai.Movie.MovieData data;

		protected global::System.Collections.Generic.List<int> entryCountList = new global::System.Collections.Generic.List<int>();

		protected int movieAddCount;

		protected bool isPlayLoop;

		protected const float STOP_WAIT_TIMEOUT_SECONDS = 5f;

		protected const float PREPARE_WAIT_TIMEOUT_SECONDS = 10f;

		protected bool IsCriStatusUpdatable
		{
			get
			{
				if (criManaMovieController == null)
				{
					return false;
				}
				return criManaMovieController.isActiveAndEnabled;
			}
		}

		protected void SetMovieFile(string movieFile, CriWare.CriMana.Player.SetMode mode)
		{
			if (criManaMovieController.player.SetFile(null, movieFile, mode))
			{
				return;
			}
			string text = "Read Error Movie File : $" + movieFile;
			global::CP.LogUtility.LogError(text);
			throw new MoviePlayerException(text, keyword);
		}

		protected async global::Cysharp.Threading.Tasks.UniTask<bool> WaitStatus(CriWare.CriMana.Player.Status checkStatus, float timeoutSeconds = 0f)
		{
			bool hasTimeout = timeoutSeconds > 0f;
			float deadline = global::UnityEngine.Time.realtimeSinceStartup + timeoutSeconds;
			bool isTimeout = false;
			bool isNotUpdatable = false;
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() =>
			{
				if (!(criManaMovieController == null))
				{
					if (hasTimeout && !IsCriStatusUpdatable)
					{
						isNotUpdatable = true;
						return true;
					}
					CriWare.CriMana.Player.Status status = criManaMovieController.player.status;
					if (status == CriWare.CriMana.Player.Status.Error)
					{
						global::CP.LogUtility.LogError("An error occurred during movie operation");
						throw new MoviePlayerException("An error occurred during movie operation");
					}
					if (status == checkStatus)
					{
						return true;
					}
					if (hasTimeout)
					{
						if (!(global::UnityEngine.Time.realtimeSinceStartup >= deadline))
						{
							return false;
						}
						isTimeout = true;
						return true;
					}
					return false;
				}
				return true;
			});
			return !isNotUpdatable && !isTimeout;
		}
	}
}
