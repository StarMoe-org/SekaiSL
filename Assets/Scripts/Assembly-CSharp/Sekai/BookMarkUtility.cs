using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using UnityEngine;
using UnityEngine.Networking;

namespace Sekai
{
	public static class BookMarkUtility
	{
		public const int DEFAULT_WIDTH = 480;

		public const int DEFAULT_HEIGHT = 270;

		public static string CacheDirectoryPath => global::UnityEngine.Application.temporaryCachePath + "/book_mark";

		public static void CreateBookMark(string text, int storyEpisodeId, int talkId, BookMarkService service, global::UnityEngine.MonoBehaviour executor, global::System.Action<global::Sekai.UserStoryEpisodeBookmark> onPlayBookMark, global::System.Action<global::Sekai.APICore<global::Sekai.PostStoryEpisodeBookmarkRequest, global::Sekai.PostStoryEpisodeBookmarkResponse>> finished, global::System.Action onCancel)
		{
			if (service.UserStoryEpisodeBookmarkList.IsNullOrEmpty())
			{
				service.ExecuteGetBookMark((APIState currentState) =>
				{
					if (currentState == APIState.SuccessComplete)
					{
						ShowCreateBookMarkDialog(text, storyEpisodeId, talkId, service, executor, onPlayBookMark, finished, onCancel);
					}
				});
			}
			else
			{
				ShowCreateBookMarkDialog(text, storyEpisodeId, talkId, service, executor, onPlayBookMark, finished, onCancel);
			}
		}

		private static void ShowCreateBookMarkDialog(string text, int storyEpisodeId, int talkId, BookMarkService service, global::UnityEngine.MonoBehaviour executor, global::System.Action<global::Sekai.UserStoryEpisodeBookmark> onPlayBookMark, global::System.Action<global::Sekai.APICore<global::Sekai.PostStoryEpisodeBookmarkRequest, global::Sekai.PostStoryEpisodeBookmarkResponse>> finished, global::System.Action onCancel)
		{
			global::System.Action action2 = default;
			ScreenManager.Instance.Show2ButtonDialog<BookMarkSettingDialog>(DialogType.BookMarkSettingDialog, "WORD_BOOK_MARK_SETTING", "MSG_BOOK_MARK_NAME_SETTING", "WORD_SANDWITCH", "WORD_CANCEL", null, () =>
			{
				onCancel?.Invoke();
			}).Setup((string name, BookmarkNameEditStatusType type) =>
			{
				OnCreateBookMark(storyEpisodeId, talkId, name, type, service, executor, finished);
			}, () =>
			{
				global::System.Action action = action2;
				BookMarkService bookMarkService = service;
				global::System.Action<global::Sekai.UserStoryEpisodeBookmark> onPlayBookMark2 = onPlayBookMark;
				if (action == null)
				{
					action = (action2 = () =>
					{
						ShowCreateBookMarkDialog(text, storyEpisodeId, talkId, service, executor, onPlayBookMark, finished, onCancel);
					});
				}
				ShowBookMarkListDialog(bookMarkService, onPlayBookMark2, action).Forget();
			}, text, !service.HasLimitCreatedNum());
		}

		private static void OnCreateBookMark(int storyEpisodeId, int talkId, string name, BookmarkNameEditStatusType type, BookMarkService service, global::UnityEngine.MonoBehaviour executor, global::System.Action<global::Sekai.APICore<global::Sekai.PostStoryEpisodeBookmarkRequest, global::Sekai.PostStoryEpisodeBookmarkResponse>> finished)
		{
			executor.StartCoroutine(ScreenShotAsync((string textureEncode) =>
			{
				service.ExecuteCreateBookMark(storyEpisodeId, talkId, name, textureEncode, type, finished);
			}));
		}

		public static async global::Cysharp.Threading.Tasks.UniTask ShowBookMarkListDialog(BookMarkService bookMarkService, global::System.Action<global::Sekai.UserStoryEpisodeBookmark> onPlayBookMark, global::System.Action onCancel, int? selectTalkId = null)
		{
			BookMarkListDialog dialog = ScreenManager.Instance.Show2ButtonDialog<BookMarkListDialog>(DialogType.BookMarkListDialog, "WORD_BOOK_MARK_LIST", null, "WORD_PLAY_BOOK_MARK", "WORD_CLOSE", null, () =>
			{
				onCancel?.Invoke();
			});
			await global::Cysharp.Threading.Tasks.UniTask.DelayFrame(1);
			dialog.Setup(bookMarkService.UserStoryEpisodeBookmarkList.OrderByDescending((UserStoryEpisodeBookmark item) => item.createdAt).ToArray(), bookMarkService.SelectStoryType, (UserStoryEpisodeBookmark userStoryEpisodeBookmark) =>
			{
				DeleteBookMark(userStoryEpisodeBookmark, bookMarkService, onPlayBookMark, onCancel);
			}, (UserStoryEpisodeBookmark userStoryEpisodeBookmark) =>
			{
				RenameBookMark(userStoryEpisodeBookmark, bookMarkService, onPlayBookMark, onCancel);
			}, onPlayBookMark, selectTalkId);
		}

