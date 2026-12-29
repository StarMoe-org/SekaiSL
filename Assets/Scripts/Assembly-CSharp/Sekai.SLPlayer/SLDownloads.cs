using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using ReSekai;
using D = ReSekai.ReSekaiDownloads;
using P = ReSekai.ReSekaiDownloadsPage;

namespace Sekai.SLPlayer
{
	/// <summary>
	/// What SekaiSL downloads ahead (<see cref="ReSekaiDownloads"/>): songs with the vocal versions asked for, every
	/// difficulty (one file), the note skin, effects and sounds as they are set.
	/// </summary>
	public static class SLDownloads
	{
		public const string Song = "song";

		private static MasterDataManager M => CP.SingletonMonoBehaviour<MasterDataManager>.Instance;

		/// <summary>Null for a song of the user's own: it is here.</summary>
		public static D.Item SongItem(MasterMusicAll music, IEnumerable<int> vocals)
		{
			if (music?.musicVocals == null || SLSongs.IsOwn(music.id)) return null;
			int[] ids = vocals.Where(v => v > 0).Distinct().OrderBy(v => v).ToArray();
			if (ids.Length == 0) return null;
			int all = music.musicVocals.Length;
			MasterMusicVocal one = ids.Length == 1 ? music.musicVocals.FirstOrDefault(v => v != null && v.id == ids[0]) : null;
			string note = one != null ? one.caption + (all > 1 ? $"（{all} 个版本中的 1 个）" : string.Empty) : ids.Length == all ? $"全部 {all} 个演唱版本" : $"{all} 个演唱版本中的 {ids.Length} 个";
			return new D.Item { kind = Song, key = music.id.ToString(), title = music.music.title, note = note, options = "vocals=" + string.Join(",", ids) };
		}

		/// <summary>The same, with the versions that are downloaded already.</summary>
		public static D.Item SongWith(MasterMusicAll music, int vocal)
		{
			D.Item before = D.DownloadedOf(Song, music.id.ToString());
			return SongItem(music, before != null ? Vocals(before).Append(vocal) : new[] { vocal });
		}

		public static bool Covers(D.Item have, D.Item want) => !Vocals(want).Except(Vocals(have)).Any();

		private static IEnumerable<int> Vocals(D.Item item)
		{
			return (item.options ?? string.Empty).Replace("vocals=", string.Empty).Split(',').Select(v => int.TryParse(v, out int id) ? id : 0).Where(id => id > 0);
		}

		/// <summary>The version a song is played with unless another is picked: the game's for its "default music" setting, else the first.</summary>
		public static int DefaultVocal(MasterMusicAll music)
		{
			if (music?.musicVocals == null || music.musicVocals.Length == 0) return 0;
			MasterMusicVocalModel vocal = MusicUtility.GetMasterMusicVocal(new MasterMusicAllModel(music), ApplicationLocalSettings.LoadFromStorage().DefaultMusicType);
			return vocal?.Id ?? music.musicVocals.OrderBy(v => v.seq).First().id;
		}

		public static UniTask<List<string>> List(D.Item item, Func<List<string>, UniTask> fetch, CancellationToken ct)
		{
			MasterMusicAll music = int.TryParse(item.key, out int id) ? M.GetMasterMusicAll(id) : null;
			if (music == null) throw new Exception("没有这首歌");
			int[] vocals = Vocals(item).Where(v => M.GetMasterMusicVocal(v) != null).ToArray();
			if (vocals.Length == 0) vocals = new[] { DefaultVocal(music) };
			var names = new HashSet<string>(SLLaunch.LiveBundles(id, vocals[0], AnyDifficulty(music)));
			names.UnionWith(vocals.Select(v => AssetBundleNames.GetLiveMusicName(M.GetMasterMusicVocal(v).assetbundleName)));
			names.Add(AssetBundleNames.GetMusicJacketName(music.music.assetbundleName));
			return UniTask.FromResult(names.ToList());
		}

		private static string AnyDifficulty(MasterMusicAll music)
		{
			return new[] { MusicDifficulty.expert, MusicDifficulty.master, MusicDifficulty.hard, MusicDifficulty.normal, MusicDifficulty.easy }.FirstOrDefault(music.ExistDifficulty).ToString();
		}

		public static D.Item Make(string kind, string key)
		{
			MasterMusicAll music = kind == Song && int.TryParse(key, out int id) ? M.GetMasterMusicAll(id) : null;
			return music == null ? null : SongWith(music, DefaultVocal(music));
		}

		/// <summary>Songs that were played before there was a queue: their chart is here.</summary>
		public static IEnumerable<D.Item> PlayedBefore(IEnumerable<MasterMusicAll> musics)
		{
			return musics.Where(m => D.IsHere(AssetBundleNames.GetLiveMusicScoreName(m.id.ToString("0000") + "_01")))
				.Select(m => SongItem(m, (m.musicVocals ?? new MasterMusicVocal[0]).Where(v => v != null && D.IsHere(AssetBundleNames.GetLiveMusicName(v.assetbundleName))).Select(v => v.id))).Where(i => i != null).ToList();
		}

		/// <summary>批量下载's ranges; the list page says which songs it lists.</summary>
		public static P.Batch[] Batches(Func<IEnumerable<MasterMusicAll>> musics, Func<IEnumerable<MasterMusicAll>> shown, Func<string> shownName)
		{
			var vocals = new P.Choice { Title = "演唱版本", Labels = new[] { "仅默认版本", "全部版本" } };
			List<D.Item> Songs(IEnumerable<MasterMusicAll> list) => list.Select(m => SongItem(m, vocals.Selected == 1 ? (m.musicVocals ?? new MasterMusicVocal[0]).Where(v => v != null).Select(v => v.id) : new[] { DefaultVocal(m) })).Where(i => i != null).ToList();
			return new[]
			{
				new P.Batch
				{
					Name = "歌曲", Unit = "首", Nothing = "这个范围里的歌曲都已下载或在队列里", Choices = new[] { vocals },
					Ranges = new[]
					{
						new P.Range { Name = () => "收藏的歌曲", Empty = "还没有收藏歌曲，可在歌曲页点「收藏」", Items = () => Songs(musics().Where(m => SLFavorites.Has(m.id))) },
						new P.Range { Name = () => "歌曲页当前列表" + shownName(), Items = () => Songs(shown()) },
						new P.Range { Name = () => "全部歌曲", Items = () => Songs(musics()) }
					}
				}
			};
		}
	}
}
