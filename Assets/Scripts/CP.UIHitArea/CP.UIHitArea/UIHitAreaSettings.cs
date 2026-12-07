using System;
using System.Collections.Generic;
using UnityEngine;

namespace CP.UIHitArea
{
	[global::UnityEngine.CreateAssetMenuAttribute(fileName = "UIHitAreaSettings", menuName = "CP/UIHitArea/Settings")]
	public sealed class UIHitAreaSettings : global::UnityEngine.ScriptableObject
	{
		[global::System.SerializableAttribute]
		public sealed class Tier
		{
			public string name;

			public float minPt;

			public global::UnityEngine.Color color;
		}

		public const string ResourcesPath = "UIHitArea/UIHitAreaSettings";

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("デバイス論理pt→基準解像度pxの換算係数。デフォルト=1920/667(横持ち・iPhone SE基準)")]
		private float ptToReferencePx = 2.8785608f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("基準解像度(px)。スクリーン座標系バックエンドの基準px変換に使用。ルートCanvasの基準解像度と一致させる")]
		private global::UnityEngine.Vector2 referenceResolution = new global::UnityEngine.Vector2
		{
			x = 1920f,
			y = 1080f
		};

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("判定ティア(minPt降順)。UI優先度別に複数の基準を定義できる")]
		private global::System.Collections.Generic.List<global::CP.UIHitArea.UIHitAreaSettings.Tier> tiers = CreateDefaultTiers();

		[global::UnityEngine.TooltipAttribute("要求ティアに未達のUIの表示色")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("可視化の色設定")]
		private global::UnityEngine.Color belowMinimumColor = new global::UnityEngine.Color
		{
			r = 1f,
			a = 1f
		};

		[global::UnityEngine.TooltipAttribute("基準未達時に表示する目標サイズガイド線（破線）の色")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color minimumGuideColor = new global::UnityEngine.Color
		{
			g = 1f,
			a = 1f
		};

		[global::UnityEngine.TooltipAttribute("クリック（タップ）操作UIの枠線色")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color clickFrameColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[global::UnityEngine.TooltipAttribute("クリック+ドラッグ操作UI（Slider/Scrollbar等）の枠線色")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color clickAndDragFrameColor = new global::UnityEngine.Color
		{
			b = 1f,
			a = 1f
		};

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("ドラッグ専用操作UI（スクロール面等）の枠線色（破線）")]
		private global::UnityEngine.Color dragOnlyFrameColor = new global::UnityEngine.Color
		{
			b = 1f,
			a = 1f
		};

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("タップ判定が重なっている領域の表示色")]
		private global::UnityEngine.Color overlapColor = new global::UnityEngine.Color
		{
			r = 1f,
			b = 1f,
			a = 0.35f
		};

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("このレイヤー名にタップ対象がある間、奥のレイヤーを操作不能とみなす(空なら無効)")]
		private global::System.Collections.Generic.List<string> blockingLayerNames = new global::System.Collections.Generic.List<string>();

		private static UIHitAreaSettings _cached;

		private static float? _runtimeMinPtOverride;

		private static readonly global::System.Collections.Generic.List<global::CP.UIHitArea.UIHitAreaSettings.Tier> _overrideTiers = new global::System.Collections.Generic.List<global::CP.UIHitArea.UIHitAreaSettings.Tier>
		{
			new Tier
			{
				name = "最低保証",
				color = new global::UnityEngine.Color
				{
					g = 1f,
					a = 1f
				}
			}
		};

		public global::UnityEngine.Color BelowMinimumColor => belowMinimumColor;

		public global::UnityEngine.Color MinimumGuideColor => minimumGuideColor;

		public global::UnityEngine.Color ClickFrameColor => clickFrameColor;

		public global::UnityEngine.Color ClickAndDragFrameColor => clickAndDragFrameColor;

		public global::UnityEngine.Color DragOnlyFrameColor => dragOnlyFrameColor;

		public global::UnityEngine.Color OverlapColor => overlapColor;

		public float PtToReferencePx => ptToReferencePx;

		public global::UnityEngine.Vector2 ReferenceResolution => referenceResolution;

		public global::System.Collections.Generic.IReadOnlyList<global::CP.UIHitArea.UIHitAreaSettings.Tier> Tiers
		{
			get
			{
				if (((float?)_runtimeMinPtOverride).HasValue)
				{
					_overrideTiers[0].minPt = _runtimeMinPtOverride.Value;
					return _overrideTiers;
				}
				return tiers;
			}
		}

		public global::System.Collections.Generic.IReadOnlyList<string> BlockingLayerNames => blockingLayerNames;

		public static void SetRuntimeMinPtOverride(float? minPt)
		{
			_runtimeMinPtOverride = minPt;
		}

		public float GetMinimumPt()
		{
			global::System.Collections.Generic.IReadOnlyList<global::CP.UIHitArea.UIHitAreaSettings.Tier> readOnlyList = Tiers;
			if (readOnlyList.Count >= 1)
			{
				return readOnlyList[readOnlyList.Count + -1].minPt;
			}
			return 0f;
		}

		public static UIHitAreaSettings Load()
		{
			if (!(_cached != null))
			{
				_cached = global::UnityEngine.Resources.Load<UIHitAreaSettings>("UIHitArea/UIHitAreaSettings");
				if (!(_cached == null))
				{
					return _cached;
				}
				_cached = global::UnityEngine.ScriptableObject.CreateInstance<UIHitAreaSettings>();
				_cached.hideFlags = global::UnityEngine.HideFlags.HideAndDontSave;
			}
			return _cached;
		}

		public static void ClearCache()
		{
			_cached = null;
		}

		private static global::System.Collections.Generic.List<global::CP.UIHitArea.UIHitAreaSettings.Tier> CreateDefaultTiers()
		{
			global::System.Collections.Generic.List<global::CP.UIHitArea.UIHitAreaSettings.Tier> list = new global::System.Collections.Generic.List<global::CP.UIHitArea.UIHitAreaSettings.Tier>();
			Tier tier = new Tier();
			tier.name = "推奨";
			tier.color = new global::UnityEngine.Color
			{
				g = 1f,
				a = 1f
			};
			tier.minPt = 44f;
			list.Add(tier);
			Tier tier2 = new Tier();
			tier2.name = "標準";
			tier2.color = new global::UnityEngine.Color
			{
				r = 1f,
				g = 235f / 255f,
				b = 4f / 255f,
				a = 1f
			};
			tier2.minPt = 33f;
			list.Add(tier2);
			Tier tier3 = new Tier();
			tier3.name = "最低";
			tier3.color = new global::UnityEngine.Color
			{
				r = 1f,
				g = 0.5f,
				a = 1f
			};
			tier3.minPt = 25f;
			list.Add(tier3);
			return list;
		}
	}
}
