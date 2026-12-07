using System;

namespace UnityEngine.Rendering
{
	public class CameraSwitcher : global::UnityEngine.MonoBehaviour
	{
		public global::UnityEngine.Camera[] m_Cameras;

		private int m_CurrentCameraIndex = -1;

		private global::UnityEngine.Camera m_OriginalCamera;

		private global::UnityEngine.Vector3 m_OriginalCameraPosition;

		private global::UnityEngine.Quaternion m_OriginalCameraRotation;

		private global::UnityEngine.Camera m_CurrentCamera;

		private global::UnityEngine.GUIContent[] m_CameraNames;

		private int[] m_CameraIndices;

		private DebugUI.EnumField m_DebugEntry;

		private int m_DebugEntryEnumIndex;

		private void OnEnable()
		{
			m_OriginalCamera = GetComponent<global::UnityEngine.Camera>();
			m_CurrentCamera = m_OriginalCamera;
			if (m_OriginalCamera == null)
			{
				global::UnityEngine.Debug.LogError("Camera Switcher needs a Camera component attached");
				return;
			}
			m_CameraNames = new global::UnityEngine.GUIContent[(m_CurrentCameraIndex = m_Cameras.Length) + 1];
			m_CameraIndices = new int[m_Cameras.Length + 1];
			global::UnityEngine.Camera[] cameras = m_Cameras;
			long num = 8L;
			long num2 = 0L;
			int num3 = 8;
			while (true)
			{
				int num4 = cameras.Length;
				if (num + -8L < num4)
				{
					if ((uint)(num + -8L) >= (uint)num4)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Camera camera = cameras[(nint)num2];
					bool flag = camera != null;
					global::UnityEngine.GUIContent[] cameraNames = m_CameraNames;
					global::UnityEngine.GUIContent gUIContent = new global::UnityEngine.GUIContent((!flag) ? "null" : camera.name);
					if (cameraNames == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (gUIContent != null)
					{
						object obj = gUIContent;
						if (((!cameraNames.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							break;
						}
					}
					if ((uint)(num + -8L) >= (uint)cameraNames.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					cameraNames[(nint)num2] = gUIContent;
					m_CameraIndices[(nint)(num + -8L)] = num3 + -8;
					cameras = m_Cameras;
					num++;
					num2++;
					num3++;
					continue;
				}
				global::UnityEngine.GUIContent[] cameraNames2 = m_CameraNames;
				global::UnityEngine.GUIContent gUIContent2 = new global::UnityEngine.GUIContent("Original Camera");
				if (cameraNames2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (gUIContent2 != null)
				{
					object obj2 = gUIContent2;
					if (((!cameraNames2.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				cameraNames2[num4] = gUIContent2;
				global::UnityEngine.Camera[] cameras2 = m_Cameras;
				int[] cameraIndices = m_CameraIndices;
				int num5 = cameras2.Length;
				cameraIndices[num5] = num5;
				DebugUI.EnumField enumField = new DebugUI.EnumField();
				enumField.displayName = "Camera Switcher";
				enumField.getter = () => m_CurrentCameraIndex;
				enumField.setter = (int value) =>
				{
					SetCameraIndex(value);
				};
				enumField.enumNames = m_CameraNames;
				enumField.enumValues = m_CameraIndices;
				enumField.getIndex = () => m_DebugEntryEnumIndex;
				enumField.setIndex = (int value) =>
				{
					m_DebugEntryEnumIndex = value;
				};
				m_DebugEntry = enumField;
				DebugManager.instance.GetPanel("Camera", createIfNull: true).children.Add(m_DebugEntry);
				return;
			}
			throw new global::System.ArrayTypeMismatchException();
		}

		private void OnDisable()
		{
			DebugUI.EnumField debugEntry = m_DebugEntry;
			if (debugEntry != null && debugEntry.panel != null)
			{
				m_DebugEntry.panel.children.Remove(m_DebugEntry);
			}
		}

		private int GetCameraCount()
		{
			return m_Cameras.Length + 1;
		}

		private global::UnityEngine.Camera GetNextCamera()
		{
			global::UnityEngine.Camera[] cameras = m_Cameras;
			int currentCameraIndex = m_CurrentCameraIndex;
			if (currentCameraIndex == cameras.Length)
			{
				return m_OriginalCamera;
			}
			return cameras[currentCameraIndex];
		}

		private void SetCameraIndex(int index)
		{
			if (index < 1 || m_Cameras.Length + 1 <= index)
			{
				return;
			}
			global::UnityEngine.Camera currentCamera = m_CurrentCamera;
			m_CurrentCameraIndex = index;
			if (currentCamera == m_OriginalCamera)
			{
				global::UnityEngine.Vector3 position = m_OriginalCamera.transform.position;
				global::UnityEngine.Camera originalCamera = m_OriginalCamera;
				m_OriginalCameraPosition = position;
				m_OriginalCameraRotation = originalCamera.transform.rotation;
			}
			m_CurrentCamera = GetNextCamera();
			if (m_CurrentCamera != null)
			{
				if (m_CurrentCamera == m_OriginalCamera)
				{
					m_OriginalCamera.transform.position = m_OriginalCameraPosition;
					m_OriginalCamera.transform.rotation = m_OriginalCameraRotation;
				}
				transform.position = m_CurrentCamera.transform.position;
				transform.rotation = m_CurrentCamera.transform.rotation;
			}
		}
	}
}
