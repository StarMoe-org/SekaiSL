using System;

namespace Sekai.Movie.Player
{
	public class MoviePlayerException : global::System.Exception
	{
		public string Key = string.Empty;

		public MoviePlayerException()
		{
		}

		public MoviePlayerException(string message, string key = null)
			: base(message)
		{
			Key = key;
		}
	}
}
