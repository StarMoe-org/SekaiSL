using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SRF.Components;
using SRF.Helpers;
using UnityEngine;

namespace SRF.Service
{
	[global::UnityEngine.AddComponentMenu("SRF/Service/Service Manager")]
	public class SRServiceManager : global::SRF.Components.SRAutoSingleton<global::SRF.Service.SRServiceManager>
	{
		private class Service
		{
			public object Object;

			public global::System.Type Type;
		}

		internal class ServiceStub
		{
			public global::System.Func<object> Constructor;

			public global::System.Type InterfaceType;

			public global::System.Func<global::System.Type> Selector;

			public global::System.Type Type;

			public override string ToString()
			{
				string text = InterfaceType.Name + " (";
				if (Type != null)
				{
					global::System.Type type = Type;
					text = ((type is null) ? (text + "Type: " + null) : (text + "Type: " + type.ToString()));
				}
				else
				{
					global::System.Func<global::System.Type> selector = Selector;
					string text2;
					global::System.Func<object> func;
					if (selector != null)
					{
						text2 = "Selector: ";
						func = selector;
					}
					else
					{
						func = Constructor;
						if (func == null)
						{
							return text + ")";
						}
						text2 = "Constructor: ";
					}
					text = text + text2 + func.ToString();
				}
				return text + ")";
			}
		}

		public const bool EnableLogging = false;

		public static int LoadingCount = 0;

		private static readonly global::System.Collections.Generic.List<global::System.Reflection.Assembly> _assemblies = new global::System.Collections.Generic.List<global::System.Reflection.Assembly>(2);

		private readonly global::SRF.SRList<global::SRF.Service.SRServiceManager.Service> _services = new global::SRF.SRList<global::SRF.Service.SRServiceManager.Service>();

		private global::System.Collections.Generic.List<global::SRF.Service.SRServiceManager.ServiceStub> _serviceStubs;

		private static bool _hasQuit;

		public static bool IsLoading => LoadingCount > 0;

		public static void RegisterAssembly<TType>()
		{
			global::System.Reflection.Assembly assembly = typeof(TType).Assembly;
			if (!_assemblies.Contains(assembly))
			{
				_assemblies.Add(assembly);
			}
		}

		public static T GetService<T>() where T : class
		{
			T val2;
			if (GetServiceInternal(typeof(T)) is T val)
			{
				val2 = val;
				if (val2 == null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				if (!_hasQuit)
				{
					object[] array = new object[2]
					{
						typeof(T).Name,
						null
					};
					object obj = _hasQuit;
					if (obj != null)
					{
						array[1] = obj;
						global::UnityEngine.Debug.LogWarning("Service {0} not found. (HasQuit: {1})".Fmt(array));
					}
					else
					{
						array[1] = obj;
						global::UnityEngine.Debug.LogWarning("Service {0} not found. (HasQuit: {1})".Fmt(array));
					}
				}
				val2 = null;
			}
			return val2;
		}

		public static object GetService(global::System.Type t)
		{
			object serviceInternal = GetServiceInternal(t);
			if (serviceInternal == null)
			{
				if (_hasQuit)
				{
					return serviceInternal;
				}
				object[] array = new object[2] { t.Name, null };
				object obj = _hasQuit;
				if (obj != null)
				{
					array[1] = obj;
					global::UnityEngine.Debug.LogWarning(string.Format("Service {0} not found. (HasQuit: {1})", array));
				}
				else
				{
					array[1] = obj;
					global::UnityEngine.Debug.LogWarning(string.Format("Service {0} not found. (HasQuit: {1})", array));
				}
			}
			return serviceInternal;
		}

		private static object GetServiceInternal(global::System.Type t)
		{
			if (_hasQuit)
			{
				return null;
			}
			if (!global::UnityEngine.Application.isPlaying)
			{
				return null;
			}
			global::SRF.SRList<global::SRF.Service.SRServiceManager.Service> services = global::SRF.Components.SRAutoSingleton<global::SRF.Service.SRServiceManager>.Instance._services;
			if (services.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					Service service = services[num];
					if (!t.IsAssignableFrom(service.Type))
					{
						if (num + 1 >= services.Count)
						{
							break;
						}
						num++;
						continue;
					}
					object obj = service.Object;
					if (obj != null)
					{
						return obj;
					}
					UnRegisterService(t);
					break;
				}
			}
			return global::SRF.Components.SRAutoSingleton<global::SRF.Service.SRServiceManager>.Instance.AutoCreateService(t);
		}

