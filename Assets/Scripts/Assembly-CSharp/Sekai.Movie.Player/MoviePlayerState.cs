using CriWare.CriMana;

namespace Sekai.Movie.Player
{
	public class MoviePlayerState
	{
		public bool IsPlaying { get; set; }

		public bool IsUnloading { get; set; }

		public CriWare.CriMana.Player.Status PlayerStatus { get; set; } = CriWare.CriMana.Player.Status.Prep;

		public MoviePlayerState()
		{
			IsPlaying = false;
			IsUnloading = false;
		}
	}
}
