using System.Collections.Generic;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterPreliminaryTournament
	{
		public const string FIRST_TOURNAMENT_TYPE = "first";

		public const string SECOND_TOURNAMENT_TYPE = "second";

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("preliminaryTournamentType")]
		public string preliminaryTournamentType;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("endAt")]
		public long endAt;

		[global::MessagePack.KeyAttribute("releaseConditionId")]
		public int releaseConditionId;

		

		
	}
}
