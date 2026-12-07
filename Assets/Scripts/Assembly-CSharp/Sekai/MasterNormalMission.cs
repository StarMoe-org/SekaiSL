using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterNormalMission
	{
		public const string FINISH_TUTORIAL = "finish_tutorial";

		public const string EQUIP_ANOTHER_COSTUME_3D = "equip_another_costum_3d";

		public const string MAKE_RARE_COSTUME_3D = "make_rare_costume_3d";

		public const string MAKE_ANOTHER_COLOR_COSTUME_3D = "make_another_color_costume_3d";

		public const string INHERIT_DATA = "inherit_data";

		public const string SKILL_LEVEL_2 = "skill_level_2";

		public const string MASTER_RANK_2 = "master_rank_2";

		public const string CHARACTER_RANK_5 = "character_rank_5";

		public const string SET_HONOR = "set_honor";

		public const string PLAY_MULTI_LIVE = "play_multi_live";

		public const string PLAY_PRIVATE_MULTI_LIVE = "play_private_multi_live";

		public const string WATCH_VIRTUAL_LIVE = "watch_virtual_live";

		public const string WATCH_PRIVATE_VIRTUAL_LIVE = "watch_private_virtual_live";

		public const string PLAY_LIVE_ANOTHER_VOCAL = "play_live_another_vocal";

		public const string CHANGE_LIVE2D_COSTUME = "change_live2d_costume";

		public const string CHANGE_DANCE_FORMATION = "change_dance_formation";

		public const string SET_VIRTUAL_LIVE_STAMP = "set_virtual_live_stamp";

		public const string CLEAR_SOLO_CHALLENGE = "clear_solo_challenge_live";

		public const string CLEAR_DUO_CHALLENGE_LIVE = "clear_duo_challenge_live";

		public const string MAKE_FRIEND = "make_friend";

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("normalMissionType")]
		public string normalMissionType;

		[global::MessagePack.KeyAttribute("requirement")]
		public int requirement;

		[global::MessagePack.KeyAttribute("sentence")]
		public string sentence;

		
	}
}
