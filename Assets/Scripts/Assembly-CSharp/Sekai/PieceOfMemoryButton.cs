using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class PieceOfMemoryButton : global::UnityEngine.MonoBehaviour
	{
		private readonly int ToCurrentTimeAnimationIdle = global::UnityEngine.Animator.StringToHash("clip_worldmap_piece_memory_on_idle");

		private readonly int ToCurrentTimeAnimationTap = global::UnityEngine.Animator.StringToHash("clip_worldmap_piece_memory_on_tap");

		private readonly int ToCurrentTimeAnimation = global::UnityEngine.Animator.StringToHash("clip_worldmap_piece_memory_on");

		private readonly int ToMemoryAnimation = global::UnityEngine.Animator.StringToHash("clip_worldmap_piece_memory_off");

		private readonly int ToMemoryAnimationIdle = global::UnityEngine.Animator.StringToHash("clip_worldmap_piece_memory_off_idle");

		private readonly int ToMemoryAnimationTap = global::UnityEngine.Animator.StringToHash("clip_worldmap_piece_memory_off_tap");

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _button;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator _animator;

		[global::UnityEngine.SerializeField]
		private AnimationClipSoundEvent _animationClipSoundEvent;

		[global::UnityEngine.SerializeField]
		private PieceOfMemoryInteraction _pieceOfMemoryInteraction;

		[global::UnityEngine.SerializeField]
		private UIPartsBalloon availableCollaboBalloon;

		private AreaTimeType _currentType;

		private global::System.Action _onInToMemory;

		private global::System.Action _onToCurrentTime;

		public void Initialize(AreaTimeType areaTImeType, global::System.Action onInToMemory, global::System.Action onToCurrentTime, bool enabledBalloon)
		{
			_onInToMemory = onInToMemory;
			_onToCurrentTime = onToCurrentTime;
			_currentType = areaTImeType;
			_animationClipSoundEvent.OnPlaySeAction = OnPlayAnimationSE;
			_button.RemoveAllAndAddListener(OnClickButton);
			_pieceOfMemoryInteraction.Initialize(OnPressButton);
			UpdateView();
			availableCollaboBalloon.Enable = enabledBalloon;
		}

		public async global::Cysharp.Threading.Tasks.UniTask StartTouchAnimation(AreaTimeType targetAreaTimeType, global::System.Threading.CancellationToken cancellationToken)
		{
			AreaTimeType areaTimeType = (_currentType = targetAreaTimeType);
			switch (areaTimeType)
			{
			case AreaTimeType.Memory:
				await StartToMemoryAnimation(cancellationToken);
				break;
			default:
				global::UnityEngine.Debug.LogError($"invalid type: {areaTimeType}");
				break;
			case AreaTimeType.Current:
				await StartToCurrentTimeAnimation(cancellationToken);
				break;
			}
		}

		public void SetIdleAnimation(AreaTimeType targetAreaTimeType)
		{
			_currentType = targetAreaTimeType;
			global::UnityEngine.Animator animator;
			int stateNameHash;
			switch (targetAreaTimeType)
			{
			case AreaTimeType.Current:
				animator = _animator;
				stateNameHash = ToMemoryAnimationIdle;
				break;
			default:
				global::UnityEngine.Debug.LogError($"invalid type: {targetAreaTimeType}");
				return;
			case AreaTimeType.Memory:
				animator = _animator;
				stateNameHash = ToCurrentTimeAnimationIdle;
				break;
			}
			animator.Play(stateNameHash);
		}

		public void UpdateCollaboBalloonActive(bool enable)
		{
			availableCollaboBalloon.Enable = enable;
		}

		private async global::Cysharp.Threading.Tasks.UniTask StartToMemoryAnimation(global::System.Threading.CancellationToken cancellationToken)
		{
			_animator.Play(ToMemoryAnimation);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => _animator.GetCurrentAnimatorStateInfo(0).shortNameHash == ToCurrentTimeAnimationIdle, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
		}

		private async global::Cysharp.Threading.Tasks.UniTask StartToCurrentTimeAnimation(global::System.Threading.CancellationToken cancellationToken)
		{
			_animator.Play(ToCurrentTimeAnimation);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => _animator.GetCurrentAnimatorStateInfo(0).shortNameHash == ToMemoryAnimationIdle, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
		}

		private void OnClickButton()
		{
			AreaTimeType currentType = _currentType;
			global::System.Action action;
			switch (currentType)
			{
			case AreaTimeType.Current:
				action = _onInToMemory;
				if (action == null)
				{
					return;
				}
				break;
			default:
				global::UnityEngine.Debug.LogError($"invalid type: {currentType}");
				return;
			case AreaTimeType.Memory:
				action = _onToCurrentTime;
				if (action != null)
				{
					break;
				}
				return;
			}
			action();
		}

		private void OnPressButton()
		{
			AreaTimeType currentType = _currentType;
			global::UnityEngine.Animator animator;
			int stateNameHash;
			switch (currentType)
			{
			case AreaTimeType.Current:
				animator = _animator;
				stateNameHash = ToMemoryAnimationTap;
				break;
			default:
				global::UnityEngine.Debug.LogError($"invalid type: {currentType}");
				return;
			case AreaTimeType.Memory:
				animator = _animator;
				stateNameHash = ToCurrentTimeAnimationTap;
				break;
			}
			animator.Play(stateNameHash);
		}

		private void UpdateView()
		{
			AreaTimeType currentType = _currentType;
			global::UnityEngine.Animator animator;
			int stateNameHash;
			switch (currentType)
			{
			case AreaTimeType.Current:
				animator = _animator;
				stateNameHash = ToMemoryAnimationIdle;
				break;
			default:
				global::UnityEngine.Debug.LogError($"invalid type {currentType}");
				return;
			case AreaTimeType.Memory:
				animator = _animator;
				stateNameHash = ToCurrentTimeAnimationIdle;
				break;
			}
			animator.Play(stateNameHash);
		}

		private void OnPlayAnimationSE(string cueName)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySE(cueName);
		}
	}
}