		private static void RenameBookMark(UserStoryEpisodeBookmark userStoryEpisodeBookmark, BookMarkService bookMarkService, global::System.Action<global::Sekai.UserStoryEpisodeBookmark> onPlayBookMark, global::System.Action onCancelBookMarkList)
		{
			int storyEpisodeId = userStoryEpisodeBookmark.storyEpisodeId;
			int talkId = userStoryEpisodeBookmark.talkId;
			int storyEpisodeId2 = storyEpisodeId;
			ScreenManager.Instance.Show2ButtonDialog<BookMarkRenameDialog>(DialogType.BookMarkRenameDialog, "WORD_BOOK_MARK_LIST", null, "WORD_DECIDE", "WORD_CANCEL", null, () =>
			{
				int value = talkId;
				BookMarkService bookMarkService2 = bookMarkService;
				global::System.Action<global::Sekai.UserStoryEpisodeBookmark> onPlayBookMark2 = onPlayBookMark;
				global::System.Action onCancel = onCancelBookMarkList;
				int? num = null;
				ShowBookMarkListDialog(bookMarkService2, onPlayBookMark2, onCancel, value).Forget();
			}).Setup(userStoryEpisodeBookmark.name, (string name, BookmarkNameEditStatusType type) =>
			{
				OnRenameBookMark(storyEpisodeId2, talkId, name, type, bookMarkService, onPlayBookMark, onCancelBookMarkList);
			});
		}

		private static void OnRenameBookMark(int storyEpisodeId, int talkId, string name, BookmarkNameEditStatusType type, BookMarkService bookMarkService, global::System.Action<global::Sekai.UserStoryEpisodeBookmark> onPlayBookMark, global::System.Action onCancelBookMarkList)
		{
			bookMarkService.ExecuteRenameBookMark(storyEpisodeId, talkId, name, type, (APICore<PatchStoryEpisodeBookmarkRequest, UserStoryEpisodeBookmark> _) =>
			{
				ShowBookMarkListDialog(bookMarkService, onPlayBookMark, onCancelBookMarkList).Forget();
			});
		}

		private static void DeleteBookMark(UserStoryEpisodeBookmark userStoryEpisodeBookmark, BookMarkService bookMarkService, global::System.Action<global::Sekai.UserStoryEpisodeBookmark> onPlayBookMark, global::System.Action onCancel)
		{
			int storyEpisodeId = userStoryEpisodeBookmark.storyEpisodeId;
			ScreenManager.Instance.Show2ButtonDialog<DeleteBookMarkDialog>(DialogType.DeleteBookMarkDialog, "WORD_CONFIRM_REMOVE_BOOK_MARK_TITLE", null, "WORD_REMOVE", "WORD_CANCEL", () =>
			{
				UserStoryEpisodeBookmark userStoryEpisodeBookmark2 = userStoryEpisodeBookmark;
				bookMarkService.ExecuteDeleteBookMark(storyEpisodeId, userStoryEpisodeBookmark2.talkId, (APICore<EmptyRequest, StoryEpisodeBookmarkResponse> apiCore) =>
				{
					if (apiCore.CurrentState == APIState.SuccessComplete)
					{
						DeleteThumbnailCache(userStoryEpisodeBookmark.thumbnailPath);
					}
					ShowBookMarkListDialog(bookMarkService, onPlayBookMark, onCancel).Forget();
				});
			}, () =>
			{
				int talkId = userStoryEpisodeBookmark.talkId;
				global::System.Action<global::Sekai.UserStoryEpisodeBookmark> onPlayBookMark2 = onPlayBookMark;
				global::System.Action onCancel2 = onCancel;
				BookMarkService bookMarkService2 = bookMarkService;
				int? num = null;
				ShowBookMarkListDialog(bookMarkService2, onPlayBookMark2, onCancel2, talkId).Forget();
			}).Setup(userStoryEpisodeBookmark);
		}

