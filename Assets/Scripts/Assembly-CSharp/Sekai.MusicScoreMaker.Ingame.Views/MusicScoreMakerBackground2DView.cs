using System;
using System.Collections;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class MusicScoreMakerBackground2DView : global::UnityEngine.MonoBehaviour
	{
		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003CSetJacketAsync_003Ed__26 : global::System.Runtime.CompilerServices.IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public MusicScoreMakerBackground2DView _003C_003E4__this;

			public int musicId;

			public global::System.Threading.CancellationToken ct;

			internal bool _003CwasActive_003E5__2;

			internal (string assetBundleName, string fileName) _003Cinfo_003E5__3;

			internal global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.Texture2D>.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				bool flag = default;
				int num3;
				try
				{
					int num = _003C_003E1__state;
					MusicScoreMakerBackground2DView musicScoreMakerBackground2DView = _003C_003E4__this;
					if (num != 0)
					{
						global::UnityEngine.SpriteRenderer[] jacketRenderers = musicScoreMakerBackground2DView._jacketRenderers;
						if (jacketRenderers != null && jacketRenderers.Length != 0)
						{
							if (!(_003CwasActive_003E5__2 = musicScoreMakerBackground2DView.gameObject.activeSelf))
							{
								musicScoreMakerBackground2DView.gameObject.SetActive(value: true);
							}
							goto IL_0105;
						}
						goto end_IL_0006;
					}
					IL_0105:
					try
					{
						global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.Texture2D>.Awaiter awaiter;
						if (num == 0)
						{
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							_003C_003E1__state = -1;
							flag = true;
						}
						else
						{
							flag = (uint)num >> 31 != 0;
							flag = (uint)num >> 31 != 0;
							musicScoreMakerBackground2DView.ClearJacket();
							flag = (uint)num >> 31 != 0;
							string currentJacketAssetBundleName = musicScoreMakerBackground2DView._currentJacketAssetBundleName;
							flag = (uint)num >> 31 != 0;
							if (!string.IsNullOrEmpty(currentJacketAssetBundleName))
							{
								flag = (uint)num >> 31 != 0;
								string currentJacketAssetBundleName2 = musicScoreMakerBackground2DView._currentJacketAssetBundleName;
								flag = (uint)num >> 31 != 0;
								global::Sekai.AssetBundleUtility.UnloadAssetBundle(currentJacketAssetBundleName2);
								flag = (uint)num >> 31 != 0;
								musicScoreMakerBackground2DView._currentJacketAssetBundleName = null;
								flag = (uint)num >> 31 != 0;
							}
							flag = (uint)num >> 31 != 0;
							global::Sekai.MasterDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
							flag = (uint)num >> 31 != 0;
							int id = musicId;
							flag = (uint)num >> 31 != 0;
							global::Sekai.MasterMusicAll masterMusicAll = instance.GetMasterMusicAll(id);
							flag = (uint)num >> 31 != 0;
							flag = (uint)num >> 31 != 0;
							global::Sekai.MasterMusicAllModel musicAll = new global::Sekai.MasterMusicAllModel(masterMusicAll);
							global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.MusicUtility).TypeHandle);
							flag = (uint)num >> 31 != 0;
							_003Cinfo_003E5__3 = global::Sekai.MusicUtility.GetJacketResourceInfo(musicAll);
							flag = (uint)num >> 31 != 0;
							string item = _003Cinfo_003E5__3.assetBundleName;
							string item2 = _003Cinfo_003E5__3.fileName;
							global::System.Threading.CancellationToken cancellationToken = ct;
							flag = (uint)num >> 31 != 0;
							global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.Texture2D> task = global::Sekai.AssetBundleUtility.LoadOrDownloadAssetAsync<global::UnityEngine.Texture2D>(item, item2, disposeAssetBundle: false, cancellationToken);
							flag = (uint)num >> 31 != 0;
							if (task.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.Texture2D>.Awaiter awaiter2 = new global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.Texture2D>.Awaiter(in task);
								flag = (uint)num >> 31 != 0;
								awaiter = awaiter2;
								goto IL_05f2;
							}
							_003C_003E1__state = 0;
							_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.Texture2D>.Awaiter(in task);
							flag = false;
							global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.Texture2D>.Awaiter awaiter3 = new global::Cysharp.Threading.Tasks.UniTask<global::UnityEngine.Texture2D>.Awaiter(in task);
							flag = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
							goto end_IL_0105;
						}
						IL_05f2:
						global::UnityEngine.Texture2D result = awaiter.GetResult();
						if (!(result != null))
						{
							goto IL_0b95;
						}
						musicScoreMakerBackground2DView._currentJacketAssetBundleName = _003Cinfo_003E5__3.assetBundleName;
						long num2 = 4L;
						while (true)
						{
							global::UnityEngine.SpriteRenderer[] jacketRenderers2 = musicScoreMakerBackground2DView._jacketRenderers;
							if (num2 + -4L >= jacketRenderers2.Length)
							{
								break;
							}
							if (jacketRenderers2[(nint)(num2 + -4L)] != null)
							{
								global::UnityEngine.SpriteRenderer[] jacketRenderers3 = musicScoreMakerBackground2DView._jacketRenderers;
								if ((uint)(num2 + -4L) >= (uint)jacketRenderers3.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								jacketRenderers3[(nint)(num2 + -4L)].sprite = global::UnityEngine.Sprite.Create(result, new global::UnityEngine.Rect(0f, 0f, result.width, result.height), new global::UnityEngine.Vector2
								{
									x = 0.5f,
									y = 0.5f
								});
								musicScoreMakerBackground2DView._jacketRenderers[(nint)(num2 + -4L)].gameObject.SetActive(value: true);
							}
							num2++;
						}
						goto IL_0b81;
						end_IL_0105:;
					}
					catch (global::System.Exception ex)
					{
						try
						{
							global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "Failed to load jacket for musicId {0}: {1}", musicId, ex.Message);
							num3 = 16;
						}
						finally
						{
							if (flag && !_003CwasActive_003E5__2 && musicScoreMakerBackground2DView.gameObject != null)
							{
								musicScoreMakerBackground2DView.gameObject.SetActive(value: false);
							}
						}
						goto end_IL_0006;
					}
					flag = false;
					global::System.Exception ex2 = null;
					num3 = 9;
					IL_0bc1:
					if (flag && !_003CwasActive_003E5__2 && musicScoreMakerBackground2DView.gameObject != null)
					{
						musicScoreMakerBackground2DView.gameObject.SetActive(value: false);
					}
					if (ex2 == null)
					{
						goto IL_0d1f;
					}
					throw ex2;
					IL_0b81:
					musicScoreMakerBackground2DView._needsRendering = true;
					IL_0b95:
					_003Cinfo_003E5__3 = default;
					ex2 = null;
					num3 = 16;
					goto IL_0bc1;
					end_IL_0006:;
				}
				catch (global::System.Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				goto IL_0d47;
				IL_0d1f:
				if ((num3 | 0x10) != 16)
				{
					return;
				}
				IL_0d47:
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public void SetStateMachine(global::System.Runtime.CompilerServices.IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("jacketCamera")]
		private global::UnityEngine.Camera backgroundCamera;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer backgroundRenderer;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("jackets")]
		private global::UnityEngine.SpriteRenderer[] _jacketRenderers;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RenderTexture backgroundTexture;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.RawImage displayRawImage;

		[global::UnityEngine.SerializeField]
		private int textureWidth = 1920;

		[global::UnityEngine.SerializeField]
		private int textureHeight = 1080;

		[global::UnityEngine.SerializeField]
		private bool createRenderTexture = true;

		private const string DEFAULT_BACKGROUND_ASSET_BUNDLE = "live/2dmode/background/default";

		private const string DEFAULT_BACKGROUND_FILE_NAME = "default";

		private global::UnityEngine.RenderTexture _createdRenderTexture;

		private string _currentJacketAssetBundleName;

		private bool _isInitialized;

		private bool _needsRendering;

		public void Setup()
		{
			SetupAsync(0).Forget();
		}

		public async global::Cysharp.Threading.Tasks.UniTask SetupAsync(int musicId, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			_isInitialized = false;
			_needsRendering = false;
			SetupRenderTexture();
			global::UnityEngine.SpriteRenderer[] jacketRenderers = _jacketRenderers;
			if (jacketRenderers != null)
			{
				long num = 4L;
				while (num + -4L < jacketRenderers.Length)
				{
					if (jacketRenderers[(nint)(num + -4L)] != null)
					{
						_jacketRenderers[(nint)(num + -4L)].gameObject.SetActive(value: false);
					}
					jacketRenderers = _jacketRenderers;
					num++;
				}
			}
			LoadDefaultBackground();
			global::CP.GameObjectUtility.ChangeLayer(gameObject, gameObject.layer, includeChildren: true);
			AdjustCameraClipPlanes();
			if (musicId >= 1)
			{
				await SetJacketAsync(musicId, ct);
			}
			_isInitialized = true;
			_needsRendering = true;
		}

		[global::System.ObsoleteAttribute("Use SetupAsync instead")]
		public void Setup(int musicId)
		{
			SetupAsync(musicId).Forget();
		}

		private global::System.Collections.IEnumerator DeactivateNextFrame()
		{
			yield return null;
			gameObject.SetActive(value: false);
		}

		private async global::Cysharp.Threading.Tasks.UniTask DeactivateNextFrameAsync()
		{
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			if (gameObject != null)
			{
				gameObject.SetActive(value: false);
			}
		}

		private void OnEnable()
		{
			if (_isInitialized && _needsRendering)
			{
				RenderOnEnableAsync().Forget();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask RenderOnEnableAsync()
		{
			RenderBackground();
			await DeactivateNextFrameAsync();
			_needsRendering = false;
		}

		private void AdjustCameraClipPlanes()
		{
			if (!(backgroundCamera == null) && !(backgroundRenderer == null))
			{
				global::UnityEngine.Vector3 position = backgroundCamera.transform.position;
				global::UnityEngine.Vector3 position2 = backgroundRenderer.transform.position;
				if ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) < 1f)
				{
					global::UnityEngine.Camera camera = backgroundCamera;
					float num = (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) * 0.1f;
					float num2 = 0.01f;
					float num3 = num;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					camera.nearClipPlane = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 > num2)) ? num2 : num3))))));
					global::UnityEngine.Camera camera2 = backgroundCamera;
					float nearClipPlane = camera2.nearClipPlane;
					camera2.farClipPlane = ((!(nearClipPlane + 0.1f > (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) * 3f)) ? ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) * 3f) : (nearClipPlane + 0.1f));
				}
			}
		}

		private void SetupRenderTexture()
		{
			if (backgroundCamera == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "backgroundCamera is null");
				return;
			}
			int num = ((global::UnityEngine.Screen.width <= 0) ? textureWidth : global::UnityEngine.Screen.width);
			int num2 = ((global::UnityEngine.Screen.height <= 0) ? textureHeight : global::UnityEngine.Screen.height);
			if (createRenderTexture)
			{
				if (_createdRenderTexture != null && (_createdRenderTexture.width != num || _createdRenderTexture.height != num2))
				{
					_createdRenderTexture.Release();
					UnityEngine.Object.Destroy(_createdRenderTexture);
					_createdRenderTexture = null;
				}
				if (_createdRenderTexture == null)
				{
					_createdRenderTexture = new global::UnityEngine.RenderTexture(num, num2, 24);
					_createdRenderTexture.name = "MusicScoreMakerBackgroundTexture";
					backgroundTexture = _createdRenderTexture;
				}
			}
			else if (backgroundTexture != null && (backgroundTexture.width != num || backgroundTexture.height != num2))
			{
				backgroundTexture.Release();
				backgroundTexture.width = num;
				backgroundTexture.height = num2;
				bool flag = backgroundTexture.Create();
			}
			if (backgroundTexture != null)
			{
				backgroundCamera.targetTexture = backgroundTexture;
				if (displayRawImage != null)
				{
					displayRawImage.texture = backgroundTexture;
				}
			}
		}

		private void RenderBackground()
		{
			if (backgroundCamera != null)
			{
				backgroundCamera.Render();
			}
		}

		public global::UnityEngine.RenderTexture GetBackgroundTexture()
		{
			return backgroundTexture;
		}

		private void LoadDefaultBackground()
		{
			if (backgroundRenderer == null)
			{
				return;
			}
			try
			{
				global::UnityEngine.Sprite sprite = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Sprite>("live/2dmode/background/default", "default");
				if (sprite != null)
				{
					backgroundRenderer.sprite = sprite;
				}
			}
			catch (global::System.Exception ex)
			{
				object[] array = new object[1];
				string message = ex.Message;
				if (message != null)
				{
					array[0] = message;
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "Failed to load default background: {0}", array);
				}
				else
				{
					array[0] = message;
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "Failed to load default background: {0}", array);
				}
			}
		}

		[global::System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(_003CSetJacketAsync_003Ed__26))]
		public global::Cysharp.Threading.Tasks.UniTask SetJacketAsync(int musicId, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			_003CSetJacketAsync_003Ed__26 obj = new _003CSetJacketAsync_003Ed__26
			{
				_003C_003E1__state = -1,
				_003C_003E4__this = this,
				musicId = musicId,
				ct = ct
			};
			obj.MoveNext();
			return ((global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}

		[global::System.ObsoleteAttribute("Use SetJacketAsync instead")]
		public void SetJacket(int musicId)
		{
			SetJacketAsync(musicId).Forget();
		}

		public void ClearJacket()
		{
			global::UnityEngine.SpriteRenderer[] jacketRenderers = _jacketRenderers;
			if (jacketRenderers == null)
			{
				return;
			}
			long num = 4L;
			while (num + -4L < jacketRenderers.Length)
			{
				if (jacketRenderers[(nint)(num + -4L)] != null)
				{
					if (_jacketRenderers[(nint)(num + -4L)].sprite != null)
					{
						UnityEngine.Object.Destroy(_jacketRenderers[(nint)(num + -4L)].sprite);
					}
					_jacketRenderers[(nint)(num + -4L)].gameObject.SetActive(value: false);
					_jacketRenderers[(nint)(num + -4L)].sprite = null;
				}
				jacketRenderers = _jacketRenderers;
				num++;
			}
		}

		public void SetBrightness(float brightness)
		{
			bool activeSelf = gameObject.activeSelf;
			if (!activeSelf)
			{
				gameObject.SetActive(value: true);
			}
			if (backgroundRenderer != null)
			{
				global::UnityEngine.SpriteRenderer spriteRenderer = backgroundRenderer;
				global::UnityEngine.Color color = default;
				float r;
				if (!(brightness < 0f))
				{
					float num = 1f;
					uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(brightness);
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					r = ((brightness == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(brightness < num)) ? num : brightness))))));
				}
				else
				{
					r = 0f;
				}
				color.r = r;
				float g;
				if (!(brightness < 0f))
				{
					float num4 = 1f;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(brightness);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					g = ((brightness == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(brightness < num4)) ? num4 : brightness))))));
				}
				else
				{
					g = 0f;
				}
				color.g = g;
				float b;
				if (!(brightness < 0f))
				{
					float num7 = 1f;
					uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(brightness);
					uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
					b = ((brightness == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(brightness < num7)) ? num7 : brightness))))));
				}
				else
				{
					b = 0f;
				}
				color.b = b;
				color.a = 1f;
				spriteRenderer.color = color;
			}
			global::UnityEngine.SpriteRenderer[] jacketRenderers = _jacketRenderers;
			if (jacketRenderers != null)
			{
				long num10 = 4L;
				while (num10 + -4L < jacketRenderers.Length)
				{
					if (jacketRenderers[(nint)(num10 + -4L)] != null)
					{
						global::UnityEngine.SpriteRenderer spriteRenderer2 = _jacketRenderers[(nint)(num10 + -4L)];
						global::UnityEngine.Color color2 = default;
						float r2;
						if (!(brightness < 0f))
						{
							float num11 = 1f;
							uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(brightness);
							uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
							r2 = ((brightness == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(brightness < num11)) ? num11 : brightness))))));
						}
						else
						{
							r2 = 0f;
						}
						color2.r = r2;
						float g2;
						if (!(brightness < 0f))
						{
							float num14 = 1f;
							uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(brightness);
							uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
							g2 = ((brightness == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : ((!(brightness < num14)) ? num14 : brightness))))));
						}
						else
						{
							g2 = 0f;
						}
						color2.g = g2;
						float b2;
						if (!(brightness < 0f))
						{
							float num17 = 1f;
							uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(brightness);
							uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
							b2 = ((brightness == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(brightness < num17)) ? num17 : brightness))))));
						}
						else
						{
							b2 = 0f;
						}
						color2.b = b2;
						color2.a = 1f;
						spriteRenderer2.color = color2;
					}
					jacketRenderers = _jacketRenderers;
					num10++;
				}
			}
			_needsRendering = true;
			if (gameObject.activeSelf)
			{
				RenderBackground();
				if (!activeSelf)
				{
					DeactivateNextFrameAsync().Forget();
				}
			}
		}

		public void Dispose()
		{
			_isInitialized = false;
			_needsRendering = false;
			ClearJacket();
			if (!string.IsNullOrEmpty(_currentJacketAssetBundleName))
			{
				global::Sekai.AssetBundleUtility.UnloadAssetBundle(_currentJacketAssetBundleName);
				_currentJacketAssetBundleName = null;
			}
			global::Sekai.AssetBundleUtility.UnloadAssetBundle("live/2dmode/background/default");
			if (backgroundRenderer != null)
			{
				backgroundRenderer.sprite = null;
			}
			if (displayRawImage != null)
			{
				displayRawImage.texture = null;
			}
			if (_createdRenderTexture != null)
			{
				if (backgroundCamera != null)
				{
					backgroundCamera.targetTexture = null;
				}
				_createdRenderTexture.Release();
				UnityEngine.Object.Destroy(_createdRenderTexture);
				_createdRenderTexture = null;
			}
		}
	}
}
