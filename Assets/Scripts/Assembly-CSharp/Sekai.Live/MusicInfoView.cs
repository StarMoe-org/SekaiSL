#define UNITY_ANDROID
using System;
using CP;
using DG.Tweening;
using SafeArea;
using Sekai.Core;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Live
{
	public class MusicInfoView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::SafeArea.SafeAreaAdjuster safeAreaAdjuster;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup viewGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup[] infoGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform mask;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage jacket;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsMusicDifficulty difficultyJacket;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh difficultyJacketText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh titleLabel;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh creatorLabel;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh singerLabel;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsMusicCollaborationRibbon collaborationRibbon;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _musicInfoRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _scoreInfoRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _scoreTitleLabel;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _scoreCreatorLabel;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _scoreIcon;

		public float JacketFadeOutDelaySec = 5.5f;

		private bool _playStartEffectEnabled;

		public float AnimationDurationSec => 6f;

		public void Setup(global::Sekai.LiveBootDataBase bootData)
		{
			global::Sekai.LiveMusicData musicData = bootData.MusicData;
			bool playStartEffectEnabled = musicData.PlayStartEffectEnabled;
			global::UnityEngine.CanvasGroup canvasGroup = viewGroup;
			_playStartEffectEnabled = playStartEffectEnabled;
			canvasGroup.alpha = 0f;
			global::UnityEngine.CanvasGroup[] array = infoGroup;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				array[(nint)num2].alpha = 0f;
				array = infoGroup;
				num++;
				num2++;
			}
			difficultyJacket.Setup(musicData.DifficultyEnum);
			SetupDifficulty(bootData.MusicData.DifficultyString);
			global::UnityEngine.GameObject scoreIcon = _scoreIcon;
			string text = string.Empty;
			scoreIcon.SetActive(value: false);
			string text2;
			bool active;
			int num3;
			if (bootData is global::Sekai.FreeLiveBootData)
			{
				global::Sekai.FreeLiveBootData freeLiveBootData = bootData as global::Sekai.FreeLiveBootData;
				if (freeLiveBootData.IsCustomMusicScore)
				{
					text = freeLiveBootData.CustomMusicScoreTitle;
					if (text == null)
					{
						text = string.Empty;
					}
					text2 = freeLiveBootData.CustomMusicScoreAuthorName;
					if (text2 == null)
					{
						text2 = string.Empty;
					}
					_scoreIcon.SetActive(value: true);
					active = true;
					num3 = 1;
					goto IL_03e0;
				}
			}
			{
				active = false;
				num3 = 0;
				text2 = text;
			}
			IL_03e0:
			_scoreInfoRoot.SetActive(active);
			global::Sekai.MasterMusic music = musicData.Music;
			titleLabel.text = music.title;
			creatorLabel.SetWordingText("MSG_CREATOR_NAME", bootData.MusicData.Music.lyricist, bootData.MusicData.Music.composer, bootData.MusicData.Music.arranger);
			singerLabel.SetWordingText("MSG_SINGER_NAME", global::Sekai.MusicUtility.GetVocalText(new global::Sekai.MasterMusicVocalModel(bootData.MusicData.Vocal), addVo: false));
			bool isCollaboration = musicData.IsCollaboration;
			global::Sekai.UIPartsMusicCollaborationRibbon uIPartsMusicCollaborationRibbon = collaborationRibbon;
			global::UnityEngine.GameObject gameObject;
			bool active2;
			if (isCollaboration)
			{
				uIPartsMusicCollaborationRibbon.SetText(musicData.Collaboration.label);
				gameObject = collaborationRibbon.gameObject;
				active2 = true;
			}
			else
			{
				gameObject = uIPartsMusicCollaborationRibbon.gameObject;
				active2 = false;
			}
			gameObject.SetActive(active2);
			if (num3 != 0)
			{
				_scoreTitleLabel.text = text;
				_scoreCreatorLabel.text = text2;
				global::UnityEngine.Vector3 localPosition = _musicInfoRoot.transform.localPosition;
				_musicInfoRoot.transform.localPosition = new global::UnityEngine.Vector3
				{
					x = localPosition.x,
					y = localPosition.y + 110f,
					z = localPosition.z
				};
				global::UnityEngine.Vector3 localPosition2 = collaborationRibbon.transform.localPosition;
				collaborationRibbon.transform.localPosition = new global::UnityEngine.Vector3
				{
					x = localPosition2.x,
					y = localPosition2.y + 90f,
					z = localPosition2.z
				};
			}
			(string, string) jacketResourceInfo = global::Sekai.MusicUtility.GetJacketResourceInfo(new global::Sekai.MasterMusicAllModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(bootData.MusicData.Music.id)));
			jacket.texture = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Texture2D>(jacketResourceInfo.Item1, jacketResourceInfo.Item2);
			int width = global::UnityEngine.Screen.width;
			_ = global::UnityEngine.Screen.height;
		}

		private void SetupDifficulty(string difficulty)
		{
			global::Sekai.UIPartsMusicDifficulty uIPartsMusicDifficulty = difficultyJacket;
			global::UnityEngine.GameObject gameObject;
			bool active;
			if ((uint)(global::Sekai.Core.EntryPoint.PlayMode + -1) <= 1u)
			{
				uIPartsMusicDifficulty.Hide();
				gameObject = difficultyJacketText.gameObject;
				active = false;
			}
			else
			{
				uIPartsMusicDifficulty.Show();
				gameObject = difficultyJacketText.gameObject;
				active = true;
			}
			gameObject.SetActive(active);
			difficultyJacketText.SetText(difficulty.ToUpper());
		}

		public void Play(float durationScale = 1f, bool disableOnlyJacketOnFinish = false, float bgFadeoutDuration = 0f, global::System.Action onFinish = null, global::System.Action onFinishViewGroupFade = null)
		{
			if (_playStartEffectEnabled)
			{
				safeAreaAdjuster.Setup();
				safeAreaAdjuster.Apply();
				difficultyJacket.transform.position = jacket.transform.position;
				global::DG.Tweening.TweenCallback tweenCallback2 = default;
				global::DG.Tweening.DOVirtual.DelayedCall(0.01f, () =>
				{
					global::DG.Tweening.Tweener tweener = viewGroup.DOFade(0f, 0f);
					gameObject.SetActive(value: true);
					MusicInfoView musicInfoView = this;
					global::DG.Tweening.Tweener tweener2 = global::DG.Tweening.ShortcutExtensions46.DOFade(musicInfoView.viewGroup, 1f, durationScale * 0.5f);
					DG.Tweening.Tween tween = global::DG.Tweening.DOVirtual.DelayedCall(0.2f, () =>
					{
						MusicInfoView musicInfoView4 = this;
						long num5 = 0L;
						while (true)
						{
							global::UnityEngine.CanvasGroup[] array = musicInfoView4.infoGroup;
							int num6 = array.Length;
							if (num5 >= num6)
							{
								return;
							}
							if ((uint)num5 >= (uint)num6)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							global::DG.Tweening.Tweener tweener3 = global::DG.Tweening.ShortcutExtensions46.DOFade(array[(nint)num5], 1f, durationScale * 0.5f);
							musicInfoView4 = this;
							if (musicInfoView4 is null)
							{
								break;
							}
							num5++;
						}
						throw new global::System.NullReferenceException();
					});
					DG.Tweening.Tween tween2 = global::DG.Tweening.DOVirtual.DelayedCall(0.5f, () =>
					{
						onFinishViewGroupFade?.Invoke();
					});
					DG.Tweening.Tween tween3 = global::DG.Tweening.DOVirtual.DelayedCall(0.8f, () =>
					{
						global::UnityEngine.Transform transform = difficultyJacket.transform;
						global::UnityEngine.Vector3 localPosition = transform.localPosition;
						global::UnityEngine.Vector3 localPosition2 = transform.localPosition;
						transform.DOLocalMove(new global::UnityEngine.Vector3
						{
							x = localPosition.x + -44f,
							y = localPosition2.y + -44f
						}, 2f).SetEase(global::DG.Tweening.Ease.OutSine);
					});
					MusicInfoView musicInfoView2 = this;
					float num = durationScale;
					musicInfoView2.PlayBackgroundAnimation(num * 1.5f, num * 2.5f);
					MusicInfoView musicInfoView3 = this;
					float num2 = durationScale;
					musicInfoView3.PlayBackgroundAnimation(num2 * 3.5f, num2 * 2.5f);
					float jacketFadeOutDelaySec = JacketFadeOutDelaySec;
					global::DG.Tweening.TweenCallback tweenCallback = tweenCallback2;
					float num3 = durationScale;
					float num4 = bgFadeoutDuration;
					if (tweenCallback == null)
					{
						tweenCallback = (tweenCallback2 = () =>
						{
							bool flag = disableOnlyJacketOnFinish;
							MusicInfoView musicInfoView4 = this;
							if (flag)
							{
								long num5 = 0L;
								while (true)
								{
									global::UnityEngine.CanvasGroup[] array = musicInfoView4.infoGroup;
									int num6 = array.Length;
									if (num5 >= num6)
									{
										return;
									}
									if ((uint)num5 >= (uint)num6)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									global::DG.Tweening.Tweener tweener3 = global::DG.Tweening.ShortcutExtensions46.DOFade(array[(nint)num5], 0f, durationScale * 0.5f);
									musicInfoView4 = this;
									if (musicInfoView4 is null)
									{
										break;
									}
									num5++;
								}
								throw new global::System.NullReferenceException();
							}
							global::DG.Tweening.ShortcutExtensions46.DOFade(musicInfoView4.viewGroup, 0f, durationScale * 0.5f).OnComplete(() =>
							{
								gameObject.SetActive(value: false);
								onFinish?.Invoke();
							});
						});
					}
					global::DG.Tweening.DOVirtual.DelayedCall(jacketFadeOutDelaySec * num3 + num4, tweenCallback);
				});
			}
			else
			{
				gameObject.SetActive(value: false);
			}
		}

		public void PlayBackgroundAnimation(float delayTimeSec, float duration)
		{
			global::DG.Tweening.DOVirtual.DelayedCall(delayTimeSec, () =>
			{
				global::DG.Tweening.Tweener tweener = mask.DOLocalMoveY(-810f, 0f);
				mask.DOLocalMoveY(810f, duration);
			});
		}

		public void FadeViewGroup(float alpha)
		{
			viewGroup.alpha = alpha;
		}
	}
}
