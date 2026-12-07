#if UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN)
using UnityEngine;
using System.Collections;

/**
 * \addtogroup CRIMANA_UNITY_COMPONENT
 * @{
 */

namespace CriWare {

/**
 * <summary>A component for controlling the sound source of movies with Ambisonic sound.</summary>
 * <remarks>
 * <para header='Description'>A component for controlling the sound source of movies with Ambisonic sound.
 * By enabling the Advanced Audio mode of CriManaMovieMaterial,
 * an object Audio Source with this component attached is created.
 * This component updates the orientation of the sound source.
 * Rotates the orientation vector of the sound source based on the angle (transform.eulerAngles ) of the GameObject to which this component is attached.</para>
 * </remarks>
 */
public class CriManaAmbisonicSource : CriMonoBehaviour
{
    #region Internal Variables
    private CriAtomEx3dSource atomEx3DsourceForAmbisonics;
    private Vector3 ambisonicSourceOrientationFront;
    private Vector3 ambisonicSourceOrientationTop;
    private Vector3 lastEulerOfAmbisonicSource;
    #endregion


    #region MonoBehaviour Methods
    public override void CriInternalUpdate()
    {
        UpdateAmbisonicSourceOrientation();
    }

    public override void CriInternalLateUpdate() { }

    protected override void OnEnable()
    {
        base.OnEnable();
        /* Ambisonic 音源の位置と向きを初期化 */
        atomEx3DsourceForAmbisonics = this.gameObject.transform.parent.GetComponent<CriManaMovieMaterial>().player.atomEx3DsourceForAmbisonics;
        if (atomEx3DsourceForAmbisonics == null)
        {
            Debug.LogError("atomEx3DsourceForAmbisonics == null");
            return;
        }
        ForceUpdateAmbisonicSourceOrientation();
    }
    #endregion


    #region Private Methods
    private void ForceUpdateAmbisonicSourceOrientation()
    {
        lastEulerOfAmbisonicSource = this.transform.eulerAngles;
        /* Ambisonic 音源の方向を回転させる */
        RoatateAmbisonicSourceOrientationByTransformOfChild(ref lastEulerOfAmbisonicSource);
        atomEx3DsourceForAmbisonics.SetOrientation(
            ambisonicSourceOrientationFront,
            ambisonicSourceOrientationTop
            );
        atomEx3DsourceForAmbisonics.Update();
    }


    private void UpdateAmbisonicSourceOrientation()
    {
        /* Ambisonic Source の角度が変わっていたら Ambisonics 音源方向を更新 */
        if (lastEulerOfAmbisonicSource != this.transform.eulerAngles)
        {
            ForceUpdateAmbisonicSourceOrientation();
        }
    }


    private void RoatateAmbisonicSourceOrientationByTransformOfChild(ref Vector3 input_euler)
    {
        Quaternion quat = Quaternion.Euler(input_euler);
        float square_norm = quat.x * quat.x + quat.y * quat.y + quat.z * quat.z + quat.w * quat.w;
        float s;
        /* 正規化係数算出 */
        if (square_norm <= 0.0f)
        {
            s = 0.0f;
        }
        else
        {
            s = 2.0f / square_norm;
        }
        float[] matrix = new float[9];
        matrix[0] = 1.0f - s * (quat.y * quat.y + quat.z * quat.z);
        matrix[1] = s * (quat.x * quat.y - quat.w * quat.z);
        matrix[2] = s * (quat.x * quat.z + quat.w * quat.y);
        matrix[3] = s * (quat.x * quat.y + quat.w * quat.z);
        matrix[4] = 1.0f - s * (quat.x * quat.x + quat.z * quat.z);
        matrix[5] = s * (quat.y * quat.z - quat.w * quat.x);
        matrix[6] = s * (quat.x * quat.z - quat.w * quat.y);
        matrix[7] = s * (quat.y * quat.z + quat.w * quat.x);
        matrix[8] = 1.0f - s * (quat.x * quat.x + quat.y * quat.y);
        /* Matrix calculation */
        {
            /* the default orientation vector to front of atom 3d source */
            Vector3 default_front = new Vector3(0, 0, 1);
            Vector3 output_front = ambisonicSourceOrientationFront;
            output_front.x = matrix[0] * default_front.x + matrix[1] * default_front.y + matrix[2] * default_front.z;
            output_front.y = matrix[3] * default_front.x + matrix[4] * default_front.y + matrix[5] * default_front.z;
            output_front.z = matrix[6] * default_front.x + matrix[7] * default_front.y + matrix[8] * default_front.z;
            ambisonicSourceOrientationFront = output_front;
        }
        {
            /* the default orientation vector to top of atom 3d source */
            Vector3 default_top = new Vector3(0, 1, 0);
            Vector3 output_top = ambisonicSourceOrientationTop;
            output_top.x = matrix[0] * default_top.x + matrix[1] * default_top.y + matrix[2] * default_top.z;
            output_top.y = matrix[3] * default_top.x + matrix[4] * default_top.y + matrix[5] * default_top.z;
            output_top.z = matrix[6] * default_top.x + matrix[7] * default_top.y + matrix[8] * default_top.z;
            ambisonicSourceOrientationTop = output_top;
        }
    }
    #endregion
}

} //namespace CriWare
/**
 * @}
 */

