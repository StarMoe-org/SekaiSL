using System;
using System.Collections.Generic;
using CP;
using DG.Tweening;


using UnityEngine;

namespace Sekai
{
	public class AreaObjectCharacter : AreaObjectDynamic
	{
		public enum CharacterDirection
		{
			None,
			Up,
			Down,
			Left,
			Right
		}

		public enum State
		{
			NotBirth,
			PlayActionSet,
			Select
		}

		public enum ModelShaderType
		{
			Normal,
			FakeFog
		}

		public enum ActionSetPlayState
		{
			Ready,
			Play,
			Blend,
			Pause
		}

		public enum ActionSetBlendState
		{
			Init,
			Move
		}

		public enum PlayStyle
		{
			None,
			ActionSet,
			WalkPath
		}

		private delegate void InitActionTypeHandler(ActionSetDetailPlayer player, float progressTime, ActionSetPath currentPath);

		private delegate bool MoveActionTypeHandler(ActionSetDetailPlayer player, ActionSetPath currentPath);

		public class WalkPathPlayData
		{
			public int CurrentIndex { get; set; }

			public float Progress { get; set; }

			public float Duration { get; set; }

			public PanoramaAreaWalkPathSnippet CurrentPath { get; set; }

			public PanoramaAreaWalkPathData Data { get; set; }
		}

		public static readonly global::UnityEngine.Vector2 COLLISION_BOX = new global::UnityEngine.Vector2
		{
			x = 720.46f,
			y = 720.46f
		};

		private const string IDLE_ANIMATION_NAME = "n_general_wait_01_f";

		private const string WALK_ANIMATION_NAME = "m_normal_walk01_f";

		private const string BACKWALK_ANIMATION_NAME = "m_normal_walk01_b";

		private const string BACKIDLE_ANIMATION_NAME = "n_general_wait_01_b";

		private const int ANIMATION_TRACK_BODY = 0;

		private const int ANIMATION_TRACK_FACIAL = 1;

		private static global::UnityEngine.Color spawnColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		private static global::UnityEngine.Color initColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f
		};

		private static global::UnityEngine.Vector2 spineCharacterScaleRatio = new global::UnityEngine.Vector2
		{
			x = 0.6f,
			y = 0.6f
		};

		private int characterId;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject spineModelPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject viewPrefab;

		private global::UnityEngine.Transform spineParent;

		private global::UnityEngine.Vector3 spineParentScale = global::UnityEngine.Vector3.one;

		private AreaClock areaClock;

		private AreaController areaController;

		private AreaDataController areaDataController;

		private CharacterDirection direction;

		private CharacterDirection beforeDirection;

		

		private ColorFader colorFader;

		private global::UnityEngine.Color backupColor;

		private global::UnityEngine.Color modelSubColor;

		private float shadowFactor;

		private global::UnityEngine.Vector2 pixcelSize = global::UnityEngine.Vector2.zero;

		private State state;

		private State beforeState;

		private ActionSetPlayState actionSetPlayState;

		private global::System.Collections.Generic.Queue<global::Sekai.ActionSetDetailPlayer> actionSetDetailPlayerQueue;

		private ActionSetDetailPlayer actionSetDetailPlayer;

		private string haveScenarioId;

		private global::System.Action<global::Sekai.ActionSetDetailPlayer> onFinishActionSetPlayer;

		private ActionSetBlendState blendState;

		private float moveTime;

		private global::UnityEngine.Vector3 moveBasePos;

		private global::UnityEngine.Vector3 moveTargetPos;

		private MasterCharacter2D masterAreaCharacter;

		private AreaObjectCharacterView viewComponent;

		private global::System.Collections.Generic.Dictionary<global::Sekai.ActionSetPath.ActionType, global::Sekai.AreaObjectCharacter.InitActionTypeHandler> initActionSetPath;

		private global::System.Collections.Generic.Dictionary<global::Sekai.ActionSetPath.ActionType, global::Sekai.AreaObjectCharacter.MoveActionTypeHandler> moveActionSetPath;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaObjectAreaItem> unionAreaItems;

		private PlayStyle playStyle;

		private WalkPathPlayData walkPathPlayData;

		public bool IsDenyClick;

		public global::UnityEngine.Vector3 SpineParentScale => spineParentScale;

		public State CurrentState => state;

		public int CharacterId => characterId;

		public ActionSetPlayState ActionSetState
		{
			get
			{
				return actionSetPlayState;
			}
			set
			{
				actionSetPlayState = value;
			}
		}

		public int ActionSetDetailPlayerQueueCount => actionSetDetailPlayerQueue.Count;

		public ActionSetDetailPlayer CurrentActionSetDetailPlayer => actionSetDetailPlayer;

		public string ScenarioId => haveScenarioId;

		public AreaObjectCharacterView ViewComponent => viewComponent;

		public global::UnityEngine.Transform ViewObjectParent { get; set; }

		public global::System.Action<global::Sekai.AreaObjectCharacter> OnFinishWalkPath { get; set; }

		

		public override global::UnityEngine.Vector2 Size => pixcelSize;

		public bool Enabled
		{
			get
			{
				return gameObject.activeSelf;
			}
			set
			{
				gameObject.SetActive(value);
				if (viewComponent != null)
				{
					viewComponent.gameObject.SetActive(value);
				}
			}
		}

		protected override void Awake()
		{
		}

		private void AwakeProcess()
		{
			base.Awake();
			roleType = AreaObjectRoleType.Character;
			unionAreaItems = new global::System.Collections.Generic.Dictionary<int, global::Sekai.AreaObjectAreaItem>();
			walkPathPlayData = new WalkPathPlayData();
		}

		protected override void Start()
		{
			base.Start();
		}

		public static void SetupEnvironment(AreaViewType viewType)
		{
			switch (viewType)
			{
			case AreaViewType.quarter_view:
			{
				float num = 0.475f;
				spineCharacterScaleRatio = new global::UnityEngine.Vector2
				{
					x = num,
					y = num
				};
				break;
			}
			case AreaViewType.side_view:
			{
				float num = 0.6f;
				spineCharacterScaleRatio = new global::UnityEngine.Vector2
				{
					x = num,
					y = num
				};
				break;
			}
			}
		}

		public void Unload()
		{
			
			
			colorFader = null;
		}

