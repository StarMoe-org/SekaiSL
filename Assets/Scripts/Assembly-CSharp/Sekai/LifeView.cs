using System;
using CP;
using Sekai.Core;
using Sekai.Live;
using UnityEngine;

namespace Sekai
{
	public class LifeView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform lifeDefault;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform lifeDamage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer lifeDefaultGauge;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer lifeDamageGauge;

		[global::UnityEngine.SerializeField]
		private NumberView number;

		[global::UnityEngine.SerializeField]
		private NumberView outlineNumber;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer pauseButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer pauseButtonDisable;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer skipButton;

		[global::UnityEngine.SerializeField]
		private LiveSpriteButton pauseButtonController;

		[global::UnityEngine.SerializeField]
		private LiveSpriteButton skipButtonController;

		private int maxLife;

		private global::UnityEngine.Vector2 lifeDefaultGaugeSize;

		private global::UnityEngine.Vector2 lifeDamageGaugeSize;

		private global::Sekai.Live.LiveBundleBuildData liveBundleBuildData;

		private void Awake()
		{
			liveBundleBuildData = global::UnityEngine.Resources.Load<global::Sekai.Live.LiveBundleBuildData>(global::Sekai.Live.LiveConfig.ConfigBundleNamePath);
		}

		public void Setup(global::System.Action callback = null)
		{
			int life = liveBundleBuildData.Life;
			global::UnityEngine.SpriteRenderer spriteRenderer = lifeDefaultGauge;
			maxLife = life;
			global::UnityEngine.Vector2 size = spriteRenderer.size;
			global::UnityEngine.SpriteRenderer spriteRenderer2 = lifeDamageGauge;
			lifeDefaultGaugeSize = size;
			global::UnityEngine.Vector2 size2 = spriteRenderer2.size;
			NumberView numberView = number;
			lifeDamageGaugeSize = size2;
			numberView.Setup("#ffffff");
			outlineNumber.Setup("#ffffff");
			SetupButton(callback);
			Clear();
		}

		private void SetupButton(global::System.Action callback = null)
		{
			if (callback != null)
			{
				global::UnityEngine.SpriteRenderer spriteRenderer = pauseButton;
				Sekai.Core.PlayMode playMode = global::Sekai.Core.EntryPoint.PlayMode;
				spriteRenderer.gameObject.SetActive(playMode != Sekai.Core.PlayMode.TutorialLive);
				skipButton.gameObject.SetActive(playMode == Sekai.Core.PlayMode.TutorialLive);
				pauseButtonDisable.gameObject.SetActive(value: false);
				pauseButtonController.Setup(() =>
				{
					global::CP.SystemUtility.SafeCallback(callback);
				});
				skipButtonController.Setup(() =>
				{
					global::CP.SystemUtility.SafeCallback(callback);
				});
			}
			else
			{
				pauseButton.gameObject.SetActive(value: false);
				pauseButtonDisable.gameObject.SetActive(value: true);
				skipButton.gameObject.SetActive(value: false);
			}
		}

		public void CalculateButtonBounds(global::UnityEngine.Camera camera)
		{
			pauseButtonController?.CalculateBounds(camera);
			skipButtonController?.CalculateBounds(camera);
		}

		public void Clear()
		{
			lifeDefault.localScale = global::UnityEngine.Vector3.one;
			lifeDamage.localScale = global::UnityEngine.Vector3.zero;
			lifeDefaultGauge.size = lifeDefaultGaugeSize;
			lifeDamageGauge.size = lifeDamageGaugeSize;
			number.UpdateNumber(maxLife);
			outlineNumber.UpdateNumber(maxLife);
		}

		public void Excute(int life)
		{
			int num = maxLife;
			global::UnityEngine.Transform transform;
			float num2;
			float z;
			float y;
			float x;
			bool flag;
			if (!((float)life / (float)num < 0f))
			{
				transform = lifeDefault;
				if ((float)life / (float)num > 1f)
				{
					num2 = 1f;
				}
				else
				{
					if (!((float)life / (float)num > 0.2f))
					{
						num2 = (float)life / (float)num;
						z = global::UnityEngine.Vector3.zero.z;
						y = global::UnityEngine.Vector3.zero.y;
						x = global::UnityEngine.Vector3.zero.x;
						flag = false;
						goto IL_017a;
					}
					num2 = (float)life / (float)num;
				}
				z = global::UnityEngine.Vector3.one.z;
				y = global::UnityEngine.Vector3.one.y;
				x = global::UnityEngine.Vector3.one.x;
				flag = true;
			}
			else
			{
				transform = lifeDefault;
				num2 = 0f;
				z = global::UnityEngine.Vector3.zero.z;
				y = global::UnityEngine.Vector3.zero.y;
				x = global::UnityEngine.Vector3.zero.x;
				flag = false;
			}
			IL_017a:
			transform.localScale = new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
			global::UnityEngine.Transform transform2 = lifeDamage;
			float z2;
			float y2;
			float x2;
			if (flag)
			{
				z2 = global::UnityEngine.Vector3.zero.z;
				y2 = global::UnityEngine.Vector3.zero.y;
				x2 = global::UnityEngine.Vector3.zero.x;
			}
			else
			{
				z2 = global::UnityEngine.Vector3.one.z;
				y2 = global::UnityEngine.Vector3.one.y;
				x2 = global::UnityEngine.Vector3.one.x;
			}
			transform2.localScale = new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z2
			};
			global::UnityEngine.SpriteRenderer spriteRenderer = lifeDefaultGauge;
			float x3 = lifeDefaultGaugeSize.x;
			float y3 = lifeDefaultGaugeSize.y;
			spriteRenderer.size = new global::UnityEngine.Vector2
			{
				x = num2 * x3,
				y = y3
			};
			global::UnityEngine.SpriteRenderer spriteRenderer2 = lifeDamageGauge;
			float x4 = lifeDamageGaugeSize.x;
			float y4 = lifeDamageGaugeSize.y;
			spriteRenderer2.size = new global::UnityEngine.Vector2
			{
				x = num2 * x4,
				y = y4
			};
			number.UpdateNumber(life);
			outlineNumber.UpdateNumber(life);
		}
	}
}