/* end of file */

#else
using System;
using UnityEngine;

namespace CriWare
{
	public class CriManaAmbisonicSource : CriMonoBehaviour
	{
		private CriAtomEx3dSource atomEx3DsourceForAmbisonics;

		private global::UnityEngine.Vector3 ambisonicSourceOrientationFront;

		private global::UnityEngine.Vector3 ambisonicSourceOrientationTop;

		private global::UnityEngine.Vector3 lastEulerOfAmbisonicSource;

		public override void CriInternalUpdate()
		{
			UpdateAmbisonicSourceOrientation();
		}

		public override void CriInternalLateUpdate()
		{
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			atomEx3DsourceForAmbisonics = gameObject.transform.parent.GetComponent<CriManaMovieMaterial>().player.atomEx3DsourceForAmbisonics;
			if (atomEx3DsourceForAmbisonics != null)
			{
				ForceUpdateAmbisonicSourceOrientation();
			}
			else
			{
				global::UnityEngine.Debug.LogError("atomEx3DsourceForAmbisonics == null");
			}
		}

		private void ForceUpdateAmbisonicSourceOrientation()
		{
			lastEulerOfAmbisonicSource = transform.eulerAngles;
			RoatateAmbisonicSourceOrientationByTransformOfChild(ref lastEulerOfAmbisonicSource);
			atomEx3DsourceForAmbisonics.SetOrientation(ambisonicSourceOrientationFront, ambisonicSourceOrientationTop);
			atomEx3DsourceForAmbisonics.Update();
		}

		private void UpdateAmbisonicSourceOrientation()
		{
			float x = lastEulerOfAmbisonicSource.x;
			float y = lastEulerOfAmbisonicSource.y;
			float z = lastEulerOfAmbisonicSource.z;
			global::UnityEngine.Vector3 eulerAngles = transform.eulerAngles;
			if (!((z - eulerAngles.z) * (z - eulerAngles.z) + ((x - eulerAngles.x) * (x - eulerAngles.x) + (y - eulerAngles.y) * (y - eulerAngles.y)) < 9.9999994E-11f))
			{
				ForceUpdateAmbisonicSourceOrientation();
			}
		}

