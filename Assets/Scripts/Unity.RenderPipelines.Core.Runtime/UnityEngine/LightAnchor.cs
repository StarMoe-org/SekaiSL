using System;

namespace UnityEngine
{
	[AddComponentMenu("Rendering/Light Anchor")]
	[ExecuteInEditMode]
	[DisallowMultipleComponent]
	public class LightAnchor : MonoBehaviour
	{
		public enum UpDirection
		{
			World,
			Local
		}

		private struct Axes
		{
			public Vector3 up;

			public Vector3 right;

			public Vector3 forward;
		}

		private const float k_ArcRadius = 5f;

		private const float k_AxisLength = 10f;

		internal const float k_MaxDistance = 10000f;

		[SerializeField]
		[Min(0f)]
		private float m_Distance;

		[SerializeField]
		private UpDirection m_FrameSpace;

		[SerializeField]
		private Transform m_AnchorPositionOverride;

		[SerializeField]
		private Vector3 m_AnchorPositionOffset;

		[SerializeField]
		private float m_Yaw;

		[SerializeField]
		private float m_Pitch;

		[SerializeField]
		private float m_Roll;

		public float yaw
		{
			get
			{
				return m_Yaw;
			}
			set
			{
				m_Yaw = value + 180f - (float)global::System.Math.Floor((value + 180f) / 360f) * 360f + -180f;
			}
		}

		public float pitch
		{
			get
			{
				return m_Pitch;
			}
			set
			{
				m_Pitch = value + 180f - (float)global::System.Math.Floor((value + 180f) / 360f) * 360f + -180f;
			}
		}

		public float roll
		{
			get
			{
				return m_Roll;
			}
			set
			{
				m_Roll = value + 180f - (float)global::System.Math.Floor((value + 180f) / 360f) * 360f + -180f;
			}
		}

