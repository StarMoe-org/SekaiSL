using System;

namespace Sekai
{
	public interface IUserColorfulPass
	{
		int ColorfulPassId { get; }

		global::System.DateTime ExpiredAt { get; }
	}
}