		public static bool HasService<T>() where T : class
		{
			return HasService(typeof(T));
		}

		public static bool HasService(global::System.Type t)
		{
			if (!_hasQuit)
			{
				if (!global::UnityEngine.Application.isPlaying)
				{
					return false;
				}
				global::SRF.SRList<global::SRF.Service.SRServiceManager.Service> services = global::SRF.Components.SRAutoSingleton<global::SRF.Service.SRServiceManager>.Instance._services;
				if (services.Count < 1)
				{
					return false;
				}
				int num = 0;
				Service service;
				while (true)
				{
					service = services[num];
					if (t.IsAssignableFrom(service.Type))
					{
						break;
					}
					if (num + 1 < services.Count)
					{
						num++;
						continue;
					}
					return false;
				}
				return service.Object != null;
			}
			return false;
		}

		public static void RegisterService<T>(object service) where T : class
		{
			RegisterService(typeof(T), service);
		}

		private static void RegisterService(global::System.Type t, object service)
		{
			if (_hasQuit)
			{
				return;
			}
			global::System.Exception ex;
			if (HasService(t))
			{
				if (GetServiceInternal(t) == service)
				{
					return;
				}
				ex = new global::System.Exception("Service already registered for type " + t.Name);
			}
			else
			{
				UnRegisterService(t);
				if (t.IsInstanceOfType(service))
				{
					global::SRF.SRList<global::SRF.Service.SRServiceManager.Service> services = global::SRF.Components.SRAutoSingleton<global::SRF.Service.SRServiceManager>.Instance._services;
					Service service2 = new Service();
					service2.Object = service;
					service2.Type = t;
					services.Add(service2);
					return;
				}
				object[] array = new object[2]
				{
					service.GetType(),
					null
				};
				if (t is not null)
				{
					array[1] = t;
					ex = new global::System.ArgumentException("service {0} must be assignable from type {1}".Fmt(array));
				}
				else
				{
					array[1] = t;
					ex = new global::System.ArgumentException("service {0} must be assignable from type {1}".Fmt(array));
				}
			}
			throw ex;
		}

		public static void UnRegisterService<T>() where T : class
		{
			UnRegisterService(typeof(T));
		}

		private static void UnRegisterService(global::System.Type t)
		{
			if (_hasQuit || !global::SRF.Components.SRAutoSingleton<global::SRF.Service.SRServiceManager>.HasInstance || !HasService(t))
			{
				return;
			}
			global::SRF.SRList<global::SRF.Service.SRServiceManager.Service> services = global::SRF.Components.SRAutoSingleton<global::SRF.Service.SRServiceManager>.Instance._services;
			int count = services.Count;
			if (count + -1 < 0)
			{
				return;
			}
			int num = count + -1;
			while (true)
			{
				if (services[num].Type == t)
				{
					services.RemoveAt(num);
				}
				if (num + -1 < 0)
				{
					break;
				}
				num += -1;
			}
		}

		protected override void Awake()
		{
			_hasQuit = false;
			base.Awake();
			UnityEngine.Object.DontDestroyOnLoad(CachedGameObject);
			CachedGameObject.hideFlags = global::UnityEngine.HideFlags.NotEditable;
		}