		private void RoatateAmbisonicSourceOrientationByTransformOfChild(ref global::UnityEngine.Vector3 input_euler)
		{
			float x = input_euler.x;
			float y = input_euler.y;
			float z = input_euler.z;
			global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.Euler(x, y, z);
			float[] array = new float[9];
			int num = array.Length;
			array[0] = 1f - (quaternion.y * quaternion.y + quaternion.z * quaternion.z) * ((quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y)) <= 0f) ? 0f : (2f / (quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y)))));
			if (num == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[1] = (quaternion.x * quaternion.y - quaternion.w * quaternion.z) * ((quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y)) <= 0f) ? 0f : (2f / (quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y)))));
			array[2] = (quaternion.x * quaternion.z + quaternion.w * quaternion.y) * ((quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y)) <= 0f) ? 0f : (2f / (quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y)))));
			if (num == 3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[3] = (quaternion.x * quaternion.y + quaternion.w * quaternion.z) * ((quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y)) <= 0f) ? 0f : (2f / (quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y)))));
			array[4] = 1f - (quaternion.x * quaternion.x + quaternion.z * quaternion.z) * ((quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y)) <= 0f) ? 0f : (2f / (quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y)))));
			if (num == 5)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[5] = (quaternion.y * quaternion.z - quaternion.w * quaternion.x) * ((quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y)) <= 0f) ? 0f : (2f / (quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y)))));
			array[6] = (quaternion.x * quaternion.z - quaternion.w * quaternion.y) * ((quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y)) <= 0f) ? 0f : (2f / (quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y)))));
			if (num == 7)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[7] = (quaternion.y * quaternion.z + quaternion.w * quaternion.x) * ((quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y)) <= 0f) ? 0f : (2f / (quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y)))));
			array[8] = 1f - (quaternion.x * quaternion.x + quaternion.y * quaternion.y) * ((quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y)) <= 0f) ? 0f : (2f / (quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y)))));
			ambisonicSourceOrientationFront = new global::UnityEngine.Vector3
			{
				x = (quaternion.x * quaternion.z + quaternion.w * quaternion.y) * ((quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y)) <= 0f) ? 0f : (2f / (quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y))))) + ((quaternion.x * quaternion.y - quaternion.w * quaternion.z) * ((quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y)) <= 0f) ? 0f : (2f / (quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y))))) * 0f + (1f - (quaternion.y * quaternion.y + quaternion.z * quaternion.z) * ((quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y)) <= 0f) ? 0f : (2f / (quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y)))))) * 0f),
				y = (quaternion.y * quaternion.z - quaternion.w * quaternion.x) * ((quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y)) <= 0f) ? 0f : (2f / (quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y))))) + ((quaternion.x * quaternion.y + quaternion.w * quaternion.z) * ((quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y)) <= 0f) ? 0f : (2f / (quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y))))) * 0f + (1f - (quaternion.x * quaternion.x + quaternion.z * quaternion.z) * ((quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y)) <= 0f) ? 0f : (2f / (quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y)))))) * 0f),
				z = 1f - (quaternion.x * quaternion.x + quaternion.y * quaternion.y) * ((quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y)) <= 0f) ? 0f : (2f / (quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y))))) + ((quaternion.x * quaternion.z - quaternion.w * quaternion.y) * ((quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y)) <= 0f) ? 0f : (2f / (quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y))))) * 0f + (quaternion.y * quaternion.z + quaternion.w * quaternion.x) * ((quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y)) <= 0f) ? 0f : (2f / (quaternion.w * quaternion.w + (quaternion.z * quaternion.z + (quaternion.x * quaternion.x + quaternion.y * quaternion.y))))) * 0f)
			};
			int num2 = array.Length;
			switch (num2)
			{
			case 0:
				throw new global::System.IndexOutOfRangeException();
			case 1:
				throw new global::System.IndexOutOfRangeException();
			}
			if (2u >= (uint)num2)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (num2 == 3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (4u >= (uint)num2)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (num2 == 5)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (6u >= (uint)num2)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (num2 == 7)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (8u >= (uint)num2)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			float num3 = array[0];
			float num4 = array[1];
			float num5 = array[2];
			float num6 = array[3];
			float num7 = array[6];
			float num8 = array[7];
			float num9 = array[4];
			float num10 = array[5];
			float num11 = array[8];
			ambisonicSourceOrientationTop = new global::UnityEngine.Vector3
			{
				x = num3 * 0f + num4 + num5 * 0f,
				y = num6 * 0f + num9 + num10 * 0f,
				z = num7 * 0f + num8 + num11 * 0f
			};
		}
	}
}

#endif