		public void Setup(int areaCharacterId, CharacterCacheData charaAsset, AreaController areaController, AreaDataController areaDataController, AreaClock areaClock)
		{
			try
			{
				AwakeProcess();
				playStyle = PlayStyle.ActionSet;
				masterAreaCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCharacter2D(areaCharacterId);
				int num = masterAreaCharacter.characterId;
				this.areaController = areaController;
				characterId = num;
				this.areaClock = areaClock;
				this.areaDataController = areaDataController;
				GridData = areaDataController.GridData;
				viewType = areaDataController.AreaViewType;
				CreateViewObject();
				global::UnityEngine.GameObject gameObject = BuildSpineModel(charaAsset);
				AttachModelShader(ModelShaderType.Normal);
				float y = pixcelSize.y;
				AddTapEvent(spineParent, new global::UnityEngine.Vector2
				{
					x = 200f,
					y = y * 0.8f
				}, new global::UnityEngine.Vector2
				{
					y = y * 0.8f * 0.5f
				});
				state = State.NotBirth;
				actionSetPlayState = ActionSetPlayState.Ready;
				InitActionSetMethods();
				InitializeColorFader();
				
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		

		

		public void UpdateAreaData(AreaClock areaClock, AreaDataController areaDataController)
		{
			RegistAreaData(areaClock, areaDataController);
		}

		internal void RegistAreaData(AreaClock areaClock, AreaDataController areaDataController)
		{
			this.areaDataController = areaDataController;
			this.areaClock = areaClock;
			GridData = areaDataController.GridData;
			viewType = areaDataController.AreaViewType;
		}

		private void UpdateViewType()
		{
			AreaViewType areaViewType = viewType;
			if ((uint)areaViewType <= 1u)
			{
				AttachModelShader((ModelShaderType)areaViewType);
			}
		}

		private void InitializeColorFader()
		{
			colorFader = spineParent.GetComponent<ColorFader>();
			bool flag = colorFader.FindFadeTarget();
			colorFader.Set(initColor);
			colorFader.Set(spawnColor);
		}

		private void CreateViewObject()
		{
			if (ViewObjectParent == null)
			{
				ViewObjectParent = areaDataController.ViewAreaObjectsParent;
			}
			if (areaDataController != null && areaDataController.PersParent != null)
			{
				CreateViewMatrix(areaDataController.PersParent);
			}
			global::UnityEngine.GameObject gameObject = global::CP.GameObjectUtility.Instantiate(viewPrefab, ViewObjectParent);
			gameObject.name = base.gameObject.name + "_View";
			viewObjectTransform = gameObject.transform;
			spineParent = gameObject.transform.Find("SpineParent");
			spineParentScale = global::UnityEngine.Vector3.one;
			viewComponent = gameObject.GetComponent<AreaObjectCharacterView>();
			viewComponent.Initialize();
		}

		public global::UnityEngine.GameObject BuildSpineModel(CharacterCacheData charaAsset)
		{
			if (ViewObjectParent == null)
			{
				ViewObjectParent = areaDataController.ViewAreaObjectsParent;
			}
			global::UnityEngine.GameObject gameObject = global::CP.GameObjectUtility.Instantiate(spineModelPrefab, ViewObjectParent);
			gameObject.name = "SpineModelCreate";
			gameObject.transform.parent = spineParent;
			gameObject.transform.position = global::UnityEngine.Vector3.zero;
			gameObject.transform.localPosition = global::UnityEngine.Vector3.zero;
			
			
			
			float x = spineCharacterScaleRatio.x;
			float y = spineCharacterScaleRatio.y;
			transform.localScale = new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = 1f
			};
			
			
			global::UnityEngine.Vector2 cOLLISION_BOX = COLLISION_BOX;
			global::UnityEngine.Vector2 vector = spineCharacterScaleRatio;
			pixcelSize = new global::UnityEngine.Vector2
			{
				x = cOLLISION_BOX.x * vector.x,
				y = cOLLISION_BOX.y * vector.y
			};
			
			return gameObject;
		}

		

		private void AttachModelShader(ModelShaderType shaderType)
		{
			try
			{
				modelSubColor = new global::UnityEngine.Color
				{
					r = 1f,
					g = 1f,
					b = 1f,
					a = 1f
				};
				switch (shaderType)
				{
				case ModelShaderType.Normal:
				{
					global::UnityEngine.Shader shader2 = global::UnityEngine.Shader.Find("Spine/Skeleton");
					
					break;
				}
				case ModelShaderType.FakeFog:
				{
					global::UnityEngine.Shader shader = global::UnityEngine.Shader.Find("Sekai/Spine/SkeletonFakeFog");
					
					
					
					break;
				}
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void SetupCollider()
		{
			float y = pixcelSize.y;
			AddTapEvent(spineParent, new global::UnityEngine.Vector2
			{
				x = 200f,
				y = y * 0.8f
			}, new global::UnityEngine.Vector2
			{
				y = y * 0.8f * 0.5f
			});
		}

		protected override void OnClickObject()
		{
			if (!IsDenyClick)
			{
				base.OnClickObject();
				viewComponent.transform.localScale = new global::UnityEngine.Vector3
				{
					x = 1.1f,
					y = 1.1f,
					z = 1f
				};
				viewComponent.transform.DOScale(1f, 0.25f);
			}
		}

		public void PauseAnimation()
		{
			
		}

		public void ResumeAnimation()
		{
			
		}

		public void ViewFadeOutAll(float duration = 0.125f, float delay = 0.125f)
		{
			try
			{
				bool isPlayFading = this.colorFader.IsPlayFading;
				ColorFader colorFader = this.colorFader;
				float r;
				float g;
				float b;
				float a;
				if (isPlayFading)
				{
					r = colorFader.FadeTargetColor.r;
					g = colorFader.FadeTargetColor.g;
					b = colorFader.FadeTargetColor.b;
					a = colorFader.FadeTargetColor.a;
				}
				else
				{
					global::UnityEngine.Color currentColor = colorFader.CurrentColor;
					float r2 = currentColor.r;
					float g2 = currentColor.g;
					float b2 = currentColor.b;
					a = currentColor.a;
					b = b2;
					g = g2;
					r = r2;
				}
				backupColor = new global::UnityEngine.Color
				{
					r = r,
					g = g,
					b = b,
					a = a
				};
				FadeAlpha(0f, delay, duration, withViewComponent: true, OnFinishHideForScenarioStart);
				foreach (AreaObjectAreaItem value in unionAreaItems.Values)
				{
					value.viewController.ColorFader.Play(initColor, delay, duration);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void ViewFadeInAll(float duration = 0.125f, float delay = 0.125f)
		{
			try
			{
				
				FadeAlpha(1f, delay, duration, withViewComponent: true, null);
				foreach (AreaObjectAreaItem value in unionAreaItems.Values)
				{
					value.viewController.ColorFader.Play(ColorUtility.WHITE_ALPHA_1, delay, duration);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void TutorialHighlight()
		{
			UpdateDrawOrder();
			
			
			
		}

		public void TutorialLowlight()
		{
			DisableCollider();
		}

		public void DisableCollider()
		{
			if (tapCollider != null)
			{
				tapCollider.enabled = false;
			}
			viewComponent.DisableColliders();
		}

		public void FadeColor(global::UnityEngine.Color target, float delay, float duration, bool withViewComponent, global::System.Action onFinish)
		{
			try
			{
				colorFader.Play(target, delay, duration, onFinish);
				if (withViewComponent)
				{
					viewComponent.FadeColor(target, delay, duration, null);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void FadeAlpha(float target, float delay, float duration, bool withViewComponent, global::System.Action onFinish)
		{
			try
			{
				colorFader.PlayAlpha(target, delay, duration, onFinish);
				if (withViewComponent)
				{
					viewComponent.FadeAlpha(target, delay, duration, null);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void Select()
		{
			State state = this.state;
			this.state = State.Select;
			beforeState = state;
		}

		public void ReleaseSelect()
		{
			state = beforeState;
		}

		private void OnFinishHideForScenarioStart()
		{
			
		}

		private bool IsInCellRange(global::UnityEngine.Vector2Int cellPos)
		{
			if ((uint)cellPos.x >> 31 << 31 == 0)
			{
				AreaGridData areaGridData = gridData;
				if (areaGridData is null)
				{
					throw new global::System.NullReferenceException();
				}
				if ((uint)cellPos.y >> 31 << 31 != 0)
				{
					return false;
				}
				if (((global::UnityEngine.Vector2Int)areaGridData.CellRange).x <= cellPos.x)
				{
					return false;
				}
				return ((global::UnityEngine.Vector2Int)areaGridData.CellRange).y > cellPos.y;
			}
			return false;
		}

		public void SetPosition(global::UnityEngine.Vector3 position)
		{
			transform.localPosition = position;
			ViewToCalcPosition();
			UpdateCellPosition(cellCenter.x, cellCenter.y);
			AdjustCellPosition();
		}

		public void SetPanoramaPosition(global::UnityEngine.Vector3 position)
		{
			transform.localPosition = position;
			ViewToCalcPosition();
		}

		public void SetCellPosition(float x, float y)
		{
			global::UnityEngine.Vector3 vector = ConvertCellToCalcPosition(x, y, cellCenter.x, cellCenter.y);
			float x2 = cellCenter.x;
			float y2 = cellCenter.y;
			calcPosition = vector;
			UpdateCellPosition(x2, y2);
			UpdateViewPosition();
		}

		public void AttachActionSetDetail(ActionSetDetailPlayer actionSetDetailPlayer, global::System.Action<global::Sekai.ActionSetDetailPlayer> onFinishActionSetPlayer)
		{
			global::System.Collections.Generic.Queue<global::Sekai.ActionSetDetailPlayer> queue = actionSetDetailPlayerQueue;
			if (queue == null)
			{
				actionSetDetailPlayerQueue = new global::System.Collections.Generic.Queue<global::Sekai.ActionSetDetailPlayer>();
				queue = actionSetDetailPlayerQueue;
			}
			queue.Enqueue(actionSetDetailPlayer);
			this.onFinishActionSetPlayer = onFinishActionSetPlayer;
		}

		public override void SetTapEvent(bool enable)
		{
			ActionSetDetailPlayer actionSetDetailPlayer = this.actionSetDetailPlayer;
			if (actionSetDetailPlayer != null)
			{
				ActionSetDetail detail = actionSetDetailPlayer.Detail;
				if (detail != null)
				{
					ActionSetDetail.ReactionType reaction = detail.Reaction;
					ActionSetDetail.ReactionType? reactionType = null;
					reactionType = reaction;
					if ((long)(uint)reactionType.GetValueOrDefault() == 0L && reactionType.HasValue)
					{
						return;
					}
				}
			}
			if (tapCollider != null)
			{
				tapCollider.enabled = enable;
			}
		}

		public void PlayActionSet(float progressTime)
		{
			if (this.actionSetDetailPlayer != null)
			{
				return;
			}
			global::System.Collections.Generic.Queue<global::Sekai.ActionSetDetailPlayer> queue = actionSetDetailPlayerQueue;
			if (queue.Count >= 1)
			{
				actionSetPlayState = ActionSetPlayState.Play;
				this.actionSetDetailPlayer = queue.Dequeue();
				ReferenceUnionAreaItems();
				ActionSetDetailPlayer actionSetDetailPlayer = this.actionSetDetailPlayer;
				ActionSetPath actionSetPath = actionSetDetailPlayer.Detail.ActionPaths[actionSetDetailPlayer.CurrentPathIndex];
				initActionSetPath[actionSetPath.Type](this.actionSetDetailPlayer, progressTime, actionSetPath);
				switch (this.actionSetDetailPlayer.Detail.Reaction)
				{
				case ActionSetDetail.ReactionType.Shop:
				{
					float y2 = pixcelSize.y;
					AddTapEvent(spineParent, new global::UnityEngine.Vector2
					{
						x = 200f,
						y = y2 * 0.8f
					}, new global::UnityEngine.Vector2
					{
						y = y2 * 0.8f * 0.5f
					});
					haveScenarioId = string.Empty;
					bool flag = int.TryParse(this.actionSetDetailPlayer.Detail.ReactionTypeBelongId, out var result);
					viewComponent.CreateShopIcon(onClickIcon: OnClickShopIcon, shopId: result);
					break;
				}
				case ActionSetDetail.ReactionType.Scenario:
				{
					float y = pixcelSize.y;
					AddTapEvent(spineParent, new global::UnityEngine.Vector2
					{
						x = 200f,
						y = y * 0.8f
					}, new global::UnityEngine.Vector2
					{
						y = y * 0.8f * 0.5f
					});
					haveScenarioId = this.actionSetDetailPlayer.Detail.ReactionTypeBelongId;
					viewComponent.DestroyShopIcon();
					break;
				}
				case ActionSetDetail.ReactionType.None:
					RemoveTapEvent();
					viewComponent.DestroyShopIcon();
					haveScenarioId = string.Empty;
					break;
				}
				shadowFactor = 1f - GetGridShadow(((global::UnityEngine.Vector2Int)calcCellPos).x, ((global::UnityEngine.Vector2Int)calcCellPos).y);
			}
		}

		private void ReferenceUnionAreaItems()
		{
			unionAreaItems.Clear();
			global::System.Collections.Generic.List<global::Sekai.ActionSetAreaItem> syncAreaItems = actionSetDetailPlayer.Detail.SyncAreaItems;
			if (syncAreaItems == null)
			{
				return;
			}
			foreach (ActionSetAreaItem item in syncAreaItems)
			{
				if (!unionAreaItems.ContainsKey(item.CategoryId))
				{
					AreaObjectAreaItem areaObjectAreaItem = areaController.CurrentAreaDataContoller.FindAreaItem(item.CategoryId);
					if (!(areaObjectAreaItem == null))
					{
						unionAreaItems.Add(item.CategoryId, areaObjectAreaItem);
					}
				}
			}
		}

		public void RestartActionSet()
		{
			ActionSetDetailPlayer actionSetDetailPlayer = this.actionSetDetailPlayer;
			ActionSetDetail detail = actionSetDetailPlayer.Detail;
			actionSetDetailPlayer.CurrentPathIndex = 0;
			ActionSetPath actionSetPath = detail.ActionPaths[0];
			float x = actionSetPath.CellPosition.x;
			int x2 = ((global::UnityEngine.Vector2Int)calcCellPos).x;
			int num;
			if (x == float.PositiveInfinity)
			{
				num = int.MinValue;
			}
			else
			{
				float num2 = x;
				num = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			if (num == x2)
			{
				float y = actionSetPath.CellPosition.y;
				int y2 = ((global::UnityEngine.Vector2Int)calcCellPos).y;
				int num3;
				if (y == float.PositiveInfinity)
				{
					num3 = int.MinValue;
				}
				else
				{
					float num4 = y;
					num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
				}
				if (num3 == y2)
				{
					goto IL_021c;
				}
			}
			if (state != State.NotBirth)
			{
				ActionSetDetailPlayer actionSetDetailPlayer2 = this.actionSetDetailPlayer;
				actionSetPlayState = ActionSetPlayState.Blend;
				state = State.PlayActionSet;
				actionSetDetailPlayer2.TimeProgress = 0f;
				blendState = ActionSetBlendState.Init;
				return;
			}
			IL_021c:
			initActionSetPath[actionSetPath.Type](this.actionSetDetailPlayer, 0f, actionSetPath);
		}

		public void BlendActionSet()
		{
			if (actionSetDetailPlayer == null)
			{
				global::System.Collections.Generic.Queue<global::Sekai.ActionSetDetailPlayer> queue = actionSetDetailPlayerQueue;
				if (queue.Count >= 1)
				{
					actionSetPlayState = ActionSetPlayState.Blend;
					state = State.PlayActionSet;
					actionSetDetailPlayer = queue.Dequeue();
					actionSetDetailPlayer.TimeProgress = 0f;
					int x = ((global::UnityEngine.Vector2Int)calcCellPos).x;
					int y = ((global::UnityEngine.Vector2Int)calcCellPos).y;
					blendState = ActionSetBlendState.Init;
					shadowFactor = 1f - GetGridShadow(x, y);
				}
			}
		}

		private void UpdateActionSetDetail()
		{
			if (actionSetPlayState == ActionSetPlayState.Ready)
			{
				return;
			}
			ActionSetDetailPlayer actionSetDetailPlayer = this.actionSetDetailPlayer;
			if (actionSetDetailPlayer == null)
			{
				return;
			}
			ActionSetPath actionSetPath = actionSetDetailPlayer.Detail.ActionPaths[actionSetDetailPlayer.CurrentPathIndex];
			switch (actionSetPlayState)
			{
			case ActionSetPlayState.Play:
			{
				if (!moveActionSetPath[actionSetPath.Type](this.actionSetDetailPlayer, actionSetPath))
				{
					break;
				}
				ActionSetDetailPlayer actionSetDetailPlayer2 = this.actionSetDetailPlayer;
				ActionSetDetail detail = actionSetDetailPlayer2.Detail;
				global::System.Collections.Generic.List<global::Sekai.ActionSetPath> actionPaths = detail.ActionPaths;
				int currentPathIndex = actionSetDetailPlayer2.CurrentPathIndex;
				if (currentPathIndex + 1 < actionPaths.Count)
				{
					actionSetDetailPlayer2.CurrentPathIndex = currentPathIndex + 1;
					ActionSetPath actionSetPath2 = actionPaths[currentPathIndex + 1];
					initActionSetPath[actionSetPath2.Type](this.actionSetDetailPlayer, 0f, actionSetPath2);
					break;
				}
				switch (detail.PlayType)
				{
				case ActionSetDetail.ActionPlayType.Once:
				{
					actionSetDetailPlayer2.IsFinish = true;
					onFinishActionSetPlayer(actionSetDetailPlayer2);
					this.actionSetDetailPlayer = null;
					global::System.Collections.Generic.Queue<global::Sekai.ActionSetDetailPlayer> queue = actionSetDetailPlayerQueue;
					actionSetPlayState = ActionSetPlayState.Ready;
					if (queue.Count < 1)
					{
						break;
					}
					ActionSetPath actionSetPath3 = queue.Peek().Detail.ActionPaths[0];
					float x = actionSetPath3.CellPosition.x;
					int x2 = ((global::UnityEngine.Vector2Int)calcCellPos).x;
					int num;
					if (x == float.PositiveInfinity)
					{
						num = int.MinValue;
					}
					else
					{
						float num2 = x;
						num = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
					}
					if (num == x2)
					{
						float y = actionSetPath3.CellPosition.y;
						int y2 = ((global::UnityEngine.Vector2Int)calcCellPos).y;
						int num3;
						if (y == float.PositiveInfinity)
						{
							num3 = int.MinValue;
						}
						else
						{
							float num4 = y;
							num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
						}
						if (num3 != y2)
						{
							BlendActionSet();
						}
						else
						{
							PlayActionSet(0f);
						}
					}
					else
					{
						BlendActionSet();
					}
					break;
				}
				case ActionSetDetail.ActionPlayType.Loop:
					RestartActionSet();
					break;
				}
				break;
			}
			case ActionSetPlayState.Blend:
				BlendingActionSetPath(this.actionSetDetailPlayer, actionSetPath);
				break;
			}
			CalcShadowFactor();
			float num5 = shadowFactor;
			modelSubColor.r = num5;
			modelSubColor.g = num5;
			modelSubColor.b = num5;
			
		}

		public void CancelAttachedDetailPlayer()
		{
			this.actionSetDetailPlayer = actionSetDetailPlayerQueue.Dequeue();
			ActionSetDetailPlayer actionSetDetailPlayer = this.actionSetDetailPlayer;
			actionSetDetailPlayer.IsFinish = true;
			onFinishActionSetPlayer(actionSetDetailPlayer);
			this.actionSetDetailPlayer = null;
			actionSetPlayState = ActionSetPlayState.Ready;
		}

		private void BlendingActionSetPath(ActionSetDetailPlayer player, ActionSetPath currentPath)
		{
			ActionSetBlendState actionSetBlendState = blendState;
			if (actionSetBlendState == ActionSetBlendState.Init)
			{
				player.TimeProgress = 0f;
				global::UnityEngine.Vector2 vector = CalcBlendMoveCell(currentPath.CellPosition);
				global::UnityEngine.Vector3 vector2 = ConvertCellToCalcPosition(((global::UnityEngine.Vector2Int)calcCellPos).x, ((global::UnityEngine.Vector2Int)calcCellPos).y, cellCenter.x, cellCenter.y);
				moveBasePos.x = vector2.x;
				moveBasePos.y = vector2.y;
				float x = cellCenter.x;
				float y = cellCenter.y;
				moveBasePos.z = vector2.z;
				moveTargetPos = ConvertCellToCalcPosition(vector.x, vector.y, x, y);
				float x2 = cellCenter.x;
				float y2 = cellCenter.y;
				blendState = ActionSetBlendState.Move;
				UpdateCellPosition(x2, y2);
				float x3 = moveTargetPos.x;
				float y3 = moveTargetPos.y;
				float x4 = moveBasePos.x;
				float y4 = moveBasePos.y;
				float z = moveTargetPos.z;
				float z2 = moveBasePos.z;
				UpdateDirection(new global::UnityEngine.Vector3
				{
					x = x3 - x4,
					y = y3 - y4,
					z = z - z2
				});
				WalkAnimation(currentPath.MotionName);
				actionSetBlendState = blendState;
			}
			if (actionSetBlendState != ActionSetBlendState.Move)
			{
				return;
			}
			float num = AreaClock.TickToTime(currentPath.OneCellMoveTick);
			float timeProgress = player.TimeProgress;
			float x5 = moveBasePos.x;
			float z3 = moveBasePos.z;
			float z4 = moveTargetPos.z;
			float x6 = moveTargetPos.x;
			float y5 = moveTargetPos.y;
			float y6 = moveBasePos.y;
			AreaClock areaClock = this.areaClock;
			global::UnityEngine.Vector3 vector3 = default;
			float num2 = x6 - x5;
			float num8;
			if (!(timeProgress / num < 0f))
			{
				float num3 = timeProgress / num;
				float num4 = 1f;
				float num5 = num3;
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				num8 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5))))));
			}
			else
			{
				num8 = 0f;
			}
			vector3.x = x5 + num2 * num8;
			float num9 = y5 - y6;
			float num15;
			if (!(timeProgress / num < 0f))
			{
				float num10 = timeProgress / num;
				float num11 = 1f;
				float num12 = num10;
				uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
				uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
				num15 = ((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(num12 < num11)) ? num11 : num12))))));
			}
			else
			{
				num15 = 0f;
			}
			vector3.y = y6 + num9 * num15;
			float num21;
			if (!(timeProgress / num < 0f))
			{
				float num16 = timeProgress / num;
				float num17 = 1f;
				float num18 = num16;
				uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
				uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
				num21 = ((num18 == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | num20)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : ((!(num18 < num17)) ? num17 : num18))))));
			}
			else
			{
				num21 = 0f;
			}
			vector3.z = z3 + num21 * (z4 - z3);
			calcPosition = vector3;
			player.TimeProgress = timeProgress + areaClock.ProgressTime;
			UpdateCellPosition(cellCenter.x, cellCenter.y);
			if (!(player.TimeProgress >= num))
			{
				return;
			}
			calcPosition = moveTargetPos;
			UpdateCellPosition(cellCenter.x, cellCenter.y);
			float x7 = currentPath.CellPosition.x;
			int x8 = ((global::UnityEngine.Vector2Int)calcCellPos).x;
			int num22;
			if (x7 == float.PositiveInfinity)
			{
				num22 = int.MinValue;
			}
			else
			{
				float num23 = x7;
				num22 = ((num23 == num23) ? ((!(num23 < 2.1474836E+09f)) ? int.MaxValue : ((num23 > -2.1474836E+09f) ? ((int)num23) : int.MinValue)) : 0);
			}
			if (num22 == x8)
			{
				float y7 = currentPath.CellPosition.y;
				int y8 = ((global::UnityEngine.Vector2Int)calcCellPos).y;
				int num24;
				if (y7 == float.PositiveInfinity)
				{
					num24 = int.MinValue;
				}
				else
				{
					float num25 = y7;
					num24 = ((num25 == num25) ? ((!(num25 < 2.1474836E+09f)) ? int.MaxValue : ((num25 > -2.1474836E+09f) ? ((int)num25) : int.MinValue)) : 0);
				}
				if (num24 != y8)
				{
					blendState = ActionSetBlendState.Init;
					return;
				}
				ActionSetDetailPlayer actionSetDetailPlayer = this.actionSetDetailPlayer;
				actionSetPlayState = ActionSetPlayState.Play;
				state = State.PlayActionSet;
				ActionSetDetail detail = actionSetDetailPlayer.Detail;
				actionSetDetailPlayer.CurrentPathIndex = 0;
				ActionSetPath actionSetPath = detail.ActionPaths[0];
				initActionSetPath[actionSetPath.Type](this.actionSetDetailPlayer, 0f, actionSetPath);
			}
			else
			{
				blendState = ActionSetBlendState.Init;
			}
		}

		private global::UnityEngine.Vector2 CalcBlendMoveCell(global::UnityEngine.Vector2 targetCell)
		{
			int x = ((global::UnityEngine.Vector2Int)calcCellPos).x;
			int y = ((global::UnityEngine.Vector2Int)calcCellPos).y;
			float x3;
			float y3;
			if (targetCell.x - (float)x > 0f)
			{
				AreaGridData areaGridData = gridData;
				if (areaGridData is null)
				{
					throw new global::System.NullReferenceException();
				}
				float num = x;
				if ((uint)(((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0) + 1) >> 31 << 31 == 0)
				{
					int x2 = ((global::UnityEngine.Vector2Int)areaGridData.CellRange).x;
					float num2 = x;
					if (x2 > ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0) + 1)
					{
						float num3 = y;
						if ((uint)((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0) >> 31 << 31 == 0)
						{
							int y2 = ((global::UnityEngine.Vector2Int)areaGridData.CellRange).y;
							float num4 = y;
							if (y2 > ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0))
							{
								x3 = x + 1;
								y3 = y;
								return new global::UnityEngine.Vector2
								{
									x = x3,
									y = y3
								};
							}
						}
					}
				}
			}
			else if (targetCell.x - (float)x < 0f)
			{
				AreaGridData areaGridData2 = gridData;
				if (areaGridData2 is null)
				{
					throw new global::System.NullReferenceException();
				}
				float num5 = x;
				if ((uint)(((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0) + -1) >> 31 << 31 == 0)
				{
					int x4 = ((global::UnityEngine.Vector2Int)areaGridData2.CellRange).x;
					float num6 = x;
					if (x4 > ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0) + -1)
					{
						float num7 = y;
						if ((uint)((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0) >> 31 << 31 == 0)
						{
							int y4 = ((global::UnityEngine.Vector2Int)areaGridData2.CellRange).y;
							float num8 = y;
							if (y4 > ((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0))
							{
								x3 = x + -1;
								y3 = y;
								return new global::UnityEngine.Vector2
								{
									x = x3,
									y = y3
								};
							}
						}
					}
				}
			}
			if (targetCell.y - (float)y > 0f)
			{
				AreaGridData areaGridData3 = gridData;
				if (areaGridData3 is null)
				{
					throw new global::System.NullReferenceException();
				}
				float num9 = x;
				if ((uint)((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) : 0) >> 31 << 31 != 0)
				{
					x3 = x;
					y3 = y;
				}
				else
				{
					int x5 = ((global::UnityEngine.Vector2Int)areaGridData3.CellRange).x;
					float num10 = x;
					if (x5 <= ((num10 == num10) ? ((!(num10 < 2.1474836E+09f)) ? int.MaxValue : ((num10 > -2.1474836E+09f) ? ((int)num10) : int.MinValue)) : 0))
					{
						x3 = x;
						y3 = y;
					}
					else
					{
						float num11 = y;
						if ((uint)(((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? int.MaxValue : ((num11 > -2.1474836E+09f) ? ((int)num11) : int.MinValue)) : 0) + 1) >> 31 << 31 != 0)
						{
							x3 = x;
							y3 = y;
						}
						else
						{
							int y5 = ((global::UnityEngine.Vector2Int)areaGridData3.CellRange).y;
							float num12 = y;
							if (y5 <= ((num12 == num12) ? ((!(num12 < 2.1474836E+09f)) ? int.MaxValue : ((num12 > -2.1474836E+09f) ? ((int)num12) : int.MinValue)) : 0) + 1)
							{
								x3 = x;
								y3 = y;
							}
							else
							{
								int num13 = ((global::UnityEngine.Vector2Int)calcCellPos).y + 1;
								x3 = x;
								y3 = num13;
							}
						}
					}
				}
			}
			else if (!(targetCell.y - (float)y < 0f))
			{
				x3 = x;
				y3 = y;
			}
			else
			{
				AreaGridData areaGridData4 = gridData;
				if (areaGridData4 is null)
				{
					throw new global::System.NullReferenceException();
				}
				float num14 = x;
				if ((uint)((num14 == num14) ? ((!(num14 < 2.1474836E+09f)) ? int.MaxValue : ((num14 > -2.1474836E+09f) ? ((int)num14) : int.MinValue)) : 0) >> 31 << 31 != 0)
				{
					x3 = x;
					y3 = y;
				}
				else
				{
					int x6 = ((global::UnityEngine.Vector2Int)areaGridData4.CellRange).x;
					float num15 = x;
					if (x6 <= ((num15 == num15) ? ((!(num15 < 2.1474836E+09f)) ? int.MaxValue : ((num15 > -2.1474836E+09f) ? ((int)num15) : int.MinValue)) : 0))
					{
						x3 = x;
						y3 = y;
					}
					else
					{
						float num16 = y;
						if ((uint)(((num16 == num16) ? ((!(num16 < 2.1474836E+09f)) ? int.MaxValue : ((num16 > -2.1474836E+09f) ? ((int)num16) : int.MinValue)) : 0) + -1) >> 31 << 31 != 0)
						{
							x3 = x;
							y3 = y;
						}
						else
						{
							int y6 = ((global::UnityEngine.Vector2Int)areaGridData4.CellRange).y;
							float num17 = y;
							if (y6 <= ((num17 == num17) ? ((!(num17 < 2.1474836E+09f)) ? int.MaxValue : ((num17 > -2.1474836E+09f) ? ((int)num17) : int.MinValue)) : 0) + -1)
							{
								x3 = x;
								y3 = y;
							}
							else
							{
								int num13 = ((global::UnityEngine.Vector2Int)calcCellPos).y + -1;
								x3 = x;
								y3 = num13;
							}
						}
					}
				}
			}
			return new global::UnityEngine.Vector2
			{
				x = x3,
				y = y3
			};
		}

		private bool IsMovableCell(int cellX, int cellY)
		{
			AreaGridData areaGridData = gridData;
			if (areaGridData is null)
			{
				throw new global::System.NullReferenceException();
			}
			if ((uint)cellX >> 31 << 31 == 0)
			{
				if (((global::UnityEngine.Vector2Int)areaGridData.CellRange).x <= cellX)
				{
					return false;
				}
				int y = ((global::UnityEngine.Vector2Int)areaGridData.CellRange).y;
				return cellY >= 0 && y > cellY;
			}
			return false;
		}

		private void InitActionSetMethods()
		{
			initActionSetPath = new global::System.Collections.Generic.Dictionary<global::Sekai.ActionSetPath.ActionType, global::Sekai.AreaObjectCharacter.InitActionTypeHandler>();
			moveActionSetPath = new global::System.Collections.Generic.Dictionary<global::Sekai.ActionSetPath.ActionType, global::Sekai.AreaObjectCharacter.MoveActionTypeHandler>();
			initActionSetPath.Add(ActionSetPath.ActionType.Enter, InitActionSetPathEnter);
			moveActionSetPath.Add(ActionSetPath.ActionType.Enter, MoveActionSetPathEnter);
			initActionSetPath.Add(ActionSetPath.ActionType.Move, InitActionSetPathMove);
			moveActionSetPath.Add(ActionSetPath.ActionType.Move, MoveActionSetPathMove);
			initActionSetPath.Add(ActionSetPath.ActionType.Stay, InitActionSetPathStay);
			moveActionSetPath.Add(ActionSetPath.ActionType.Stay, MoveActionSetPathStay);
			initActionSetPath.Add(ActionSetPath.ActionType.Exit, InitActionSetPathExit);
			moveActionSetPath.Add(ActionSetPath.ActionType.Exit, MoveActionSetPathExit);
			initActionSetPath.Add(ActionSetPath.ActionType.HideStay, InitActionSetPathHideStay);
			moveActionSetPath.Add(ActionSetPath.ActionType.HideStay, MoveActionSetPathHideStay);
		}

		private void InitActionSetPathCommon(ActionSetDetailPlayer player, float progressTime, ActionSetPath currentPath, string motionName)
		{
			if (state == State.NotBirth)
			{
				FadeColor(spawnColor, 0f, 0.2f, withViewComponent: true, null);
				state = State.PlayActionSet;
			}
			player.TimeProgress = progressTime;
			player.BeforeTimeProgress = progressTime;
			player.BalloonState = ActionSetDetailPlayer.PathOptionEffectState.Ready;
			player.EmoteState = ActionSetDetailPlayer.PathOptionEffectState.Ready;
			CheckReproductionBalloon(player, currentPath);
			CheckReproductionEmoticon(player, currentPath);
			
			float num = AreaClock.TimeToTick(player.TimeProgress);
			float durationTick = currentPath.DurationTick;
			if (!string.IsNullOrEmpty(motionName))
			{
				
			}
			short areaItemIndex = currentPath.AreaItemIndex;
			if ((uint)areaItemIndex >> 31 << 31 != 0)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.ActionSetAreaItem> syncAreaItems = player.Detail.SyncAreaItems;
			if (syncAreaItems.Count <= (ushort)areaItemIndex)
			{
				return;
			}
			ActionSetAreaItem actionSetAreaItem = syncAreaItems[(ushort)areaItemIndex];
			if (unionAreaItems.ContainsKey(actionSetAreaItem.CategoryId))
			{
				AreaObjectAreaItem areaObjectAreaItem = unionAreaItems[actionSetAreaItem.CategoryId];
				if (areaObjectAreaItem != null)
				{
					areaObjectAreaItem.PlayAnimation(actionSetAreaItem.AnimatonName, num / durationTick, actionSetAreaItem.IsLoop);
				}
			}
		}

		private void InitActionSetPathEnter(ActionSetDetailPlayer player, float progressTime, ActionSetPath currentPath)
		{
			InitActionSetPathCommon(player, progressTime, currentPath, "n_general_wait_01_f");
		}

		private bool MoveActionSetPathEnter(ActionSetDetailPlayer player, ActionSetPath currentPath)
		{
			return IsPassSyncPath(player, currentPath);
		}

		private void InitActionSetPathMove(ActionSetDetailPlayer player, float progressTime, ActionSetPath currentPath)
		{
			SetActionSetPathDirection(currentPath);
			bool flag = string.IsNullOrEmpty(currentPath.MotionName);
			InitActionSetPathCommon(player, progressTime, currentPath, string.Empty);
			global::System.Collections.Generic.List<global::Sekai.ActionSetPath> actionPaths = player.Detail.ActionPaths;
			int currentPathIndex = player.CurrentPathIndex;
			ActionSetPath actionSetPath = ((currentPathIndex + 1 < actionPaths.Count) ? actionPaths[currentPathIndex + 1] : currentPath);
			moveBasePos = ConvertCellToCalcPosition(currentPath.CellPosition.x, currentPath.CellPosition.y, cellCenter.x, cellCenter.y);
			global::UnityEngine.Vector3 vector = ConvertCellToCalcPosition(actionSetPath.CellPosition.x, actionSetPath.CellPosition.y, cellCenter.x, cellCenter.y);
			float x = moveBasePos.x;
			float y = moveBasePos.y;
			float z = moveBasePos.z;
			moveTargetPos = vector;
			UpdateDirection(new global::UnityEngine.Vector3
			{
				x = vector.x - x,
				y = vector.y - y,
				z = vector.z - z
			});
			WalkAnimation(currentPath.MotionName, UnityEngine.Random.Range(0f, 1f));
		}

		private void WalkAnimation(string overwriteMotionName, float startTime = 0f)
		{
			
			float x = moveTargetPos.x;
			float x2 = moveBasePos.x;
			float z = moveTargetPos.z;
			float z2 = moveBasePos.z;
			string empty = string.Empty;
			
			
			bool flag = string.IsNullOrEmpty(overwriteMotionName);
			int value;
			string text2;
			if (!(x - x2 < 0f) && !(z - z2 > 0f))
			{
				
				text2 = "m_normal_walk01_f";
			}
			else {
				value = 1045220557;
				text2 = "m_normal_walk01_b";
			}
			
		}

		private bool MoveActionSetPathMove(ActionSetDetailPlayer player, ActionSetPath currentPath)
		{
			if (IsPassSyncPath(player, currentPath))
			{
				float x = moveBasePos.x;
				float y = moveBasePos.y;
				float x2 = moveTargetPos.x;
				float y2 = moveTargetPos.y;
				float z = moveBasePos.z;
				float z2 = moveTargetPos.z;
				UpdateDirection(new global::UnityEngine.Vector3
				{
					x = x2 - x,
					y = y2 - y,
					z = z2 - z
				});
				WalkAnimation(currentPath.MotionName);
				float num = AreaClock.TickToTime(currentPath.DurationTick);
				float timeProgress = player.TimeProgress;
				float x3 = moveBasePos.x;
				float z3 = moveBasePos.z;
				float z4 = moveTargetPos.z;
				float x4 = moveTargetPos.x;
				float y3 = moveTargetPos.y;
				float y4 = moveBasePos.y;
				AreaClock areaClock = this.areaClock;
				global::UnityEngine.Vector3 vector = default;
				float num2 = x4 - x3;
				float num8;
				if (!(timeProgress / num < 0f))
				{
					float num3 = timeProgress / num;
					float num4 = 1f;
					float num5 = num3;
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
					uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					num8 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5))))));
				}
				else
				{
					num8 = 0f;
				}
				vector.x = x3 + num2 * num8;
				float num9 = y3 - y4;
				float num15;
				if (!(timeProgress / num < 0f))
				{
					float num10 = timeProgress / num;
					float num11 = 1f;
					float num12 = num10;
					uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
					uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
					num15 = ((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(num12 < num11)) ? num11 : num12))))));
				}
				else
				{
					num15 = 0f;
				}
				vector.y = y4 + num9 * num15;
				float num21;
				if (!(timeProgress / num < 0f))
				{
					float num16 = timeProgress / num;
					float num17 = 1f;
					float num18 = num16;
					uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
					uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
					num21 = ((num18 == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | num20)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : ((!(num18 < num17)) ? num17 : num18))))));
				}
				else
				{
					num21 = 0f;
				}
				vector.z = z3 + num21 * (z4 - z3);
				calcPosition = vector;
				player.TimeProgress = timeProgress + areaClock.ProgressTime;
				CheckAndShowBalloon(player, currentPath);
				CheckAndShowEmoticon(player, currentPath);
				float num22 = (player.BeforeTimeProgress = player.TimeProgress);
				if (num22 >= num)
				{
					calcPosition = moveTargetPos;
				}
				UpdateCellPosition(cellCenter.x, cellCenter.y);
				return num22 >= num;
			}
			return false;
		}

		private void InitActionSetPathStay(ActionSetDetailPlayer player, float progressTime, ActionSetPath currentPath)
		{
			SetActionSetPathDirection(currentPath);
			InitActionSetPathCommon(player, progressTime, currentPath, GetStayMotion(currentPath));
		}

		private bool MoveActionSetPathStay(ActionSetDetailPlayer player, ActionSetPath currentPath)
		{
			if (IsPassSyncPath(player, currentPath))
			{
				AreaClock areaClock = this.areaClock;
				player.TimeProgress += areaClock.ProgressTime;
				CheckAndShowBalloon(player, currentPath);
				CheckAndShowEmoticon(player, currentPath);
				if ((player.BeforeTimeProgress = player.TimeProgress) < AreaClock.TickToTime(currentPath.DurationTick))
				{
					return false;
				}
				return true;
			}
			return false;
		}

		private void InitActionSetPathExit(ActionSetDetailPlayer player, float progressTime, ActionSetPath currentPath)
		{
			SetActionSetPathDirection(currentPath);
			InitActionSetPathCommon(player, progressTime, currentPath, GetStayMotion(currentPath));
			FadeColor(initColor, 0f, 0.2f, withViewComponent: true, null);
		}

		private bool MoveActionSetPathExit(ActionSetDetailPlayer player, ActionSetPath currentPath)
		{
			if (IsPassSyncPath(player, currentPath))
			{
				AreaClock areaClock = this.areaClock;
				player.TimeProgress += areaClock.ProgressTime;
				CheckAndShowBalloon(player, currentPath);
				CheckAndShowEmoticon(player, currentPath);
				float num = (player.BeforeTimeProgress = player.TimeProgress);
				float durationTick = currentPath.DurationTick;
				float num2 = 5f;
				float num3 = durationTick;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				if (num < AreaClock.TickToTime((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 > num2)) ? num2 : num3)))))))
				{
					return false;
				}
				state = State.NotBirth;
				return true;
			}
			return false;
		}

		private void InitActionSetPathHideStay(ActionSetDetailPlayer player, float progressTime, ActionSetPath currentPath)
		{
			SetActionSetPathDirection(currentPath);
			InitActionSetPathCommon(player, progressTime, currentPath, GetStayMotion(currentPath));
			state = State.NotBirth;
			FadeColor(initColor, 0f, 0.2f, withViewComponent: true, null);
		}

		private bool MoveActionSetPathHideStay(ActionSetDetailPlayer player, ActionSetPath currentPath)
		{
			if (IsPassSyncPath(player, currentPath))
			{
				AreaClock areaClock = this.areaClock;
				player.TimeProgress += areaClock.ProgressTime;
				CheckAndShowBalloon(player, currentPath);
				CheckAndShowEmoticon(player, currentPath);
				if ((player.BeforeTimeProgress = player.TimeProgress) < AreaClock.TickToTime(currentPath.DurationTick))
				{
					return false;
				}
				return true;
			}
			return false;
		}

		private bool IsPassSyncPath(ActionSetDetailPlayer player, ActionSetPath currentPath)
		{
			if ((uint)currentPath.WaitPathIndex >> 31 << 31 == 0)
			{
				int syncTargetPathNumber = player.Controller.GetSyncTargetPathNumber(currentPath.WaitActionSetId, currentPath.WaitCharacterId);
				if ((uint)syncTargetPathNumber >> 31 << 31 != 0)
				{
					return true;
				}
				if (syncTargetPathNumber >= currentPath.WaitPathIndex)
				{
					return true;
				}
				FadeColor(initColor, 0f, 0.2f, withViewComponent: true, null);
				return false;
			}
			return true;
		}

		private void CheckAndShowBalloon(ActionSetDetailPlayer player, ActionSetPath currentPath)
		{
			short balloonIndex = currentPath.BalloonIndex;
			if ((uint)balloonIndex >> 31 << 31 != 0)
			{
				return;
			}
			ActionSetBalloon actionSetBalloon = player.Detail.Balloons[(ushort)balloonIndex];
			float num = AreaClock.TickToTime(actionSetBalloon.DelayTick);
			float num2 = AreaClock.TickToTime(actionSetBalloon.DelayTick + actionSetBalloon.ShowTick);
			float timeProgress = player.TimeProgress;
			if (timeProgress >= num && timeProgress < num2 && player.BalloonState == ActionSetDetailPlayer.PathOptionEffectState.Ready)
			{
				AreaController refMapController = player.Controller.RefMapController;
				MasterCharacter2D masterCharacter2D = masterAreaCharacter;
				AreaTalkBalloonController talkBalloonController = refMapController.TalkBalloonController;
				int id = masterCharacter2D.id;
				int actionSetId = player.ActionSetId;
				float showTick = actionSetBalloon.ShowTick;
				string message = actionSetBalloon.Message;
				string voiceId = actionSetBalloon.VoiceId;
				bool showNewIcon = player.GetShowNewIcon();
				AreaTalkBalloon areaTalkBalloon = talkBalloonController.ShowDependAreaClock(id, actionSetId, showTick, message, voiceId, cutFadeIn: false, showNew: false, actionSetBalloon.Emote);
				if (IsTapEvent)
				{
					areaTalkBalloon.RegisterClickEvent(OnClickBalloon);
				}
				player.BalloonState = ActionSetDetailPlayer.PathOptionEffectState.Executed;
			}
		}

		private void OnClickShopIcon(IAreaObject obj)
		{
			OnClickObject();
		}

		private void OnClickBalloon(AreaTalkBalloon balloon)
		{
			OnClickObject();
		}

		private void CheckReproductionBalloon(ActionSetDetailPlayer player, ActionSetPath currentPath)
		{
			short balloonIndex = currentPath.BalloonIndex;
			if ((uint)balloonIndex >> 31 << 31 != 0 || player.TimeProgress <= 0f)
			{
				return;
			}
			ActionSetBalloon actionSetBalloon = player.Detail.Balloons[(ushort)balloonIndex];
			float num = AreaClock.TickToTime(actionSetBalloon.DelayTick);
			float num2 = AreaClock.TickToTime(actionSetBalloon.DelayTick + actionSetBalloon.ShowTick);
			float timeProgress = player.TimeProgress;
			if (timeProgress >= num && timeProgress < num2)
			{
				float durationTick = AreaClock.TimeToTick(num2 - timeProgress);
				AreaController refMapController = player.Controller.RefMapController;
				MasterCharacter2D masterCharacter2D = masterAreaCharacter;
				AreaTalkBalloonController talkBalloonController = refMapController.TalkBalloonController;
				int id = masterCharacter2D.id;
				int actionSetId = player.ActionSetId;
				string message = actionSetBalloon.Message;
				string voiceId = actionSetBalloon.VoiceId;
				bool showNewIcon = player.GetShowNewIcon();
				AreaTalkBalloon areaTalkBalloon = talkBalloonController.ShowDependAreaClock(id, actionSetId, durationTick, message, voiceId, cutFadeIn: true, showNew: false, actionSetBalloon.Emote);
				if (IsTapEvent)
				{
					areaTalkBalloon.RegisterClickEvent(OnClickBalloon);
				}
				player.BalloonState = ActionSetDetailPlayer.PathOptionEffectState.Executed;
			}
		}

		private void CheckAndShowEmoticon(ActionSetDetailPlayer player, ActionSetPath currentPath)
		{
			short emoteIndex = currentPath.EmoteIndex;
			if ((uint)emoteIndex >> 31 << 31 == 0)
			{
				ActionSetEmote actionSetEmote = player.Detail.Emotes[(ushort)emoteIndex];
				float num = AreaClock.TickToTime(actionSetEmote.DelayTick);
				AreaClock.TickToTime(actionSetEmote.DelayTick + actionSetEmote.ShowTick);
			}
		}

		private void CheckReproductionEmoticon(ActionSetDetailPlayer player, ActionSetPath currentPath)
		{
			short emoteIndex = currentPath.EmoteIndex;
			if ((uint)emoteIndex >> 31 << 31 == 0 && !(player.TimeProgress <= 0f))
			{
				ActionSetEmote actionSetEmote = player.Detail.Emotes[(ushort)emoteIndex];
				float num = AreaClock.TickToTime(actionSetEmote.DelayTick);
				float num2 = AreaClock.TickToTime(actionSetEmote.DelayTick + actionSetEmote.ShowTick);
				float timeProgress = player.TimeProgress;
				if (timeProgress >= num && timeProgress < num2)
				{
					AreaClock.TimeToTick(num2 - timeProgress);
				}
			}
		}

		private string GetStayMotion(ActionSetPath currentPath)
		{
			if (string.IsNullOrEmpty(currentPath.MotionName))
			{
				if ((direction | CharacterDirection.Down) == CharacterDirection.Left)
				{
					return "n_general_wait_01_b";
				}
				return "n_general_wait_01_f";
			}
			return currentPath.MotionName;
		}

		private void SetActionSetPathDirection(ActionSetPath currentPath)
		{
			
			CharacterDirection characterDirection = currentPath.Direction;
			if (characterDirection == CharacterDirection.None)
			{
				return;
			}
			AreaViewType areaViewType = viewType;
			CharacterDirection characterDirection2 = direction;
			direction = characterDirection;
			beforeDirection = characterDirection2;
			
			bool flipX;
			switch (areaViewType)
			{
			default:
				return;
			case AreaViewType.quarter_view:
				
				flipX = (((uint)(characterDirection + -3) <= 1u) ? true : false);
				break;
			case AreaViewType.side_view:
				if (characterDirection == CharacterDirection.Right)
				{
					
					characterDirection = direction;
				}
				if (characterDirection != CharacterDirection.Left)
				{
					return;
				}
				
				flipX = false;
				break;
			}
			
		}

		public void PlayMob(global::UnityEngine.Transform objParent, global::UnityEngine.Transform viewParent, PanoramaAreaWalkPathData walkPathData)
		{
			if (walkPathData.Snippets.Count > 1)
			{
				playStyle = PlayStyle.WalkPath;
				actionSetPlayState = ActionSetPlayState.Play;
				Enabled = true;
				transform.parent = objParent;
				viewComponent.transform.parent = viewParent;
				FadeAlpha(0f, 0f, 0f, withViewComponent: true, null);
				WalkPathPlayData walkPathPlayData = this.walkPathPlayData;
				walkPathPlayData.Data = walkPathData;
				walkPathPlayData.CurrentIndex = 0;
				WalkPathPlayData walkPathPlayData2 = this.walkPathPlayData;
				walkPathPlayData2.CurrentPath = walkPathPlayData2.Data.Snippets[this.walkPathPlayData.CurrentIndex];
				SetPanoramaPosition(this.walkPathPlayData.CurrentPath.transform.localPosition);
				Update();
				float gridShadow = GetGridShadow(((global::UnityEngine.Vector2Int)calcCellPos).x, ((global::UnityEngine.Vector2Int)calcCellPos).y);
				WalkPathPlayData walkPathPlayData3 = this.walkPathPlayData;
				shadowFactor = 1f - gridShadow;
				global::UnityEngine.Vector3 vector = WalkSnippetToCalcPosition(walkPathPlayData3.Data.Snippets[this.walkPathPlayData.CurrentIndex]);
				WalkPathPlayData walkPathPlayData4 = this.walkPathPlayData;
				moveBasePos = vector;
				global::UnityEngine.Vector3 vector2 = WalkSnippetToCalcPosition(walkPathPlayData4.Data.Snippets[this.walkPathPlayData.CurrentIndex + 1]);
				WalkPathPlayData walkPathPlayData5 = this.walkPathPlayData;
				moveTargetPos = vector2;
				PanoramaAreaWalkPathSnippet currentPath = walkPathPlayData5.CurrentPath;
				walkPathPlayData5.Progress = 0f;
				walkPathPlayData5.Duration = currentPath.Duration;
				FadeAlpha(1f, 0f, 0.5f, withViewComponent: true, null);
			}
			else
			{
				actionSetPlayState = ActionSetPlayState.Ready;
				Enabled = false;
			}
		}

		public void PrewarmMob(global::UnityEngine.Transform objParent, global::UnityEngine.Transform viewParent, PanoramaAreaWalkPathData walkPathData, int snippetIndex, float progress)
		{
			if (walkPathData.Snippets.Count <= 1)
			{
				actionSetPlayState = ActionSetPlayState.Ready;
				Enabled = false;
			}
			playStyle = PlayStyle.WalkPath;
			actionSetPlayState = ActionSetPlayState.Play;
			Enabled = true;
			transform.parent = objParent;
			viewComponent.transform.parent = viewParent;
			FadeAlpha(1f, 0f, 0f, withViewComponent: true, null);
			WalkPathPlayData walkPathPlayData = this.walkPathPlayData;
			walkPathPlayData.Data = walkPathData;
			walkPathPlayData.CurrentIndex = snippetIndex;
			this.walkPathPlayData.CurrentPath = walkPathData.Snippets[this.walkPathPlayData.CurrentIndex];
			SetPanoramaPosition(this.walkPathPlayData.CurrentPath.transform.localPosition);
			moveBasePos = WalkSnippetToCalcPosition(walkPathData.Snippets[this.walkPathPlayData.CurrentIndex]);
			global::UnityEngine.Vector3 vector = WalkSnippetToCalcPosition(walkPathData.Snippets[this.walkPathPlayData.CurrentIndex + 1]);
			WalkPathPlayData walkPathPlayData2 = this.walkPathPlayData;
			moveTargetPos = vector;
			float duration = walkPathPlayData2.CurrentPath.Duration;
			walkPathPlayData2.Progress = duration * progress;
			walkPathPlayData2.Duration = duration;
			Update();
			shadowFactor = 1f - GetGridShadow(((global::UnityEngine.Vector2Int)calcCellPos).x, ((global::UnityEngine.Vector2Int)calcCellPos).y);
		}

		public void StopMob(global::UnityEngine.Transform backyard)
		{
			if (this.walkPathPlayData != null)
			{
				actionSetPlayState = ActionSetPlayState.Ready;
				playStyle = PlayStyle.WalkPath;
				transform.parent = backyard;
				viewComponent.transform.parent = backyard;
				WalkPathPlayData walkPathPlayData = this.walkPathPlayData;
				walkPathPlayData.Data = null;
				walkPathPlayData.CurrentIndex = 0;
				walkPathPlayData.Progress = 0f;
				areaDataController = null;
				Enabled = false;
			}
		}

		private global::UnityEngine.Vector3 WalkSnippetToCalcPosition(PanoramaAreaWalkPathSnippet snippet)
		{
			global::UnityEngine.Vector3 localPosition = snippet.transform.localPosition;
			global::UnityEngine.Vector3 localPosition2 = snippet.transform.localPosition;
			global::UnityEngine.Vector3 localPosition3 = snippet.transform.localPosition;
			return new global::UnityEngine.Vector3
			{
				x = localPosition.x,
				y = -localPosition3.z,
				z = localPosition2.y
			};
		}

		private void UpdateWalkPath()
		{
			if (actionSetPlayState != ActionSetPlayState.Play)
			{
				return;
			}
			PanoramaAreaWalkPathSnippet currentPath = this.walkPathPlayData.CurrentPath;
			if (currentPath is null)
			{
				throw new global::System.NullReferenceException();
			}
			float x = moveBasePos.x;
			float y = moveBasePos.y;
			float x2 = moveTargetPos.x;
			float y2 = moveTargetPos.y;
			float z = moveBasePos.z;
			float z2 = moveTargetPos.z;
			UpdateDirection(vertical: currentPath.DirectionVertical, holizonal: currentPath.DirectionHorizontal, vec: new global::UnityEngine.Vector3
			{
				x = x2 - x,
				y = y2 - y,
				z = z2 - z
			});
			WalkAnimationPanorama(this.walkPathPlayData.CurrentPath);
			WalkPathPlayData walkPathPlayData = this.walkPathPlayData;
			float progress = walkPathPlayData.Progress;
			if (progress < walkPathPlayData.Duration)
			{
				walkPathPlayData.Progress = progress + global::UnityEngine.Time.deltaTime;
				WalkPathPlayData walkPathPlayData2 = this.walkPathPlayData;
				float progress2 = walkPathPlayData2.Progress;
				float duration = walkPathPlayData2.Duration;
				if (!(progress2 >= duration))
				{
					float x3 = moveBasePos.x;
					float y3 = moveBasePos.y;
					float x4 = moveTargetPos.x;
					float y4 = moveTargetPos.y;
					float z3 = moveBasePos.z;
					float z4 = moveTargetPos.z;
					global::UnityEngine.Vector3 vector = default;
					float num = x4 - x3;
					float num7;
					if (!(progress2 / duration < 0f))
					{
						float num2 = progress2 / duration;
						float num3 = 1f;
						float num4 = num2;
						uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
						uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
						num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
					}
					else
					{
						num7 = 0f;
					}
					vector.x = x3 + num * num7;
					float num8 = y4 - y3;
					float num14;
					if (!(progress2 / duration < 0f))
					{
						float num9 = progress2 / duration;
						float num10 = 1f;
						float num11 = num9;
						uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
						uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
						num14 = ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 < num10)) ? num10 : num11))))));
					}
					else
					{
						num14 = 0f;
					}
					vector.y = y3 + num8 * num14;
					float num20;
					if (!(progress2 / duration < 0f))
					{
						float num15 = progress2 / duration;
						float num16 = 1f;
						float num17 = num15;
						uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
						uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
						num20 = ((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(num17 < num16)) ? num16 : num17))))));
					}
					else
					{
						num20 = 0f;
					}
					vector.z = z3 + num20 * (z4 - z3);
					calcPosition = vector;
				}
				else
				{
					walkPathPlayData2.Progress = duration;
					float x5 = moveTargetPos.x;
					float y5 = moveTargetPos.y;
					calcPosition.x = x5;
					calcPosition.y = y5;
					float z5 = moveTargetPos.z;
					calcPosition.z = z5;
					int currentIndex = walkPathPlayData2.CurrentIndex;
					PanoramaAreaWalkPathData data = walkPathPlayData2.Data;
					walkPathPlayData2.CurrentIndex = currentIndex + 1;
					if (currentIndex + 2 < data.Snippets.Count)
					{
						WalkPathPlayData walkPathPlayData3 = this.walkPathPlayData;
						walkPathPlayData3.CurrentPath = walkPathPlayData3.Data.Snippets[this.walkPathPlayData.CurrentIndex];
						global::UnityEngine.Vector3 vector2 = WalkSnippetToCalcPosition(this.walkPathPlayData.CurrentPath);
						WalkPathPlayData walkPathPlayData4 = this.walkPathPlayData;
						moveBasePos = vector2;
						global::UnityEngine.Vector3 vector3 = WalkSnippetToCalcPosition(walkPathPlayData4.Data.Snippets[this.walkPathPlayData.CurrentIndex + 1]);
						WalkPathPlayData walkPathPlayData5 = this.walkPathPlayData;
						moveTargetPos = vector3;
						PanoramaAreaWalkPathSnippet currentPath2 = walkPathPlayData5.CurrentPath;
						walkPathPlayData5.Progress = 0f;
						walkPathPlayData5.Duration = currentPath2.Duration;
					}
					else
					{
						actionSetPlayState = ActionSetPlayState.Ready;
						FadeAlpha(0f, 0f, 0.5f, withViewComponent: true, () =>
						{
							global::CP.SystemUtility.SafeCallback(OnFinishWalkPath, this);
						});
					}
				}
				UpdateCellPosition(cellCenter.x, cellCenter.y);
			}
			CalcShadowFactor();
			global::UnityEngine.Color currentColor = colorFader.CurrentColor;
			AreaDataController.SideViewParam sideViewParamater = areaDataController.SideViewParamater;
			
			float z6 = calcPosition.z;
			float baseLineY = sideViewParamater.BaseLineY;
			float scaleRev = sideViewParamater.ScaleRev;
			float g = shadowFactor;
			global::UnityEngine.Color baseColor = default;
			float r;
			if (!((baseLineY + z6) * scaleRev * 0.65f < 0.1f))
			{
				float num21 = (baseLineY + z6) * scaleRev * 0.65f;
				float num22 = 0.5f;
				float num23 = num21;
				uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
				uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
				r = ((num23 == num22) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | num25)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : ((!(num23 < num22)) ? num22 : num23))))));
			}
			else
			{
				r = 0.1f;
			}
			baseColor.r = r;
			baseColor.g = g;
			baseColor.b = currentColor.b;
			baseColor.a = currentColor.a;
			
		}

		public void UpdateDirectionSideView(global::UnityEngine.Vector3 vec, CharacterDirection vertical = CharacterDirection.None, CharacterDirection horizontal = CharacterDirection.None)
		{
			beforeDirection = direction;
			if (horizontal != CharacterDirection.None)
			{
				direction = horizontal;
				switch (horizontal)
				{
				default:
					return;
				case CharacterDirection.Right:
					
					if (vertical != CharacterDirection.Up)
					{
						return;
					}
					break;
				case CharacterDirection.Up:
					
					if (vertical != CharacterDirection.Down)
					{
						return;
					}
					break;
				}
			}
			else
			{
				
				bool flipX;
				if (vec.x > 0f)
				{
					
					direction = CharacterDirection.Right;
					flipX = true;
				}
				else
				{
					if (!(vec.x < 0f))
					{
						return;
					}
					
					direction = CharacterDirection.Left;
					flipX = false;
				}
				
				if (!(vec.z > 0f))
				{
					return;
				}
			}
			
			
		}

		private void WalkAnimationPanorama(PanoramaAreaWalkPathSnippet snippet, float startTime = 0f)
		{
			
			float x = moveTargetPos.x;
			float z = moveTargetPos.z;
			float x2 = moveBasePos.x;
			float z2 = moveBasePos.z;
			string text = string.Empty;
			
			string overwriteAnimation = snippet.OverwriteAnimation;
			
			if (!string.IsNullOrEmpty(overwriteAnimation))
			{
				text = snippet.OverwriteAnimation;
			}
			int value;
			if (x - x2 + (z - z2) != 0f)
			{
				float num = x - x2 + (z - z2);
				float num2 = 0f;
				if (!(!(num >= num2) & !(num <= num2)))
				{
					bool flag;
					string text3;
					if (z - z2 > 0f)
					{
						
						flag = string.IsNullOrEmpty(text);
						text3 = "m_normal_walk01_b";
					}
					else
					{
						
						flag = string.IsNullOrEmpty(text);
						text3 = "m_normal_walk01_f";
					}
					text = ((!flag) ? text : text3);
					goto IL_0392;
				}
			}
			
			if (string.IsNullOrEmpty(text))
			{
				text = snippet.DirectionVertical switch
				{
					CharacterDirection.Down => "n_general_wait_01_f", 
					CharacterDirection.Up => "n_general_wait_01_b", 
					_ => text, 
				};
			}
			IL_0392:
			if (!string.IsNullOrEmpty(text))
			{
				
			}
		}

		public void ChangeMotion(int trackIndex, string motionName, float normalizedStartTime, float blendDuration = 0.2f)
		{
			
			
			{
				
				
			}
			
		}

		public void UpdateDirectionQuaterView(global::UnityEngine.Vector3 vec)
		{
			CharacterDirection characterDirection = (beforeDirection = direction);
			
			bool flipX;
			if (vec.x > 0f)
			{
				direction = CharacterDirection.Right;
				
				flipX = true;
			}
			else if (vec.x < 0f)
			{
				direction = CharacterDirection.Left;
				
				flipX = true;
			}
			else if (vec.z > 0f)
			{
				direction = CharacterDirection.Up;
				
				flipX = false;
			}
			else if (vec.z < 0f)
			{
				direction = CharacterDirection.Down;
				
				flipX = false;
			}
			else if ((uint)(characterDirection + -3) < 2u)
			{
				
				flipX = true;
			}
			else
			{
				
				flipX = false;
			}
			
		}

		public void UpdateDirection(global::UnityEngine.Vector3 vec, CharacterDirection vertical = CharacterDirection.None, CharacterDirection holizonal = CharacterDirection.None)
		{
			switch (viewType)
			{
			case AreaViewType.quarter_view:
				UpdateDirectionQuaterView(vec);
				break;
			case AreaViewType.side_view:
				UpdateDirectionSideView(vec, vertical, holizonal);
				break;
			}
		}

		public void ForceColorFadeComplete()
		{
			ColorFader colorFader = this.colorFader;
			if (colorFader.CurrentState == ColorFader.State.Fading)
			{
				colorFader.Set(colorFader.FadeTargetColor);
			}
		}

		protected override void Update()
		{
			UpdateDrawOrder();
			switch (playStyle)
			{
			case PlayStyle.ActionSet:
				UpdateActionSetDetail();
				break;
			case PlayStyle.WalkPath:
				UpdateWalkPath();
				break;
			}
		}

		public void UpdateDrawOrder()
		{
			
			switch (viewType)
			{
			case AreaViewType.quarter_view:
			{
				
				float z3 = calcPosition.z;
				float x = calcPosition.x;
				int sortingOrder2;
				if (x - z3 == float.PositiveInfinity)
				{
					sortingOrder2 = int.MinValue;
				}
				else
				{
					float num2 = x - z3;
					sortingOrder2 = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
				}
				
				break;
			}
			case AreaViewType.side_view:
			{
				
				float z = calcPosition.z;
				int sortingOrder;
				if (z == float.NegativeInfinity)
				{
					sortingOrder = int.MinValue;
				}
				else
				{
					float num = -z;
					sortingOrder = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
				}
				
				AreaDataController.SideViewParam sideViewParamater = areaDataController.SideViewParamater;
				float z2 = calcPosition.z;
				float baseLineY = sideViewParamater.BaseLineY;
				float scaleRev = sideViewParamater.ScaleRev;
				global::UnityEngine.Transform transform = spineParent;
				spineParentScale.x = (-z2 - baseLineY) * scaleRev + 1f;
				spineParentScale.y = (-z2 - baseLineY) * scaleRev + 1f;
				transform.transform.localScale = spineParentScale;
				break;
			}
			}
		}

		protected override void LateUpdate()
		{
			base.LateUpdate();
			UpdateViewObjectPosition();
		}

		private void CalcShadowFactor()
		{
			float gridShadow = GetGridShadow(((global::UnityEngine.Vector2Int)calcCellPos).x, ((global::UnityEngine.Vector2Int)calcCellPos).y);
			float num = shadowFactor;
			if (!(num > 1f - gridShadow))
			{
				if (num < 1f - gridShadow)
				{
					shadowFactor = ((!(num + 0.02f >= 1f - gridShadow)) ? (num + 0.02f) : (1f - gridShadow));
				}
			}
			else
			{
				shadowFactor = ((!(num + -0.02f <= 1f - gridShadow)) ? (num + -0.02f) : (1f - gridShadow));
			}
		}

		private void AdjustShadowFactor()
		{
			shadowFactor = 1f - GetGridShadow(((global::UnityEngine.Vector2Int)calcCellPos).x, ((global::UnityEngine.Vector2Int)calcCellPos).y);
		}
	}
}