		protected void UpdateStubs()
		{
			if (_serviceStubs != null)
			{
				return;
			}
			RegisterAssembly<SRServiceManager>();
			_serviceStubs = new global::System.Collections.Generic.List<global::SRF.Service.SRServiceManager.ServiceStub>();
			global::System.Collections.Generic.List<global::System.Type> list = new global::System.Collections.Generic.List<global::System.Type>();
			using (global::System.Collections.Generic.List<global::System.Reflection.Assembly>.Enumerator enumerator = _assemblies.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					try
					{
						list.AddRange(enumerator.Current.GetTypes());
					}
					catch (global::System.Exception exception)
					{
						global::UnityEngine.Debug.LogError($"[SRServiceManager] Error loading assembly {enumerator.Current.FullName}", this);
						global::UnityEngine.Debug.LogException(exception);
					}
				}
			}
			foreach (global::System.Type item in list)
			{
				ScanType(item);
			}
		}

		protected object AutoCreateService(global::System.Type t)
		{
			UpdateStubs();
			object obj;
			using (global::System.Collections.Generic.List<global::SRF.Service.SRServiceManager.ServiceStub>.Enumerator enumerator = _serviceStubs.GetEnumerator())
			{
				while (true)
				{
					if (!enumerator.MoveNext())
					{
						obj = null;
						break;
					}
					ServiceStub current = enumerator.Current;
					if (current.InterfaceType != t)
					{
						continue;
					}
					global::System.Func<object> constructor = current.Constructor;
					if (constructor != null)
					{
						obj = constructor();
					}
					else
					{
						global::System.Type type = current.Type;
						if (type == null)
						{
							type = current.Selector();
						}
						obj = DefaultServiceConstructor(t, type);
					}
					if (!HasService(t))
					{
						RegisterService(t, obj);
					}
					break;
				}
			}
			return obj;
		}

		protected void OnApplicationQuit()
		{
			global::System.Collections.Generic.List<global::System.Reflection.Assembly> assemblies = _assemblies;
			_hasQuit = true;
			int count = assemblies.Count;
			assemblies.Clear();
		}

		private static object DefaultServiceConstructor(global::System.Type serviceIntType, global::System.Type implType)
		{
			if (typeof(global::UnityEngine.MonoBehaviour).IsAssignableFrom(implType))
			{
				return new global::UnityEngine.GameObject("_S_" + serviceIntType.Name).AddComponent(implType);
			}
			if (typeof(global::UnityEngine.ScriptableObject).IsAssignableFrom(implType))
			{
				return global::UnityEngine.ScriptableObject.CreateInstance(implType);
			}
			return global::System.Activator.CreateInstance(implType);
		}

		private void ScanType(global::System.Type type)
		{
			ServiceAttribute attribute = global::SRF.Helpers.SRReflection.GetAttribute<ServiceAttribute>(type);
			if (attribute != null)
			{
				global::System.Collections.Generic.List<global::SRF.Service.SRServiceManager.ServiceStub> serviceStubs = _serviceStubs;
				ServiceStub serviceStub = new ServiceStub();
				serviceStub.Type = type;
				serviceStub.InterfaceType = attribute.ServiceType;
				serviceStubs.Add(serviceStub);
			}
			ScanTypeForConstructors(type, _serviceStubs);
			ScanTypeForSelectors(type, _serviceStubs);
		}

