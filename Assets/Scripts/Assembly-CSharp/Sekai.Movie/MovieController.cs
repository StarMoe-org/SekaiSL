using Sekai.Movie.Player;
using UnityEngine;

namespace Sekai.Movie
{
	public class MovieController
	{
		public global::Sekai.Movie.Player.MoviePlayer MoviePlayer;

		public global::Sekai.Movie.Player.MoviePlayerState MoviePlayerState;

		public readonly bool OwnsAssetBundleRef;

		public readonly global::UnityEngine.GameObject RenderTarget;

		public bool IsAssetBundleRefReturned { get; private set; }

		public bool TryMarkAssetBundleRefReturned()
		{
			if (OwnsAssetBundleRef)
			{
				if (IsAssetBundleRefReturned)
				{
					return false;
				}
				IsAssetBundleRefReturned = true;
				return true;
			}
			return false;
		}

		public MovieController(string key, global::UnityEngine.GameObject gameObject, MovieData movieData, global::UnityEngine.Shader shader = null, bool ownsAssetBundleRef = false)
		{
			MoviePlayer = new global::Sekai.Movie.Player.MoviePlayer(key, gameObject, movieData, shader);
			MoviePlayerState = new global::Sekai.Movie.Player.MoviePlayerState();
			RenderTarget = gameObject;
			OwnsAssetBundleRef = ownsAssetBundleRef;
		}
	}
}
