using System;
using System.Collections.Generic;
using System.IO;
using CP;
using ReSekai.Decompiler;
using UnityEngine;

public class CloneCreater : global::UnityEngine.MonoBehaviour
{
	[global::UnityEngine.SerializeField]
	private global::UnityEngine.GameObject obj;

	[global::UnityEngine.SerializeField]
	private global::UnityEngine.GameObject[] parents;

	[global::UnityEngine.SerializeField]
	private int[] nums;

	private float angle;

	private float len;

	private global::UnityEngine.Vector3 prevPos;

	private global::UnityEngine.Ray ray;

	private global::UnityEngine.RaycastHit hit;

	private float lenmargine = 2f;

	private float anglemargine = 2f;

	private void Start()
	{
		foreach (global::UnityEngine.Vector3 item in LoadPositionCSV("PenlightMap"))
		{
			global::CP.GameObjectUtility.Instantiate(obj, transform).transform.localPosition = item;
		}
	}

	private void Update()
	{
	}

	private void CreateObject(int num, global::UnityEngine.Transform parent)
	{
		global::System.IO.StreamWriter streamWriter = new global::System.IO.FileInfo(global::UnityEngine.Application.dataPath + "PenlightMap.csv").AppendText();
		float num2 = lenmargine;
		float num3 = 9f;
		float sine = default;
		float cosine = default;
		while (true)
		{
			float num4 = 0f;
			while (true)
			{
				float num5 = UnityEngine.Random.Range(-0.3f, 0.3f);
				global::ReSekai.Decompiler.NativeImports.sincosf((num4 + anglemargine * UnityEngine.Random.Range(-0.3f, 0.3f)) * ((float)3.141592653589793 / 180f), ref sine, ref cosine);
				float x = global::UnityEngine.Vector3.up.x;
				float y = global::UnityEngine.Vector3.up.y;
				float z = global::UnityEngine.Vector3.up.z;
				ray.origin = new global::UnityEngine.Vector3
				{
					x = (num3 + num2 * num5) * cosine,
					y = -1f,
					z = (num3 + num2 * num5) * sine
				};
				ray.direction = global::UnityEngine.Vector3.up;
				if (global::UnityEngine.Physics.Raycast(ray, out hit, float.PositiveInfinity))
				{
					float x2 = prevPos.x;
					float y2 = prevPos.y;
					float z2 = prevPos.z;
					global::UnityEngine.Vector3 point = hit.point;
					if (!((float)global::System.Math.Sqrt((z2 - point.z) * (z2 - point.z) + ((x2 - point.x) * (x2 - point.x) + (y2 - point.y) * (y2 - point.y))) < 1f))
					{
						global::CP.GameObjectUtility.Instantiate(obj, parent).transform.localPosition = hit.point;
						prevPos = hit.point;
						streamWriter.WriteLine(prevPos.x + "," + prevPos.y + "," + prevPos.z + ",");
					}
				}
				num2 = lenmargine;
				float num6 = anglemargine;
				if (!(num4 + (num6 - num3 * 0.02f) <= 360f))
				{
					break;
				}
				num4 += num6 - num3 * 0.02f;
			}
			if (!(num3 + num2 <= 50f))
			{
				break;
			}
			num3 += num2;
		}
		streamWriter.Close();
	}

	private global::System.Collections.Generic.List<global::UnityEngine.Vector3> LoadPositionCSV(string path)
	{
		global::System.Collections.Generic.List<global::UnityEngine.Vector3> list = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
		global::System.IO.StringReader stringReader = new global::System.IO.StringReader((global::UnityEngine.Resources.Load(path) as global::UnityEngine.TextAsset).text);
		if ((uint)stringReader.Peek() >> 31 << 31 == 0)
		{
			do
			{
				string[] array = stringReader.ReadLine().Split(',');
				float x = float.Parse(array[0]);
				float y = float.Parse(array[1]);
				float z = float.Parse(array[2]);
				list.Add(new global::UnityEngine.Vector3
				{
					x = x,
					y = y,
					z = z
				});
			}
			while ((uint)stringReader.Peek() >> 31 << 31 == 0);
			return list;
		}
		return list;
	}
}