		private static void ScanTypeForSelectors(global::System.Type t, global::System.Collections.Generic.List<global::SRF.Service.SRServiceManager.ServiceStub> stubs)
		{
			global::System.Reflection.MethodInfo[] methods = t.GetMethods(global::System.Reflection.BindingFlags.Static | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic);
			if (methods.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				global::System.Reflection.MethodInfo methodInfo = methods[(nint)num];
				ServiceSelectorAttribute attrib = global::SRF.Helpers.SRReflection.GetAttribute<ServiceSelectorAttribute>(methodInfo);
				if (attrib != null)
				{
					object[] array;
					string format;
					if (methodInfo.ReturnType != typeof(global::System.Type))
					{
						array = new object[2];
						string text = t.Name;
						if (text != null && !(text is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[0] = text;
						string text2 = methodInfo.Name;
						if (text2 != null && !(text2 is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[1] = text2;
						format = "ServiceSelector must have return type of Type ({0}.{1}())";
					}
					else
					{
						if (methodInfo.GetParameters().Length == 0)
						{
							ServiceStub serviceStub = stubs.FirstOrDefault((ServiceStub p) =>
							{
								ServiceSelectorAttribute serviceSelectorAttribute = attrib;
								return p.InterfaceType == serviceSelectorAttribute.ServiceType;
							});
							if (serviceStub == null)
							{
								serviceStub = new ServiceStub();
								serviceStub.InterfaceType = attrib.ServiceType;
								stubs.Add(serviceStub);
							}
							global::System.Delegate obj = global::System.Delegate.CreateDelegate(typeof(global::System.Func<global::System.Type>), methodInfo);
							if (obj is not null)
							{
								if (!(obj is global::System.Func<global::System.Type> selector))
								{
									throw new global::System.InvalidCastException();
								}
								serviceStub.Selector = selector;
								if (!(obj is global::System.Func<global::System.Type>))
								{
									throw new global::System.InvalidCastException();
								}
							}
							else
							{
								serviceStub.Selector = null;
							}
							goto IL_0444;
						}
						array = new object[2];
						string text3 = t.Name;
						if (text3 != null && !(text3 is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[0] = text3;
						string text4 = methodInfo.Name;
						if (text4 != null && !(text4 is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[1] = text4;
						format = "ServiceSelector must have no parameters ({0}.{1}())";
					}
					global::UnityEngine.Debug.LogError(string.Format(format, array));
				}
				IL_0444:
				if (num + 1L >= methods.Length)
				{
					break;
				}
				num++;
			}
		}

		private static void ScanTypeForConstructors(global::System.Type t, global::System.Collections.Generic.List<global::SRF.Service.SRServiceManager.ServiceStub> stubs)
		{
			global::System.Reflection.MethodInfo[] methods = t.GetMethods(global::System.Reflection.BindingFlags.Static | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic);
			if (methods.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				global::System.Reflection.MethodInfo methodInfo = methods[(nint)num];
				ServiceConstructorAttribute attrib = global::SRF.Helpers.SRReflection.GetAttribute<ServiceConstructorAttribute>(methodInfo);
				if (attrib != null)
				{
					object[] array;
					string format;
					if (methodInfo.ReturnType != attrib.ServiceType)
					{
						array = new object[3];
						string text = t.Name;
						if (text != null && !(text is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[0] = text;
						string text2 = methodInfo.Name;
						if (text2 != null && !(text2 is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[1] = text2;
						global::System.Type serviceType = attrib.ServiceType;
						if (serviceType is not null && !(serviceType is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[2] = serviceType;
						format = "ServiceConstructor must have return type of {2} ({0}.{1}())";
					}
					else
					{
						if (methodInfo.GetParameters().Length == 0)
						{
							ServiceStub serviceStub = stubs.FirstOrDefault((ServiceStub p) =>
							{
								ServiceConstructorAttribute serviceConstructorAttribute = attrib;
								return p.InterfaceType == serviceConstructorAttribute.ServiceType;
							});
							if (serviceStub == null)
							{
								serviceStub = new ServiceStub();
								serviceStub.InterfaceType = attrib.ServiceType;
								stubs.Add(serviceStub);
							}
							global::System.Reflection.MethodInfo m = methodInfo;
							serviceStub.Constructor = () => m.Invoke(null, null);
							goto IL_045b;
						}
						array = new object[2];
						string text3 = t.Name;
						if (text3 != null && !(text3 is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[0] = text3;
						string text4 = methodInfo.Name;
						if (text4 != null && !(text4 is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[1] = text4;
						format = "ServiceConstructor must have no parameters ({0}.{1}())";
					}
					global::UnityEngine.Debug.LogError(string.Format(format, array));
				}
				IL_045b:
				if (num + 1L >= methods.Length)
				{
					break;
				}
				num++;
			}
		}

		private static global::System.Reflection.MethodInfo[] GetStaticMethods(global::System.Type t)
		{
			return t.GetMethods(global::System.Reflection.BindingFlags.Static | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic);
		}
	}
}
