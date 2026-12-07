using System;
using System.Collections.Generic;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening.Plugins.Core
{
	internal static class PluginsManager
	{
		private static ITweenPlugin _floatPlugin;

		private static ITweenPlugin _doublePlugin;

		private static ITweenPlugin _intPlugin;

		private static ITweenPlugin _uintPlugin;

		private static ITweenPlugin _longPlugin;

		private static ITweenPlugin _ulongPlugin;

		private static ITweenPlugin _vector2Plugin;

		private static ITweenPlugin _vector3Plugin;

		private static ITweenPlugin _vector4Plugin;

		private static ITweenPlugin _quaternionPlugin;

		private static ITweenPlugin _colorPlugin;

		private static ITweenPlugin _rectPlugin;

		private static ITweenPlugin _rectOffsetPlugin;

		private static ITweenPlugin _stringPlugin;

		private static ITweenPlugin _vector3ArrayPlugin;

		private static ITweenPlugin _color2Plugin;

		private const int _MaxCustomPlugins = 20;

		private static global::System.Collections.Generic.Dictionary<global::System.Type, global::DG.Tweening.Plugins.Core.ITweenPlugin> _customPlugins;

		internal static ABSTweenPlugin<T1, T2, TPlugOptions> GetDefaultPlugin<T1, T2, TPlugOptions>() where TPlugOptions : struct, global::DG.Tweening.Plugins.Options.IPlugOptions
		{
			global::System.Type typeFromHandle = typeof(T1);
			global::System.Type typeFromHandle2 = typeof(T2);
			global::System.Type typeFromHandle3 = typeof(global::UnityEngine.Vector3);
			ITweenPlugin tweenPlugin;
			if ((object)typeFromHandle == typeFromHandle2 && (object)typeFromHandle == typeFromHandle3)
			{
				if (_vector3Plugin == null)
				{
					_vector3Plugin = new global::DG.Tweening.Plugins.Vector3Plugin();
				}
				tweenPlugin = _vector3Plugin;
				if (tweenPlugin != null && tweenPlugin is ABSTweenPlugin<T1, T2, TPlugOptions>)
				{
					return tweenPlugin as ABSTweenPlugin<T1, T2, TPlugOptions>;
				}
			}
			else if ((object)typeFromHandle == typeof(global::UnityEngine.Vector3) && (object)typeFromHandle2 == typeof(global::UnityEngine.Vector3[]))
			{
				if (_vector3ArrayPlugin == null)
				{
					_vector3ArrayPlugin = new global::DG.Tweening.Plugins.Vector3ArrayPlugin();
				}
				tweenPlugin = _vector3ArrayPlugin;
				if (tweenPlugin != null && tweenPlugin is ABSTweenPlugin<T1, T2, TPlugOptions>)
				{
					return tweenPlugin as ABSTweenPlugin<T1, T2, TPlugOptions>;
				}
			}
			else if ((object)typeFromHandle != typeof(global::UnityEngine.Quaternion))
			{
				if ((object)typeFromHandle != typeof(global::UnityEngine.Vector2))
				{
					if ((object)typeFromHandle != typeof(float))
					{
						if ((object)typeFromHandle != typeof(global::UnityEngine.Color))
						{
							if ((object)typeFromHandle != typeof(int))
							{
								if ((object)typeFromHandle != typeof(global::UnityEngine.Vector4))
								{
									if ((object)typeFromHandle != typeof(global::UnityEngine.Rect))
									{
										if ((object)typeFromHandle != typeof(global::UnityEngine.RectOffset))
										{
											if ((object)typeFromHandle != typeof(uint))
											{
												if ((object)typeFromHandle != typeof(string))
												{
													if ((object)typeFromHandle != typeof(global::DG.Tweening.Color2))
													{
														if ((object)typeFromHandle != typeof(long))
														{
															if ((object)typeFromHandle != typeof(ulong))
															{
																if ((object)typeFromHandle != typeof(double))
																{
																	return null;
																}
																if (_doublePlugin == null)
																{
																	_doublePlugin = new global::DG.Tweening.Plugins.DoublePlugin();
																}
																tweenPlugin = _doublePlugin;
																if (tweenPlugin != null && tweenPlugin is ABSTweenPlugin<T1, T2, TPlugOptions>)
																{
																	return tweenPlugin as ABSTweenPlugin<T1, T2, TPlugOptions>;
																}
															}
															else
															{
																if (_ulongPlugin == null)
																{
																	_ulongPlugin = new global::DG.Tweening.Plugins.UlongPlugin();
																}
																tweenPlugin = _ulongPlugin;
																if (tweenPlugin != null && tweenPlugin is ABSTweenPlugin<T1, T2, TPlugOptions>)
																{
																	return tweenPlugin as ABSTweenPlugin<T1, T2, TPlugOptions>;
																}
															}
														}
														else
														{
															if (_longPlugin == null)
															{
																_longPlugin = new global::DG.Tweening.Plugins.LongPlugin();
															}
															tweenPlugin = _longPlugin;
															if (tweenPlugin != null && tweenPlugin is ABSTweenPlugin<T1, T2, TPlugOptions>)
															{
																return tweenPlugin as ABSTweenPlugin<T1, T2, TPlugOptions>;
															}
														}
													}
													else
													{
														if (_color2Plugin == null)
														{
															_color2Plugin = new global::DG.Tweening.Plugins.Color2Plugin();
														}
														tweenPlugin = _color2Plugin;
														if (tweenPlugin != null && tweenPlugin is ABSTweenPlugin<T1, T2, TPlugOptions>)
														{
															return tweenPlugin as ABSTweenPlugin<T1, T2, TPlugOptions>;
														}
													}
												}
												else
												{
													if (_stringPlugin == null)
													{
														_stringPlugin = new global::DG.Tweening.Plugins.StringPlugin();
													}
													tweenPlugin = _stringPlugin;
													if (tweenPlugin != null && tweenPlugin is ABSTweenPlugin<T1, T2, TPlugOptions>)
													{
														return tweenPlugin as ABSTweenPlugin<T1, T2, TPlugOptions>;
													}
												}
											}
											else
											{
												if (_uintPlugin == null)
												{
													_uintPlugin = new global::DG.Tweening.Plugins.UintPlugin();
												}
												tweenPlugin = _uintPlugin;
												if (tweenPlugin != null && tweenPlugin is ABSTweenPlugin<T1, T2, TPlugOptions>)
												{
													return tweenPlugin as ABSTweenPlugin<T1, T2, TPlugOptions>;
												}
											}
										}
										else
										{
											if (_rectOffsetPlugin == null)
											{
												_rectOffsetPlugin = new global::DG.Tweening.Plugins.RectOffsetPlugin();
											}
											tweenPlugin = _rectOffsetPlugin;
											if (tweenPlugin != null && tweenPlugin is ABSTweenPlugin<T1, T2, TPlugOptions>)
											{
												return tweenPlugin as ABSTweenPlugin<T1, T2, TPlugOptions>;
											}
										}
									}
									else
									{
										if (_rectPlugin == null)
										{
											_rectPlugin = new global::DG.Tweening.Plugins.RectPlugin();
										}
										tweenPlugin = _rectPlugin;
										if (tweenPlugin != null && tweenPlugin is ABSTweenPlugin<T1, T2, TPlugOptions>)
										{
											return tweenPlugin as ABSTweenPlugin<T1, T2, TPlugOptions>;
										}
									}
								}
								else
								{
									if (_vector4Plugin == null)
									{
										_vector4Plugin = new global::DG.Tweening.Plugins.Vector4Plugin();
									}
									tweenPlugin = _vector4Plugin;
									if (tweenPlugin != null && tweenPlugin is ABSTweenPlugin<T1, T2, TPlugOptions>)
									{
										return tweenPlugin as ABSTweenPlugin<T1, T2, TPlugOptions>;
									}
								}
							}
							else
							{
								if (_intPlugin == null)
								{
									_intPlugin = new global::DG.Tweening.Plugins.IntPlugin();
								}
								tweenPlugin = _intPlugin;
								if (tweenPlugin != null && tweenPlugin is ABSTweenPlugin<T1, T2, TPlugOptions>)
								{
									return tweenPlugin as ABSTweenPlugin<T1, T2, TPlugOptions>;
								}
							}
						}
						else
						{
							if (_colorPlugin == null)
							{
								_colorPlugin = new global::DG.Tweening.Plugins.ColorPlugin();
							}
							tweenPlugin = _colorPlugin;
							if (tweenPlugin != null && tweenPlugin is ABSTweenPlugin<T1, T2, TPlugOptions>)
							{
								return tweenPlugin as ABSTweenPlugin<T1, T2, TPlugOptions>;
							}
						}
					}
					else if (_floatPlugin == null)
					{
						_floatPlugin = new global::DG.Tweening.Plugins.FloatPlugin();
						tweenPlugin = _floatPlugin;
						if (tweenPlugin != null && tweenPlugin is ABSTweenPlugin<T1, T2, TPlugOptions>)
						{
							return tweenPlugin as ABSTweenPlugin<T1, T2, TPlugOptions>;
						}
					}
					else
					{
						tweenPlugin = _floatPlugin;
						if (tweenPlugin != null && tweenPlugin is ABSTweenPlugin<T1, T2, TPlugOptions>)
						{
							return tweenPlugin as ABSTweenPlugin<T1, T2, TPlugOptions>;
						}
					}
				}
				else
				{
					if (_vector2Plugin == null)
					{
						_vector2Plugin = new global::DG.Tweening.Plugins.Vector2Plugin();
					}
					tweenPlugin = _vector2Plugin;
					if (tweenPlugin != null && tweenPlugin is ABSTweenPlugin<T1, T2, TPlugOptions>)
					{
						return tweenPlugin as ABSTweenPlugin<T1, T2, TPlugOptions>;
					}
				}
			}
			else if ((object)typeFromHandle2 != typeof(global::UnityEngine.Quaternion))
			{
				if (_quaternionPlugin == null)
				{
					_quaternionPlugin = new global::DG.Tweening.Plugins.QuaternionPlugin();
				}
				tweenPlugin = _quaternionPlugin;
				if (tweenPlugin != null && tweenPlugin is ABSTweenPlugin<T1, T2, TPlugOptions>)
				{
					return tweenPlugin as ABSTweenPlugin<T1, T2, TPlugOptions>;
				}
			}
			else
			{
				global::DG.Tweening.Core.Debugger.LogError("Quaternion tweens require a Vector3 endValue");
			}
			return null;
		}

		public static ABSTweenPlugin<T1, T2, TPlugOptions> GetCustomPlugin<TPlugin, T1, T2, TPlugOptions>() where TPlugin : ITweenPlugin, new() where TPlugOptions : struct, global::DG.Tweening.Plugins.Options.IPlugOptions
		{
			//IL_00ee: Expected Obj, but got VT
			//IL_008d: Expected Obj, but got VT
			global::System.Type typeFromHandle = typeof(TPlugin);
			global::System.Collections.Generic.Dictionary<global::System.Type, global::DG.Tweening.Plugins.Core.ITweenPlugin> customPlugins = _customPlugins;
			ITweenPlugin tweenPlugin;
			if (customPlugins != null)
			{
				if (!customPlugins.TryGetValue(typeFromHandle, out var value))
				{
					TPlugin val = new TPlugin();
					_customPlugins.Add(typeFromHandle, val);
					tweenPlugin = val;
				}
				else
				{
					tweenPlugin = value;
				}
			}
			else
			{
				_customPlugins = new global::System.Collections.Generic.Dictionary<global::System.Type, global::DG.Tweening.Plugins.Core.ITweenPlugin>(20);
				TPlugin val = new TPlugin();
				_customPlugins.Add(typeFromHandle, val);
				tweenPlugin = val;
			}
			if (tweenPlugin != null)
			{
				if (!(tweenPlugin is ABSTweenPlugin<T1, T2, TPlugOptions>))
				{
					return null;
				}
				return tweenPlugin as ABSTweenPlugin<T1, T2, TPlugOptions>;
			}
			return null;
		}

		internal static void PurgeAll()
		{
			_floatPlugin = null;
			_intPlugin = null;
			_uintPlugin = null;
			_longPlugin = null;
			_ulongPlugin = null;
			_vector2Plugin = null;
			_vector3Plugin = null;
			_vector4Plugin = null;
			_quaternionPlugin = null;
			_colorPlugin = null;
			_rectPlugin = null;
			_rectOffsetPlugin = null;
			_stringPlugin = null;
			_vector3ArrayPlugin = null;
			_color2Plugin = null;
			_customPlugins?.Clear();
		}
	}
}
