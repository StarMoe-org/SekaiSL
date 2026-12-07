#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System.Collections;
using CriWare.CriMana;
using UnityEngine;

namespace CriWare
{
	public abstract class CriManaMovieMaterialBase : CriMonoBehaviour
	{
		public enum MaxFrameDrop
		{
			Disabled = 0,
			One = 1,
			Two = 2,
			Three = 3,
			Four = 4,
			Five = 5,
			Six = 6,
			Seven = 7,
			Eight = 8,
			Nine = 9,
			Ten = 10,
			Infinite = -1
		}

		public enum RenderMode
		{
			Always,
			OnVisibility,
			Never
		}

		public delegate void OnApplicationPauseCallback(CriManaMovieMaterialBase manaMovieMaterial, bool appPause);

		public bool playOnStart;

		public bool restartOnEnable;

		public RenderMode renderMode;

		public OnApplicationPauseCallback onApplicationPauseCallback;

		private global::CriWare.CriMana.Player.TimerType _timerType = global::CriWare.CriMana.Player.TimerType.Audio;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Material _material;

		[global::UnityEngine.SerializeField]
		private MaxFrameDrop _maxFrameDrop;

		private bool materialOwn;

		protected bool isMonoBehaviourStartCalled;

		private bool wasDisabled;

		private bool wasPausedOnDisable;

		private bool previousOnApplicationPauseStatus;

		private global::UnityEngine.WaitForEndOfFrame frameEnd = new global::UnityEngine.WaitForEndOfFrame();

		private bool unpauseOnApplicationUnpause;

		private CriManaMoviePlayerHolder playerHolder;

		public MaxFrameDrop maxFrameDrop
		{
			get
			{
				return _maxFrameDrop;
			}
			set
			{
				global::CriWare.CriMana.Player player = this.player;
				_maxFrameDrop = value;
				if (player != null)
				{
					player.maxFrameDrop = (int)value;
				}
			}
		}

		protected abstract bool initializeWithAdvancedAudio { get; }

		protected abstract bool initializeWithAmbisonics { get; }

		public bool isMaterialAvailable { get; private set; }

		public global::CriWare.CriMana.Player player { get; private set; }

		public global::UnityEngine.Material material
		{
			get
			{
				return _material;
			}
			set
			{
				if (value != _material)
				{
					DestroyOwnMaterial();
					_material = value;
					isMaterialAvailable = false;
				}
			}
		}

		public global::CriWare.CriMana.Player.TimerType timerType
		{
			get
			{
				return _timerType;
			}
			set
			{
				global::CriWare.CriMana.Player player = this.player;
				_timerType = value;
				player?.SetMasterTimerType(value);
			}
		}

		protected abstract uint FilePathLength { get; }

		protected bool HaveRendererOwner { get; private set; }

		private void DestroyOwnMaterial()
		{
			if (materialOwn)
			{
				if (!(_material != null))
				{
					materialOwn = false;
					return;
				}
				global::UnityEngine.Object.Destroy(_material);
				_material = null;
			}
			materialOwn = false;
		}

		protected abstract void SetDataToPlayer();

		public void Play()
		{
			player.Start();
			CriInternalUpdate();
		}

		public void Stop()
		{
			player.Stop();
			if (isMaterialAvailable)
			{
				isMaterialAvailable = false;
				OnMaterialAvailableChanged();
			}
		}

		public void Pause(bool sw)
		{
			if (wasDisabled)
			{
				wasPausedOnDisable = sw;
			}
			else
			{
				player.Pause(sw);
			}
		}

		protected virtual void OnMaterialAvailableChanged()
		{
		}

		protected virtual void OnMaterialUpdated()
		{
		}

		public void PlayerManualInitialize()
		{
			if (player != null)
			{
				global::UnityEngine.Debug.LogError("[CRIWARE][Error] CriManaMovieMaterial is already initialized. There is no need to call this function multiple times.");
				return;
			}
			player = new global::CriWare.CriMana.Player(initializeWithAdvancedAudio, initializeWithAmbisonics, FilePathLength);
			player.SetMasterTimerType(_timerType);
			isMaterialAvailable = false;
		}

		public void PlayerManualFinalize()
		{
			global::CriWare.CriMana.Player player = this.player;
			if (player != null)
			{
				player.Dispose();
				this.player = null;
				DestroyOwnMaterial();
			}
		}

		public void PlayerManualSetup()
		{
			bool flag = GetComponent<global::UnityEngine.Renderer>() != null;
			global::UnityEngine.Material material = _material;
			HaveRendererOwner = flag;
			if (material == null)
			{
				CreateMaterial();
			}
			SetDataToPlayer();
			if (playOnStart)
			{
				player.Start();
			}
		}

