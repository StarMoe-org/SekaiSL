using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CP;
using DG.Tweening;
using Sekai.Core;
using Sekai.Core.Live;
using Sekai.Scripts.Live.CutIn;
using UnityEngine;

namespace Sekai.Live
{
	public class LiveFrontView : global::Sekai.Core.Live.LiveViewBase
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform liveRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer fade;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer deadMask;

		[global::UnityEngine.SerializeField]
		private global::Sekai.LaneView laneView;

		[global::UnityEngine.SerializeField]
		private MusicInfoView musicInfo;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Renderer backgroundRenderer;

		[global::UnityEngine.SerializeField]
		private global::Sekai.JudgmentView judgmentView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.JudgmentDescriptionView judgmentDescriptionView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.ComboView comboView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.ScoreView scoreView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.LifeView lifeView;

		[global::UnityEngine.SerializeField]
		private LiveResultView liveResultView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Core.Live.CutinManager cutinManager;

		[global::UnityEngine.SerializeField]
		private SkillView skillView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.CountdownView countdownView;

		[global::UnityEngine.SerializeField]
		private ScreenEffectView screenEffectView;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform effectRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Camera effectCamera;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.CameraSizeUpdater cameraSizeUpdater;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Camera frontViewCamera;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject autoLabel;

		[global::UnityEngine.SerializeField]
		private global::Sekai.ConsecutiveAutoLiveView consecutiveAutoLiveView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.NoteShowRateView noteShowRateView;

		private NotesViewManager notesViewManager;

		private global::Sekai.TapEffectView tapEffect;

		private global::Sekai.LongTapEffectView longTapEffectView;

		private global::UnityEngine.Material backgroundMaterial;

		private bool isCutInEnabled;

		private global::Sekai.Core.Live.BaseLiveController baseController;

		private global::System.Collections.Generic.Dictionary<global::UnityEngine.SpriteRenderer, float> spriteRendererAlphaDict;

		private bool isAuto;

		private bool isPlayedHaptic;

		private int life;

		private global::Sekai.LiveMusicData.CollaborationModeState _collaborationModeState;

		public global::Sekai.ConsecutiveAutoLiveView ConsecutiveAutoLiveView => consecutiveAutoLiveView;

		public global::Sekai.ScoreView ScoreView => scoreView;

