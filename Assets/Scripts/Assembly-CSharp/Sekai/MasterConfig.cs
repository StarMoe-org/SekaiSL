using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterConfig
	{
		public const string BOOST_MAX_COUNT = "boost_max_count";

		public const string BOOST_RECOVERY_MAX_COUNT = "boost_recovery_max_count";

		public const string BOOST_RECOVERY_SECOND = "boost_recovery_second";

		public const string BOOST_SCALE = "boost_scale";

		public const string RANK_UP_RECOVER_BOOST_COUNT = "rank_up_recover_boost_count";

		public const string DEFAULT_DECK_MEMBER_1 = "default_deck_member_1";

		public const string DEFAULT_DECK_MEMBER_2 = "default_deck_member_2";

		public const string DEFAULT_DECK_MEMBER_3 = "default_deck_member_3";

		public const string DEFAULT_DECK_MEMBER_4 = "default_deck_member_4";

		public const string DEFAULT_DECK_MEMBER_5 = "default_deck_member_5";

		public const string ACTION_SET_BASE_UNIT_EXP = "action_set_base_unit_exp";

		public const string CONTINUE_COST = "continue_cost";

		public const string MULTI_LIVE_POWER_RANGE_UPPER_LIMIT_INIT = "multi_live_power_range_upper_limit_init";

		public const string MULTI_LIVE_POWER_RANGE_LOWER_LIMIT_INIT = "multi_live_power_range_lower_limit_init";

		public const string MULTI_LIVE_POWER_RANGE_UPPER_LIMIT_SPREAD = "multi_live_power_range_upper_limit_spread";

		public const string MULTI_LIVE_POWER_RANGE_LOWER_LIMIT_SPREAD = "multi_live_poert_range_spread_second";

		public const string MULTI_LIVE_POWER_RANGE_SPREAD_SECOND = "multi_live_power_range_spread_second: マルチライブでマッチング閾値を広げる秒数.";

		public const string WEEKLY_RESET_REFERENCE = "weekly_reset_reference";

		public const string DRABLE_BEGINNER_GACHA_HOUR = "drawable_beginner_gacha_hour";

		public const string NOTES_SLIDE_WIDTH_COLLISION = "notes_slide_width_collision";

		public const string NOTES_SLIDE_MISS_MESH = "notes_slide_miss_mesh";

		public const string FLICK_INPUT_JUDGE_DISTANCE = "flick_input_judge_distance";

		public const string ACTION_SET_REWARD_JEWEL_QUANTITY = "action_set_reward_jewel_quantity";

		public const string VIRTUAL_LIVE_SYNC_POLLING_SECOND = "virtual_live_sync_polling_second";

		public const string DATE_CHANGE_HOUR = "date_change_hour";

		public const string VIRTUAL_LIVE_GROUP_MESSAGE_SYNC_COUNT = "virtual_live_group_message_sync_count";

		public const string AUTO_LIVE_DAILY_PLAY_COUNT_LIMIT = "auto_live_daily_play_count_limit";

		public const string AUTO_LIVE_AVAILABLE_BOOST_ITEM_IDS = "auto_live_available_boost_item_ids";

		public const string STORE_URL = "apple_store_url";

		public const string VIRTUAL_LIVE_IGNORE_FULL_USER_IDS = "virtual_live_ignore_full_user_ids";

		public const string INFORMATION_IMAGE_PATH = "information_image_path";

		public const string SVL_RESPOND_TYPE = "svl_respond_type";

		public const string SVL_ROOM_CAPACITY = "svl_room_capacity";

		public const string SVL_ROOM_INTERVAL = "svl_room_interval";

		public const string SVL_SYNC_PLAYER_INTERVAL = "svl_sync_player_interval";

		public const string SVL_CONNECTION_TIMEOUT = "svl_connection_timeout";

		public const string MULTILIVE_CONNECTION_TIMEOUT = "multi_live_connection_timeout";

		public const string FRIEND_COUNT_LIMIT = "friend_count_limit";

		public const string USER_BLOCK_COUNT_LIMIT = "user_block_count_limit";

		public const string FRIEND_REQUEST_MESSAGE_LENGTH_LIMIT = "friend_request_message_length_limit";

		public const string SPECIAL_JACKET_MUSIC_IDS = "special_jacket_music_ids";

		public const string CHEERFUL_CARNIVAL_JUDGE_TEAM_RULE_PLAYER_COUNT = "cheerful_carnival_team_select_free_limit";

		public const string CHEERFUL_CARNIVAL_JUDGE_TEAM_SUSPEND_RECRUITE_RATIO = "cheerful_carnival_team_select_force_rate";

		public const string CHEERFUL_CARNIVAL_JUDGE_TEAM_RECRUITE_RATIO = "cheerful_carnival_team_select_solicitation_rate";

		public const string BOOST_PRESENT_RECEIVABLE_LIMIT = "boost_present_receivable_limit";

		public const string GACHA_SEAL_TICKET_EXCHANGE_TO_GACHA_SEAL_UNABLE_AT = "gacha_seal_ticket_exchange_to_gacha_seal_unable_at";

		public const string CUSTOM_PROFILE_CAN_SNAP_DELTA_ROTATION_DEG = "custom_profile_can_snap_delta_rotation_deg";

		public const string CUSTOM_PROFILE_ROTATION_PER_SNAP_DEG = "custom_profile_rotation_per_snap_deg";

		public const string CUSTOM_PROFILE_UNSNAPPED_ROTATION_THRESHOLD_DEG = "custom_profile_unsnapped_rotation_threshold_deg";

		public const string CUSTOM_PROFILE_CAN_SNAP_DELTA_MOVE_VALUE = "custom_profile_can_snap_delta_move_value";

		public const string CUSTOM_PROFILE_UNSNAPPED_MOVE_THRESHOLD = "custom_profile_unsnapped_move_threshold";

		public const string CUSTOM_PROFILE_DELTA_MOVE_VALUE_PER_SNAP = "custom_profile_delta_move_value_per_snap";

		public const string CUSTOM_PROFILE_MIN_CONTENT_SIZE = "custom_profile_min_content_size";

		public const string CUSTOM_PROFILE_MAX_CONTENT_SCALE = "custom_profile_max_content_scale";

		public const string CUSTOM_PROFILE_SCALE_BASE_SIZE = "custom_profile_scale_base_size";

		public const string CUSTOM_PROFILE_DRAG_MODE_LONG_PRESS_TIME_SEC = "custom_profile_drag_mode_long_press_time_sec";

		public const string CUSTOM_PROFILE_MAX_PLACE_CONTENT_COUNT = "custom_profile_max_place_content_count";

		public const string CUSTOM_PROFILE_THUMBNAIL_PATH_PREFIX = "custom_profile_thumbnail_path_prefix";

		public const string CHARACTER_3D_FORCE_UPDATE_SPRING_BONE_FRAME_COUNT = "force_update_spring_bone_frame_count";

		public const string CUSTOM_PROFILE_MIN_TEXT_SIZE = "custom_profile_min_text_size";

		public const string CUSTOM_PROFILE_MAX_TEXT_SIZE = "custom_profile_max_text_size";

		public const string CUSTOM_PROFILE_TEXT_LINE_SPACING_FACTOR = "custom_profile_text_line_spacing_factor";

		public const string MULTI_LIVE_FEVER_PROGRESS = "multi_live_fever_progress";

		public const string MULTI_LIVE_SUPER_FEVER_PROGRESS = "multi_live_super_fever_progress";

		public const string GOOGLE_BILLING_PENDING_CODE = "google_billing_pending_code";

		public const string EVENT_PIAPRO_POINT_BONUS = "event_piapro_point_bonus";

		public const string DEFAULT_UI_SOUND_VOLUME = "default_ui_sound_volume";

		public const string STREAMING_VIRTUAL_LIVE_UI_SOUND_VOLUME = "streaming_virtual_live_ui_sound_volume";

		public const string LOGIN_STATUS_ONLINE_EXPIRE_SEC = "login_status_online_expire_sec";

		public const string LOGIN_STATUS_SOLO_LIVE_EXPIRE_SEC = "login_status_solo_live_expire_sec";

		public const string LOGIN_STATUS_MULTI_LIVE_EXPIRE_SEC = "login_status_multi_live_expire_sec";

		public const string LOGIN_STATUS_VIRTUAL_LIVE_EXPIRE_SEC = "login_status_virtual_live_expire_sec";

		public const string INVITATION_EXPIRE_SEC = "invitation_expire_sec";

		public const string INVITATION_POLLING_PERIOD_SEC = "invitation_polling_period_sec";

		public const string RANK_MATCH_MATCHING_CLASS_SCALE = "rank_match_matching_class_scale";

		public const string EVENT_ARCHIVE_COMPLETE_READ_REWARD_JEWEL_QUANTITY = "event_archive_complete_read_reward_jewel_quantity";

		public const string DISPLAY_STORY_READ_STATUS = "display_story_read_status";

		public const string WORLD_BLOOM_SUPPORT_DECK_EVENT_ITEM_CORRECTION_VALUE = "world_bloom_support_deck_event_item_correction_value";

		public const string CARD_EPISODE_RELEASE_TICKET_MATERIAL_ID = "card_episode_release_ticket_material_id";

		public const string CARD_EPISODE_RELEASE_COST_QUANTITY = "card_episode_release_cost_quantity";

		public const string MYSEKAI_FIXTURE_GAME_CHARACTER_BONUS_RATE_SCALE = "mysekai_fixture_game_character_bonus_rate_scale";

		public const string WORLD_BLOOM_SUPPORT_DECK_FIXED_ID_FOR_FINALE = "world_bloom_support_deck_fixed_id_for_finale";

		public const string MULTI_LIVE_DECK_TOTAL_POWER_LOWER_MIN = "multi_live_deck_total_power_lower_min";

		public const string MULTI_LIVE_DECK_TOTAL_POWER_LOWER_MAX = "multi_live_deck_total_power_lower_max";

		public const string MULTI_LIVE_DECK_TOTAL_POWER_UPPER_MIN = "multi_live_deck_total_power_upper_min";

		public const string MULTI_LIVE_DECK_TOTAL_POWER_UPPER_MAX = "multi_live_deck_total_power_upper_max";

		public const string CUSTOM_MUSIC_SCORE_RECOMMEND_INPUT_RECENT_PLAYED_MUSIC_IDS_COUNT = "custom_music_score_recommend_input_recent_played_music_ids_count";

		public const string CUSTOM_MUSIC_SCORE_RECOMMEND_INPUT_TOTAL_PLAYED_MUSIC_IDS_COUNT = "custom_music_score_recommend_input_total_played_music_ids_count";

		public const string CUSTOM_MUSIC_SCORE_RECOMMEND_INPUT_RANDOM_MUSIC_IDS_COUNT = "custom_music_score_recommend_input_random_music_ids_count";

		public const string CUSTOM_MUSIC_SCORE_RECOMMEND_INPUT_RECENT_PLAYED_MUSIC_IDS_LOTTERY_COUNT = "custom_music_score_recommend_input_recent_played_music_ids_lottery_count";

		public const string CUSTOM_MUSIC_SCORE_RECOMMEND_INPUT_TOTAL_PLAYED_MUSIC_IDS_LOTTERY_COUNT = "custom_music_score_recommend_input_total_played_music_ids_lottery_count";

		[global::MessagePack.KeyAttribute("configKey")]
		public string configKey;

		[global::MessagePack.KeyAttribute("value")]
		public string value;

		public const string CUSTOM_MUSIC_SCORE_S3_PATH_PREFIX = "custom_music_score_s3_path_prefix";

		public const string CUSTOM_MUSIC_SCORE_PREVIEW_S3_PATH_PREFIX = "custom_music_score_preview_s3_path_prefix";

		public const string CUSTOM_MUSIC_SCORE_DRAFT_MAX_SLOT_COUNT_BASE = "custom_music_score_draft_max_slot_count_base";

		public const string CUSTOM_MUSIC_SCORE_DRAFT_TITLE_MAX_LENGTH = "custom_music_score_draft_title_max_length";

		public const string CUSTOM_MUSIC_SCORE_DRAFT_MEMO_MAX_LENGTH = "custom_music_score_draft_memo_max_length";

		public const string CUSTOM_MUSIC_SCORE_TITLE_MAX_LENGTH = "custom_music_score_title_max_length";

		public const string CUSTOM_MUSIC_SCORE_DESCRIPTION_MAX_LENGTH = "custom_music_score_description_max_length";

		public const string CUSTOM_MUSIC_SCORE_PUBLISHED_COUNT_LIMIT = "custom_music_score_published_count_limit";

		public const string CUSTOM_MUSIC_SCORE_TAG_COUNT_MIN = "custom_music_score_tag_count_min";

		public const string CUSTOM_MUSIC_SCORE_TAG_COUNT_MAX = "custom_music_score_tag_count_max";

		public const string CUSTOM_MUSIC_SCORE_BOOKMARK_LIMIT = "custom_music_score_bookmark_limit";

		public const string CUSTOM_MUSIC_SCORE_JSON_MAX_SIZE_KB = "custom_music_score_json_max_size_kb";
	}
}
