using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Sekai.ApiData;
using Sekai.Live;
using Sekai.MusicScoreMaker.Common;
using Sekai.MusicScoreMaker.Ingame.Models;

namespace Sekai.MusicScoreMaker.OutGame
{
	/// <summary>SekaiSL keeps the editor data from an official chart and the download of a published chart; the server's list, bookmark and filter models are cropped.</summary>
	public static class MusicScoreDataFactory
	{
		[global::JetBrains.Annotations.CanBeNullAttribute]
		public static global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData CreateMusicScoreMakerData(int musicId, string musicDifficulty)
		{
			try
			{
				global::Sekai.Live.MusicScore musicScore = global::Sekai.Live.MusicScoreFactory.Create(musicId, musicDifficulty, isNeedComboNote: false);
				if (musicScore != null)
				{
					return new global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData(musicScore);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
			return null;
		}

		[global::JetBrains.Annotations.ItemCanBeNullAttribute]
		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData> CreateMusicScoreMakerDataAsync(string path, bool isOfficialScore, global::System.Threading.CancellationToken ct)
		{
			return await new global::Sekai.MusicScoreMaker.Common.MusicScoreDataDownloader(global::Sekai.MusicScoreMaker.Common.MusicScoreDataDownloader.DownloadType.Default, isOfficialScore, path).ExecuteAsync(ct);
		}

		[global::JetBrains.Annotations.ItemCanBeNullAttribute]
		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData> CreateMusicScoreMakerDataForPreviewAsync(string path, bool isOfficialScore, global::System.Threading.CancellationToken ct)
		{
			return await new global::Sekai.MusicScoreMaker.Common.MusicScoreDataDownloader(global::Sekai.MusicScoreMaker.Common.MusicScoreDataDownloader.DownloadType.Preview, isOfficialScore, path).ExecuteAsync(ct);
		}
	}
}