		public override void Setup(global::Sekai.Core.Live.BaseLiveController baseController)
		{
			base.Setup(baseController);
			int num = LiveConfig.Life;
			this.baseController = baseController;
			life = num;
			lifeView.Setup(OnPause);
			global::Sekai.LiveBootDataBase bootData = this.baseController.BootData;
			scoreView.Setup(bootData.MusicData);
			skillView.Setup();
			global::Sekai.LiveSettingData settings = baseController.Settings;
			comboView.Setup(settings.UseAllPerfectEffect);
			countdownView.Setup();
			screenEffectView.Setup();
			global::Sekai.Core.Live.BaseLiveController baseLiveController = this.baseController;
			cutinManager.Setup(baseLiveController.BootData, baseController);
			musicInfo.Setup(baseController.BootData);
			noteShowRateView.Setup(baseController.Settings);
			consecutiveAutoLiveView.Setup(OnConsecutiveAutoLivePause, () =>
			{
				OnConsecutiveAutoLiveResume();
			}, () =>
			{
				OnConsecutiveAutoLiveFinish();
			}, frontViewCamera);
			float orthographicSize = cameraSizeUpdater.OrthographicSize;
			global::UnityEngine.Transform transform = backgroundRenderer.transform;
			int width = global::UnityEngine.Screen.width;
			int height = global::UnityEngine.Screen.height;
			transform.localScale = new global::UnityEngine.Vector3
			{
				x = (orthographicSize + orthographicSize) * ((float)width / (float)height),
				y = orthographicSize + orthographicSize,
				z = 1f
			};
			backgroundMaterial = new global::UnityEngine.Material(backgroundRenderer.material);
			backgroundRenderer.material = backgroundMaterial;
			backgroundMaterial.mainTexture = baseController.BackgroundTexture;
			backgroundMaterial.color = new global::UnityEngine.Color
			{
				a = 1f
			};
			global::UnityEngine.SpriteRenderer spriteRenderer = deadMask;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(ScreenConfig).TypeHandle);
			if (spriteRenderer is null)
			{
				throw new global::System.NullReferenceException();
			}
			float aspect = ScreenConfig.Aspect;
			spriteRenderer.size = new global::UnityEngine.Vector2
			{
				x = (orthographicSize + orthographicSize) * aspect,
				y = orthographicSize + orthographicSize
			};
			fade.enabled = false;
			autoLabel?.SetActive(value: false);
			global::Sekai.LiveBootDataBase bootData2 = baseController.BootData;
			if (bootData2 != null)
			{
				if (bootData2 is global::Sekai.FreeLiveBootData)
				{
					isAuto = (bootData2 as global::Sekai.FreeLiveBootData).IsAuto;
				}
				if (baseController.BootData is global::Sekai.ChallengeLiveBootData)
				{
					isAuto = bootData2.IsAuto;
				}
			}
			notesViewManager = new NotesViewManager();
			notesViewManager.Setup(liveRoot);
			laneView.Setup(baseController.Settings);
			spriteRendererAlphaDict = liveRoot.GetComponentsInChildren<global::UnityEngine.SpriteRenderer>(includeInactive: true).ToDictionary((global::UnityEngine.SpriteRenderer x) => x, (global::UnityEngine.SpriteRenderer y) => y.color.a);
			UpdateSpriteAlpha(0f);
			baseController.BaseCamera = frontViewCamera;
			global::Sekai.LiveBootDataBase bootData3 = baseController.BootData;
			global::Sekai.MusicCategory musicCategory;
			LiveFrontView liveFrontView;
			LiveFrontView liveFrontView2;
			if (bootData3 != null)
			{
				musicCategory = bootData3.MusicCategory;
				liveFrontView = this;
				liveFrontView2 = null;
			}
			else
			{
				musicCategory = global::Sekai.MusicCategory.none;
				liveFrontView = null;
				liveFrontView2 = this;
			}
			isCutInEnabled = global::Sekai.AnotherCutInUtility.IsCutInEnable(musicCategory);
			bool shouldPlayVoiceSE;
			if (bootData3 != null)
			{
				liveFrontView._collaborationModeState = bootData3.MusicData.CollaboModeState;
				shouldPlayVoiceSE = !bootData3.IsAuto && _collaborationModeState == global::Sekai.LiveMusicData.CollaborationModeState.On;
			}
			else
			{
				liveFrontView2._collaborationModeState = global::Sekai.LiveMusicData.CollaborationModeState.Off;
				shouldPlayVoiceSE = false;
			}
			liveResultView.Setup(shouldPlayVoiceSE);
		}

		public override void CreateNotePool(global::System.Collections.Generic.Dictionary<(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType), int> notePoolCount)
		{
			notesViewManager.CreateNotePool(baseController, notePoolCount);
		}

		public override void SetupScore(global::Sekai.Core.Live.LiveScore score)
		{
			cutinManager.SetupScore(score);
			scoreView.SetupScore(score);
		}

		public override void OnLoad()
		{
			SetupTapEffect();
			UpdateSpriteAlpha(0f);
			cutinManager.Load();
			skillView.Load();
		}

		public override void OnUnload()
		{
			tapEffect.Dispose();
			liveResultView.Unload();
			skillView.Unload();
			cutinManager.Unload();
		}

		private void SetupTapEffect()
		{
			tapEffect = effectRoot.gameObject.AddComponent<global::Sekai.TapEffectView>();
			tapEffect.Setup(baseController);
			longTapEffectView = new global::UnityEngine.GameObject("LongTapEffect", typeof(global::Sekai.LongTapEffectView)).GetComponent<global::Sekai.LongTapEffectView>();
			longTapEffectView.transform.SetParent(effectRoot, worldPositionStays: false);
			longTapEffectView.Setup();
			effectRoot.transform.position = transform.position;
			global::UnityEngine.Camera camera = effectCamera;
			camera.fieldOfView = global::Sekai.Core.SekaiCameraAspect.CalculateVerticalFov(camera.fieldOfView);
			global::UnityEngine.Shader.SetGlobalMatrix(global::Sekai.ShaderPropertyID.TAP_EFFECT_VIEW_MATRIX_ID, effectCamera.worldToCameraMatrix);
			global::UnityEngine.Shader.SetGlobalMatrix(global::Sekai.ShaderPropertyID.TAP_EFFECT_PROJECTION_MATRIX_ID, global::UnityEngine.GL.GetGPUProjectionMatrix(effectCamera.projectionMatrix, renderIntoTexture: false));
			effectCamera.enabled = false;
		}

		public override void MusicStart(float time)
		{
			if (baseController.BootData.MusicData.PlayStartEffectEnabled)
			{
				UpdateSpriteAlpha(0f);
				int durationScale = 1;
				global::CP.DelayCall.Reserve(0.1f, () =>
				{
					musicInfo.Play(durationScale);
					LiveFrontView liveFrontView = this;
					float brightness2 = liveFrontView.baseController.Settings.Brightness;
					liveFrontView.backgroundMaterial.DOColor(new global::UnityEngine.Color
					{
						r = brightness2,
						g = brightness2,
						b = brightness2,
						a = 1f
					}, 2f).OnComplete(() =>
					{
						PlayStartVoice(durationScale);
					});
				});
			}
			else
			{
				musicInfo.Play();
				global::Sekai.LiveSettingData settings = baseController.Settings;
				global::UnityEngine.Material material = backgroundMaterial;
				float brightness = settings.Brightness;
				material.color = new global::UnityEngine.Color
				{
					r = brightness,
					g = brightness,
					b = brightness,
					a = 1f
				};
			}
		}

		private void PlayStartVoice(int durationScale)
		{
			if (_collaborationModeState == global::Sekai.LiveMusicData.CollaborationModeState.On)
			{
				global::DG.Tweening.DOVirtual.DelayedCall((float)durationScale * 0.1f, () =>
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayIngameVoiceOneShot(LiveSoundDefine.SE_LIVE_START);
				});
			}
		}

		public override void RhythmGameStart()
		{
			lifeView.CalculateButtonBounds(frontViewCamera);
			consecutiveAutoLiveView.CalculateButtonBounds(frontViewCamera);
			FadeIn();
		}

		public override void Result(global::Sekai.Core.Live.LiveResultAnimationType animationType)
		{
			liveResultView.Execute(animationType);
		}

		public override void Finish()
		{
			FadeOut(1f);
		}

		public override void Finish(float duration)
		{
			FadeOut(duration);
		}

		private void UpdateSpriteAlpha(float alpha)
		{
			if (this == null)
			{
				return;
			}
			foreach (global::System.Collections.Generic.KeyValuePair<global::UnityEngine.SpriteRenderer, float> item in spriteRendererAlphaDict)
			{
				global::UnityEngine.Color color = item.Key.color;
				item.Key.color = new global::UnityEngine.Color
				{
					r = color.r,
					g = color.g,
					b = color.b,
					a = item.Value * alpha
				};
			}
		}

		public override void Retry()
		{
			notesViewManager.Clear();
			longTapEffectView.Clear();
			tapEffect.Clear();
			comboView.Clear();
			scoreView.Clear();
			lifeView.Clear();
			cutinManager.Clear();
			skillView.Clear();
			global::UnityEngine.GameObject gameObject = autoLabel;
			life = LiveConfig.Life;
			gameObject?.SetActive(value: false);
			UpdateSpriteAlpha(0f);
		}

		private void OnPause()
		{
			countdownView.StopCountdown();
			baseController.Pause();
		}

		private void OnResume()
		{
			baseController.Resume();
			countdownView.StartCountdown();
		}

		private void OnConsecutiveAutoLivePause()
		{
			global::Sekai.Core.Live.BaseLiveController baseLiveController = baseController;
			if (baseLiveController is not null && baseLiveController is global::Sekai.Core.Live.SoloLiveController)
			{
				global::Sekai.Core.Live.SoloLiveController soloLiveController = baseLiveController as global::Sekai.Core.Live.SoloLiveController;
				if (soloLiveController.IsPlayableState)
				{
					soloLiveController.PauseLive();
				}
			}
		}

		private void OnConsecutiveAutoLiveResume()
		{
			global::Sekai.Core.Live.BaseLiveController baseLiveController = baseController;
			if (baseLiveController is not null && baseLiveController is global::Sekai.Core.Live.SoloLiveController)
			{
				(baseLiveController as global::Sekai.Core.Live.SoloLiveController).ResumeNoCountDown();
			}
		}

		private void OnConsecutiveAutoLiveFinish()
		{
			consecutiveAutoLiveView.Hide();
			// SekaiSL: consecutive auto live (AutoLiveUtility) is cropped, so there is no saved run to remove.
			global::Sekai.Core.Live.BaseLiveController baseLiveController = baseController;
			if (baseLiveController is not null && baseLiveController is global::Sekai.Core.Live.SoloLiveController)
			{
				(baseLiveController as global::Sekai.Core.Live.SoloLiveController).ShowConsecutiveAutoLiveRetireDialog();
			}
		}

		public override void Countdown()
		{
			countdownView.StartCountdown();
		}

		private void FadeIn()
		{
			if (baseController.BootData.MusicData.PlayStartEffectEnabled)
			{
				global::CP.TweenFloat tweenFloat = new global::CP.TweenFloat(0f, 1f, 2f, UpdateSpriteAlpha);
				CP.Tween tween = tweenFloat.UseBasicCallback();
				tweenFloat.callbackAttachment.onComplete = () =>
				{
					global::UnityEngine.GameObject gameObject2 = autoLabel;
					if (gameObject2 is not null)
					{
						bool flag2 = isAuto;
						if (flag2)
						{
							flag2 = true /* SekaiSL: AutoLiveUtility cropped, no consecutive auto live is running */;
						}
						gameObject2.SetActive(flag2);
					}
				};
				tweenFloat.Start();
				return;
			}
			UpdateSpriteAlpha(1f);
			global::UnityEngine.GameObject gameObject = autoLabel;
			if (gameObject is not null)
			{
				bool flag = isAuto;
				if (flag)
				{
					flag = true /* SekaiSL: AutoLiveUtility cropped, no consecutive auto live is running */;
				}
				gameObject.SetActive(flag);
			}
		}

		private void FadeOut()
		{
			FadeOut(1f);
		}

		private void FadeOut(float duration)
		{
			autoLabel?.SetActive(value: false);
			fade.enabled = true;
			new global::CP.TweenFloat(0f, 1f, duration, (float time) =>
			{
				if (fade != null)
				{
					global::UnityEngine.SpriteRenderer spriteRenderer = fade;
					global::UnityEngine.Color color = default;
					float num4;
					if (!(time < 0f))
					{
						float num = 1f;
						uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(time);
						uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
						num4 = ((time == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(time < num)) ? num : time))))));
					}
					else
					{
						num4 = 0f;
					}
					color.r = num4 * 0f + 0f;
					float num8;
					if (!(time < 0f))
					{
						float num5 = 1f;
						uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(time);
						uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
						num8 = ((time == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(time < num5)) ? num5 : time))))));
					}
					else
					{
						num8 = 0f;
					}
					color.g = num8 * 0f + 0f;
					float num12;
					if (!(time < 0f))
					{
						float num9 = 1f;
						uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(time);
						uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
						num12 = ((time == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(time < num9)) ? num9 : time))))));
					}
					else
					{
						num12 = 0f;
					}
					color.b = num12 * 0f + 0f;
					float num16;
					if (!(time < 0f))
					{
						float num13 = 1f;
						uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(time);
						uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
						num16 = ((time == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : ((!(time < num13)) ? num13 : time))))));
					}
					else
					{
						num16 = 0f;
					}
					color.a = num16 + 0f;
					spriteRenderer.color = color;
				}
			}).Start();
		}

		private void OnDestroy()
		{
			if (backgroundMaterial != null)
			{
				UnityEngine.Object.Destroy(backgroundMaterial);
			}
		}

		public override void OnUpdate(float time)
		{
			global::Sekai.Core.Live.BaseLiveController baseLiveController = baseController;
			isPlayedHaptic = false;
			global::Sekai.MasterMusic music = baseLiveController.BootData.MusicData.Music;
			SkillView skillView = this.skillView;
			float fillerSec = music.fillerSec;
			try
			{
				skillView.OnUpdate(time - fillerSec);
			}
			catch (global::System.Exception ex)
			{
				global::Sekai.SLPlayer.SLFaults.Report("技能画面", ex, time - fillerSec); // SekaiSL: the notes still move
			}
			notesViewManager.OnUpdate(time - fillerSec);
			longTapEffectView.Excute(time - fillerSec);
			UpdateLaneMask();
		}

		public override void UpdateSkill(global::Sekai.SkillData skillData, float time, global::Sekai.Core.Live.LiveScore score, bool isEncore)
		{
			skillView.UpdateSkill(skillData, time);
			cutinManager.PlaySkill(skillData, score, isEncore);
		}

		public override void SpawnNote(INote note)
		{
			notesViewManager.SpawnNote(note);
			if (note != null && note is LongNote)
			{
				longTapEffectView.Add(note as LongNote);
			}
		}

		public override void UnspawnNote(INote note)
		{
			notesViewManager.UnspawnNote(note);
			if (note != null && note is LongNote)
			{
				longTapEffectView.Remove(note as LongNote);
			}
		}

		public override void JudgmentNote(INote note)
		{
			Effect(note);
			judgmentView.Excute(note.JudgeInfo);
			judgmentDescriptionView.Excute(note.JudgeInfo);
		}

		public override void Unpicked(int lane, ref LiveTouch touch)
		{
			tapEffect.Unpicked(lane, ref touch);
		}

		public override void UpdateScore(ref global::Sekai.Core.Live.LiveScore score, int addScore)
		{
			scoreView.UpdateScore(ref score, addScore);
		}

		public override void UpdateCombo(global::Sekai.Core.Live.LiveScore score)
		{
			cutinManager.PlayCombo(score);
			comboView.Excute(score);
		}

		public override void UpdateLife(int life)
		{
			lifeView.Excute(life);
			this.life = life;
		}

		private void UpdateLaneMask()
		{
			global::UnityEngine.Color color = deadMask.color;
			int num = life;
			deadMask.color = new global::UnityEngine.Color
			{
				r = color.r,
				g = color.g,
				b = color.b,
				a = color.a + (((num != 0) ? 0f : 1f) - color.a) * 0.1f
			};
		}

		private void Effect(INote note)
		{
			tapEffect.Excute(note, CheckPlayedHaptic);
			screenEffectView.Excute(note);
		}

		private bool CheckPlayedHaptic()
		{
			bool result = isPlayedHaptic;
			isPlayedHaptic = true;
			return result;
		}

		private void LateUpdate()
		{
			if (isCutInEnabled)
			{
				global::Sekai.Scripts.Live.CutIn.CutInTransition.Instance.ApplyMaterialProperty(backgroundMaterial);
			}
		}
	}
}
