using System;
using System.Collections.Generic;
using System.Reflection;
using SRF.Helpers;
using SRF.Service;
using UnityEngine;

namespace SRF
{
	public abstract class SRMonoBehaviourEx : SRMonoBehaviour
	{
		private struct FieldInfo
		{
			public bool AutoCreate;

			public bool AutoSet;

			public System.Reflection.FieldInfo Field;

			public bool Import;

			public global::System.Type ImportType;
		}

		private static global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Collections.Generic.IList<global::SRF.SRMonoBehaviourEx.FieldInfo>> _checkedFields;

		private static void CheckFields(SRMonoBehaviourEx instance, bool justSet = false)
		{
			if (_checkedFields == null)
			{
				_checkedFields = new global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Collections.Generic.IList<global::SRF.SRMonoBehaviourEx.FieldInfo>>();
			}
			global::System.Type type = instance.GetType();
			global::System.Collections.Generic.IList<global::SRF.SRMonoBehaviourEx.FieldInfo> cache;
			if (_checkedFields.TryGetValue(instance.GetType(), out var value))
			{
				cache = value;
			}
			else
			{
				global::System.Collections.Generic.List<global::SRF.SRMonoBehaviourEx.FieldInfo> list = ScanType(type);
				_checkedFields.Add(type, list);
				cache = list;
			}
			PopulateObject(cache, instance, justSet);
		}

		private static void PopulateObject(global::System.Collections.Generic.IList<global::SRF.SRMonoBehaviourEx.FieldInfo> cache, SRMonoBehaviourEx instance, bool justSet)
		{
			int num = 0;
			FieldInfo fieldInfo;
			while (true)
			{
				if (num >= cache.Count)
				{
					return;
				}
				fieldInfo = cache[num];
				object obj;
				if (global::System.Collections.Generic.EqualityComparer<object>.Default.Equals(fieldInfo.Field.GetValue(instance), null))
				{
					if (!fieldInfo.Import)
					{
						if (fieldInfo.AutoSet)
						{
							global::UnityEngine.Component component = instance.GetComponent(fieldInfo.Field.FieldType);
							if (!global::System.Collections.Generic.EqualityComparer<object>.Default.Equals(component, null))
							{
								obj = component;
								goto IL_0328;
							}
						}
						if (!justSet)
						{
							break;
						}
						goto IL_0441;
					}
					global::System.Type type = ((fieldInfo.ImportType is null) ? fieldInfo.Field.FieldType : fieldInfo.ImportType);
					obj = global::SRF.Service.SRServiceManager.GetService(type);
					if (obj != null)
					{
						goto IL_0328;
					}
					global::UnityEngine.Debug.LogWarning(string.Format("Field {0} import failed (Type {1})", new object[2]
					{
						fieldInfo.Field.Name,
						type
					}));
				}
				IL_0441:
				num++;
				continue;
				IL_0328:
				fieldInfo.Field.SetValue(instance, obj);
				goto IL_0441;
			}
			if (fieldInfo.AutoCreate)
			{
				global::UnityEngine.Component value = instance.CachedGameObject.AddComponent(fieldInfo.Field.FieldType);
				fieldInfo.Field.SetValue(instance, value);
			}
			object[] array = new object[1];
			string text = fieldInfo.Field.Name;
			if (text != null)
			{
				array[0] = text;
				throw new global::UnityEngine.UnassignedReferenceException("Field {0} is unassigned, but marked with RequiredFieldAttribute".Fmt(array));
			}
			array[0] = text;
			throw new global::UnityEngine.UnassignedReferenceException("Field {0} is unassigned, but marked with RequiredFieldAttribute".Fmt(array));
		}

		private static global::System.Collections.Generic.List<global::SRF.SRMonoBehaviourEx.FieldInfo> ScanType(global::System.Type t)
		{
			global::System.Collections.Generic.List<global::SRF.SRMonoBehaviourEx.FieldInfo> list = new global::System.Collections.Generic.List<global::SRF.SRMonoBehaviourEx.FieldInfo>();
			RequiredFieldAttribute attribute = global::SRF.Helpers.SRReflection.GetAttribute<RequiredFieldAttribute>(t);
			System.Reflection.FieldInfo[] fields = t.GetFields(global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic);
			if (fields.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					System.Reflection.FieldInfo fieldInfo = fields[(nint)num];
					RequiredFieldAttribute attribute2 = global::SRF.Helpers.SRReflection.GetAttribute<RequiredFieldAttribute>(fieldInfo);
					ImportAttribute attribute3 = global::SRF.Helpers.SRReflection.GetAttribute<ImportAttribute>(fieldInfo);
					if (attribute != null || attribute2 != null || attribute3 != null)
					{
						global::System.Type importType;
						bool autoCreate;
						bool autoSet;
						bool import;
						if (attribute3 != null)
						{
							importType = attribute3.Service;
							autoCreate = false;
							autoSet = false;
							System.Reflection.FieldInfo fieldInfo2 = fieldInfo;
							import = true;
						}
						else
						{
							if (attribute2 != null)
							{
								autoSet = attribute2.AutoSearch;
								autoCreate = attribute2.AutoCreate;
							}
							else
							{
								autoSet = attribute.AutoSearch;
								autoCreate = attribute.AutoCreate;
							}
							System.Reflection.FieldInfo fieldInfo2 = fieldInfo;
							import = false;
							importType = null;
						}
						list.Add(new FieldInfo
						{
							AutoCreate = autoCreate,
							AutoSet = autoSet,
							Field = fieldInfo,
							Import = import,
							ImportType = importType
						});
					}
					if (num + 1L >= fields.Length)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return list;
		}

		protected virtual void Awake()
		{
			CheckFields(this);
		}

		protected virtual void Start()
		{
		}

		protected virtual void Update()
		{
		}

		protected virtual void FixedUpdate()
		{
		}

		protected virtual void OnEnable()
		{
		}

		protected virtual void OnDisable()
		{
		}

		protected virtual void OnDestroy()
		{
		}
	}
}