		public static global::System.Collections.IEnumerator ScreenShotAsync(global::System.Action<string> onFinish)
		{
			ScreenLayerTouchEffect layerComponent = ScreenManager.Instance.GetLayerComponent<ScreenLayerTouchEffect>(MenuScreenType.TouchEffect);
			if (layerComponent != null)
			{
				layerComponent.EndAllEffect();
			}
			int height = global::UnityEngine.Screen.height;
			int width = global::UnityEngine.Screen.width;
			int height2 = 270;
			int width2 = 480;
			int height3;
			int width3;
			if ((float)height / (float)width < 0.5625f)
			{
				int num;
				if ((float)height / (float)width / 0.5625f * 270f == float.PositiveInfinity)
				{
					num = int.MinValue;
				}
				else
				{
					float num2 = (float)height / (float)width / 0.5625f * 270f;
					num = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
				}
				height2 = num;
				int num3;
				if ((float)height / (float)width / 0.5625f * 270f == float.PositiveInfinity)
				{
					num3 = int.MinValue;
				}
				else
				{
					float num4 = (float)height / (float)width / 0.5625f * 270f;
					num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
				}
				height3 = num3;
				width3 = 480;
			}
			else
			{
				int num5;
				if (480f / ((float)height / (float)width / 0.5625f) == float.PositiveInfinity)
				{
					num5 = int.MinValue;
				}
				else
				{
					float num6 = 480f / ((float)height / (float)width / 0.5625f);
					num5 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
				}
				width2 = num5;
				int num7;
				if (480f / ((float)height / (float)width / 0.5625f) == float.PositiveInfinity)
				{
					num7 = int.MinValue;
				}
				else
				{
					float num8 = 480f / ((float)height / (float)width / 0.5625f);
					num7 = ((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0);
				}
				height3 = 270;
				width3 = num7;
			}
			global::UnityEngine.RenderTexture cameraTexture = new global::UnityEngine.RenderTexture(width3, height3, 24);
			global::UnityEngine.Camera[] allCameras = global::UnityEngine.Camera.allCameras;
			if (allCameras.Length >= 1)
			{
				long num9 = 0L;
				int num10 = 0;
				while (true)
				{
					global::UnityEngine.Camera camera = allCameras[(nint)num9];
					global::UnityEngine.RenderTexture targetTexture = camera.targetTexture;
					camera.targetTexture = cameraTexture;
					camera.Render();
					camera.targetTexture = targetTexture;
					if (num10 + 1 >= allCameras.Length)
					{
						break;
					}
					num9 = (uint)(num10 + 1);
					num10++;
				}
			}
			yield return new global::UnityEngine.WaitForEndOfFrame();
			global::UnityEngine.Texture2D texture2D = new global::UnityEngine.Texture2D(global::UnityEngine.Screen.width, global::UnityEngine.Screen.height, global::UnityEngine.TextureFormat.ARGB32, mipChain: false);
			texture2D.ReadPixels(new global::UnityEngine.Rect(0f, 0f, global::UnityEngine.Screen.width, global::UnityEngine.Screen.height), 0, 0);
			texture2D.Apply();
			global::UnityEngine.Texture2D tex = ScreenShotUtility.Resize(texture2D, width2, height2);
			global::UnityEngine.RenderTexture.active = null;
			onFinish?.Invoke(global::CP.Base64Utility.Encode(tex.EncodeToJPG()));
			cameraTexture.Release();
		}

		public static global::System.Collections.IEnumerator GetCacheOrDownloadThumbnailTexture(string imagePath, global::System.Action<global::UnityEngine.Texture2D> callback)
		{
			string filePath = CacheDirectoryPath + "/" + imagePath;
			string path = filePath;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::System.IO.Path).TypeHandle);
			string directoryName = global::System.IO.Path.GetDirectoryName(path);
			if (!global::System.IO.Directory.Exists(directoryName))
			{
				global::System.IO.Directory.CreateDirectory(directoryName);
			}
			global::UnityEngine.Texture2D texture = null;
			if (global::System.IO.File.Exists(filePath))
			{
				byte[] data = global::System.IO.File.ReadAllBytes(filePath);
				texture = new global::UnityEngine.Texture2D(1, 1);
				texture.LoadImage(data);
				texture.Apply();
			}
			else
			{
				using global::CP.UnityWebRequestClient client = new global::CP.UnityWebRequestClient();
				string sekaiGameAPIDomain = EnvironmentConfig.SekaiGameAPIDomain;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::System.IO.Path).TypeHandle);
				string text = global::System.IO.Path.Combine(sekaiGameAPIDomain, imagePath);
				global::UnityEngine.Networking.UnityWebRequest.ClearCookieCache(new global::System.Uri(text));
				client.Get(text, new global::UnityEngine.Networking.DownloadHandlerTexture());
				client.SendRequest();
				yield return client.WaitForResponse();
				global::CP.UnityWebRequestClient unityWebRequestClient = client;
				global::CP.HttpResult resultInfo = unityWebRequestClient.ResultInfo;
				if (resultInfo.HttpStatus == global::CP.HttpResult.Status.Success)
				{
					texture = unityWebRequestClient.ResponseTexture;
				}
				else
				{
					global::CP.LogUtility.LogError($"Download image failed because of [{resultInfo.StatusCode}]: {client.ResultInfo.ErrorMessage}");
				}
				global::UnityEngine.WaitForEndOfFrame waitForEndOfFrame = new global::UnityEngine.WaitForEndOfFrame();
				global::UnityEngine.Texture2D saveBuffer = new global::UnityEngine.Texture2D(texture.width, texture.height);
				saveBuffer.SetPixels32(texture.GetPixels32());
				saveBuffer.Apply();
				yield return waitForEndOfFrame;
				global::System.IO.File.WriteAllBytes(filePath, saveBuffer.EncodeToPNG());
				yield return waitForEndOfFrame;
				UnityEngine.Object.DestroyImmediate(saveBuffer);
				yield return waitForEndOfFrame;
			}
			callback(texture);
		}

		public static void DeleteThumbnailCache(string imagePath)
		{
			string path = CacheDirectoryPath + "/" + imagePath;
			if (global::System.IO.File.Exists(path))
			{
				global::System.IO.File.Delete(path);
			}
		}
	}
}
