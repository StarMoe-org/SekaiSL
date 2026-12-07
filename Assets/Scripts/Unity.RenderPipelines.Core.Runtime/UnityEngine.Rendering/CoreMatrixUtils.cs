namespace UnityEngine.Rendering
{
	public static class CoreMatrixUtils
	{
		public static void MatrixTimesTranslation(ref global::UnityEngine.Matrix4x4 inOutMatrix, global::UnityEngine.Vector3 translation)
		{
			float m = inOutMatrix.m00;
			float m2 = inOutMatrix.m10;
			float m3 = inOutMatrix.m20;
			float m4 = inOutMatrix.m01;
			float m5 = inOutMatrix.m11;
			float m6 = inOutMatrix.m02;
			float m7 = inOutMatrix.m12;
			float m8 = inOutMatrix.m22;
			float m9 = inOutMatrix.m21;
			float m10 = inOutMatrix.m03;
			float m11 = inOutMatrix.m13;
			float m12 = inOutMatrix.m23;
			inOutMatrix.m03 = m10 + (m * translation.x + m4 * translation.y + m6 * translation.z);
			inOutMatrix.m13 = m11 + (m2 * translation.x + m5 * translation.y + m7 * translation.z);
			inOutMatrix.m23 = m12 + (translation.x * m3 + translation.y * m9 + translation.z * m8);
		}

		public static void TranslationTimesMatrix(ref global::UnityEngine.Matrix4x4 inOutMatrix, global::UnityEngine.Vector3 translation)
		{
			float m = inOutMatrix.m20;
			float m2 = inOutMatrix.m30;
			float m3 = inOutMatrix.m21;
			float m4 = inOutMatrix.m31;
			float m5 = inOutMatrix.m22;
			float m6 = inOutMatrix.m32;
			float m7 = inOutMatrix.m23;
			float m8 = inOutMatrix.m33;
			float m9 = inOutMatrix.m00;
			float m10 = inOutMatrix.m10;
			float m11 = inOutMatrix.m01;
			float m12 = inOutMatrix.m11;
			float m13 = inOutMatrix.m02;
			float m14 = inOutMatrix.m12;
			float m15 = inOutMatrix.m03;
			float m16 = inOutMatrix.m13;
			inOutMatrix.m00 = m9 + translation.x * m2;
			inOutMatrix.m10 = m10 + translation.y * m2;
			inOutMatrix.m01 = m11 + translation.x * m4;
			inOutMatrix.m11 = m12 + translation.y * m4;
			inOutMatrix.m02 = m13 + translation.x * m6;
			inOutMatrix.m12 = m14 + translation.y * m6;
			inOutMatrix.m03 = m15 + translation.x * m8;
			inOutMatrix.m13 = m16 + translation.y * m8;
			inOutMatrix.m20 = translation.z * m2 + m;
			inOutMatrix.m21 = translation.z * m4 + m3;
			inOutMatrix.m22 = translation.z * m6 + m5;
			inOutMatrix.m23 = translation.z * m8 + m7;
		}

		public static global::UnityEngine.Matrix4x4 MultiplyPerspectiveMatrix(global::UnityEngine.Matrix4x4 perspective, global::UnityEngine.Matrix4x4 rhs)
		{
			return new global::UnityEngine.Matrix4x4
			{
				m00 = perspective.m00 * rhs.m00,
				m10 = perspective.m11 * rhs.m10,
				m20 = perspective.m22 * rhs.m20 + perspective.m23 * rhs.m30,
				m30 = -rhs.m20,
				m01 = perspective.m00 * rhs.m01,
				m11 = perspective.m11 * rhs.m11,
				m21 = perspective.m22 * rhs.m21 + perspective.m23 * rhs.m31,
				m31 = -rhs.m21,
				m02 = perspective.m00 * rhs.m02,
				m12 = perspective.m11 * rhs.m12,
				m22 = perspective.m22 * rhs.m22 + perspective.m23 * rhs.m32,
				m32 = -rhs.m22,
				m03 = perspective.m00 * rhs.m03,
				m13 = perspective.m11 * rhs.m13,
				m23 = perspective.m22 * rhs.m23 + perspective.m23 * rhs.m33,
				m33 = -rhs.m23
			};
		}

		private static global::UnityEngine.Matrix4x4 MultiplyOrthoMatrixCentered(global::UnityEngine.Matrix4x4 ortho, global::UnityEngine.Matrix4x4 rhs)
		{
			return new global::UnityEngine.Matrix4x4
			{
				m00 = ortho.m00 * rhs.m00,
				m10 = ortho.m11 * rhs.m10,
				m20 = ortho.m22 * rhs.m20 + ortho.m23 * rhs.m30,
				m30 = rhs.m20,
				m01 = ortho.m00 * rhs.m01,
				m11 = ortho.m11 * rhs.m11,
				m21 = ortho.m22 * rhs.m21 + ortho.m23 * rhs.m31,
				m31 = rhs.m21,
				m02 = ortho.m00 * rhs.m02,
				m12 = ortho.m11 * rhs.m12,
				m22 = ortho.m22 * rhs.m22 + ortho.m23 * rhs.m32,
				m32 = rhs.m22,
				m03 = ortho.m00 * rhs.m03,
				m13 = ortho.m11 * rhs.m13,
				m23 = ortho.m22 * rhs.m23 + ortho.m23 * rhs.m33,
				m33 = rhs.m23
			};
		}

		private static global::UnityEngine.Matrix4x4 MultiplyGenericOrthoMatrix(global::UnityEngine.Matrix4x4 ortho, global::UnityEngine.Matrix4x4 rhs)
		{
			return new global::UnityEngine.Matrix4x4
			{
				m00 = ortho.m00 * rhs.m00 + ortho.m03 * rhs.m30,
				m10 = ortho.m11 * rhs.m10 + rhs.m30 * ortho.m13,
				m20 = ortho.m22 * rhs.m20 + rhs.m30 * ortho.m23,
				m30 = rhs.m20,
				m01 = ortho.m00 * rhs.m01 + ortho.m03 * rhs.m31,
				m11 = rhs.m31 * ortho.m13 + ortho.m11 * rhs.m11,
				m21 = rhs.m31 * ortho.m23 + ortho.m22 * rhs.m21,
				m31 = rhs.m21,
				m02 = ortho.m00 * rhs.m02 + ortho.m03 * rhs.m32,
				m12 = rhs.m32 * ortho.m13 + ortho.m11 * rhs.m12,
				m22 = rhs.m32 * ortho.m23 + ortho.m22 * rhs.m22,
				m32 = rhs.m22,
				m03 = ortho.m00 * rhs.m03 + ortho.m03 * rhs.m33,
				m13 = rhs.m33 * ortho.m13 + ortho.m11 * rhs.m13,
				m23 = rhs.m33 * ortho.m23 + ortho.m22 * rhs.m23,
				m33 = rhs.m23
			};
		}

		public static global::UnityEngine.Matrix4x4 MultiplyOrthoMatrix(global::UnityEngine.Matrix4x4 ortho, global::UnityEngine.Matrix4x4 rhs, bool centered)
		{
			if (centered)
			{
				return MultiplyGenericOrthoMatrix(ortho, rhs);
			}
			return new global::UnityEngine.Matrix4x4
			{
				m00 = ortho.m00 * rhs.m00,
				m10 = ortho.m11 * rhs.m10,
				m20 = ortho.m22 * rhs.m20 + ortho.m23 * rhs.m30,
				m30 = rhs.m20,
				m01 = ortho.m00 * rhs.m01,
				m11 = ortho.m11 * rhs.m11,
				m21 = ortho.m22 * rhs.m21 + ortho.m23 * rhs.m31,
				m31 = rhs.m21,
				m02 = ortho.m00 * rhs.m02,
				m12 = ortho.m11 * rhs.m12,
				m22 = ortho.m22 * rhs.m22 + ortho.m23 * rhs.m32,
				m32 = rhs.m22,
				m03 = ortho.m00 * rhs.m03,
				m13 = ortho.m11 * rhs.m13,
				m23 = ortho.m22 * rhs.m23 + ortho.m23 * rhs.m33,
				m33 = rhs.m23
			};
		}

		public static global::UnityEngine.Matrix4x4 MultiplyProjectionMatrix(global::UnityEngine.Matrix4x4 projMatrix, global::UnityEngine.Matrix4x4 rhs, bool orthoCentered)
		{
			float m4;
			float m5;
			float m6;
			float m7;
			if (orthoCentered)
			{
				float m = rhs.m20;
				float m2 = rhs.m21;
				float m3 = rhs.m22;
				m4 = rhs.m23;
				m5 = m3;
				m6 = m2;
				m7 = m;
			}
			else
			{
				float num = -rhs.m20;
				float num2 = -rhs.m21;
				float num3 = -rhs.m22;
				m4 = -rhs.m23;
				m5 = num3;
				m6 = num2;
				m7 = num;
			}
			return new global::UnityEngine.Matrix4x4
			{
				m00 = projMatrix.m00 * rhs.m00,
				m10 = projMatrix.m11 * rhs.m10,
				m20 = projMatrix.m22 * rhs.m20 + projMatrix.m23 * rhs.m30,
				m30 = m7,
				m01 = projMatrix.m00 * rhs.m01,
				m11 = projMatrix.m11 * rhs.m11,
				m21 = projMatrix.m22 * rhs.m21 + projMatrix.m23 * rhs.m31,
				m31 = m6,
				m02 = projMatrix.m00 * rhs.m02,
				m12 = projMatrix.m11 * rhs.m12,
				m22 = projMatrix.m22 * rhs.m22 + projMatrix.m23 * rhs.m32,
				m32 = m5,
				m03 = projMatrix.m00 * rhs.m03,
				m13 = projMatrix.m11 * rhs.m13,
				m23 = projMatrix.m22 * rhs.m23 + projMatrix.m23 * rhs.m33,
				m33 = m4
			};
		}
	}
}
