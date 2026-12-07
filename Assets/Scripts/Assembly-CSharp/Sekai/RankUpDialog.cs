using System.Collections.Generic;
using System.Threading;
using Beebyte.Obfuscator;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.Extensions;

using UnityEngine;

namespace Sekai
{
	public class RankUpDialog : Common1ButtonDialog
	{
		private global::System.Collections.Generic.List<global::Sekai.AwardGetDialog.DummyAwardData> awardDataList;

		

		private global::System.Threading.CancellationTokenSource animationCts;

		protected override void Awake()
		{
			base.Awake();
		}

		public void Setup(int beforeRank, int afterRank, int beforeBoost, int afterBoost)
		{
			positiveButton.RemoveAllAndAddListener(OnClickOK);
			animationCts = new global::System.Threading.CancellationTokenSource();
			
			global::System.Threading.CancellationTokenSource cancellationTokenSource = animationCts;
			
		}

		public void Setup(int beforeRank, int afterRank)
		{
			positiveButton.RemoveAllAndAddListener(OnClickOK);
			animationCts = new global::System.Threading.CancellationTokenSource();
			
			global::System.Threading.CancellationTokenSource cancellationTokenSource = animationCts;
			
		}

		protected override void OnClickOK()
		{
			{
				animationCts.Cancel();
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Open()
		{
			OpenPreprocess();
			windowObject.transform.localScale = global::UnityEngine.Vector3.one;
			currentState = DialogState.Show;
			if (fillCover != null)
			{
				fillCover.Fader.Play(ColorUtility.BLACK_ALPHA_HALF, 0f, 0.05f);
			}
			if (base.openSE != OpenSE.None)
			{
				SoundManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
				string[] array = seArray;
				OpenSE openSE = base.openSE;
				int num = array.Length;
				instance.PlaySEOneShot(array[(int)openSE]);
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Close()
		{
			global::DG.Tweening.Tweener tweener = GetComponent<global::UnityEngine.CanvasGroup>().DOFade(0f, 0.1f).SetEase(global::DG.Tweening.Ease.Linear).OnComplete(DestroyMyself);
			currentState = DialogState.PlayCloseAnimation;
			if (fillCover != null)
			{
				fillCover.Fader.Play(ColorUtility.BLACK_ALPHA_0, 0f, 0.1f);
			}
		}
	}
}
