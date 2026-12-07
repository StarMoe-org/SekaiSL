using Beebyte.Obfuscator;
using CP;
using DG.Tweening;

using UnityEngine;

namespace Sekai
{
	public class UnitRankUpDialog : Common1ButtonDialog
	{
		

		private UnitType type;

		private int beforeRank;

		private int afterRank;

		protected override void Awake()
		{
			base.Awake();
		}

		public void Setup(UnitType unitType, int beforeRank, int afterRank)
		{
			this.beforeRank = beforeRank;
			this.afterRank = afterRank;
			type = unitType;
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