		public virtual bool RenderTargetManualSetup()
		{
			return true;
		}

		public virtual void RenderTargetManualFinalize()
		{
		}

		public void PlayerManualUpdate()
		{
			global::CriWare.CriMana.Player player = this.player;
			if (player == null)
			{
				return;
			}
			if (player.timerType == global::CriWare.CriMana.Player.TimerType.User)
			{
				player.UpdateWithUserTime(0uL, 1000uL);
			}
			else
			{
				player.Update();
			}
			global::CriWare.CriMana.Player player2 = this.player;
			bool flag;
			if (player2.isFrameAvailable && player2.UpdateMaterial(_material))
			{
				OnMaterialUpdated();
				if (isMaterialAvailable)
				{
					return;
				}
				flag = true;
			}
			else
			{
				if (!isMaterialAvailable)
				{
					return;
				}
				flag = false;
			}
			isMaterialAvailable = flag;
			OnMaterialAvailableChanged();
		}

		protected virtual void Awake()
		{
			PlayerManualInitialize();
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			if (wasDisabled)
			{
				global::CriWare.CriMana.Player player = this.player;
				if (player == null)
				{
					wasDisabled = false;
					return;
				}
				if (!player.isAlive)
				{
					wasDisabled = false;
					return;
				}
				this.player.Pause(wasPausedOnDisable);
				if (!restartOnEnable)
				{
					wasDisabled = false;
					return;
				}
				global::UnityEngine.Coroutine coroutine = StartCoroutine(RestartPlayerRoutine());
			}
			wasDisabled = false;
		}

		private global::System.Collections.IEnumerator RestartPlayerRoutine()
		{
			if (player.status != global::CriWare.CriMana.Player.Status.Playing && player.status != global::CriWare.CriMana.Player.Status.PlayEnd)
			{
				yield break;
			}
			Stop();
			while (player.status != global::CriWare.CriMana.Player.Status.Stop)
			{
				if (player.status != global::CriWare.CriMana.Player.Status.StopProcessing)
				{
					yield break;
				}
				yield return frameEnd;
			}
			Play();
			player.Pause(wasPausedOnDisable);
		}

		protected override void OnDisable()
		{
			base.OnDisable();
			global::CriWare.CriMana.Player player = this.player;
			if (player != null)
			{
				if (!player.isAlive)
				{
					wasDisabled = true;
					return;
				}
				bool flag = this.player.IsPaused();
				global::CriWare.CriMana.Player player2 = this.player;
				wasPausedOnDisable = flag;
				player2.Pause(sw: true);
			}
			wasDisabled = true;
		}

		protected virtual void OnDestroy()
		{
			RenderTargetManualFinalize();
			PlayerManualFinalize();
		}

		protected virtual void Start()
		{
			PlayerManualSetup();
			isMonoBehaviourStartCalled = true;
			if (!RenderTargetManualSetup())
			{
				global::UnityEngine.Object.Destroy(this);
			}
		}

		public override void CriInternalUpdate()
		{
			PlayerManualUpdate();
		}

		public virtual void RenderMovie()
		{
			player.OnWillRenderObject(this);
		}

		public override void CriInternalLateUpdate()
		{
			if (renderMode == RenderMode.Always)
			{
				player.OnWillRenderObject(this);
			}
		}

		protected virtual void OnWillRenderObject()
		{
			if (renderMode == RenderMode.OnVisibility)
			{
				player.OnWillRenderObject(this);
			}
		}

		private void OnApplicationPause(bool appPause)
		{
			ProcessApplicationPause(appPause);
		}

		private void ProcessApplicationPause(bool appPause)
		{
			if (previousOnApplicationPauseStatus == appPause)
			{
				return;
			}
			OnApplicationPauseCallback onApplicationPauseCallback = this.onApplicationPauseCallback;
			previousOnApplicationPauseStatus = appPause;
			if (onApplicationPauseCallback != null)
			{
				onApplicationPauseCallback(this, appPause);
				return;
			}
			global::CriWare.CriMana.Player player = this.player;
			if (player == null)
			{
				return;
			}
			if (appPause)
			{
				bool flag = player.IsPaused();
				unpauseOnApplicationUnpause = !flag;
				if (!flag)
				{
					this.player.PauseOnApplicationPause(sw: true);
				}
			}
			else
			{
				if (unpauseOnApplicationUnpause)
				{
					player.PauseOnApplicationPause(sw: false);
				}
				unpauseOnApplicationUnpause = false;
			}
		}

		private void CreateMaterial()
		{
			_material = new global::UnityEngine.Material(global::UnityEngine.Shader.Find("CriMana/SofdecPrimeYuv"));
			_material.name = "CriMana-MovieMaterial";
			materialOwn = true;
		}
	}
}

#endif