		public float distance
		{
			get
			{
				return m_Distance;
			}
			set
			{
				float num4;
				if (!(value < 0f))
				{
					float num = 10000f;
					uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					num4 = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value < num)) ? num : value))))));
				}
				else
				{
					num4 = 0f;
				}
				m_Distance = num4;
			}
		}

		public UpDirection frameSpace
		{
			get
			{
				return m_FrameSpace;
			}
			set
			{
				m_FrameSpace = value;
			}
		}

		public Vector3 anchorPosition
		{
			get
			{
				float num;
				float num2;
				float num3;
				float num4;
				float num5;
				float num6;
				if (m_AnchorPositionOverride != null)
				{
					Vector3 position = m_AnchorPositionOverride.position;
					Vector3 vector = m_AnchorPositionOverride.TransformDirection(m_AnchorPositionOffset);
					float x = position.x;
					float x2 = vector.x;
					float y = position.y;
					float y2 = vector.y;
					float z = position.z;
					num = vector.z;
					num2 = z;
					num3 = y2;
					num4 = y;
					num5 = x2;
					num6 = x;
				}
				else
				{
					Vector3 position2 = transform.position;
					Vector3 forward = transform.forward;
					float num7 = m_Distance;
					float x3 = position2.x;
					float num8 = forward.x * num7;
					float y3 = position2.y;
					float num9 = forward.y * num7;
					float z2 = position2.z;
					num = forward.z * num7;
					num2 = z2;
					num3 = num9;
					num4 = y3;
					num5 = num8;
					num6 = x3;
				}
				return new Vector3
				{
					x = num6 + num5,
					y = num4 + num3,
					z = num2 + num
				};
			}
		}

		public Transform anchorPositionOverride
		{
			get
			{
				return m_AnchorPositionOverride;
			}
			set
			{
				m_AnchorPositionOverride = value;
			}
		}

		public Vector3 anchorPositionOffset
		{
			get
			{
				return m_AnchorPositionOffset;
			}
			set
			{
				m_AnchorPositionOffset = value;
			}
		}

		public static float NormalizeAngleDegree(float angle)
		{
			return angle + 180f - (float)global::System.Math.Floor((angle + 180f) / 360f) * 360f + -180f;
		}

		public void SynchronizeOnTransform(Camera camera)
		{
			Axes worldSpaceAxes = GetWorldSpaceAxes(camera, anchorPosition);
			Vector3 position = transform.position;
			Vector3 vector = anchorPosition;
			float num3;
			float num4;
			float num5;
			if ((float)global::System.Math.Sqrt((position.z - vector.z) * (position.z - vector.z) + ((position.x - vector.x) * (position.x - vector.x) + (position.y - vector.y) * (position.y - vector.y))) != 0f)
			{
				float num = position.x - vector.x;
				float num2 = position.y - vector.y;
				num3 = position.z - vector.z;
				num4 = num2;
				num5 = num;
			}
			else
			{
				Vector3 forward = transform.forward;
				float num6 = -forward.x;
				float num7 = -forward.y;
				num3 = -forward.z;
				num4 = num7;
				num5 = num6;
			}
			float epsilon = Mathf.Epsilon;
			float num8;
			float num9;
			float num10;
			if (worldSpaceAxes.up.z * worldSpaceAxes.up.z + (worldSpaceAxes.up.x * worldSpaceAxes.up.x + worldSpaceAxes.up.y * worldSpaceAxes.up.y) < epsilon)
			{
				num8 = num5;
				num9 = num4;
				num10 = num3;
			}
			else
			{
				float num11 = num5 - worldSpaceAxes.up.x * (worldSpaceAxes.up.z * num3 + (worldSpaceAxes.up.x * num5 + worldSpaceAxes.up.y * num4)) / (worldSpaceAxes.up.z * worldSpaceAxes.up.z + (worldSpaceAxes.up.x * worldSpaceAxes.up.x + worldSpaceAxes.up.y * worldSpaceAxes.up.y));
				float num12 = num4 - worldSpaceAxes.up.y * (worldSpaceAxes.up.z * num3 + (worldSpaceAxes.up.x * num5 + worldSpaceAxes.up.y * num4)) / (worldSpaceAxes.up.z * worldSpaceAxes.up.z + (worldSpaceAxes.up.x * worldSpaceAxes.up.x + worldSpaceAxes.up.y * worldSpaceAxes.up.y));
				num10 = num3 - worldSpaceAxes.up.z * (worldSpaceAxes.up.z * num3 + (worldSpaceAxes.up.x * num5 + worldSpaceAxes.up.y * num4)) / (worldSpaceAxes.up.z * worldSpaceAxes.up.z + (worldSpaceAxes.up.x * worldSpaceAxes.up.x + worldSpaceAxes.up.y * worldSpaceAxes.up.y));
				num9 = num12;
				num8 = num11;
			}
			if ((float)global::System.Math.Sqrt(num8 * num8 + num9 * num9 + num10 * num10) < 0.0001f)
			{
				float epsilon2 = Mathf.Epsilon;
				if ((worldSpaceAxes.up.z + worldSpaceAxes.right.z * 0.0001f) * (worldSpaceAxes.up.z + worldSpaceAxes.right.z * 0.0001f) + ((worldSpaceAxes.up.x + worldSpaceAxes.right.x * 0.0001f) * (worldSpaceAxes.up.x + worldSpaceAxes.right.x * 0.0001f) + (worldSpaceAxes.up.y + worldSpaceAxes.right.y * 0.0001f) * (worldSpaceAxes.up.y + worldSpaceAxes.right.y * 0.0001f)) < epsilon2)
				{
					num10 = num3;
					num8 = num5;
					num9 = num4;
				}
				else
				{
					float num13 = num3 - (worldSpaceAxes.up.z + worldSpaceAxes.right.z * 0.0001f) * ((worldSpaceAxes.up.z + worldSpaceAxes.right.z * 0.0001f) * num3 + ((worldSpaceAxes.up.x + worldSpaceAxes.right.x * 0.0001f) * num5 + (worldSpaceAxes.up.y + worldSpaceAxes.right.y * 0.0001f) * num4)) / ((worldSpaceAxes.up.z + worldSpaceAxes.right.z * 0.0001f) * (worldSpaceAxes.up.z + worldSpaceAxes.right.z * 0.0001f) + ((worldSpaceAxes.up.x + worldSpaceAxes.right.x * 0.0001f) * (worldSpaceAxes.up.x + worldSpaceAxes.right.x * 0.0001f) + (worldSpaceAxes.up.y + worldSpaceAxes.right.y * 0.0001f) * (worldSpaceAxes.up.y + worldSpaceAxes.right.y * 0.0001f)));
					float num14 = num5 - (worldSpaceAxes.up.x + worldSpaceAxes.right.x * 0.0001f) * ((worldSpaceAxes.up.z + worldSpaceAxes.right.z * 0.0001f) * num3 + ((worldSpaceAxes.up.x + worldSpaceAxes.right.x * 0.0001f) * num5 + (worldSpaceAxes.up.y + worldSpaceAxes.right.y * 0.0001f) * num4)) / ((worldSpaceAxes.up.z + worldSpaceAxes.right.z * 0.0001f) * (worldSpaceAxes.up.z + worldSpaceAxes.right.z * 0.0001f) + ((worldSpaceAxes.up.x + worldSpaceAxes.right.x * 0.0001f) * (worldSpaceAxes.up.x + worldSpaceAxes.right.x * 0.0001f) + (worldSpaceAxes.up.y + worldSpaceAxes.right.y * 0.0001f) * (worldSpaceAxes.up.y + worldSpaceAxes.right.y * 0.0001f)));
					num9 = num4 - (worldSpaceAxes.up.y + worldSpaceAxes.right.y * 0.0001f) * ((worldSpaceAxes.up.z + worldSpaceAxes.right.z * 0.0001f) * num3 + ((worldSpaceAxes.up.x + worldSpaceAxes.right.x * 0.0001f) * num5 + (worldSpaceAxes.up.y + worldSpaceAxes.right.y * 0.0001f) * num4)) / ((worldSpaceAxes.up.z + worldSpaceAxes.right.z * 0.0001f) * (worldSpaceAxes.up.z + worldSpaceAxes.right.z * 0.0001f) + ((worldSpaceAxes.up.x + worldSpaceAxes.right.x * 0.0001f) * (worldSpaceAxes.up.x + worldSpaceAxes.right.x * 0.0001f) + (worldSpaceAxes.up.y + worldSpaceAxes.right.y * 0.0001f) * (worldSpaceAxes.up.y + worldSpaceAxes.right.y * 0.0001f)));
					num8 = num14;
					num10 = num13;
				}
			}
			float z;
			float y;
			float x;
			if ((float)global::System.Math.Sqrt(num10 * num10 + (num8 * num8 + num9 * num9)) > 1E-05f)
			{
				float num15 = num8 / (float)global::System.Math.Sqrt(num10 * num10 + (num8 * num8 + num9 * num9));
				float num16 = num9 / (float)global::System.Math.Sqrt(num10 * num10 + (num8 * num8 + num9 * num9));
				z = num10 / (float)global::System.Math.Sqrt(num10 * num10 + (num8 * num8 + num9 * num9));
				y = num16;
				x = num15;
			}
			else
			{
				x = Vector3.zero.x;
				y = Vector3.zero.y;
				z = Vector3.zero.z;
			}
			float num17 = Vector3.SignedAngle(worldSpaceAxes.forward, new Vector3
			{
				x = x,
				y = y,
				z = z
			}, worldSpaceAxes.up);
			float num18 = Vector3.SignedAngle(axis: Quaternion.AngleAxis(num17, worldSpaceAxes.up) * worldSpaceAxes.right, from: new Vector3
			{
				x = x,
				y = y,
				z = z
			}, to: new Vector3
			{
				x = num5,
				y = num4,
				z = num3
			});
			m_Yaw = num17 + 180f - (float)global::System.Math.Floor((num17 + 180f) / 360f) * 360f + -180f;
			m_Pitch = num18 + 180f - (float)global::System.Math.Floor((num18 + 180f) / 360f) * 360f + -180f;
			Vector3 vector2 = transform.rotation.eulerAngles;
			Vector3 vector3 = vector2;
			m_Roll = vector3.z + 180f - (float)global::System.Math.Floor((vector3.z + 180f) / 360f) * 360f + -180f;
		}

		public void UpdateTransform(Camera camera, Vector3 anchor)
		{
			Axes worldSpaceAxes = GetWorldSpaceAxes(camera, anchor);
			UpdateTransform(worldSpaceAxes.up, worldSpaceAxes.right, worldSpaceAxes.forward, anchor);
		}

		private Axes GetWorldSpaceAxes(Camera camera, Vector3 anchor)
		{
			float x;
			float y;
			float z;
			float x2;
			float y2;
			float z2;
			float x3;
			float y3;
			float z3;
			if (transform.IsChildOf(camera.transform))
			{
				x = Vector3.up.x;
				y = Vector3.up.y;
				z = Vector3.up.z;
				x2 = Vector3.right.x;
				y2 = Vector3.right.y;
				z2 = Vector3.right.z;
				x3 = Vector3.forward.x;
				y3 = Vector3.forward.y;
				z3 = Vector3.forward.z;
			}
			else
			{
				Matrix4x4 matrix4x = camera.cameraToWorldMatrix;
				if (m_FrameSpace == UpDirection.Local)
				{
					Vector3 up = Camera.main.transform.up;
					matrix4x = (Matrix4x4.Scale(new Vector3
					{
						x = 1f,
						y = 1f,
						z = -1f
					}) * Matrix4x4.LookAt(camera.transform.position, anchor, up).inverse).inverse;
				}
				else if (!camera.orthographic)
				{
					Vector3 position = camera.transform.position;
					if (!((position.z - anchor.z) * (position.z - anchor.z) + ((position.x - anchor.x) * (position.x - anchor.x) + (position.y - anchor.y) * (position.y - anchor.y)) < 9.9999994E-11f))
					{
						Vector3 position2 = camera.transform.position;
						float z4;
						float y4;
						float x4;
						if ((float)global::System.Math.Sqrt((anchor.z - position2.z) * (anchor.z - position2.z) + ((anchor.x - position2.x) * (anchor.x - position2.x) + (anchor.y - position2.y) * (anchor.y - position2.y))) > 1E-05f)
						{
							float num = (anchor.x - position2.x) / (float)global::System.Math.Sqrt((anchor.z - position2.z) * (anchor.z - position2.z) + ((anchor.x - position2.x) * (anchor.x - position2.x) + (anchor.y - position2.y) * (anchor.y - position2.y)));
							float num2 = (anchor.y - position2.y) / (float)global::System.Math.Sqrt((anchor.z - position2.z) * (anchor.z - position2.z) + ((anchor.x - position2.x) * (anchor.x - position2.x) + (anchor.y - position2.y) * (anchor.y - position2.y)));
							z4 = (anchor.z - position2.z) / (float)global::System.Math.Sqrt((anchor.z - position2.z) * (anchor.z - position2.z) + ((anchor.x - position2.x) * (anchor.x - position2.x) + (anchor.y - position2.y) * (anchor.y - position2.y)));
							y4 = num2;
							x4 = num;
						}
						else
						{
							x4 = Vector3.zero.x;
							y4 = Vector3.zero.y;
							z4 = Vector3.zero.z;
						}
						Quaternion q = Quaternion.LookRotation(new Vector3
						{
							x = x4,
							y = y4,
							z = z4
						});
						matrix4x = (Matrix4x4.Scale(new Vector3
						{
							x = 1f,
							y = 1f,
							z = -1f
						}) * Matrix4x4.TRS(camera.transform.position, q, Vector3.one).inverse).inverse;
					}
				}
				float x5 = Vector3.up.x;
				float y5 = Vector3.up.y;
				float z5 = Vector3.up.z;
				Vector4 vector = matrix4x * new Vector4
				{
					x = x5,
					y = y5,
					z = z5
				};
				if ((float)global::System.Math.Sqrt(vector.w * vector.w + (vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y))) > 1E-05f)
				{
					float num3 = vector.x / (float)global::System.Math.Sqrt(vector.w * vector.w + (vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)));
					float num4 = vector.y / (float)global::System.Math.Sqrt(vector.w * vector.w + (vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)));
					z = vector.z / (float)global::System.Math.Sqrt(vector.w * vector.w + (vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)));
					y = num4;
					x = num3;
				}
				else
				{
					x = Vector4.zero.x;
					y = Vector4.zero.y;
					z = Vector4.zero.z;
				}
				float x6 = Vector3.right.x;
				float y6 = Vector3.right.y;
				float z6 = Vector3.right.z;
				Vector4 vector2 = matrix4x * new Vector4
				{
					x = x6,
					y = y6,
					z = z6
				};
				if ((float)global::System.Math.Sqrt(vector2.w * vector2.w + (vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y))) > 1E-05f)
				{
					float num5 = vector2.x / (float)global::System.Math.Sqrt(vector2.w * vector2.w + (vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y)));
					float num6 = vector2.y / (float)global::System.Math.Sqrt(vector2.w * vector2.w + (vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y)));
					z2 = vector2.z / (float)global::System.Math.Sqrt(vector2.w * vector2.w + (vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y)));
					y2 = num6;
					x2 = num5;
				}
				else
				{
					x2 = Vector4.zero.x;
					y2 = Vector4.zero.y;
					z2 = Vector4.zero.z;
				}
				float x7 = Vector3.forward.x;
				float y7 = Vector3.forward.y;
				float z7 = Vector3.forward.z;
				Vector4 vector3 = matrix4x * new Vector4
				{
					x = x7,
					y = y7,
					z = z7
				};
				if ((float)global::System.Math.Sqrt(vector3.w * vector3.w + (vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y))) > 1E-05f)
				{
					float num7 = vector3.x / (float)global::System.Math.Sqrt(vector3.w * vector3.w + (vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y)));
					float num8 = vector3.y / (float)global::System.Math.Sqrt(vector3.w * vector3.w + (vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y)));
					z3 = vector3.z / (float)global::System.Math.Sqrt(vector3.w * vector3.w + (vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y)));
					y3 = num8;
					x3 = num7;
				}
				else
				{
					x3 = Vector4.zero.x;
					y3 = Vector4.zero.y;
					z3 = Vector4.zero.z;
				}
			}
			return new Axes
			{
				up = 
				{
					x = x,
					y = y,
					z = z
				},
				right = 
				{
					x = x2,
					y = y2,
					z = z2
				},
				forward = 
				{
					x = x3,
					y = y3,
					z = z3
				}
			};
		}

		private void Update()
		{
			if (m_AnchorPositionOverride == null || Camera.main == null)
			{
				return;
			}
			if (!m_AnchorPositionOverride.hasChanged)
			{
				if (Camera.main.transform.hasChanged)
				{
					UpdateTransform(Camera.main, anchorPosition);
				}
			}
			else
			{
				UpdateTransform(Camera.main, anchorPosition);
			}
		}

		private void OnDrawGizmosSelected()
		{
			Camera main = Camera.main;
			if (!(main == null))
			{
				Axes worldSpaceAxes = GetWorldSpaceAxes(main, anchorPosition);
				Vector3 position = transform.position;
			}
		}

		private void UpdateTransform(Vector3 up, Vector3 right, Vector3 forward, Vector3 anchor)
		{
			Quaternion quaternion = Quaternion.AngleAxis(m_Yaw, up);
			Quaternion quaternion2 = Quaternion.AngleAxis(m_Pitch, right);
			Vector3 vector = new Quaternion
			{
				x = quaternion.y * quaternion2.z + (quaternion.w * quaternion2.x + quaternion.x * quaternion2.w) - quaternion.z * quaternion2.y,
				y = quaternion.z * quaternion2.x + (quaternion.w * quaternion2.y + quaternion.y * quaternion2.w) - quaternion.x * quaternion2.z,
				z = quaternion.x * quaternion2.y + (quaternion.w * quaternion2.z + quaternion.z * quaternion2.w) - quaternion.y * quaternion2.x,
				w = quaternion.w * quaternion2.w - quaternion.x * quaternion2.x - quaternion.y * quaternion2.y - quaternion.z * quaternion2.z
			} * forward;
			float num = m_Distance;
			transform.position = new Vector3
			{
				x = anchor.x + vector.x * num,
				y = anchor.y + vector.y * num,
				z = anchor.z + vector.z * num
			};
			Vector3 vector2 = new Quaternion
			{
				x = quaternion.y * quaternion2.z + (quaternion.w * quaternion2.x + quaternion.x * quaternion2.w) - quaternion.z * quaternion2.y,
				y = quaternion.z * quaternion2.x + (quaternion.w * quaternion2.y + quaternion.y * quaternion2.w) - quaternion.x * quaternion2.z,
				z = quaternion.x * quaternion2.y + (quaternion.w * quaternion2.z + quaternion.z * quaternion2.w) - quaternion.y * quaternion2.x,
				w = quaternion.w * quaternion2.w - quaternion.x * quaternion2.x - quaternion.y * quaternion2.y - quaternion.z * quaternion2.z
			} * forward;
			float num4;
			float num5;
			float num6;
			if ((float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y)) > 1E-05f)
			{
				float num2 = vector2.x / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
				float num3 = vector2.y / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
				num4 = vector2.z / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
				num5 = num3;
				num6 = num2;
			}
			else
			{
				num6 = Vector3.zero.x;
				num5 = Vector3.zero.y;
				num4 = Vector3.zero.z;
			}
			Vector3 vector3 = Quaternion.LookRotation(new Vector3
			{
				x = -num6,
				y = -num5,
				z = -num4
			}, up).eulerAngles;
			Vector3 vector4 = vector3;
			float z = m_Roll;
			transform.eulerAngles = new Vector3
			{
				x = vector4.x,
				y = vector4.y,
				z = z
			};
		}
	}
}
