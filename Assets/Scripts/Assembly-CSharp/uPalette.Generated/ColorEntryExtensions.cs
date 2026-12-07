using System;

namespace uPalette.Generated
{
	public static class ColorEntryExtensions
	{
		public static string ToEntryId(this ColorEntry entry)
		{
			if ((uint)entry < 60u)
			{
				return entry switch
				{
					ColorEntry.base_dbl => "52b8e92b-8f31-472f-90e4-e1d056d97f0a", 
					ColorEntry.base_dbl_a50 => "dbd2484f-07b2-4c6f-9532-d898e1add02f", 
					ColorEntry.base_wh => "f6fcc356-bcab-4fe5-95a2-d51f0956c0e4", 
					ColorEntry.base_gn => "b69386e6-4ab1-4822-9350-7a80ac69f66a", 
					ColorEntry.base_pk => "d93e42ef-060c-4f1f-a45b-5a867bbcdb38", 
					ColorEntry.base_rd => "7e511786-e752-47a5-961d-5aa98ccd664c", 
					ColorEntry.base_lgr => "97144667-3f76-4dda-aa37-56a4fef7235f", 
					ColorEntry.base_bgr => "3a9ab456-bc05-4a6f-b1ee-eb1f087769fb", 
					ColorEntry.base_gr => "988af3b9-e0c0-4cc5-858f-fa3a0395c5c3", 
					ColorEntry.base_dgr => "29188d96-b56e-4c7d-9956-7d73c835a01f", 
					ColorEntry.base_lyw => "8802ff5d-6727-43a9-a678-ed89f63ac520", 
					ColorEntry.base_empty1 => "2761ddc7-0ffd-436f-b0af-1f78cf5259e8", 
					ColorEntry.base_empty2 => "54a15d67-c755-4cc2-8fed-f9f86511a39d", 
					ColorEntry.base_dsb_a50 => "92431d8d-b71e-4c7f-80f0-b39a5d5d1096", 
					ColorEntry.text_dbl => "1b297916-c385-4f5e-bc7c-541e1a061841", 
					ColorEntry.text_gn => "9d6ef8d7-184c-4155-a936-9ffd40aee31a", 
					ColorEntry.text_pk => "af0827a8-dde2-4ed2-9f64-42bd35370f4e", 
					ColorEntry.text_rd => "34d816e1-9d7d-4f80-909c-95a85dcdd2e3", 
					ColorEntry.text_wh => "ce6baabd-063b-4295-b5ec-d99c87fd0d3c", 
					ColorEntry.text_lbl => "8d98b646-8572-4cce-bc63-ac57f316db3e", 
					ColorEntry.gauge_gn => "1d5bda10-1140-46b3-b251-7aa0cbd0e9be", 
					ColorEntry.player_none => "ab6a1cbb-1281-4100-ba84-846ec488ec3b", 
					ColorEntry.player_1 => "9bb70023-6d95-4b22-9c89-17f991399e90", 
					ColorEntry.player_2 => "0e47f5de-9c51-41e5-8171-f0e4dbba8b9b", 
					ColorEntry.player_3 => "bfd9bf29-7d57-4faf-b078-9ab887988c2a", 
					ColorEntry.player_4 => "a6c3755b-c415-42e1-ade8-11d5cad52a83", 
					ColorEntry.player_5 => "73536fb6-00f4-449b-8b59-fcce8ffbcee7", 
					ColorEntry.difficulty_easy => "670cff8a-1cc9-44a9-a84f-d745f76b74d5", 
					ColorEntry.difficulty_normal => "54e54e2b-9bb3-4e77-8f74-792c65a6c03a", 
					ColorEntry.difficulty_hard => "5260b474-0fef-4044-a0ea-684bbf23762c", 
					ColorEntry.difficulty_expert => "0f2c40af-5986-475f-a7d8-5b2b0cfc7402", 
					ColorEntry.difficulty_master => "ca3f45c7-12ef-452b-9a00-d703049f5394", 
					ColorEntry.live_rankmatch => "478803fb-87cf-4962-b0b2-baef962c567f", 
					ColorEntry.live_rival => "a33d6ccd-2dad-45fe-9e48-132ebeb9ba61", 
					ColorEntry.live_you => "c5aecf95-a555-4f73-ad20-2fcd2c46ff31", 
					ColorEntry.rank_chr => "678bd622-193c-4c45-a9b2-1f7ca9e8e14b", 
					ColorEntry.rank_kizuna => "72bac268-e7b8-4edc-8d5f-e7ae4be4d83e", 
					ColorEntry.difficulty_none => "6b4fa67c-d895-42bf-b19c-2a3db3e32002", 
					ColorEntry.challengeStage_1 => "d05b1f44-15db-4f53-9555-5bb2bed8d7a2", 
					ColorEntry.challengeStage_2 => "929dac2d-02e2-4194-8db7-c5e6e38e925a", 
					ColorEntry.challengeStage_3 => "766fe407-74e2-4a92-a997-a064c977e664", 
					ColorEntry.challengeStage_4 => "648e9298-670d-4f4e-adbb-18ecdf4cd69c", 
					ColorEntry.challengeStage_5 => "6f7aa696-50d7-4ba8-acfb-3fce879138d2", 
					ColorEntry.tap_wh_1 => "ac6cec9d-1cc2-43b1-87d9-81cd31c387aa", 
					ColorEntry.tap_gn_1 => "c7494b6b-6f94-4a5a-b5c3-ed169e39c4be", 
					ColorEntry.tap_gn_2 => "d1b3a3b3-3655-4189-b339-ee2603d06c2b", 
					ColorEntry.tap_gn_3 => "d42f9f2c-861d-4053-b122-7902e459d3d5", 
					ColorEntry.tap_gn_4 => "6fdd8cac-6ccb-4f7b-be9e-3d0d200a031d", 
					ColorEntry.base_dbl_a30 => "acc4715c-db0a-4bf7-9b70-8bc0c4a60a6b", 
					ColorEntry.disable_a50 => "cd1f471c-0a9c-42de-a69a-c1eab9d43fd8", 
					ColorEntry.base_wh_a0 => "f44225df-8d88-4afa-9ccd-0a166faba8ba", 
					ColorEntry.text_dgr_a50 => "5cefd3c8-2f35-4b90-b7ed-5c949e627066", 
					ColorEntry.text_wh_a30 => "a46537cf-68e5-4ee1-9721-ecc54b22b436", 
					ColorEntry.difficulty_append => "b3bb248a-5bfb-4201-9987-f50c492926f0", 
					ColorEntry.base_lgr_a80 => "4b1119db-6a46-4441-9f2e-234383182cd3", 
					ColorEntry.normal_stamina => "f37268e8-aaa6-4674-b4ff-f38a6d7aab9a", 
					ColorEntry.decrease_stamina => "db89fd70-eccf-4921-8eeb-f36b539ec8c4", 
					ColorEntry.challengeStage_6 => "9548ce72-781f-4cf2-99af-5269185505bc", 
					ColorEntry.base_wh_a20 => "96f17cd6-d8da-4f17-84a9-203b91ecf4ce", 
					_ => "42b93290-ed3e-4f69-972b-04b66b6be42b", 
				};
			}
			throw new global::System.ArgumentOutOfRangeException("entry", entry, null);
		}
	}
}
