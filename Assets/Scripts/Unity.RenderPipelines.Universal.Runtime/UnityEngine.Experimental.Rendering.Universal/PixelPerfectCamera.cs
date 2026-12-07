using System;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Scripting.APIUpdating;
using UnityEngine.U2D;

namespace UnityEngine.Experimental.Rendering.Universal
{
	[global::UnityEngine.AddComponentMenu("Rendering/2D/Pixel Perfect Camera")]
	[global::UnityEngine.DisallowMultipleComponent]
	[global::UnityEngine.HelpURLAttribute("https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@latest/index.html?subfolder=/manual/2d-pixelperfect.html%23properties")]
	[global::UnityEngine.ExecuteInEditMode]
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.Camera))]
	[global::UnityEngine.Scripting.APIUpdating.MovedFromAttribute("UnityEngine.Experimental.Rendering")]
	public class PixelPerfectCamera : global::UnityEngine.MonoBehaviour, global::UnityEngine.Rendering.Universal.IPixelPerfectCamera, global::UnityEngine.ISerializationCallbackReceiver
	{
		public enum CropFrame
		{
			None,
			Pillarbox,
			Letterbox,
			Windowbox,
			StretchFill
		}

		public enum GridSnapping
		{
			None,
			PixelSnapping,
			UpscaleRenderTexture
		}

		public enum PixelPerfectFilterMode
		{
			RetroAA,
			Point
		}

		private enum ComponentVersions
		{
			Version_Unserialized,
			Version_1
		}

		[global::UnityEngine.SerializeField]
		private int m_AssetsPPU = 100;

		[global::UnityEngine.SerializeField]
		private int m_RefResolutionX = 320;

		[global::UnityEngine.SerializeField]
		private int m_RefResolutionY = 180;

		[global::UnityEngine.SerializeField]
		private CropFrame m_CropFrame;

		[global::UnityEngine.SerializeField]
		private GridSnapping m_GridSnapping;

		[global::UnityEngine.SerializeField]
		private PixelPerfectFilterMode m_FilterMode;

		private global::UnityEngine.Camera m_Camera;

		private global::UnityEngine.Rendering.Universal.PixelPerfectCameraInternal m_Internal;

		private bool m_CinemachineCompatibilityMode;

		public CropFrame cropFrame
		{
			get
			{
				return m_CropFrame;
			}
			set
			{
				m_CropFrame = value;
			}
		}

		public GridSnapping gridSnapping
		{
			get
			{
				return m_GridSnapping;
			}
			set
			{
				m_GridSnapping = value;
			}
		}

		public float orthographicSize => m_Internal.orthoSize;

		public int assetsPPU
		{
			get
			{
				return m_AssetsPPU;
			}
			set
			{
				m_AssetsPPU = ((value <= 1) ? 1 : value);
			}
		}

		public int refResolutionX
		{
			get
			{
				return m_RefResolutionX;
			}
			set
			{
				m_RefResolutionX = ((value <= 1) ? 1 : value);
			}
		}

		public int refResolutionY
		{
			get
			{
				return m_RefResolutionY;
			}
			set
			{
				m_RefResolutionY = ((value <= 1) ? 1 : value);
			}
		}

		[global::System.ObsoleteAttribute("Use gridSnapping instead", false)]
		public bool upscaleRT
		{
			get
			{
				return m_GridSnapping == GridSnapping.UpscaleRenderTexture;
			}
			set
			{
				m_GridSnapping = (value ? GridSnapping.UpscaleRenderTexture : GridSnapping.None);
			}
		}

		[global::System.ObsoleteAttribute("Use gridSnapping instead", false)]
		public bool pixelSnapping
		{
			get
			{
				return m_GridSnapping == GridSnapping.PixelSnapping;
			}
			set
			{
				m_GridSnapping = (value ? GridSnapping.PixelSnapping : GridSnapping.None);
			}
		}

		[global::System.ObsoleteAttribute("Use cropFrame instead", false)]
		public bool cropFrameX
		{
			get
			{
				CropFrame cropFrame = m_CropFrame;
				if ((uint)(cropFrame + -1) <= 3u)
				{
					return ((13u >> (int)(((cropFrame & (CropFrame)0xF) + 15) & (CropFrame)0xF)) & 1) != 0;
				}
				return false;
			}
			set
			{
				CropFrame cropFrame = m_CropFrame;
				if (value)
				{
					switch (cropFrame)
					{
					case CropFrame.None:
						m_CropFrame = CropFrame.Pillarbox;
						break;
					case CropFrame.Letterbox:
						m_CropFrame = CropFrame.Windowbox;
						break;
					}
				}
				else if ((uint)(cropFrame + -3) < 2u)
				{
					m_CropFrame = CropFrame.Letterbox;
				}
				else if (cropFrame == CropFrame.Pillarbox)
				{
					m_CropFrame = CropFrame.None;
				}
			}
		}

		[global::System.ObsoleteAttribute("Use cropFrame instead", false)]
		public bool cropFrameY
		{
			get
			{
				return (uint)(m_CropFrame + -2) < 3u;
			}
			set
			{
				CropFrame cropFrame = m_CropFrame;
				if (value)
				{
					switch (cropFrame)
					{
					case CropFrame.None:
						m_CropFrame = CropFrame.Letterbox;
						break;
					case CropFrame.Pillarbox:
						m_CropFrame = CropFrame.Windowbox;
						break;
					}
				}
				else if ((uint)(cropFrame + -3) < 2u)
				{
					m_CropFrame = CropFrame.Pillarbox;
				}
				else if (cropFrame == CropFrame.Letterbox)
				{
					m_CropFrame = CropFrame.None;
				}
			}
		}

		[global::System.ObsoleteAttribute("Use cropFrame instead", false)]
		public bool stretchFill
		{
			get
			{
				return m_CropFrame == CropFrame.StretchFill;
			}
			set
			{
				m_CropFrame = (value ? CropFrame.StretchFill : CropFrame.Windowbox);
			}
		}

		public int pixelRatio
		{
			get
			{
				bool cinemachineCompatibilityMode = m_CinemachineCompatibilityMode;
				global::UnityEngine.Rendering.Universal.PixelPerfectCameraInternal pixelPerfectCameraInternal = m_Internal;
				if (cinemachineCompatibilityMode)
				{
					if (m_GridSnapping == GridSnapping.UpscaleRenderTexture)
					{
						int zoom = pixelPerfectCameraInternal.zoom;
						return pixelPerfectCameraInternal.cinemachineVCamZoom * zoom;
					}
					return pixelPerfectCameraInternal.cinemachineVCamZoom;
				}
				return pixelPerfectCameraInternal.zoom;
			}
		}

		public bool requiresUpscalePass => m_Internal.requiresUpscaling;

		internal global::UnityEngine.FilterMode finalBlitFilterMode => (global::UnityEngine.FilterMode)(((m_FilterMode == PixelPerfectFilterMode.RetroAA) ? 1 : 0) & 1);

		internal global::UnityEngine.Vector2Int offscreenRTSize
		{
			get
			{
				global::UnityEngine.Rendering.Universal.PixelPerfectCameraInternal pixelPerfectCameraInternal = m_Internal;
				return new global::UnityEngine.Vector2Int(pixelPerfectCameraInternal.offscreenRTWidth, pixelPerfectCameraInternal.offscreenRTHeight);
			}
		}

		private global::UnityEngine.Vector2Int cameraRTSize
		{
			get
			{
				global::UnityEngine.RenderTexture targetTexture = m_Camera.targetTexture;
				if (targetTexture == null)
				{
					return new global::UnityEngine.Vector2Int(global::UnityEngine.Screen.width, global::UnityEngine.Screen.height);
				}
				return new global::UnityEngine.Vector2Int(targetTexture.width, targetTexture.height);
			}
		}

		public global::UnityEngine.Vector3 RoundToPixel(global::UnityEngine.Vector3 position)
		{
			float unitsPerPixel = m_Internal.unitsPerPixel;
			float z;
			float y2;
			float x2;
			if (unitsPerPixel == 0f)
			{
				float x = position.x;
				float y = position.y;
				z = position.z;
				y2 = y;
				x2 = x;
			}
			else
			{
				float num3;
				if (!(position.x / unitsPerPixel >= 0f))
				{
					if ((((double)(position.x / unitsPerPixel) != global::System.Math.Truncate(position.x / unitsPerPixel)) ? ((double)(position.x / unitsPerPixel) - global::System.Math.Truncate(position.x / unitsPerPixel)) : (((double)(position.x / unitsPerPixel) == 0.0) ? ((double)(position.x / unitsPerPixel)) : ((!((double)(position.x / unitsPerPixel) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						float num = -1f;
						double num2 = global::System.Math.Truncate(position.x / unitsPerPixel);
						num3 = (((((num2 != num2) ? 0L : ((!(num2 < 9.223372036854776E+18)) ? long.MaxValue : ((num2 > -9.223372036854776E+18) ? ((long)num2) : long.MinValue))) & 1L) != 0L) ? ((float)global::System.Math.Truncate(position.x / unitsPerPixel) + num) : ((float)global::System.Math.Truncate(position.x / unitsPerPixel)));
					}
					else
					{
						num3 = (float)global::System.Math.Ceiling(position.x / unitsPerPixel + -0.5f);
					}
				}
				else if ((((double)(position.x / unitsPerPixel) != global::System.Math.Truncate(position.x / unitsPerPixel)) ? ((double)(position.x / unitsPerPixel) - global::System.Math.Truncate(position.x / unitsPerPixel)) : (((double)(position.x / unitsPerPixel) == 0.0) ? ((double)(position.x / unitsPerPixel)) : ((!((double)(position.x / unitsPerPixel) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					float num = 1f;
					double num4 = global::System.Math.Truncate(position.x / unitsPerPixel);
					num3 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? ((float)global::System.Math.Truncate(position.x / unitsPerPixel) + num) : ((float)global::System.Math.Truncate(position.x / unitsPerPixel)));
				}
				else
				{
					num3 = (float)global::System.Math.Floor(position.x / unitsPerPixel + 0.5f);
				}
				float num7;
				if (!(position.y / unitsPerPixel >= 0f))
				{
					if ((((double)(position.y / unitsPerPixel) != global::System.Math.Truncate(position.y / unitsPerPixel)) ? ((double)(position.y / unitsPerPixel) - global::System.Math.Truncate(position.y / unitsPerPixel)) : (((double)(position.y / unitsPerPixel) == 0.0) ? ((double)(position.y / unitsPerPixel)) : ((!((double)(position.y / unitsPerPixel) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						float num5 = -1f;
						double num6 = global::System.Math.Truncate(position.y / unitsPerPixel);
						num7 = (((((num6 != num6) ? 0L : ((!(num6 < 9.223372036854776E+18)) ? long.MaxValue : ((num6 > -9.223372036854776E+18) ? ((long)num6) : long.MinValue))) & 1L) != 0L) ? ((float)global::System.Math.Truncate(position.y / unitsPerPixel) + num5) : ((float)global::System.Math.Truncate(position.y / unitsPerPixel)));
					}
					else
					{
						num7 = (float)global::System.Math.Ceiling(position.y / unitsPerPixel + -0.5f);
					}
				}
				else if ((((double)(position.y / unitsPerPixel) != global::System.Math.Truncate(position.y / unitsPerPixel)) ? ((double)(position.y / unitsPerPixel) - global::System.Math.Truncate(position.y / unitsPerPixel)) : (((double)(position.y / unitsPerPixel) == 0.0) ? ((double)(position.y / unitsPerPixel)) : ((!((double)(position.y / unitsPerPixel) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					float num5 = 1f;
					double num8 = global::System.Math.Truncate(position.y / unitsPerPixel);
					num7 = (((((num8 != num8) ? 0L : ((!(num8 < 9.223372036854776E+18)) ? long.MaxValue : ((num8 > -9.223372036854776E+18) ? ((long)num8) : long.MinValue))) & 1L) != 0L) ? ((float)global::System.Math.Truncate(position.y / unitsPerPixel) + num5) : ((float)global::System.Math.Truncate(position.y / unitsPerPixel)));
				}
				else
				{
					num7 = (float)global::System.Math.Floor(position.y / unitsPerPixel + 0.5f);
				}
				float num11;
				if (!(position.z / unitsPerPixel >= 0f))
				{
					if ((((double)(position.z / unitsPerPixel) != global::System.Math.Truncate(position.z / unitsPerPixel)) ? ((double)(position.z / unitsPerPixel) - global::System.Math.Truncate(position.z / unitsPerPixel)) : (((double)(position.z / unitsPerPixel) == 0.0) ? ((double)(position.z / unitsPerPixel)) : ((!((double)(position.z / unitsPerPixel) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						float num9 = -1f;
						double num10 = global::System.Math.Truncate(position.z / unitsPerPixel);
						num11 = (((((num10 != num10) ? 0L : ((!(num10 < 9.223372036854776E+18)) ? long.MaxValue : ((num10 > -9.223372036854776E+18) ? ((long)num10) : long.MinValue))) & 1L) != 0L) ? ((float)global::System.Math.Truncate(position.z / unitsPerPixel) + num9) : ((float)global::System.Math.Truncate(position.z / unitsPerPixel)));
					}
					else
					{
						num11 = (float)global::System.Math.Ceiling(position.z / unitsPerPixel + -0.5f);
					}
				}
				else if ((((double)(position.z / unitsPerPixel) != global::System.Math.Truncate(position.z / unitsPerPixel)) ? ((double)(position.z / unitsPerPixel) - global::System.Math.Truncate(position.z / unitsPerPixel)) : (((double)(position.z / unitsPerPixel) == 0.0) ? ((double)(position.z / unitsPerPixel)) : ((!((double)(position.z / unitsPerPixel) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					float num9 = 1f;
					double num12 = global::System.Math.Truncate(position.z / unitsPerPixel);
					num11 = (((((num12 != num12) ? 0L : ((!(num12 < 9.223372036854776E+18)) ? long.MaxValue : ((num12 > -9.223372036854776E+18) ? ((long)num12) : long.MinValue))) & 1L) != 0L) ? ((float)global::System.Math.Truncate(position.z / unitsPerPixel) + num9) : ((float)global::System.Math.Truncate(position.z / unitsPerPixel)));
				}
				else
				{
					num11 = (float)global::System.Math.Floor(position.z / unitsPerPixel + 0.5f);
				}
				x2 = unitsPerPixel * num3;
				y2 = unitsPerPixel * num7;
				z = unitsPerPixel * num11;
			}
			return new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z
			};
		}

		public float CorrectCinemachineOrthoSize(float targetOrthoSize)
		{
			global::UnityEngine.Rendering.Universal.PixelPerfectCameraInternal pixelPerfectCameraInternal = m_Internal;
			m_CinemachineCompatibilityMode = true;
			return pixelPerfectCameraInternal?.CorrectCinemachineOrthoSize(targetOrthoSize) ?? targetOrthoSize;
		}

		private void PixelSnap()
		{
			global::UnityEngine.Vector3 position = m_Camera.transform.position;
			global::UnityEngine.Vector3 vector = RoundToPixel(position);
			global::UnityEngine.Matrix4x4 inverse = global::UnityEngine.Matrix4x4.TRS(q: global::UnityEngine.Quaternion.identity, s: global::UnityEngine.Vector3.one, pos: new global::UnityEngine.Vector3
			{
				x = position.x + (vector.x - position.x),
				y = position.y + (vector.y - position.y),
				z = position.z - (vector.z - position.z)
			}).inverse;
			global::UnityEngine.Matrix4x4 inverse2 = global::UnityEngine.Matrix4x4.Rotate(m_Camera.transform.rotation).inverse;
			global::UnityEngine.Matrix4x4 matrix4x = global::UnityEngine.Matrix4x4.Scale(new global::UnityEngine.Vector3
			{
				x = 1f,
				y = 1f,
				z = -1f
			});
			m_Camera.worldToCameraMatrix = matrix4x * inverse2 * inverse;
		}

		private void Awake()
		{
			m_Camera = GetComponent<global::UnityEngine.Camera>();
			m_Internal = new global::UnityEngine.Rendering.Universal.PixelPerfectCameraInternal(this);
			UpdateCameraProperties();
		}

		private void UpdateCameraProperties()
		{
			global::UnityEngine.Vector2Int vector2Int = cameraRTSize;
			m_Internal.CalculateCameraProperties(vector2Int.x, vector2Int.y);
			global::UnityEngine.Rendering.Universal.PixelPerfectCameraInternal pixelPerfectCameraInternal = m_Internal;
			bool useOffscreenRT = pixelPerfectCameraInternal.useOffscreenRT;
			global::UnityEngine.Camera camera = m_Camera;
			if (useOffscreenRT)
			{
				camera.pixelRect = pixelPerfectCameraInternal.CalculateFinalBlitPixelRect(vector2Int.x, vector2Int.y);
			}
			else
			{
				camera.rect = new global::UnityEngine.Rect(0f, 0f, 1f, 1f);
			}
		}

		private void OnBeginCameraRendering(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera camera)
		{
			if (camera == m_Camera)
			{
				UpdateCameraProperties();
				PixelSnap();
				if (!m_CinemachineCompatibilityMode)
				{
					global::UnityEngine.Rendering.Universal.PixelPerfectCameraInternal pixelPerfectCameraInternal = m_Internal;
					m_Camera.orthographicSize = pixelPerfectCameraInternal.orthoSize;
				}
				global::UnityEngine.U2D.PixelPerfectRendering.pixelSnapSpacing = m_Internal.unitsPerPixel;
			}
		}

		private void OnEndCameraRendering(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera camera)
		{
			if (camera == m_Camera)
			{
				global::UnityEngine.U2D.PixelPerfectRendering.pixelSnapSpacing = 0f;
			}
		}

		private void OnEnable()
		{
			m_CinemachineCompatibilityMode = false;
			global::UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
			global::UnityEngine.Rendering.RenderPipelineManager.endCameraRendering += OnEndCameraRendering;
		}

		internal void OnDisable()
		{
			global::UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
			global::UnityEngine.Rendering.RenderPipelineManager.endCameraRendering -= OnEndCameraRendering;
			m_Camera.rect = new global::UnityEngine.Rect(0f, 0f, 1f, 1f);
			m_Camera.ResetWorldToCameraMatrix();
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
