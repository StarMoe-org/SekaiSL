using System;
using System.Runtime.CompilerServices;
using CP;
using Cysharp.Text;
using DG.Tweening;


using UnityEngine;

namespace Sekai
{
	public class AreaObjectWorldTreeView : global::UnityEngine.MonoBehaviour
	{
		

		[global::UnityEngine.SerializeField]
		private AreaObjectOriginPosition originPosition;

		[global::UnityEngine.SerializeField]
		private float _effectOffsetY = 80f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 _talkBalloonOffset = new global::UnityEngine.Vector2
		{
			y = 164f
		};

		private ColorFader _colorFader;

		private float _currentAnimationTime;

		private int _drawOrder;

		private WorldTreeType _treeType;

		private MasterAreaSpiritWorldTree _master;

		private global::UnityEngine.GameObject _idleEffect;

		private global::UnityEngine.GameObject _swayEffect;

		private const float SEEDLING_PARTICLE_OFFSET_Y = 80f;

		public global::UnityEngine.Vector2 TalkBalloonOffset => _talkBalloonOffset;

		public int DrawOrder => _drawOrder;

		public AreaObjectOriginPosition OriginPosition => originPosition;

		public ColorFader ColorFader => _colorFader;

		private void Awake()
		{
			_colorFader = null;
		}

		public void Initialize(int treeId, WorldTreeType type)
		{
			_master = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAreaSpiritWorldTree(treeId);
			_treeType = type;
			_colorFader = gameObject.GetComponent<ColorFader>();
			if (_colorFader == null)
			{
				_colorFader = gameObject.AddComponent<ColorFader>();
			}
			_colorFader.DefaultColor = ColorUtility.WHITE_ALPHA_1;
			ColorFader colorFader = _colorFader;
			colorFader.IncludeChildren = true;
			bool flag = colorFader.Initialize();
			PlayAnimation(TreeState.idle, isLoop: true);
			PlayTreeEffect(TreeState.idle);
		}

		private void InitializeAnimation()
		{
			PlayAnimation(TreeState.idle, isLoop: true);
			PlayTreeEffect(TreeState.idle);
		}

		public void OnEnable()
		{
		}

		public void OnDisable()
		{
		}

		public void PlayAnimation(TreeState state, bool isLoop)
		{
			global::Cysharp.Text.Utf16ValueStringBuilder utf16ValueStringBuilder = default;
			
			global::Cysharp.Text.Utf16ValueStringBuilder utf16ValueStringBuilder2 = global::Cysharp.Text.ZString.CreateStringBuilder();
			WorldTreeType treeType = _treeType;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Cysharp.Text.Utf16ValueStringBuilder).TypeHandle);
			try
			{
				utf16ValueStringBuilder2.AppendFormat("{0}_common_{1}_01", treeType, state);
				
			}
			finally
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Cysharp.Text.Utf16ValueStringBuilder).TypeHandle);
				utf16ValueStringBuilder2.Dispose();
			}
			if (isLoop)
			{
				return;
			}
			utf16ValueStringBuilder = global::Cysharp.Text.ZString.CreateStringBuilder();
			WorldTreeType treeType2 = _treeType;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Cysharp.Text.Utf16ValueStringBuilder).TypeHandle);
			try
			{
				utf16ValueStringBuilder.AppendFormat("{0}_common_idle_01", treeType2);
				
			}
			finally
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Cysharp.Text.Utf16ValueStringBuilder).TypeHandle);
				utf16ValueStringBuilder.Dispose();
			}
		}

		public void PauseAnimation()
		{
			
		}

		public void ResumuAnimation(float timeScale = 1f)
		{
			
		}

		public void SetDrawOrder(int orderInLayer)
		{
			_drawOrder = orderInLayer;
		}

		public void PlayTreeEffect(string assetBundleName, TreeState state)
		{
			global::UnityEngine.GameObject treeEffectLoadedAsset = AreaController.GetTreeEffectLoadedAsset(_master.TreeType, assetBundleName, state);
			if (!(treeEffectLoadedAsset != null))
			{
				return;
			}
			float effectOffsetY = _effectOffsetY;
			switch (state)
			{
			case TreeState.idle:
				if (_idleEffect == null)
				{
					_idleEffect = UnityEngine.Object.Instantiate(treeEffectLoadedAsset, transform);
					_idleEffect.transform.localPosition = new global::UnityEngine.Vector3
					{
						y = effectOffsetY
					};
				}
				else
				{
					_idleEffect.SetActive(value: true);
				}
				break;
			case TreeState.sway:
			{
				if (_idleEffect != null)
				{
					_idleEffect.SetActive(value: false);
				}
				DestroyOneShotEffect();
				_swayEffect = UnityEngine.Object.Instantiate(treeEffectLoadedAsset, transform);
				_swayEffect.transform.localPosition = new global::UnityEngine.Vector3
				{
					y = effectOffsetY
				};
				DG.Tweening.Tween tween = global::DG.Tweening.DOVirtual.DelayedCall(3f, () =>
				{
					PlayTreeEffect(TreeState.idle);
				});
				DestroyOneShotEffect(3f);
				break;
			}
			}
		}

		public void PlayTreeEffect(TreeState state)
		{
			PlayTreeEffect(_master.displayAssetbundleName, state);
		}

		public void DestroyOneShotEffect(float delay = 0f)
		{
			if (_swayEffect != null)
			{
				UnityEngine.Object.Destroy(_swayEffect, delay);
			}
		}
	}
}
