using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml.Serialization;
using dnlib.DotNet;
using HarmonyLib;
using TinyJson;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace UnityModManagerNet
{
	// Token: 0x02000008 RID: 8
	public class UnityModManager
	{
		/// <summary>
		/// Contains version of UnityEngine
		/// </summary>
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00002E63 File Offset: 0x00001063
		// (set) Token: 0x06000011 RID: 17 RVA: 0x00002E6A File Offset: 0x0000106A
		public static Version unityVersion { get; private set; }

		/// <summary>
		/// Contains version of a game, if configured [0.15.0]
		/// </summary>
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00002E72 File Offset: 0x00001072
		// (set) Token: 0x06000013 RID: 19 RVA: 0x00002E79 File Offset: 0x00001079
		public static Version gameVersion { get; private set; } = new Version();

		/// <summary>
		/// Contains version of UMM
		/// </summary>
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00002E81 File Offset: 0x00001081
		// (set) Token: 0x06000015 RID: 21 RVA: 0x00002E88 File Offset: 0x00001088
		public static Version version { get; private set; } = typeof(UnityModManager).Assembly.GetName().Version;

		/// <summary>
		/// Path to Mods folder
		/// </summary>
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002E90 File Offset: 0x00001090
		// (set) Token: 0x06000017 RID: 23 RVA: 0x00002E97 File Offset: 0x00001097
		public static string modsPath { get; private set; }

		/// <summary>
		/// [0.26.0]
		/// </summary>
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000018 RID: 24 RVA: 0x00002EA0 File Offset: 0x000010A0
		// (remove) Token: 0x06000019 RID: 25 RVA: 0x00002ED4 File Offset: 0x000010D4
		public static event UnityModManager.ToggleModsListen toggleModsListen;

		/// <summary>
		/// Does the OnSessionStart support [0.27.0]
		/// </summary>
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002F07 File Offset: 0x00001107
		public static bool IsSupportOnSessionStart
		{
			get
			{
				return !string.IsNullOrEmpty(UnityModManager.Config.SessionStartPoint);
			}
		}

		/// <summary>
		/// Does the OnSessionStop support [0.27.0]
		/// </summary>
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00002F1B File Offset: 0x0000111B
		public static bool IsSupportOnSessionStop
		{
			get
			{
				return !string.IsNullOrEmpty(UnityModManager.Config.SessionStopPoint);
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002F2F File Offset: 0x0000112F
		// (set) Token: 0x0600001D RID: 29 RVA: 0x00002F36 File Offset: 0x00001136
		internal static UnityModManager.Param Params { get; set; } = new UnityModManager.Param();

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002F3E File Offset: 0x0000113E
		// (set) Token: 0x0600001F RID: 31 RVA: 0x00002F45 File Offset: 0x00001145
		internal static UnityModManager.InstallerParam InstallerParams { get; set; } = new UnityModManager.InstallerParam();

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002F4D File Offset: 0x0000114D
		// (set) Token: 0x06000021 RID: 33 RVA: 0x00002F54 File Offset: 0x00001154
		internal static UnityModManager.GameInfo Config { get; set; } = new UnityModManager.GameInfo();

		// Token: 0x06000022 RID: 34 RVA: 0x00002F5C File Offset: 0x0000115C
		public static void Main()
		{
			AppDomain currentDomain = AppDomain.CurrentDomain;
			AssemblyLoadEventHandler assemblyLoadEventHandler;
			if ((assemblyLoadEventHandler = UnityModManager.<>O.<0>__OnLoad) == null)
			{
				assemblyLoadEventHandler = (UnityModManager.<>O.<0>__OnLoad = new AssemblyLoadEventHandler(UnityModManager.OnLoad));
			}
			currentDomain.AssemblyLoad += assemblyLoadEventHandler;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002F84 File Offset: 0x00001184
		private static void OnLoad(object sender, AssemblyLoadEventArgs args)
		{
			string name = args.LoadedAssembly.GetName().Name;
			if (name == "Assembly-CSharp" || name == "GH.Runtime" || name == "AtomGame" || name == "Game")
			{
				AppDomain currentDomain = AppDomain.CurrentDomain;
				AssemblyLoadEventHandler assemblyLoadEventHandler;
				if ((assemblyLoadEventHandler = UnityModManager.<>O.<0>__OnLoad) == null)
				{
					assemblyLoadEventHandler = (UnityModManager.<>O.<0>__OnLoad = new AssemblyLoadEventHandler(UnityModManager.OnLoad));
				}
				currentDomain.AssemblyLoad -= assemblyLoadEventHandler;
				Injector.Run(true);
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00003004 File Offset: 0x00001204
		public static bool Initialize()
		{
			if (UnityModManager.initialized)
			{
				return true;
			}
			UnityModManager.initialized = true;
			UnityModManager.Logger.Clear();
			UnityModManager.Logger.Log("Initialize.");
			UnityModManager.Logger.Log(string.Format("Version: {0}.", UnityModManager.version));
			try
			{
				UnityModManager.Logger.Log(string.Format("OS: {0} {1}.", Environment.OSVersion, Environment.GetEnvironmentVariable("PROCESSOR_ARCHITECTURE")));
				UnityModManager.Logger.Log(string.Format("Net Framework: {0}.", Environment.Version));
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
			UnityModManager.unityVersion = UnityModManager.ParseVersion(Application.unityVersion);
			UnityModManager.Logger.Log(string.Format("Unity Engine: {0}.", UnityModManager.unityVersion));
			if (!Assembly.GetExecutingAssembly().Location.Contains(string.Format("Managed{0}UnityModManager", Path.DirectorySeparatorChar)))
			{
				UnityModManager.Logger.Error("Duplicate files found " + Assembly.GetExecutingAssembly().Location + ". The UnityModManager folder must be located only in \\Game\\*Data\\Managed\\ directory. This folder is created automatically after installation via UnityModManager.exe.");
			}
			UnityModManager.Config = UnityModManager.GameInfo.Load();
			if (UnityModManager.Config == null)
			{
				return false;
			}
			UnityModManager.Logger.Log("Game: " + UnityModManager.Config.Name + ".");
			UnityModManager.Logger.NativeLog(string.Format("IsSupportOnSessionStart: {0}.", UnityModManager.IsSupportOnSessionStart));
			UnityModManager.Logger.NativeLog(string.Format("IsSupportOnSessionStop: {0}.", UnityModManager.IsSupportOnSessionStop));
			UnityModManager.Params = UnityModManager.Param.Load();
			UnityModManager.InstallerParams = UnityModManager.InstallerParam.Load();
			UnityModManager.modsPath = Path.Combine(Environment.CurrentDirectory, UnityModManager.Config.ModsDirectory);
			if (!Directory.Exists(UnityModManager.modsPath))
			{
				string text = Path.Combine(Path.GetDirectoryName(Environment.CurrentDirectory), UnityModManager.Config.ModsDirectory);
				if (Directory.Exists(text))
				{
					UnityModManager.modsPath = text;
				}
				else
				{
					Directory.CreateDirectory(UnityModManager.modsPath);
				}
			}
			UnityModManager.Logger.Log("Mods path: " + UnityModManager.modsPath + ".");
			UnityModManager.OldModsPath = UnityModManager.modsPath;
			KeyBinding.Initialize();
			AppDomain currentDomain = AppDomain.CurrentDomain;
			ResolveEventHandler resolveEventHandler;
			if ((resolveEventHandler = UnityModManager.<>O.<1>__CurrentDomain_AssemblyResolve) == null)
			{
				resolveEventHandler = (UnityModManager.<>O.<1>__CurrentDomain_AssemblyResolve = new ResolveEventHandler(UnityModManager.CurrentDomain_AssemblyResolve));
			}
			currentDomain.AssemblyResolve += resolveEventHandler;
			return true;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00003214 File Offset: 0x00001414
		private static Assembly CurrentDomain_AssemblyResolve(object sender, ResolveEventArgs args)
		{
			Assembly assembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault<Assembly>((Assembly a) => a.FullName == args.Name);
			if (assembly != null)
			{
				return assembly;
			}
			string text = null;
			if (args.Name.StartsWith("0Harmony12"))
			{
				text = "0Harmony12.dll";
			}
			else if (args.Name.StartsWith("0Harmony, Version=1.") || args.Name.StartsWith("0Harmony-1.2"))
			{
				text = "0Harmony-1.2.dll";
			}
			else if (args.Name.StartsWith("0Harmony, Version=2."))
			{
				text = "0Harmony.dll";
			}
			if (text != null)
			{
				string text2 = Path.Combine(Path.GetDirectoryName(typeof(UnityModManager).Assembly.Location), text);
				if (File.Exists(text2))
				{
					try
					{
						return Assembly.LoadFile(text2);
					}
					catch (Exception ex)
					{
						UnityModManager.Logger.Error(ex.ToString());
					}
				}
			}
			return null;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00003318 File Offset: 0x00001518
		public static void Start()
		{
			if (UnityModManager.started)
			{
				return;
			}
			try
			{
				UnityModManager._Start();
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				UnityModManager.OpenUnityFileLog();
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00003354 File Offset: 0x00001554
		private static void _Start()
		{
			if (!UnityModManager.Initialize())
			{
				UnityModManager.Logger.Log("Cancel start due to an error.");
				UnityModManager.OpenUnityFileLog();
				return;
			}
			UnityModManager.Logger.Log("Starting.");
			UnityModManager.started = true;
			UnityModManager.ParseGameVersion();
			UnityModManager.GameScripts.Init();
			UnityModManager.GameScripts.OnBeforeLoadMods();
			if (Directory.Exists(UnityModManager.modsPath))
			{
				UnityModManager.Logger.Log("Parsing mods.");
				Dictionary<string, UnityModManager.ModEntry> dictionary = new Dictionary<string, UnityModManager.ModEntry>();
				int num = 0;
				foreach (string text in Directory.GetDirectories(UnityModManager.modsPath))
				{
					string text2 = Path.Combine(text, UnityModManager.Config.ModInfo);
					if (!File.Exists(text2))
					{
						text2 = Path.Combine(text, UnityModManager.Config.ModInfo.ToLower());
					}
					if (File.Exists(text2))
					{
						num++;
						UnityModManager.Logger.Log("Reading file '" + text2 + "'.");
						UnityModManager.ModEntry modEntry;
						try
						{
							UnityModManager.ModInfo modInfo = File.ReadAllText(text2).FromJson<UnityModManager.ModInfo>();
							if (string.IsNullOrEmpty(modInfo.Id))
							{
								UnityModManager.Logger.Error("Id is null.");
								goto IL_02F6;
							}
							if (dictionary.ContainsKey(modInfo.Id))
							{
								UnityModManager.Logger.Error("Id '" + modInfo.Id + "' already uses another mod.");
								goto IL_02F6;
							}
							if (string.IsNullOrEmpty(modInfo.AssemblyName) && File.Exists(Path.Combine(text, modInfo.Id + ".dll")))
							{
								modInfo.AssemblyName = modInfo.Id + ".dll";
							}
							modEntry = new UnityModManager.ModEntry(modInfo, text + Path.DirectorySeparatorChar.ToString());
							dictionary.Add(modInfo.Id, modEntry);
						}
						catch (Exception ex)
						{
							UnityModManager.Logger.Error("Error parsing file '" + text2 + "'.");
							Debug.LogException(ex);
							goto IL_02F6;
						}
						string text3 = Path.Combine(text, "TextureReplacer");
						if (Directory.Exists(text3))
						{
							foreach (string text4 in Directory.GetDirectories(text3))
							{
								try
								{
									string text5 = Path.Combine(text4, "skin.json");
									UnityModManager.TextureReplacer.Skin skin;
									if (File.Exists(text5))
									{
										skin = File.ReadAllText(text5).FromJson<UnityModManager.TextureReplacer.Skin>();
									}
									else
									{
										skin = new UnityModManager.TextureReplacer.Skin
										{
											Name = new DirectoryInfo(text4).Name
										};
									}
									skin.modEntry = modEntry;
									skin.textures = new Dictionary<string, UnityModManager.TextureReplacer.Skin.texture>();
									modEntry.Skins.Add(skin);
									foreach (string text6 in Directory.GetFiles(text4))
									{
										if (!text6.EndsWith("skin.json"))
										{
											if (text6.EndsWith(".png") || text6.EndsWith(".jpg"))
											{
												skin.textures[Path.GetFileNameWithoutExtension(text6)] = new UnityModManager.TextureReplacer.Skin.texture
												{
													Path = text6
												};
											}
											else
											{
												UnityModManager.Logger.Log("Unsupported file format for '" + text6 + "'.");
											}
										}
									}
								}
								catch (Exception ex2)
								{
									UnityModManager.Logger.Error("Error");
									Debug.LogException(ex2);
								}
							}
						}
					}
					IL_02F6:;
				}
				if (dictionary.Count > 0)
				{
					UnityModManager.Logger.Log("Sorting mods.");
					UnityModManager.TopoSort(dictionary);
					UnityModManager.Params.ReadModParams();
					UnityModManager.Logger.Log("Loading mods.");
					foreach (UnityModManager.ModEntry modEntry2 in UnityModManager.modEntries)
					{
						if (!modEntry2.Enabled)
						{
							modEntry2.Logger.Log("To skip (disabled).");
						}
						else
						{
							modEntry2.Active = true;
						}
					}
				}
				UnityModManager.Logger.Log(string.Format("Finish. Successful loaded {0}/{1} mods.", UnityModManager.modEntries.Count<UnityModManager.ModEntry>((UnityModManager.ModEntry x) => !x.ErrorOnLoading), num).ToUpper());
				Console.WriteLine();
				IEnumerable<Assembly> enumerable = from x in AppDomain.CurrentDomain.GetAssemblies()
					where x.ManifestModule.Name == "UnityModManager.dll"
					select x;
				if (enumerable.Count<Assembly>() > 1)
				{
					UnityModManager.Logger.Error("Detected extra copies of UMM.");
					foreach (Assembly assembly in enumerable)
					{
						UnityModManager.Logger.Log("- " + assembly.CodeBase);
					}
					Console.WriteLine();
				}
				Console.WriteLine();
			}
			else
			{
				UnityModManager.Logger.Log("Directory '" + UnityModManager.modsPath + "' not exists.");
			}
			UnityModManager.GameScripts.OnAfterLoadMods();
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00003818 File Offset: 0x00001A18
		internal static void ApplySkins()
		{
			if (UnityModManager.unityVersion < UnityModManager.VER_2018_2)
			{
				return;
			}
			UnityModManager.Logger.Log("Replacing textures.");
			Material[] array = Resources.FindObjectsOfTypeAll<Material>();
			foreach (UnityModManager.TextureReplacer.Skin skin in UnityModManager.allSkins)
			{
				if (skin.Conditions.IsEmpty)
				{
					foreach (Material material in array)
					{
						UnityModManager.texturePropertyNames.Clear();
						UnityModManager.GetTexturePropertyNames.Invoke(material, new object[] { UnityModManager.texturePropertyNames });
						foreach (string text in UnityModManager.texturePropertyNames)
						{
							Texture texture = material.GetTexture(text);
							if (texture && !string.IsNullOrEmpty(texture.name))
							{
								Texture2D texture2D = texture as Texture2D;
								if (texture2D != null)
								{
									foreach (KeyValuePair<string, UnityModManager.TextureReplacer.Skin.texture> keyValuePair in skin.textures)
									{
										if (texture.name == keyValuePair.Key)
										{
											material.SetTexture(text, keyValuePair.Value.Texture);
											UnityModManager.Logger.Log(string.Concat(new string[] { "Replaced texture '", texture.name, "' in material '", material.name, "'." }));
											if (!keyValuePair.Value.Previous)
											{
												keyValuePair.Value.Previous = texture2D;
												break;
											}
											break;
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00003A4C File Offset: 0x00001C4C
		private static void ParseGameVersion()
		{
			if (string.IsNullOrEmpty(UnityModManager.Config.GameVersionPoint))
			{
				return;
			}
			try
			{
				UnityModManager.Logger.Log("Start parsing game version.");
				object obj = UnityModManager.TryGetValueFromDllPoint(UnityModManager.Config.GameVersionPoint);
				string text = ((obj != null) ? obj.ToString() : null);
				if (text != null)
				{
					UnityModManager.Logger.Log("Found game version string: '" + text + "'.");
					UnityModManager.gameVersion = UnityModManager.ParseVersion(text);
					UnityModManager.Logger.Log(string.Format("Game version detected as '{0}'.", UnityModManager.gameVersion));
				}
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				UnityModManager.OpenUnityFileLog();
			}
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00003AEC File Offset: 0x00001CEC
		private static object TryGetValueFromDllPoint(string point)
		{
			Match match = new Regex("^\\[(.+\\.dll)\\](\\w+)((?:\\.\\w+(?:\\(\\))?)+)$", RegexOptions.IgnoreCase).Match(point);
			if (!match.Success)
			{
				UnityModManager.Logger.Error("Malformed DLL point: '" + point + "'");
				return null;
			}
			string value = match.Groups[1].Value;
			string text = match.Groups[2].Value;
			string[] array = match.Groups[3].Value.Trim(new char[] { '.' }).Split(new char[] { '.' });
			Assembly assembly = Assembly.Load(value);
			if (assembly == null)
			{
				UnityModManager.Logger.Error("File '" + value + "' not found.");
				return null;
			}
			Type type = assembly.GetType(text);
			int i;
			for (i = 0; i < array.Length; i++)
			{
				string text2 = array[i];
				if (text2.EndsWith("()"))
				{
					break;
				}
				text = text + "." + text2;
				Type type2 = assembly.GetType(text);
				if (type2 != null)
				{
					type = type2;
				}
				else if (type != null)
				{
					break;
				}
			}
			if (type == null)
			{
				UnityModManager.Logger.Error("No class found at '" + text + "'");
				return null;
			}
			if (i == array.Length)
			{
				UnityModManager.Logger.Error("Could not provide a value because '" + text + "' is a type");
				return null;
			}
			object obj = null;
			int num = i;
			while (i < array.Length)
			{
				string text3 = array[i];
				if (text3.EndsWith("()"))
				{
					text3 = text3.Substring(0, text3.Length - 2);
				}
				if (!UnityModManager.GetValueFromMember(type, ref obj, text3, i == num))
				{
					return null;
				}
				if (obj == null)
				{
					UnityModManager.Logger.Error(string.Concat(new string[] { "'", type.FullName, ".", text3, "' returned null" }));
					return null;
				}
				type = obj.GetType();
				i++;
			}
			return obj;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00003CD4 File Offset: 0x00001ED4
		private static bool GetValueFromMember(Type cls, ref object instance, string name, bool _static)
		{
			BindingFlags bindingFlags = BindingFlags.Public | BindingFlags.NonPublic | (_static ? BindingFlags.Static : (BindingFlags.Instance | BindingFlags.FlattenHierarchy));
			FieldInfo field = cls.GetField(name, bindingFlags);
			if (field != null)
			{
				instance = field.GetValue(instance);
				return true;
			}
			PropertyInfo property = cls.GetProperty(name, bindingFlags);
			if (property != null)
			{
				instance = property.GetValue(instance, null);
				return true;
			}
			MethodInfo method = cls.GetMethod(name, bindingFlags, null, Type.EmptyTypes, null);
			if (method != null)
			{
				instance = method.Invoke(instance, null);
				return true;
			}
			UnityModManager.Logger.Error(string.Concat(new string[]
			{
				"Class '",
				cls.FullName,
				"' does not have a ",
				_static ? "static" : "non-static",
				" member '",
				name,
				"'"
			}));
			return false;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00003D90 File Offset: 0x00001F90
		private static void DFS(string id, Dictionary<string, UnityModManager.ModEntry> mods)
		{
			if (UnityModManager.modEntries.Any<UnityModManager.ModEntry>((UnityModManager.ModEntry m) => m.Info.Id == id))
			{
				return;
			}
			foreach (string text in mods[id].Requirements.Keys)
			{
				if (mods.ContainsKey(text))
				{
					UnityModManager.DFS(text, mods);
				}
			}
			foreach (string text2 in mods[id].LoadAfter)
			{
				if (mods.ContainsKey(text2))
				{
					UnityModManager.DFS(text2, mods);
				}
			}
			UnityModManager.modEntries.Add(mods[id]);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00003E94 File Offset: 0x00002094
		private static void TopoSort(Dictionary<string, UnityModManager.ModEntry> mods)
		{
			foreach (string text in mods.Keys)
			{
				UnityModManager.DFS(text, mods);
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00003EE8 File Offset: 0x000020E8
		public static UnityModManager.ModEntry FindMod(string id)
		{
			return UnityModManager.modEntries.FirstOrDefault<UnityModManager.ModEntry>((UnityModManager.ModEntry x) => x.Info.Id == id);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00003F18 File Offset: 0x00002118
		public static Version GetVersion()
		{
			return UnityModManager.version;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00003F20 File Offset: 0x00002120
		public static void SaveSettingsAndParams()
		{
			UnityModManager.Params.Save();
			foreach (UnityModManager.ModEntry modEntry in UnityModManager.modEntries)
			{
				if (modEntry.Active && modEntry.OnSaveGUI != null)
				{
					try
					{
						modEntry.OnSaveGUI(modEntry);
					}
					catch (Exception ex)
					{
						modEntry.Logger.LogException("OnSaveGUI", ex);
					}
				}
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00003FB4 File Offset: 0x000021B4
		private static void CheckModUpdates()
		{
			UnityModManager.Logger.Log("Checking updates.");
			if (!UnityModManager.HasNetworkConnection())
			{
				UnityModManager.Logger.Log("No network connection or firewall blocked.");
				return;
			}
			UnityModManager.Params.LastUpdateCheck = DateTime.Now;
			HashSet<string> hashSet = new HashSet<string>();
			HashSet<string> hashSet2 = new HashSet<string>();
			foreach (UnityModManager.ModEntry modEntry in UnityModManager.modEntries)
			{
				if (!string.IsNullOrEmpty(modEntry.Info.Repository))
				{
					hashSet.Add(modEntry.Info.Repository);
				}
				string text;
				string text2;
				if (!string.IsNullOrEmpty(modEntry.Info.HomePage) && UnityModManager.ParseNexusUrl(modEntry.Info.HomePage, out text, out text2))
				{
					hashSet2.Add(modEntry.Info.HomePage);
				}
			}
			if (hashSet.Count > 0)
			{
				foreach (string text3 in hashSet)
				{
					if (UnityModManager.unityVersion < new Version(5, 4))
					{
						MonoBehaviour instance = UnityModManager.UI.Instance;
						string text4 = text3;
						UnityAction<string, string> unityAction;
						if ((unityAction = UnityModManager.<>O.<2>__ParseRepository) == null)
						{
							unityAction = (UnityModManager.<>O.<2>__ParseRepository = new UnityAction<string, string>(UnityModManager.ParseRepository));
						}
						instance.StartCoroutine(UnityModManager.DownloadString_5_3(text4, unityAction));
					}
					else
					{
						MonoBehaviour instance2 = UnityModManager.UI.Instance;
						string text5 = text3;
						UnityAction<string, string> unityAction2;
						if ((unityAction2 = UnityModManager.<>O.<2>__ParseRepository) == null)
						{
							unityAction2 = (UnityModManager.<>O.<2>__ParseRepository = new UnityAction<string, string>(UnityModManager.ParseRepository));
						}
						instance2.StartCoroutine(UnityModManager.DownloadString(text5, unityAction2));
					}
				}
			}
			if (hashSet2.Count > 0)
			{
				foreach (string text6 in hashSet2)
				{
					if (UnityModManager.unityVersion >= new Version(5, 4))
					{
						MonoBehaviour instance3 = UnityModManager.UI.Instance;
						string text7 = text6;
						UnityAction<string, string> unityAction3;
						if ((unityAction3 = UnityModManager.<>O.<3>__ParseNexus) == null)
						{
							unityAction3 = (UnityModManager.<>O.<3>__ParseNexus = new UnityAction<string, string>(UnityModManager.ParseNexus));
						}
						instance3.StartCoroutine(UnityModManager.DownloadString(text7, unityAction3));
					}
				}
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000041CC File Offset: 0x000023CC
		private static void ParseRepository(string json, string url)
		{
			if (string.IsNullOrEmpty(json))
			{
				return;
			}
			try
			{
				UnityModManager.Repository repository = json.FromJson<UnityModManager.Repository>();
				if (repository != null && repository.Releases != null && repository.Releases.Length != 0)
				{
					foreach (UnityModManager.Repository.Release release in repository.Releases)
					{
						if (!string.IsNullOrEmpty(release.Id) && !string.IsNullOrEmpty(release.Version))
						{
							UnityModManager.ModEntry modEntry = UnityModManager.FindMod(release.Id);
							if (modEntry != null)
							{
								Version version = UnityModManager.ParseVersion(release.Version);
								if (modEntry.Version < version && (modEntry.NewestVersion == null || modEntry.NewestVersion < version))
								{
									modEntry.NewestVersion = version;
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				UnityModManager.Logger.Log(string.Format("Error checking mod updates on '{0}'.", url));
				UnityModManager.Logger.Log(ex.Message);
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x000042C0 File Offset: 0x000024C0
		private static void ParseNexus(string json, string url)
		{
			if (string.IsNullOrEmpty(json))
			{
				return;
			}
			try
			{
				UnityModManager.NexusModInfo nexusModInfo = json.FromJson<UnityModManager.NexusModInfo>();
				if (nexusModInfo != null && !string.IsNullOrEmpty(nexusModInfo.version))
				{
					UnityModManager.ModEntry modEntry = UnityModManager.modEntries.Find((UnityModManager.ModEntry x) => x.Info.HomePage == url);
					if (modEntry != null)
					{
						Version version = UnityModManager.ParseVersion(nexusModInfo.version);
						if (modEntry.Version < version && (modEntry.NewestVersion == null || modEntry.NewestVersion < version))
						{
							modEntry.NewestVersion = version;
						}
					}
				}
			}
			catch (Exception ex)
			{
				UnityModManager.Logger.Log(string.Format("Error checking mod updates on '{0}'.", url));
				UnityModManager.Logger.Log(ex.Message);
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00004388 File Offset: 0x00002588
		public static bool HasNetworkConnection()
		{
			try
			{
				int num = 2000;
				Ping ping = new Ping("8.8.8.8");
				while (!ping.isDone)
				{
					Thread.Sleep(10);
					num -= 10;
					if (num <= 0)
					{
						return false;
					}
				}
				return true;
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
			}
			return false;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000043E8 File Offset: 0x000025E8
		private static IEnumerator DownloadString(string url, UnityAction<string, string> handler)
		{
			string orgUrl = url;
			UnityWebRequest www = UnityWebRequest.Get(url);
			string text;
			string text2;
			if (UnityModManager.ParseNexusUrl(url, out text, out text2))
			{
				if (string.IsNullOrEmpty(UnityModManager.InstallerParams.APIkey))
				{
					if (!UnityModManager.nexusApiSupportLogged)
					{
						UnityModManager.nexusApiSupportLogged = true;
						UnityModManager.Logger.Log("The nexus api key is missing. Without it, you won't be able to check for updates. You can configure it via the UnityModManager Installer. If you don't need it, just ignore.");
					}
					yield break;
				}
				url = string.Concat(new string[] { "https://api.nexusmods.com/v1/games/", text, "/mods/", text2, ".json" });
				www = UnityWebRequest.Get(url);
				www.SetRequestHeader("Content-Type", "application/json");
				www.SetRequestHeader("apikey", UnityModManager.InstallerParams.APIkey);
				www.SetRequestHeader("Application-Version", UnityModManager.version.ToString());
				www.SetRequestHeader("Application-Name", "UnityModManager");
			}
			yield return www.Send();
			MethodInfo methodInfo;
			if (UnityModManager.ParseVersion(Application.unityVersion).Major >= 2017)
			{
				methodInfo = typeof(UnityWebRequest).GetMethod("get_isNetworkError");
			}
			else
			{
				methodInfo = typeof(UnityWebRequest).GetMethod("get_isError");
			}
			if (methodInfo == null || (bool)methodInfo.Invoke(www, null))
			{
				UnityModManager.Logger.Log(www.error);
				UnityModManager.Logger.Log(string.Format("Error downloading '{0}'.", url));
				yield break;
			}
			handler.Invoke(www.downloadHandler.text, orgUrl);
			yield break;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000043FE File Offset: 0x000025FE
		private static IEnumerator DownloadString_5_3(string url, UnityAction<string, string> handler)
		{
			WWW www = new WWW(url);
			yield return www;
			if (!string.IsNullOrEmpty(www.error))
			{
				UnityModManager.Logger.Log(www.error);
				UnityModManager.Logger.Log(string.Format("Error downloading '{0}'.", url));
				yield break;
			}
			handler.Invoke(www.text, url);
			yield break;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00004414 File Offset: 0x00002614
		public static void OpenUnityFileLog()
		{
			new Thread(delegate
			{
				Thread.CurrentThread.IsBackground = true;
				string[] array = new string[]
				{
					Application.persistentDataPath,
					Application.dataPath
				};
				string[] array2 = new string[] { "Player.log", "output_log.txt" };
				foreach (string text in array)
				{
					foreach (string text2 in array2)
					{
						string text3 = Path.Combine(text, text2);
						if (File.Exists(text3))
						{
							Thread.Sleep(500);
							Application.OpenURL(text3);
							return;
						}
					}
				}
			}).Start();
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00004440 File Offset: 0x00002640
		public static Version ParseVersion(string str)
		{
			string[] array = str.Split(new char[] { '.' });
			if (array.Length >= 4)
			{
				Regex regex = new Regex("\\D");
				return new Version(int.Parse(regex.Replace(array[0], "")), int.Parse(regex.Replace(array[1], "")), int.Parse(regex.Replace(array[2], "")), int.Parse(regex.Replace(array[3], "")));
			}
			if (array.Length >= 3)
			{
				Regex regex2 = new Regex("\\D");
				return new Version(int.Parse(regex2.Replace(array[0], "")), int.Parse(regex2.Replace(array[1], "")), int.Parse(regex2.Replace(array[2], "")));
			}
			if (array.Length >= 2)
			{
				Regex regex3 = new Regex("\\D");
				return new Version(int.Parse(regex3.Replace(array[0], "")), int.Parse(regex3.Replace(array[1], "")));
			}
			if (array.Length >= 1)
			{
				return new Version(int.Parse(new Regex("\\D").Replace(array[0], "")), 0);
			}
			UnityModManager.Logger.Error("Error parsing version " + str);
			return new Version();
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00004590 File Offset: 0x00002790
		public static bool ParseNexusUrl(string url, out string game, out string id)
		{
			game = null;
			id = null;
			using (IEnumerator enumerator = new Regex("https:\\/\\/www\\.nexusmods\\.com\\/(\\w+)\\/mods\\/(\\d+)", RegexOptions.IgnoreCase).Matches(url).GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					Match match = (Match)enumerator.Current;
					game = match.Groups[1].Value;
					id = match.Groups[2].Value;
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00004620 File Offset: 0x00002820
		public static bool IsUnixPlatform()
		{
			int platform = (int)Environment.OSVersion.Platform;
			return platform == 4 || platform == 6 || platform == 128;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x0000464A File Offset: 0x0000284A
		public static bool IsMacPlatform()
		{
			return Environment.OSVersion.Platform == PlatformID.MacOSX;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x0000465C File Offset: 0x0000285C
		public static bool IsLinuxPlatform()
		{
			int platform = (int)Environment.OSVersion.Platform;
			return platform == 4 || platform == 128;
		}

		// Token: 0x04000006 RID: 6
		private static readonly Version VER_0 = new Version();

		// Token: 0x04000007 RID: 7
		private static readonly Version VER_0_13 = new Version(0, 13);

		// Token: 0x04000008 RID: 8
		private static readonly Version VER_2018_2 = new Version(2018, 2);

		// Token: 0x0400000C RID: 12
		private static ModuleDefMD thisModuleDef = ModuleDefMD.Load(typeof(UnityModManager).Module);

		// Token: 0x0400000D RID: 13
		private static bool forbidDisableMods;

		/// <summary>
		/// List of all mods
		/// </summary>
		// Token: 0x0400000E RID: 14
		public static readonly List<UnityModManager.ModEntry> modEntries = new List<UnityModManager.ModEntry>();

		/// <summary>
		/// [0.28.0]
		/// </summary>
		// Token: 0x04000010 RID: 16
		internal static readonly List<UnityModManager.TextureReplacer.Skin> allSkins = new List<UnityModManager.TextureReplacer.Skin>();

		// Token: 0x04000012 RID: 18
		[Obsolete("Please use modsPath!!!!This is compatible with mod of ver before 0.13")]
		public static string OldModsPath = "";

		// Token: 0x04000016 RID: 22
		internal static bool started;

		// Token: 0x04000017 RID: 23
		internal static bool initialized;

		// Token: 0x04000018 RID: 24
		private static MethodInfo GetTexturePropertyNames = typeof(Material).GetMethod("GetTexturePropertyNames", new Type[] { typeof(List<string>) });

		// Token: 0x04000019 RID: 25
		private static List<string> texturePropertyNames = new List<string>();

		// Token: 0x0400001A RID: 26
		private static bool nexusApiSupportLogged;

		// Token: 0x02000029 RID: 41
		public sealed class Param
		{
			// Token: 0x060000F3 RID: 243 RVA: 0x00007E88 File Offset: 0x00006088
			public void Save()
			{
				try
				{
					this.ModParams.Clear();
					foreach (UnityModManager.ModEntry modEntry in UnityModManager.modEntries)
					{
						this.ModParams.Add(new UnityModManager.Param.Mod
						{
							Id = modEntry.Info.Id,
							Enabled = modEntry.Enabled,
							Hotkey = modEntry.Hotkey
						});
					}
					using (StreamWriter streamWriter = new StreamWriter(UnityModManager.Param.filepath))
					{
						new XmlSerializer(typeof(UnityModManager.Param)).Serialize(streamWriter, this);
					}
				}
				catch (Exception ex)
				{
					UnityModManager.Logger.Error("Can't write file '" + UnityModManager.Param.filepath + "'.");
					Debug.LogException(ex);
				}
			}

			// Token: 0x060000F4 RID: 244 RVA: 0x00007F80 File Offset: 0x00006180
			public static UnityModManager.Param Load()
			{
				if (File.Exists(UnityModManager.Param.filepath))
				{
					try
					{
						using (FileStream fileStream = File.OpenRead(UnityModManager.Param.filepath))
						{
							return new XmlSerializer(typeof(UnityModManager.Param)).Deserialize(fileStream) as UnityModManager.Param;
						}
					}
					catch (Exception ex)
					{
						UnityModManager.Logger.Error("Can't read file '" + UnityModManager.Param.filepath + "'.");
						Debug.LogException(ex);
					}
				}
				return new UnityModManager.Param();
			}

			// Token: 0x060000F5 RID: 245 RVA: 0x00008010 File Offset: 0x00006210
			internal void ReadModParams()
			{
				foreach (UnityModManager.Param.Mod mod in this.ModParams)
				{
					UnityModManager.ModEntry modEntry = UnityModManager.FindMod(mod.Id);
					if (modEntry != null)
					{
						modEntry.Enabled = mod.Enabled;
						modEntry.Hotkey = ((mod.Hotkey != null) ? mod.Hotkey : new KeyBinding());
					}
				}
			}

			// Token: 0x04000090 RID: 144
			public static KeyBinding DefaultHotkey = new KeyBinding
			{
				keyCode = 291,
				modifiers = 1
			};

			// Token: 0x04000091 RID: 145
			public static KeyBinding EscapeHotkey = new KeyBinding
			{
				keyCode = 27
			};

			// Token: 0x04000092 RID: 146
			public KeyBinding Hotkey = new KeyBinding();

			// Token: 0x04000093 RID: 147
			public int CheckUpdates = 1;

			// Token: 0x04000094 RID: 148
			public int ShowOnStart = 1;

			// Token: 0x04000095 RID: 149
			public float WindowWidth;

			// Token: 0x04000096 RID: 150
			public float WindowHeight;

			// Token: 0x04000097 RID: 151
			public float UIScale = 1f;

			// Token: 0x04000098 RID: 152
			public string UIFont;

			// Token: 0x04000099 RID: 153
			public DateTime LastUpdateCheck;

			// Token: 0x0400009A RID: 154
			public List<UnityModManager.Param.Mod> ModParams = new List<UnityModManager.Param.Mod>();

			// Token: 0x0400009B RID: 155
			private static readonly string filepath = Path.Combine(Path.GetDirectoryName(typeof(UnityModManager.Param).Assembly.Location), "Params.xml");

			// Token: 0x02000043 RID: 67
			[Serializable]
			public class Mod
			{
				// Token: 0x0400014C RID: 332
				[XmlAttribute]
				public string Id;

				// Token: 0x0400014D RID: 333
				[XmlAttribute]
				public bool Enabled = true;

				// Token: 0x0400014E RID: 334
				public KeyBinding Hotkey = new KeyBinding();
			}
		}

		// Token: 0x0200002A RID: 42
		[XmlRoot("Param")]
		public sealed class InstallerParam
		{
			// Token: 0x060000F8 RID: 248 RVA: 0x00008130 File Offset: 0x00006330
			public static UnityModManager.InstallerParam Load()
			{
				string text = Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "UnityModManagerNet"), "Params.xml");
				if (File.Exists(text))
				{
					try
					{
						using (FileStream fileStream = File.OpenRead(text))
						{
							return new XmlSerializer(typeof(UnityModManager.InstallerParam)).Deserialize(fileStream) as UnityModManager.InstallerParam;
						}
					}
					catch (Exception ex)
					{
						UnityModManager.Logger.Error("Can't read file '" + text + "'.");
						Debug.LogException(ex);
					}
				}
				return new UnityModManager.InstallerParam();
			}

			// Token: 0x0400009C RID: 156
			public string APIkey;
		}

		// Token: 0x0200002B RID: 43
		[XmlRoot("Config")]
		public class GameInfo
		{
			// Token: 0x060000FA RID: 250 RVA: 0x000081D8 File Offset: 0x000063D8
			public static UnityModManager.GameInfo Load()
			{
				UnityModManager.GameInfo gameInfo2;
				try
				{
					using (FileStream fileStream = File.OpenRead(UnityModManager.GameInfo.filepath))
					{
						UnityModManager.GameInfo gameInfo = new XmlSerializer(typeof(UnityModManager.GameInfo)).Deserialize(fileStream) as UnityModManager.GameInfo;
						if (!string.IsNullOrEmpty(gameInfo.Name))
						{
							gameInfo.Name = gameInfo.Name.Replace("&amp;", "&");
						}
						if (!string.IsNullOrEmpty(gameInfo.Folder))
						{
							gameInfo.Folder = gameInfo.Folder.Replace("&amp;", "&");
						}
						if (!string.IsNullOrEmpty(gameInfo.GameExe))
						{
							gameInfo.GameExe = gameInfo.GameExe.Replace("&amp;", "&");
						}
						gameInfo2 = gameInfo;
					}
				}
				catch (Exception ex)
				{
					UnityModManager.Logger.Error("Can't read file '" + UnityModManager.GameInfo.filepath + "'.");
					Debug.LogException(ex);
					gameInfo2 = null;
				}
				return gameInfo2;
			}

			// Token: 0x0400009D RID: 157
			[XmlAttribute]
			public string Name;

			// Token: 0x0400009E RID: 158
			public string Folder;

			// Token: 0x0400009F RID: 159
			public string ModsDirectory;

			// Token: 0x040000A0 RID: 160
			public string ModInfo;

			// Token: 0x040000A1 RID: 161
			public string EntryPoint;

			// Token: 0x040000A2 RID: 162
			public string StartingPoint;

			// Token: 0x040000A3 RID: 163
			public string UIStartingPoint;

			// Token: 0x040000A4 RID: 164
			public string TextureReplacingPoint;

			// Token: 0x040000A5 RID: 165
			public string SessionStartPoint;

			// Token: 0x040000A6 RID: 166
			public string SessionStopPoint;

			// Token: 0x040000A7 RID: 167
			public string GameExe;

			// Token: 0x040000A8 RID: 168
			public string GameVersionPoint;

			// Token: 0x040000A9 RID: 169
			public string MinimalManagerVersion;

			// Token: 0x040000AA RID: 170
			private static readonly string filepath = Path.Combine(Path.GetDirectoryName(typeof(UnityModManager.GameInfo).Assembly.Location), "Config.xml");
		}

		// Token: 0x0200002C RID: 44
		private class GameScripts
		{
			// Token: 0x060000FD RID: 253 RVA: 0x00008304 File Offset: 0x00006504
			public static void Init()
			{
				string text = UnityModManager.Config.Name.Replace(" ", "").Replace(":", "");
				foreach (Type type in typeof(UnityModManager.GameScripts).GetNestedTypes(BindingFlags.NonPublic))
				{
					if (type.IsClass && type.IsSubclassOf(typeof(UnityModManager.GameScripts.GameScript)) && type.Name == text)
					{
						UnityModManager.GameScripts.GameScript gameScript = (UnityModManager.GameScripts.GameScript)Activator.CreateInstance(type);
						UnityModManager.GameScripts.scripts.Add(gameScript);
						UnityModManager.Logger.Log("Initialize game script " + type.Name);
					}
				}
			}

			// Token: 0x060000FE RID: 254 RVA: 0x000083B4 File Offset: 0x000065B4
			public static void OnBeforeLoadMods()
			{
				foreach (UnityModManager.GameScripts.GameScript gameScript in UnityModManager.GameScripts.scripts)
				{
					try
					{
						gameScript.OnBeforeLoadMods();
					}
					catch (Exception ex)
					{
						UnityModManager.Logger.LogException("OnBeforeLoadMods", ex);
					}
				}
			}

			// Token: 0x060000FF RID: 255 RVA: 0x00008424 File Offset: 0x00006624
			public static void OnAfterLoadMods()
			{
				foreach (UnityModManager.GameScripts.GameScript gameScript in UnityModManager.GameScripts.scripts)
				{
					try
					{
						gameScript.OnAfterLoadMods();
					}
					catch (Exception ex)
					{
						UnityModManager.Logger.LogException("OnAfterLoadMods", ex);
					}
				}
			}

			// Token: 0x06000100 RID: 256 RVA: 0x00008494 File Offset: 0x00006694
			public static void OnModToggle(UnityModManager.ModEntry modEntry, bool value)
			{
				foreach (UnityModManager.GameScripts.GameScript gameScript in UnityModManager.GameScripts.scripts)
				{
					try
					{
						gameScript.OnModToggle(modEntry, value);
					}
					catch (Exception ex)
					{
						UnityModManager.Logger.LogException("OnModToggle", ex);
					}
				}
			}

			// Token: 0x06000101 RID: 257 RVA: 0x00008504 File Offset: 0x00006704
			public static void OnToggleWindow(bool value)
			{
				foreach (UnityModManager.GameScripts.GameScript gameScript in UnityModManager.GameScripts.scripts)
				{
					try
					{
						gameScript.OnToggleWindow(value);
					}
					catch (Exception ex)
					{
						UnityModManager.Logger.LogException("OnToggleWindow", ex);
					}
				}
			}

			// Token: 0x040000AB RID: 171
			private static readonly List<UnityModManager.GameScripts.GameScript> scripts = new List<UnityModManager.GameScripts.GameScript>();

			// Token: 0x02000044 RID: 68
			private class GameScript
			{
				// Token: 0x060001B6 RID: 438 RVA: 0x00010E63 File Offset: 0x0000F063
				public virtual void OnModToggle(UnityModManager.ModEntry modEntry, bool value)
				{
				}

				// Token: 0x060001B7 RID: 439 RVA: 0x00010E65 File Offset: 0x0000F065
				public virtual void OnBeforeLoadMods()
				{
				}

				// Token: 0x060001B8 RID: 440 RVA: 0x00010E67 File Offset: 0x0000F067
				public virtual void OnAfterLoadMods()
				{
				}

				/// <summary>
				/// [0.21.3]
				/// </summary>
				// Token: 0x060001B9 RID: 441 RVA: 0x00010E69 File Offset: 0x0000F069
				public virtual void OnToggleWindow(bool value)
				{
				}
			}
		}

		// Token: 0x0200002D RID: 45
		private static class Textures
		{
			// Token: 0x06000104 RID: 260 RVA: 0x00008588 File Offset: 0x00006788
			public static void Init()
			{
				FieldInfo[] array = (from x in typeof(UnityModManager.Textures).GetFields(BindingFlags.Static | BindingFlags.NonPublic)
					where x.FieldType == typeof(string)
					select x).ToArray<FieldInfo>();
				FieldInfo[] array2 = (from x in typeof(UnityModManager.Textures).GetFields(BindingFlags.Static | BindingFlags.Public)
					where x.FieldType == typeof(Texture2D)
					select x).ToArray<FieldInfo>();
				for (int i = 0; i < array2.Length; i++)
				{
					FieldInfo f = array2[i];
					Texture2D texture2D = new Texture2D(2, 2, 5, false, true);
					f.SetValue(null, texture2D);
					Texture2D texture2D2 = texture2D;
					FieldInfo fieldInfo = array.FirstOrDefault<FieldInfo>((FieldInfo x) => x.Name == f.Name + "Base64");
					Utils.LoadImage(texture2D2, Convert.FromBase64String(((string)((fieldInfo != null) ? fieldInfo.GetValue(null) : null)) ?? ""));
				}
				int num = 128;
				UnityModManager.Textures.SettingsNormal.ResizeToIfLess(num);
				UnityModManager.Textures.SettingsActive.ResizeToIfLess(num);
				UnityModManager.Textures.WWW.ResizeToIfLess(num);
				UnityModManager.Textures.Updates.ResizeToIfLess(num);
			}

			// Token: 0x040000AC RID: 172
			private static string WindowBase64 = "iVBORw0KGgoAAAANSUhEUgAAAAIAAAEACAYAAACZCaebAAAAnElEQVRIS63MtQHDQADAwPdEZmaG/fdJCq2g7qqLvu/7hRBCZOF9X0ILz/MQWrjvm1DHdV3MFs7zJLRwHAehhX3fCS1s20ZoYV1XQgvLshDqmOeZ2cI0TYQWxnEktDAMA6GFvu8JLXRdR2ihbVtCHU3TMFuo65rQQlVVhBbKsiS0UBQFoYU8zwktZFlGqCNNU2YLSZIQWojjmFDCH22GtZAncD8TAAAAAElFTkSuQmCC";

			// Token: 0x040000AD RID: 173
			private static string SettingsNormalBase64 = "iVBORw0KGgoAAAANSUhEUgAAABgAAAAYCAQAAABKfvVzAAAACXBIWXMAAA3XAAAN1wFCKJt4AAAJsmlUWHRYTUw6Y29tLmFkb2JlLnhtcAAAAAAAPD94cGFja2V0IGJlZ2luPSLvu78iIGlkPSJXNU0wTXBDZWhpSHpyZVN6TlRjemtjOWQiPz4gPHg6eG1wbWV0YSB4bWxuczp4PSJhZG9iZTpuczptZXRhLyIgeDp4bXB0az0iQWRvYmUgWE1QIENvcmUgNS42LWMxNDIgNzkuMTYwOTI0LCAyMDE3LzA3LzEzLTAxOjA2OjM5ICAgICAgICAiPiA8cmRmOlJERiB4bWxuczpyZGY9Imh0dHA6Ly93d3cudzMub3JnLzE5OTkvMDIvMjItcmRmLXN5bnRheC1ucyMiPiA8cmRmOkRlc2NyaXB0aW9uIHJkZjphYm91dD0iIiB4bWxuczp4bXA9Imh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC8iIHhtbG5zOmRjPSJodHRwOi8vcHVybC5vcmcvZGMvZWxlbWVudHMvMS4xLyIgeG1sbnM6cGhvdG9zaG9wPSJodHRwOi8vbnMuYWRvYmUuY29tL3Bob3Rvc2hvcC8xLjAvIiB4bWxuczp4bXBNTT0iaHR0cDovL25zLmFkb2JlLmNvbS94YXAvMS4wL21tLyIgeG1sbnM6c3RFdnQ9Imh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC9zVHlwZS9SZXNvdXJjZUV2ZW50IyIgeG1sbnM6c3RSZWY9Imh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC9zVHlwZS9SZXNvdXJjZVJlZiMiIHhtcDpDcmVhdG9yVG9vbD0iQWRvYmUgUGhvdG9zaG9wIENDIChXaW5kb3dzKSIgeG1wOkNyZWF0ZURhdGU9IjIwMTgtMDktMDlUMTY6MTI6NTArMDM6MDAiIHhtcDpNb2RpZnlEYXRlPSIyMDE4LTA5LTA5VDE4OjMyOjQ2KzAzOjAwIiB4bXA6TWV0YWRhdGFEYXRlPSIyMDE4LTA5LTA5VDE4OjMyOjQ2KzAzOjAwIiBkYzpmb3JtYXQ9ImltYWdlL3BuZyIgcGhvdG9zaG9wOkNvbG9yTW9kZT0iMSIgeG1wTU06SW5zdGFuY2VJRD0ieG1wLmlpZDpiZTNlYTRkYy0zYjU4LTIxNDctOWQzMi04NmRiYTFjNmM4MjMiIHhtcE1NOkRvY3VtZW50SUQ9ImFkb2JlOmRvY2lkOnBob3Rvc2hvcDoyMmYzNGE4Yy1jZjBiLTVkNDMtODRkYy05ODgyY2UyMTFhYTMiIHhtcE1NOk9yaWdpbmFsRG9jdW1lbnRJRD0ieG1wLmRpZDpiNjZhYTU5Ny1mODA5LTA0NGYtOWYzYi0wMTZlODdiODFkZjEiPiA8eG1wTU06SGlzdG9yeT4gPHJkZjpTZXE+IDxyZGY6bGkgc3RFdnQ6YWN0aW9uPSJjcmVhdGVkIiBzdEV2dDppbnN0YW5jZUlEPSJ4bXAuaWlkOmI2NmFhNTk3LWY4MDktMDQ0Zi05ZjNiLTAxNmU4N2I4MWRmMSIgc3RFdnQ6d2hlbj0iMjAxOC0wOS0wOVQxNjoxMjo1MCswMzowMCIgc3RFdnQ6c29mdHdhcmVBZ2VudD0iQWRvYmUgUGhvdG9zaG9wIENDIChXaW5kb3dzKSIvPiA8cmRmOmxpIHN0RXZ0OmFjdGlvbj0iY29udmVydGVkIiBzdEV2dDpwYXJhbWV0ZXJzPSJmcm9tIGltYWdlL3BuZyB0byBhcHBsaWNhdGlvbi92bmQuYWRvYmUucGhvdG9zaG9wIi8+IDxyZGY6bGkgc3RFdnQ6YWN0aW9uPSJzYXZlZCIgc3RFdnQ6aW5zdGFuY2VJRD0ieG1wLmlpZDoyNGZjMTdlMS1jOWY3LTk5NDUtYmFkOC00NWZhNGI1MjgwNTgiIHN0RXZ0OndoZW49IjIwMTgtMDktMDlUMTg6MzI6MjcrMDM6MDAiIHN0RXZ0OnNvZnR3YXJlQWdlbnQ9IkFkb2JlIFBob3Rvc2hvcCBDQyAoV2luZG93cykiIHN0RXZ0OmNoYW5nZWQ9Ii8iLz4gPHJkZjpsaSBzdEV2dDphY3Rpb249InNhdmVkIiBzdEV2dDppbnN0YW5jZUlEPSJ4bXAuaWlkOmZiYTVjMTY5LTkzNGItOGI0NS1hMjg3LTc2NzJkYjc1MjY2ZiIgc3RFdnQ6d2hlbj0iMjAxOC0wOS0wOVQxODozMjo0NiswMzowMCIgc3RFdnQ6c29mdHdhcmVBZ2VudD0iQWRvYmUgUGhvdG9zaG9wIENDIChXaW5kb3dzKSIgc3RFdnQ6Y2hhbmdlZD0iLyIvPiA8cmRmOmxpIHN0RXZ0OmFjdGlvbj0iY29udmVydGVkIiBzdEV2dDpwYXJhbWV0ZXJzPSJmcm9tIGFwcGxpY2F0aW9uL3ZuZC5hZG9iZS5waG90b3Nob3AgdG8gaW1hZ2UvcG5nIi8+IDxyZGY6bGkgc3RFdnQ6YWN0aW9uPSJkZXJpdmVkIiBzdEV2dDpwYXJhbWV0ZXJzPSJjb252ZXJ0ZWQgZnJvbSBhcHBsaWNhdGlvbi92bmQuYWRvYmUucGhvdG9zaG9wIHRvIGltYWdlL3BuZyIvPiA8cmRmOmxpIHN0RXZ0OmFjdGlvbj0ic2F2ZWQiIHN0RXZ0Omluc3RhbmNlSUQ9InhtcC5paWQ6YmUzZWE0ZGMtM2I1OC0yMTQ3LTlkMzItODZkYmExYzZjODIzIiBzdEV2dDp3aGVuPSIyMDE4LTA5LTA5VDE4OjMyOjQ2KzAzOjAwIiBzdEV2dDpzb2Z0d2FyZUFnZW50PSJBZG9iZSBQaG90b3Nob3AgQ0MgKFdpbmRvd3MpIiBzdEV2dDpjaGFuZ2VkPSIvIi8+IDwvcmRmOlNlcT4gPC94bXBNTTpIaXN0b3J5PiA8eG1wTU06RGVyaXZlZEZyb20gc3RSZWY6aW5zdGFuY2VJRD0ieG1wLmlpZDpmYmE1YzE2OS05MzRiLThiNDUtYTI4Ny03NjcyZGI3NTI2NmYiIHN0UmVmOmRvY3VtZW50SUQ9InhtcC5kaWQ6YjY2YWE1OTctZjgwOS0wNDRmLTlmM2ItMDE2ZTg3YjgxZGYxIiBzdFJlZjpvcmlnaW5hbERvY3VtZW50SUQ9InhtcC5kaWQ6YjY2YWE1OTctZjgwOS0wNDRmLTlmM2ItMDE2ZTg3YjgxZGYxIi8+IDwvcmRmOkRlc2NyaXB0aW9uPiA8L3JkZjpSREY+IDwveDp4bXBtZXRhPiA8P3hwYWNrZXQgZW5kPSJyIj8+KBN97QAAAGtJREFUOI3FkTESgCAMBDcOhX6ZHr+snZZy4MRBUbcLmYS7nCWAkYMVIWpJAGDJXgyXwW/XWNraBgIG5EOFpNJDs6RwttWj+YebkhTnBN/l4EjqlIPipvJ+Dl08CHN2s2h/Bac8lXRpmknLHSshDz5/7DVxAAAAAElFTkSuQmCC";

			// Token: 0x040000AE RID: 174
			private static string SettingsActiveBase64 = "iVBORw0KGgoAAAANSUhEUgAAABgAAAAYCAQAAABKfvVzAAAACXBIWXMAAA3XAAAN1wFCKJt4AAAJsmlUWHRYTUw6Y29tLmFkb2JlLnhtcAAAAAAAPD94cGFja2V0IGJlZ2luPSLvu78iIGlkPSJXNU0wTXBDZWhpSHpyZVN6TlRjemtjOWQiPz4gPHg6eG1wbWV0YSB4bWxuczp4PSJhZG9iZTpuczptZXRhLyIgeDp4bXB0az0iQWRvYmUgWE1QIENvcmUgNS42LWMxNDIgNzkuMTYwOTI0LCAyMDE3LzA3LzEzLTAxOjA2OjM5ICAgICAgICAiPiA8cmRmOlJERiB4bWxuczpyZGY9Imh0dHA6Ly93d3cudzMub3JnLzE5OTkvMDIvMjItcmRmLXN5bnRheC1ucyMiPiA8cmRmOkRlc2NyaXB0aW9uIHJkZjphYm91dD0iIiB4bWxuczp4bXA9Imh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC8iIHhtbG5zOmRjPSJodHRwOi8vcHVybC5vcmcvZGMvZWxlbWVudHMvMS4xLyIgeG1sbnM6cGhvdG9zaG9wPSJodHRwOi8vbnMuYWRvYmUuY29tL3Bob3Rvc2hvcC8xLjAvIiB4bWxuczp4bXBNTT0iaHR0cDovL25zLmFkb2JlLmNvbS94YXAvMS4wL21tLyIgeG1sbnM6c3RFdnQ9Imh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC9zVHlwZS9SZXNvdXJjZUV2ZW50IyIgeG1sbnM6c3RSZWY9Imh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC9zVHlwZS9SZXNvdXJjZVJlZiMiIHhtcDpDcmVhdG9yVG9vbD0iQWRvYmUgUGhvdG9zaG9wIENDIChXaW5kb3dzKSIgeG1wOkNyZWF0ZURhdGU9IjIwMTgtMDktMDlUMTY6MTI6NTArMDM6MDAiIHhtcDpNb2RpZnlEYXRlPSIyMDE4LTA5LTA5VDE4OjMzOjAyKzAzOjAwIiB4bXA6TWV0YWRhdGFEYXRlPSIyMDE4LTA5LTA5VDE4OjMzOjAyKzAzOjAwIiBkYzpmb3JtYXQ9ImltYWdlL3BuZyIgcGhvdG9zaG9wOkNvbG9yTW9kZT0iMSIgeG1wTU06SW5zdGFuY2VJRD0ieG1wLmlpZDowNTVkNWY0My00MmViLTdiNDMtOTdkZi1mYjc2MWY2NzcyNjkiIHhtcE1NOkRvY3VtZW50SUQ9ImFkb2JlOmRvY2lkOnBob3Rvc2hvcDoyZjNlNWU4NC04NzM4LTdlNDEtYmExZi00MzljMWU3YjI2NTEiIHhtcE1NOk9yaWdpbmFsRG9jdW1lbnRJRD0ieG1wLmRpZDpiNjZhYTU5Ny1mODA5LTA0NGYtOWYzYi0wMTZlODdiODFkZjEiPiA8eG1wTU06SGlzdG9yeT4gPHJkZjpTZXE+IDxyZGY6bGkgc3RFdnQ6YWN0aW9uPSJjcmVhdGVkIiBzdEV2dDppbnN0YW5jZUlEPSJ4bXAuaWlkOmI2NmFhNTk3LWY4MDktMDQ0Zi05ZjNiLTAxNmU4N2I4MWRmMSIgc3RFdnQ6d2hlbj0iMjAxOC0wOS0wOVQxNjoxMjo1MCswMzowMCIgc3RFdnQ6c29mdHdhcmVBZ2VudD0iQWRvYmUgUGhvdG9zaG9wIENDIChXaW5kb3dzKSIvPiA8cmRmOmxpIHN0RXZ0OmFjdGlvbj0iY29udmVydGVkIiBzdEV2dDpwYXJhbWV0ZXJzPSJmcm9tIGltYWdlL3BuZyB0byBhcHBsaWNhdGlvbi92bmQuYWRvYmUucGhvdG9zaG9wIi8+IDxyZGY6bGkgc3RFdnQ6YWN0aW9uPSJzYXZlZCIgc3RFdnQ6aW5zdGFuY2VJRD0ieG1wLmlpZDoyNGZjMTdlMS1jOWY3LTk5NDUtYmFkOC00NWZhNGI1MjgwNTgiIHN0RXZ0OndoZW49IjIwMTgtMDktMDlUMTg6MzI6MjcrMDM6MDAiIHN0RXZ0OnNvZnR3YXJlQWdlbnQ9IkFkb2JlIFBob3Rvc2hvcCBDQyAoV2luZG93cykiIHN0RXZ0OmNoYW5nZWQ9Ii8iLz4gPHJkZjpsaSBzdEV2dDphY3Rpb249InNhdmVkIiBzdEV2dDppbnN0YW5jZUlEPSJ4bXAuaWlkOjQ1NGEwNjIxLTQwZmMtNTU0Yy1hZDkzLWNkM2ZjMzIxMTdlYyIgc3RFdnQ6d2hlbj0iMjAxOC0wOS0wOVQxODozMzowMiswMzowMCIgc3RFdnQ6c29mdHdhcmVBZ2VudD0iQWRvYmUgUGhvdG9zaG9wIENDIChXaW5kb3dzKSIgc3RFdnQ6Y2hhbmdlZD0iLyIvPiA8cmRmOmxpIHN0RXZ0OmFjdGlvbj0iY29udmVydGVkIiBzdEV2dDpwYXJhbWV0ZXJzPSJmcm9tIGFwcGxpY2F0aW9uL3ZuZC5hZG9iZS5waG90b3Nob3AgdG8gaW1hZ2UvcG5nIi8+IDxyZGY6bGkgc3RFdnQ6YWN0aW9uPSJkZXJpdmVkIiBzdEV2dDpwYXJhbWV0ZXJzPSJjb252ZXJ0ZWQgZnJvbSBhcHBsaWNhdGlvbi92bmQuYWRvYmUucGhvdG9zaG9wIHRvIGltYWdlL3BuZyIvPiA8cmRmOmxpIHN0RXZ0OmFjdGlvbj0ic2F2ZWQiIHN0RXZ0Omluc3RhbmNlSUQ9InhtcC5paWQ6MDU1ZDVmNDMtNDJlYi03YjQzLTk3ZGYtZmI3NjFmNjc3MjY5IiBzdEV2dDp3aGVuPSIyMDE4LTA5LTA5VDE4OjMzOjAyKzAzOjAwIiBzdEV2dDpzb2Z0d2FyZUFnZW50PSJBZG9iZSBQaG90b3Nob3AgQ0MgKFdpbmRvd3MpIiBzdEV2dDpjaGFuZ2VkPSIvIi8+IDwvcmRmOlNlcT4gPC94bXBNTTpIaXN0b3J5PiA8eG1wTU06RGVyaXZlZEZyb20gc3RSZWY6aW5zdGFuY2VJRD0ieG1wLmlpZDo0NTRhMDYyMS00MGZjLTU1NGMtYWQ5My1jZDNmYzMyMTE3ZWMiIHN0UmVmOmRvY3VtZW50SUQ9InhtcC5kaWQ6YjY2YWE1OTctZjgwOS0wNDRmLTlmM2ItMDE2ZTg3YjgxZGYxIiBzdFJlZjpvcmlnaW5hbERvY3VtZW50SUQ9InhtcC5kaWQ6YjY2YWE1OTctZjgwOS0wNDRmLTlmM2ItMDE2ZTg3YjgxZGYxIi8+IDwvcmRmOkRlc2NyaXB0aW9uPiA8L3JkZjpSREY+IDwveDp4bXBtZXRhPiA8P3hwYWNrZXQgZW5kPSJyIj8+rc0l4AAAAF5JREFUOI3FkUsSgCAMQx+OC73/Zd3VpUYhTMcPb0chk9CUAFg42LCUAIjzxAsmf11ziP4jFcDXkZKCtENaMFdmdgV/9aC8Hek+api1I1nGFKdcdjamOOVppP6nVz3uep4WJ6dlbD4AAAAASUVORK5CYII=";

			// Token: 0x040000AF RID: 175
			private static string StatusActiveBase64 = "iVBORw0KGgoAAAANSUhEUgAAABgAAAAYCAYAAADgdz34AAAACXBIWXMAAAsTAAALEwEAmpwYAAAIf2lUWHRYTUw6Y29tLmFkb2JlLnhtcAAAAAAAPD94cGFja2V0IGJlZ2luPSLvu78iIGlkPSJXNU0wTXBDZWhpSHpyZVN6TlRjemtjOWQiPz4gPHg6eG1wbWV0YSB4bWxuczp4PSJhZG9iZTpuczptZXRhLyIgeDp4bXB0az0iQWRvYmUgWE1QIENvcmUgNS42LWMxNDIgNzkuMTYwOTI0LCAyMDE3LzA3LzEzLTAxOjA2OjM5ICAgICAgICAiPiA8cmRmOlJERiB4bWxuczpyZGY9Imh0dHA6Ly93d3cudzMub3JnLzE5OTkvMDIvMjItcmRmLXN5bnRheC1ucyMiPiA8cmRmOkRlc2NyaXB0aW9uIHJkZjphYm91dD0iIiB4bWxuczp4bXA9Imh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC8iIHhtbG5zOmRjPSJodHRwOi8vcHVybC5vcmcvZGMvZWxlbWVudHMvMS4xLyIgeG1sbnM6eG1wTU09Imh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC9tbS8iIHhtbG5zOnN0RXZ0PSJodHRwOi8vbnMuYWRvYmUuY29tL3hhcC8xLjAvc1R5cGUvUmVzb3VyY2VFdmVudCMiIHhtbG5zOnN0UmVmPSJodHRwOi8vbnMuYWRvYmUuY29tL3hhcC8xLjAvc1R5cGUvUmVzb3VyY2VSZWYjIiB4bWxuczpwaG90b3Nob3A9Imh0dHA6Ly9ucy5hZG9iZS5jb20vcGhvdG9zaG9wLzEuMC8iIHhtcDpDcmVhdG9yVG9vbD0iQWRvYmUgUGhvdG9zaG9wIENDIChXaW5kb3dzKSIgeG1wOkNyZWF0ZURhdGU9IjIwMTgtMDktMDlUMTc6MDg6NTIrMDM6MDAiIHhtcDpNZXRhZGF0YURhdGU9IjIwMTgtMDktMDlUMTc6MDk6MDErMDM6MDAiIHhtcDpNb2RpZnlEYXRlPSIyMDE4LTA5LTA5VDE3OjA5OjAxKzAzOjAwIiBkYzpmb3JtYXQ9ImltYWdlL3BuZyIgeG1wTU06SW5zdGFuY2VJRD0ieG1wLmlpZDoyOWQ1NWMzNi0xNzYxLTE1NDYtOTgyMC1kMWRkNjliZDE0NTciIHhtcE1NOkRvY3VtZW50SUQ9ImFkb2JlOmRvY2lkOnBob3Rvc2hvcDplOTEwMGY5Yi00NTU4LWE2NDYtYTY3Ny0xY2I0NjY3YTRjYjciIHhtcE1NOk9yaWdpbmFsRG9jdW1lbnRJRD0ieG1wLmRpZDplODZhMjVmNi1lNmU0LTdlNDEtYWI0MC02MzZkMzljZDkwZjgiIHBob3Rvc2hvcDpDb2xvck1vZGU9IjMiPiA8eG1wTU06SGlzdG9yeT4gPHJkZjpTZXE+IDxyZGY6bGkgc3RFdnQ6YWN0aW9uPSJjcmVhdGVkIiBzdEV2dDppbnN0YW5jZUlEPSJ4bXAuaWlkOmU4NmEyNWY2LWU2ZTQtN2U0MS1hYjQwLTYzNmQzOWNkOTBmOCIgc3RFdnQ6d2hlbj0iMjAxOC0wOS0wOVQxNzowODo1MiswMzowMCIgc3RFdnQ6c29mdHdhcmVBZ2VudD0iQWRvYmUgUGhvdG9zaG9wIENDIChXaW5kb3dzKSIvPiA8cmRmOmxpIHN0RXZ0OmFjdGlvbj0ic2F2ZWQiIHN0RXZ0Omluc3RhbmNlSUQ9InhtcC5paWQ6NWYwNzJhODUtYjU4Zi1mMzQ4LTliOGQtZGQyZjE3NDQyOGY2IiBzdEV2dDp3aGVuPSIyMDE4LTA5LTA5VDE3OjA5OjAxKzAzOjAwIiBzdEV2dDpzb2Z0d2FyZUFnZW50PSJBZG9iZSBQaG90b3Nob3AgQ0MgKFdpbmRvd3MpIiBzdEV2dDpjaGFuZ2VkPSIvIi8+IDxyZGY6bGkgc3RFdnQ6YWN0aW9uPSJjb252ZXJ0ZWQiIHN0RXZ0OnBhcmFtZXRlcnM9ImZyb20gYXBwbGljYXRpb24vdm5kLmFkb2JlLnBob3Rvc2hvcCB0byBpbWFnZS9wbmciLz4gPHJkZjpsaSBzdEV2dDphY3Rpb249ImRlcml2ZWQiIHN0RXZ0OnBhcmFtZXRlcnM9ImNvbnZlcnRlZCBmcm9tIGFwcGxpY2F0aW9uL3ZuZC5hZG9iZS5waG90b3Nob3AgdG8gaW1hZ2UvcG5nIi8+IDxyZGY6bGkgc3RFdnQ6YWN0aW9uPSJzYXZlZCIgc3RFdnQ6aW5zdGFuY2VJRD0ieG1wLmlpZDoyOWQ1NWMzNi0xNzYxLTE1NDYtOTgyMC1kMWRkNjliZDE0NTciIHN0RXZ0OndoZW49IjIwMTgtMDktMDlUMTc6MDk6MDErMDM6MDAiIHN0RXZ0OnNvZnR3YXJlQWdlbnQ9IkFkb2JlIFBob3Rvc2hvcCBDQyAoV2luZG93cykiIHN0RXZ0OmNoYW5nZWQ9Ii8iLz4gPC9yZGY6U2VxPiA8L3htcE1NOkhpc3Rvcnk+IDx4bXBNTTpEZXJpdmVkRnJvbSBzdFJlZjppbnN0YW5jZUlEPSJ4bXAuaWlkOjVmMDcyYTg1LWI1OGYtZjM0OC05YjhkLWRkMmYxNzQ0MjhmNiIgc3RSZWY6ZG9jdW1lbnRJRD0ieG1wLmRpZDplODZhMjVmNi1lNmU0LTdlNDEtYWI0MC02MzZkMzljZDkwZjgiIHN0UmVmOm9yaWdpbmFsRG9jdW1lbnRJRD0ieG1wLmRpZDplODZhMjVmNi1lNmU0LTdlNDEtYWI0MC02MzZkMzljZDkwZjgiLz4gPC9yZGY6RGVzY3JpcHRpb24+IDwvcmRmOlJERj4gPC94OnhtcG1ldGE+IDw/eHBhY2tldCBlbmQ9InIiPz7dzHWlAAAEt0lEQVRIiXWWW2xUVRSGv332OTPodFoGKC2osdAOCZFbgFhoSERHuRkgJhhFffEVePSG8mSClxh8UCFRY/RFaMQHRI0QDZEHi0QJKBE1NCQggpXeYC49M917Lx/OOdOLdE1W1pyZvf9//f9eZ86owoUnSXsp0ipN2kuRUgEpFRCogAPz9uaA7cBGYAnQCtSAq0Av8A1wCBhiilDrfn+alErVwdNeio/n75sOvADsnmrjpHgdeOt2RGr978/EwGlSKuDTjnd2APuTBT3FM1wML/HPaD9lV0GjafQbmKGbyE+bT1d2xXi8ncCB/xEEKiDtBXyef/9lYC/AiVs/cPLWjxRtGa00Hh6eUgA4ERwOK5YGneGBxk4KjWsSzFeA15ILPX/XIrTyOLLgo2eBdwA+G/iKo0PfEroqAIJEwMlLHAaDFUvJVjhf+YMRV+W+OxcAFIArwDkA9eCFJzixsLsJGAboHjjKl0PfESgfX/lopdF4aOWhUHVCKw4bqzBiGBXD5tzDPDlzS9J8Dhj2jRiAlwCODB2ne+AovvIjC7Bo0XjKwxMPbzwBDhHBYDBiGRVD98BR0l6Kx3IbAF4EdisRmQEMAGzv3cWgGSalArTSkYJ6996E6RBcXYWRyK6ajJLTTXTn6zMy0yeacw4Pfs3l6lV85TOqDIHy0ei6Nd4ki5y4cVZFCqxYrthrHB78msdnPAqw3QfWA5y8eYqyG8FXPj46VpBMz5g9SbiYxMVKjBgM0Xl8f7MnIdjgA8uMMZwt/UbZViYA+0rjKU3Uu5qgQJCYxNZVGLFYsZwrXcAYg+/7S32gpVgscuNmP1YZnGcY1Qq0QnmxNUoxXoPEIysSW+UEbJTi4Ib0UywWyeVyLT5QLZfLKV1WVMWAp1CaqHoK50XvURDfZ4gkLAKOiMAJYqPPrIJSqUQul8MHrodhmG2qNlCqlSKgGDBSMUYwgUFAbFSJq7ioNvlNhGEI0OcDf4rIgpbRmfxV/jvarGJgpcBjImnsUQKGiwjFJdLgnmxrMgu/+MDxTCazeSHt/FQ+i8TdRZbEoN647us3QmxPsn7cnoXZDjKZDMAxHzjU3Nz83trMKr4YPcZQdThppB5qCgJxk9YpmJ6eztrMKpqbmwEOeXM/WDQYBMEbbW1trEmtxIUOGbFIeSxd0eKKBleKs2hwxYlrZMTiQsea1Era2toIguANYNAj6uLNfD7PptYCXanlSOhwocWNWFxlXC3HWZn0XWiR0NGVWs6m1gL5fB7gTQAPgdZ9C4e11jsKhQJbZq/j/vQypCZIzUVZjXOq65rQmV7G1pb1FAoFtNY7iX+ddXbzbMQIb5149+c9jzxn29vbH+KaoVaqMlAdomprY4fokqkZy6xqYHXDcrbO28i2bdtobGzcA7xdP5c5Hy5CKpFcqTj+ffXiDmPM/tOnT9PT08Op/jNcrl6l3wxStiMAZPQdzPJncG/6blbPWkFXVxednZ34vv//R+bcT5bUCVwl8vLG3t4c8HwYhrvPnz9Pb28vfX19FItFALLZLC0tLXR0dLB48WKmTZs29UP/roNLkRGHSyZhxCGhRWpC/75LOeApYAPR35Y58b7rwK/AMeDg7YCT+A96mKaYuYno5AAAAABJRU5ErkJggg==";

			// Token: 0x040000B0 RID: 176
			private static string StatusInactiveBase64 = "iVBORw0KGgoAAAANSUhEUgAAABgAAAAYCAYAAADgdz34AAAACXBIWXMAAAsTAAALEwEAmpwYAAAIf2lUWHRYTUw6Y29tLmFkb2JlLnhtcAAAAAAAPD94cGFja2V0IGJlZ2luPSLvu78iIGlkPSJXNU0wTXBDZWhpSHpyZVN6TlRjemtjOWQiPz4gPHg6eG1wbWV0YSB4bWxuczp4PSJhZG9iZTpuczptZXRhLyIgeDp4bXB0az0iQWRvYmUgWE1QIENvcmUgNS42LWMxNDIgNzkuMTYwOTI0LCAyMDE3LzA3LzEzLTAxOjA2OjM5ICAgICAgICAiPiA8cmRmOlJERiB4bWxuczpyZGY9Imh0dHA6Ly93d3cudzMub3JnLzE5OTkvMDIvMjItcmRmLXN5bnRheC1ucyMiPiA8cmRmOkRlc2NyaXB0aW9uIHJkZjphYm91dD0iIiB4bWxuczp4bXA9Imh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC8iIHhtbG5zOmRjPSJodHRwOi8vcHVybC5vcmcvZGMvZWxlbWVudHMvMS4xLyIgeG1sbnM6eG1wTU09Imh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC9tbS8iIHhtbG5zOnN0RXZ0PSJodHRwOi8vbnMuYWRvYmUuY29tL3hhcC8xLjAvc1R5cGUvUmVzb3VyY2VFdmVudCMiIHhtbG5zOnN0UmVmPSJodHRwOi8vbnMuYWRvYmUuY29tL3hhcC8xLjAvc1R5cGUvUmVzb3VyY2VSZWYjIiB4bWxuczpwaG90b3Nob3A9Imh0dHA6Ly9ucy5hZG9iZS5jb20vcGhvdG9zaG9wLzEuMC8iIHhtcDpDcmVhdG9yVG9vbD0iQWRvYmUgUGhvdG9zaG9wIENDIChXaW5kb3dzKSIgeG1wOkNyZWF0ZURhdGU9IjIwMTgtMDktMDlUMTc6MDg6NTIrMDM6MDAiIHhtcDpNZXRhZGF0YURhdGU9IjIwMTgtMDktMDlUMTc6NTg6MzErMDM6MDAiIHhtcDpNb2RpZnlEYXRlPSIyMDE4LTA5LTA5VDE3OjU4OjMxKzAzOjAwIiBkYzpmb3JtYXQ9ImltYWdlL3BuZyIgeG1wTU06SW5zdGFuY2VJRD0ieG1wLmlpZDphYjJiZWI3Ni0wY2JiLWIyNDctYjdhYS0zMWI1NjYzYjJjNDEiIHhtcE1NOkRvY3VtZW50SUQ9ImFkb2JlOmRvY2lkOnBob3Rvc2hvcDpiNzRkODNkZC03NmM0LWQ1NDYtYWEyNi02N2Y3YjMyMGNlYzgiIHhtcE1NOk9yaWdpbmFsRG9jdW1lbnRJRD0ieG1wLmRpZDplODZhMjVmNi1lNmU0LTdlNDEtYWI0MC02MzZkMzljZDkwZjgiIHBob3Rvc2hvcDpDb2xvck1vZGU9IjMiPiA8eG1wTU06SGlzdG9yeT4gPHJkZjpTZXE+IDxyZGY6bGkgc3RFdnQ6YWN0aW9uPSJjcmVhdGVkIiBzdEV2dDppbnN0YW5jZUlEPSJ4bXAuaWlkOmU4NmEyNWY2LWU2ZTQtN2U0MS1hYjQwLTYzNmQzOWNkOTBmOCIgc3RFdnQ6d2hlbj0iMjAxOC0wOS0wOVQxNzowODo1MiswMzowMCIgc3RFdnQ6c29mdHdhcmVBZ2VudD0iQWRvYmUgUGhvdG9zaG9wIENDIChXaW5kb3dzKSIvPiA8cmRmOmxpIHN0RXZ0OmFjdGlvbj0ic2F2ZWQiIHN0RXZ0Omluc3RhbmNlSUQ9InhtcC5paWQ6ZThjZTMxMGEtODRkYi1lNjQyLWEyYWYtOWQyNDQ0OWUwOTBkIiBzdEV2dDp3aGVuPSIyMDE4LTA5LTA5VDE3OjU4OjMxKzAzOjAwIiBzdEV2dDpzb2Z0d2FyZUFnZW50PSJBZG9iZSBQaG90b3Nob3AgQ0MgKFdpbmRvd3MpIiBzdEV2dDpjaGFuZ2VkPSIvIi8+IDxyZGY6bGkgc3RFdnQ6YWN0aW9uPSJjb252ZXJ0ZWQiIHN0RXZ0OnBhcmFtZXRlcnM9ImZyb20gYXBwbGljYXRpb24vdm5kLmFkb2JlLnBob3Rvc2hvcCB0byBpbWFnZS9wbmciLz4gPHJkZjpsaSBzdEV2dDphY3Rpb249ImRlcml2ZWQiIHN0RXZ0OnBhcmFtZXRlcnM9ImNvbnZlcnRlZCBmcm9tIGFwcGxpY2F0aW9uL3ZuZC5hZG9iZS5waG90b3Nob3AgdG8gaW1hZ2UvcG5nIi8+IDxyZGY6bGkgc3RFdnQ6YWN0aW9uPSJzYXZlZCIgc3RFdnQ6aW5zdGFuY2VJRD0ieG1wLmlpZDphYjJiZWI3Ni0wY2JiLWIyNDctYjdhYS0zMWI1NjYzYjJjNDEiIHN0RXZ0OndoZW49IjIwMTgtMDktMDlUMTc6NTg6MzErMDM6MDAiIHN0RXZ0OnNvZnR3YXJlQWdlbnQ9IkFkb2JlIFBob3Rvc2hvcCBDQyAoV2luZG93cykiIHN0RXZ0OmNoYW5nZWQ9Ii8iLz4gPC9yZGY6U2VxPiA8L3htcE1NOkhpc3Rvcnk+IDx4bXBNTTpEZXJpdmVkRnJvbSBzdFJlZjppbnN0YW5jZUlEPSJ4bXAuaWlkOmU4Y2UzMTBhLTg0ZGItZTY0Mi1hMmFmLTlkMjQ0NDllMDkwZCIgc3RSZWY6ZG9jdW1lbnRJRD0ieG1wLmRpZDplODZhMjVmNi1lNmU0LTdlNDEtYWI0MC02MzZkMzljZDkwZjgiIHN0UmVmOm9yaWdpbmFsRG9jdW1lbnRJRD0ieG1wLmRpZDplODZhMjVmNi1lNmU0LTdlNDEtYWI0MC02MzZkMzljZDkwZjgiLz4gPC9yZGY6RGVzY3JpcHRpb24+IDwvcmRmOlJERj4gPC94OnhtcG1ldGE+IDw/eHBhY2tldCBlbmQ9InIiPz6CJz7aAAAD3UlEQVRIiaWWS0grVxzGf2dmjIYQm/iKWRhEr6UQrQXRhXTVLHqr9QVxobhxewUXQttr6baPS6GL0nZ53VUkGxeF3m677sJ2fKT4SNCSaywSIYnJvDJdmBkmqba39MDHOcOc833/1/nPiK2tLWRZRlGUhlmSJGZmZsLAEvAe8CbQC+jAH8AJ8COwDRR4YChCCCRJQgjhYm5uLgR8CGzec8YHvFHH+8C3wOfAl/cJKUIIAJd8YWHhSf0QAOfn51xfX1MqlTAMAyEEra2t+P1+Ojs7icVi1A3ZBNaA7xoEnIVt2ySTyY+BTwHOzs7IZrNomtbgIYBhGBSLRS4vLzk+Pqa/v5/BwUHqhoWAzxxeeX5+HiEEy8vLq8DXAPv7+6TTaUzTdMWd2UGtVsO2bXRdJ5/PY5omPT09AAngHNgDkGq1GisrK68BzwFUVSWdTmNZ1n9COp1GVVXH8Od1T+4EgKcAR0dHqKqKaZqYpollWe7aMAx37YV3j6qqHB4eOiIfAQjbtjuAa4BUKkWlUkGSpAZ44+/NmRMqL/x+P4uLi862ToW7Oufg4ICbm5sHyR8SaBbRNI2DgwPi8TjAkgK8C5DJZNB1/X8L1Go1MpmMI/BYAd4yTZNcLtcgcN8FfEigWSSXy2GaJoqijCpApFgsUigUqNVqf7P+VXLQLKDrOsVikXA4HFEArVwu+wzDcG9qM7kkSQCuiHMvvOTeWZIkSqUS4XAYBXhZrVaDQggqlUpDSP6tipqJHQQCAarVKkBeAX63bfv1lpYWNE3Dtu0GkWbcF38vALq6uhw7flWAnwKBwEwoFOL09NTd5ITkVZPsPRMKhQgEAgAvFGC7u7v7m1gsxt7eHuVyuSHO95E3i3jJA4EAsViM7u5ugG356uqqMjs722aa5tsXFxdu42puA95nb9twepGTh4GBASYnJ4lEIl8APyh1C54NDQ09jcfjFAoFstks9R7l5uQhD5x3kiTR399PPB5naGgI4BmAZNs2q6urN7IsP0kkEsTjcaLRaIOlTgk3w7snGo0yPDxMIpFAluU14AZAHh8fx7IsUqnUL0tLS9bg4OA7hUKB29tbyuUyhmH8Y9X4fD76+voYGxsjmUzS3t7+CfCV46U8MTGBbdtYlsXOzs7PKysrf46MjEx3dHQghGi4VJZlAeDz+QgGg/T29jI6OsrU1BTT09P4/f41LzmAWF9fR9M0F4ZhkEqlwsAH1Wp1U1VVTk5OyOfzFItFAILBIJFIhEePHjEyMkJbW9uDH32xsbHhkuu67sKyLHZ3d8PAMvCYu9+WaP3cS+A34AXw/X3EzvgLFKrw+QQN6BEAAAAASUVORK5CYII=";

			// Token: 0x040000B1 RID: 177
			private static string StatusNeedRestartBase64 = "iVBORw0KGgoAAAANSUhEUgAAABgAAAAYCAYAAADgdz34AAAACXBIWXMAAAsTAAALEwEAmpwYAAAIf2lUWHRYTUw6Y29tLmFkb2JlLnhtcAAAAAAAPD94cGFja2V0IGJlZ2luPSLvu78iIGlkPSJXNU0wTXBDZWhpSHpyZVN6TlRjemtjOWQiPz4gPHg6eG1wbWV0YSB4bWxuczp4PSJhZG9iZTpuczptZXRhLyIgeDp4bXB0az0iQWRvYmUgWE1QIENvcmUgNS42LWMxNDIgNzkuMTYwOTI0LCAyMDE3LzA3LzEzLTAxOjA2OjM5ICAgICAgICAiPiA8cmRmOlJERiB4bWxuczpyZGY9Imh0dHA6Ly93d3cudzMub3JnLzE5OTkvMDIvMjItcmRmLXN5bnRheC1ucyMiPiA8cmRmOkRlc2NyaXB0aW9uIHJkZjphYm91dD0iIiB4bWxuczp4bXA9Imh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC8iIHhtbG5zOmRjPSJodHRwOi8vcHVybC5vcmcvZGMvZWxlbWVudHMvMS4xLyIgeG1sbnM6eG1wTU09Imh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC9tbS8iIHhtbG5zOnN0RXZ0PSJodHRwOi8vbnMuYWRvYmUuY29tL3hhcC8xLjAvc1R5cGUvUmVzb3VyY2VFdmVudCMiIHhtbG5zOnN0UmVmPSJodHRwOi8vbnMuYWRvYmUuY29tL3hhcC8xLjAvc1R5cGUvUmVzb3VyY2VSZWYjIiB4bWxuczpwaG90b3Nob3A9Imh0dHA6Ly9ucy5hZG9iZS5jb20vcGhvdG9zaG9wLzEuMC8iIHhtcDpDcmVhdG9yVG9vbD0iQWRvYmUgUGhvdG9zaG9wIENDIChXaW5kb3dzKSIgeG1wOkNyZWF0ZURhdGU9IjIwMTgtMDktMDlUMTc6MDg6NTIrMDM6MDAiIHhtcDpNZXRhZGF0YURhdGU9IjIwMTgtMDktMDlUMTc6NTc6MTArMDM6MDAiIHhtcDpNb2RpZnlEYXRlPSIyMDE4LTA5LTA5VDE3OjU3OjEwKzAzOjAwIiBkYzpmb3JtYXQ9ImltYWdlL3BuZyIgeG1wTU06SW5zdGFuY2VJRD0ieG1wLmlpZDphYjljYTE2MS01NTA1LTM2NDItYjBmZi04NWM2YTQ4OTQzOTMiIHhtcE1NOkRvY3VtZW50SUQ9ImFkb2JlOmRvY2lkOnBob3Rvc2hvcDpkZjAzYzgxNS01ZGFhLTZjNDUtOWU4ZC03NWJhYWViNWY0OGEiIHhtcE1NOk9yaWdpbmFsRG9jdW1lbnRJRD0ieG1wLmRpZDplODZhMjVmNi1lNmU0LTdlNDEtYWI0MC02MzZkMzljZDkwZjgiIHBob3Rvc2hvcDpDb2xvck1vZGU9IjMiPiA8eG1wTU06SGlzdG9yeT4gPHJkZjpTZXE+IDxyZGY6bGkgc3RFdnQ6YWN0aW9uPSJjcmVhdGVkIiBzdEV2dDppbnN0YW5jZUlEPSJ4bXAuaWlkOmU4NmEyNWY2LWU2ZTQtN2U0MS1hYjQwLTYzNmQzOWNkOTBmOCIgc3RFdnQ6d2hlbj0iMjAxOC0wOS0wOVQxNzowODo1MiswMzowMCIgc3RFdnQ6c29mdHdhcmVBZ2VudD0iQWRvYmUgUGhvdG9zaG9wIENDIChXaW5kb3dzKSIvPiA8cmRmOmxpIHN0RXZ0OmFjdGlvbj0ic2F2ZWQiIHN0RXZ0Omluc3RhbmNlSUQ9InhtcC5paWQ6MGE1N2VhNDUtMjc3ZC01MjQxLWE2MjktYjlmYTFhYTNlNTk0IiBzdEV2dDp3aGVuPSIyMDE4LTA5LTA5VDE3OjU3OjEwKzAzOjAwIiBzdEV2dDpzb2Z0d2FyZUFnZW50PSJBZG9iZSBQaG90b3Nob3AgQ0MgKFdpbmRvd3MpIiBzdEV2dDpjaGFuZ2VkPSIvIi8+IDxyZGY6bGkgc3RFdnQ6YWN0aW9uPSJjb252ZXJ0ZWQiIHN0RXZ0OnBhcmFtZXRlcnM9ImZyb20gYXBwbGljYXRpb24vdm5kLmFkb2JlLnBob3Rvc2hvcCB0byBpbWFnZS9wbmciLz4gPHJkZjpsaSBzdEV2dDphY3Rpb249ImRlcml2ZWQiIHN0RXZ0OnBhcmFtZXRlcnM9ImNvbnZlcnRlZCBmcm9tIGFwcGxpY2F0aW9uL3ZuZC5hZG9iZS5waG90b3Nob3AgdG8gaW1hZ2UvcG5nIi8+IDxyZGY6bGkgc3RFdnQ6YWN0aW9uPSJzYXZlZCIgc3RFdnQ6aW5zdGFuY2VJRD0ieG1wLmlpZDphYjljYTE2MS01NTA1LTM2NDItYjBmZi04NWM2YTQ4OTQzOTMiIHN0RXZ0OndoZW49IjIwMTgtMDktMDlUMTc6NTc6MTArMDM6MDAiIHN0RXZ0OnNvZnR3YXJlQWdlbnQ9IkFkb2JlIFBob3Rvc2hvcCBDQyAoV2luZG93cykiIHN0RXZ0OmNoYW5nZWQ9Ii8iLz4gPC9yZGY6U2VxPiA8L3htcE1NOkhpc3Rvcnk+IDx4bXBNTTpEZXJpdmVkRnJvbSBzdFJlZjppbnN0YW5jZUlEPSJ4bXAuaWlkOjBhNTdlYTQ1LTI3N2QtNTI0MS1hNjI5LWI5ZmExYWEzZTU5NCIgc3RSZWY6ZG9jdW1lbnRJRD0ieG1wLmRpZDplODZhMjVmNi1lNmU0LTdlNDEtYWI0MC02MzZkMzljZDkwZjgiIHN0UmVmOm9yaWdpbmFsRG9jdW1lbnRJRD0ieG1wLmRpZDplODZhMjVmNi1lNmU0LTdlNDEtYWI0MC02MzZkMzljZDkwZjgiLz4gPC9yZGY6RGVzY3JpcHRpb24+IDwvcmRmOlJERj4gPC94OnhtcG1ldGE+IDw/eHBhY2tldCBlbmQ9InIiPz58w4sCAAAEb0lEQVRIiY2WT2gUdxTHP7/5t1vWTXc2bhNblQhuvbi2RaqyGonsQXuIqNFDCh5Kb3run7Q9FEqrYiltQduLJ0P2opKLVEW9SCIRFFtPQiAojWmi0U12NjuZnfn9etiZdLJG6YPHzG/mve/3fd/7Mb8RI8UiWiKBlkigJxKIRALNstAsiy3nztlAP/ARsAXoBDzgb2Ac+AMoAy94hYnRXbvQkskmiWWhJZN8MDSUAT4HBl6V2GIngNMrEYnR3buXgDXLYuvFi8eAM1HA81u3cB4+xJuawq/VELqO0daG2d7Oqk2byHZ3x/GOA2dXJrAsPrx8+Svge4Bn167x7OZN/GoVoesITQNNa2ZJiZISFQQY6TSr9+xh9d69EebXwA/RQv907VqErrPt6tVPgF8BJoeGmL50Cem6oFTTQ+DIle+jfJ/AcZi/f5+gXqetUAAoAY+B+wBiZMcOirdvvwlUACbPn+ef4WE000QYRtMjBUI0iZRaUhARyUaDzgMHeOfo0ah4G6gYstEA+BJg6sIFJgcHEaYJQYAwTYTvg6YhQm/iK1QQNIl8H9VoIH2fycFBtGSSNUeOAHwBDAilVBaYBbh78CDe7CyaZTWrNs2X+x9ZbA6q0UAFAdLzsLJZtg4PR1HtBs19zpNymYWJCYRhoBqNZe1BiBVbRKgkapPyfRYePeJJuczb/f0A/QawF2D2xg2CWg1hGMh47/+PghaSZ9evRwT7DOB93/d5cfcuvuMsBzaM/3ovxDIFS4OODzu8Vu7dw/d9DMN4zwA6qtUqlZkZkBLN89AAXQg0QAurFy0ESimQEiklEgiUQgISWJiZoVqtYtt2hwEs1mo1q26aSM9DhMC6UmiAUAotCBBACI8KXYY7SgJBbC2UwnEcbNvGAKZc1003bBvXcSACjlQohQBaJrBUrQqrjwgBrEwG13UBpg3goVLqXdXZSe3x4yWApepDMk2IZQpkDDQODmCtXx/d/mkAV1OpVK+xeTP1sTFk9FmIgQpAiz2PFMTbFM95q1AglUoBXNGAci6Xwy6VCDIZ6kqxoBQ1pahKSVVKHCmZb3En9q4WxteVIshksEslcrkcQFk7nc0+N03zZFdXF+meHhbDwMgXlMIJAeLuhO+iOFcpFpUi3dNDV1cXpmmeBJ5rYe9O5fN51vX2kuruxguD3VhyvcXdFmBPKVLd3azr7SWfzwOcimbJt7Zd0XX9WKlUYt2hQ6wqFvHCpIhs8TVrTylWFYus7+ujVCqh6/pxwq+zEQ1xIJP57USl0n748OHvLgBBMsmLO3fwq1VeZ2Y6jb1tG/n9++nr66Otre0bYqea+NG2l0n/aW7umO/7Z8bGxhgdHWVqZIT6xATe06f4tRoARiqFlcvxxoYNrNm5k2KxyPbt2zEM4+Uj8+dsFjcamJQsAr/MzdnAZ67rDjx48IDx8XGmp6ephmrS6TQdHR1s3LiRQqFAMpl89aF/NkbgxocG/D4/bwMfA/to/rasCfOmgL+AK8DQSsCR/QsjSb1FKvuN9QAAAABJRU5ErkJggg==";

			// Token: 0x040000B2 RID: 178
			private static string WWWBase64 = "iVBORw0KGgoAAAANSUhEUgAAAB8AAAAfCAYAAAAfrhY5AAAACXBIWXMAAA7EAAAOxAGVKw4bAAAGjWlUWHRYTUw6Y29tLmFkb2JlLnhtcAAAAAAAPD94cGFja2V0IGJlZ2luPSLvu78iIGlkPSJXNU0wTXBDZWhpSHpyZVN6TlRjemtjOWQiPz4gPHg6eG1wbWV0YSB4bWxuczp4PSJhZG9iZTpuczptZXRhLyIgeDp4bXB0az0iQWRvYmUgWE1QIENvcmUgNS42LWMxNDIgNzkuMTYwOTI0LCAyMDE3LzA3LzEzLTAxOjA2OjM5ICAgICAgICAiPiA8cmRmOlJERiB4bWxuczpyZGY9Imh0dHA6Ly93d3cudzMub3JnLzE5OTkvMDIvMjItcmRmLXN5bnRheC1ucyMiPiA8cmRmOkRlc2NyaXB0aW9uIHJkZjphYm91dD0iIiB4bWxuczp4bXA9Imh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC8iIHhtbG5zOmRjPSJodHRwOi8vcHVybC5vcmcvZGMvZWxlbWVudHMvMS4xLyIgeG1sbnM6cGhvdG9zaG9wPSJodHRwOi8vbnMuYWRvYmUuY29tL3Bob3Rvc2hvcC8xLjAvIiB4bWxuczp4bXBNTT0iaHR0cDovL25zLmFkb2JlLmNvbS94YXAvMS4wL21tLyIgeG1sbnM6c3RFdnQ9Imh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC9zVHlwZS9SZXNvdXJjZUV2ZW50IyIgeG1wOkNyZWF0b3JUb29sPSJBZG9iZSBQaG90b3Nob3AgQ0MgKFdpbmRvd3MpIiB4bXA6Q3JlYXRlRGF0ZT0iMjAxOC0wOS0xOFQyMDowMjo0OSswMzowMCIgeG1wOk1vZGlmeURhdGU9IjIwMTgtMDktMTlUMTI6MjE6MDkrMDM6MDAiIHhtcDpNZXRhZGF0YURhdGU9IjIwMTgtMDktMTlUMTI6MjE6MDkrMDM6MDAiIGRjOmZvcm1hdD0iaW1hZ2UvcG5nIiBwaG90b3Nob3A6Q29sb3JNb2RlPSIzIiB4bXBNTTpJbnN0YW5jZUlEPSJ4bXAuaWlkOjllZWQwYzk5LWQ4YmItMTk0Yi1hOTU2LWI0Mzg4MzZiNGE1NyIgeG1wTU06RG9jdW1lbnRJRD0iYWRvYmU6ZG9jaWQ6cGhvdG9zaG9wOjE0YmE2MTBjLTcxMzMtM2E0Yy05NDkyLWUwNTczZDE5YmUxOCIgeG1wTU06T3JpZ2luYWxEb2N1bWVudElEPSJ4bXAuZGlkOjRlYjUxNDViLTY5YjEtODE0Zi1hNmEyLWRhNGU3ZDliMjlmMyI+IDx4bXBNTTpIaXN0b3J5PiA8cmRmOlNlcT4gPHJkZjpsaSBzdEV2dDphY3Rpb249ImNyZWF0ZWQiIHN0RXZ0Omluc3RhbmNlSUQ9InhtcC5paWQ6NGViNTE0NWItNjliMS04MTRmLWE2YTItZGE0ZTdkOWIyOWYzIiBzdEV2dDp3aGVuPSIyMDE4LTA5LTE4VDIwOjAyOjQ5KzAzOjAwIiBzdEV2dDpzb2Z0d2FyZUFnZW50PSJBZG9iZSBQaG90b3Nob3AgQ0MgKFdpbmRvd3MpIi8+IDxyZGY6bGkgc3RFdnQ6YWN0aW9uPSJzYXZlZCIgc3RFdnQ6aW5zdGFuY2VJRD0ieG1wLmlpZDozYWU1NzdiOS00MWEwLTU1NGUtYTU1NC0zMmViZmI1ZDFjNzMiIHN0RXZ0OndoZW49IjIwMTgtMDktMThUMjA6MDY6MTErMDM6MDAiIHN0RXZ0OnNvZnR3YXJlQWdlbnQ9IkFkb2JlIFBob3Rvc2hvcCBDQyAoV2luZG93cykiIHN0RXZ0OmNoYW5nZWQ9Ii8iLz4gPHJkZjpsaSBzdEV2dDphY3Rpb249InNhdmVkIiBzdEV2dDppbnN0YW5jZUlEPSJ4bXAuaWlkOjllZWQwYzk5LWQ4YmItMTk0Yi1hOTU2LWI0Mzg4MzZiNGE1NyIgc3RFdnQ6d2hlbj0iMjAxOC0wOS0xOVQxMjoyMTowOSswMzowMCIgc3RFdnQ6c29mdHdhcmVBZ2VudD0iQWRvYmUgUGhvdG9zaG9wIENDIChXaW5kb3dzKSIgc3RFdnQ6Y2hhbmdlZD0iLyIvPiA8L3JkZjpTZXE+IDwveG1wTU06SGlzdG9yeT4gPC9yZGY6RGVzY3JpcHRpb24+IDwvcmRmOlJERj4gPC94OnhtcG1ldGE+IDw/eHBhY2tldCBlbmQ9InIiPz5HbzubAAAEM0lEQVRIicWXTWwVVRTHf2doQUKnMWkhgOK7o2gMoiCGHZBoQozs+LCyMOwq8T2iW1pJCCZQjStiZxpwZ4wp5WslCxdScFUaJMpHjBrmloABeWxmXiFt6RwXnfcYXqcfiTY9izfz7v3N+Z+cuffMuaKqiAgzWp8uKJSH3xC0U9DVCi2itKjwQOAByh+JOF8M3VvyK4ckmcmdqiKzEff86DOEdpDCzFHqEHA8LDYfmUncmVIwiHZ6fvS3F8SKyDpN2INqr6JXaWR5WHQFICy6kiSyQtGrqPZqwh5V2eAFsXpBdKfQE22fSiNX3PhxF8pJRFag2h8W3TYHeQ6R3Q1jC7aF7e69LD+0r+luw9iCbYjsRmSFLbm7gAsgK52E08aPD89KfE2fLhRhvwqjoMWw6L6zpk8XqnAE4K9Pl9zOc1QdF6HrrWPaGH7c9DawT2FMhM41fbpwWnEviL56VK6MoKyzxeZnwmJzDyL66H7lCoIR1Z35CaxZG+A9GI8vI6Jh0fVtqXmRiqx/VK6MGD/uysK1BVcIKu856LkZnP83U1DkXVtq+vGpBSckx+dUeEIESL55EowqAOnq/AnVSfsunZuUci+INWfs/bxxVMX48cXqnKpO/JggOmCC+GResF5PvNX40WDuXJ4IYPxo0OuJt+bPxae8IOqsic+H1SrcfFmDtfYMsJ2J5dAGnAB2p9cy0JLOAZwBNgHLsqwx5oS1tgxcNMbsALDWKnDfGLPMWlvPKnDWAQZSx8+mjgG2pKItdcEOAEvrWWttlb1Uxy+11uaxAJccoLqYXgE2p/ebgVdzMjUTWy8+LSthGAJcAx4CG4HvgA+B31PwOrA240zTIDYC3wJ7qqwxprZNrbXXgNemYMeNMWurRWYgBQD602s1wrxtVmXP17FZG5iGHYQntT2brvM8bQNMbf3TzNW/giw7kCd+C7gJ2AyYW2BS1taxU4nfMsZk2UFgfvf5vFY4ByZ6NOPHp/KguarttQiqjrwg7p/Tr1oQ/5z9qtWaCeNHQyLyQl60/7OFYdF9sa57ddrnfAEoIOx98j+jZ/y4ywtiLXRX1mefMX501Qti9bqjXdnx+vQaP/7AC2I1QfRbdrwQVN70glizPdykvt2W3I7FrU2LHEevGD8a8YK4hKq0NLgbUCyO5DYcVROhF+Vm4Z67IX3Hnxg/GnXQXxa3Ni2yJbcjy09qnW+0yajCYYFGoNvrqfRf3itjidABsPro8PN5wi/5D1dNRMD+C4fksempXBQ4KtAAfH6jTUbrn8k9NNiieyCBHajeAbaYID6NcBfV3seN4+cK3ZXlWX7V18Mrx+XxD6r6faKUvSA+K7BJ0dsJ7AiL7sHcTM3yrNYB8hGCmRacsFBVj9lS85fTQbM+KAJwUB2zfPh10aQDeFmVVoFWhbIIZeBPVI6E/zRdm+0p9V+lFDjVQcCm0AAAAABJRU5ErkJggg==";

			// Token: 0x040000B3 RID: 179
			private static string UpdatesBase64 = "iVBORw0KGgoAAAANSUhEUgAAAEIAAABCCAYAAADjVADoAAAACXBIWXMAAA7EAAAOxAGVKw4bAAAFwmlUWHRYTUw6Y29tLmFkb2JlLnhtcAAAAAAAPD94cGFja2V0IGJlZ2luPSLvu78iIGlkPSJXNU0wTXBDZWhpSHpyZVN6TlRjemtjOWQiPz4gPHg6eG1wbWV0YSB4bWxuczp4PSJhZG9iZTpuczptZXRhLyIgeDp4bXB0az0iQWRvYmUgWE1QIENvcmUgNS42LWMxNDIgNzkuMTYwOTI0LCAyMDE3LzA3LzEzLTAxOjA2OjM5ICAgICAgICAiPiA8cmRmOlJERiB4bWxuczpyZGY9Imh0dHA6Ly93d3cudzMub3JnLzE5OTkvMDIvMjItcmRmLXN5bnRheC1ucyMiPiA8cmRmOkRlc2NyaXB0aW9uIHJkZjphYm91dD0iIiB4bWxuczp4bXA9Imh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC8iIHhtbG5zOmRjPSJodHRwOi8vcHVybC5vcmcvZGMvZWxlbWVudHMvMS4xLyIgeG1sbnM6cGhvdG9zaG9wPSJodHRwOi8vbnMuYWRvYmUuY29tL3Bob3Rvc2hvcC8xLjAvIiB4bWxuczp4bXBNTT0iaHR0cDovL25zLmFkb2JlLmNvbS94YXAvMS4wL21tLyIgeG1sbnM6c3RFdnQ9Imh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC9zVHlwZS9SZXNvdXJjZUV2ZW50IyIgeG1wOkNyZWF0b3JUb29sPSJBZG9iZSBQaG90b3Nob3AgQ0MgKFdpbmRvd3MpIiB4bXA6Q3JlYXRlRGF0ZT0iMjAxOC0wOS0xOFQyMDozNjo0NSswMzowMCIgeG1wOk1vZGlmeURhdGU9IjIwMTgtMDktMTlUMTE6MDY6NTkrMDM6MDAiIHhtcDpNZXRhZGF0YURhdGU9IjIwMTgtMDktMTlUMTE6MDY6NTkrMDM6MDAiIGRjOmZvcm1hdD0iaW1hZ2UvcG5nIiBwaG90b3Nob3A6Q29sb3JNb2RlPSIzIiB4bXBNTTpJbnN0YW5jZUlEPSJ4bXAuaWlkOmE1Zjg4NDg3LWU0MmUtMDc0OS04MDYwLWE5YmMwNWM2Yzg2NCIgeG1wTU06RG9jdW1lbnRJRD0iYWRvYmU6ZG9jaWQ6cGhvdG9zaG9wOmY1M2Q1NTJhLWNiMDgtZDc0ZS1hOGE2LTI0YjQ2MzRlZWEyMyIgeG1wTU06T3JpZ2luYWxEb2N1bWVudElEPSJ4bXAuZGlkOjQxMDdiYjQ2LWRmYzEtNWI0Mi05ZDIxLTViZGM4YmVjMjE5ZCI+IDx4bXBNTTpIaXN0b3J5PiA8cmRmOlNlcT4gPHJkZjpsaSBzdEV2dDphY3Rpb249ImNyZWF0ZWQiIHN0RXZ0Omluc3RhbmNlSUQ9InhtcC5paWQ6NDEwN2JiNDYtZGZjMS01YjQyLTlkMjEtNWJkYzhiZWMyMTlkIiBzdEV2dDp3aGVuPSIyMDE4LTA5LTE4VDIwOjM2OjQ1KzAzOjAwIiBzdEV2dDpzb2Z0d2FyZUFnZW50PSJBZG9iZSBQaG90b3Nob3AgQ0MgKFdpbmRvd3MpIi8+IDxyZGY6bGkgc3RFdnQ6YWN0aW9uPSJzYXZlZCIgc3RFdnQ6aW5zdGFuY2VJRD0ieG1wLmlpZDphNWY4ODQ4Ny1lNDJlLTA3NDktODA2MC1hOWJjMDVjNmM4NjQiIHN0RXZ0OndoZW49IjIwMTgtMDktMTlUMTE6MDY6NTkrMDM6MDAiIHN0RXZ0OnNvZnR3YXJlQWdlbnQ9IkFkb2JlIFBob3Rvc2hvcCBDQyAoV2luZG93cykiIHN0RXZ0OmNoYW5nZWQ9Ii8iLz4gPC9yZGY6U2VxPiA8L3htcE1NOkhpc3Rvcnk+IDwvcmRmOkRlc2NyaXB0aW9uPiA8L3JkZjpSREY+IDwveDp4bXBtZXRhPiA8P3hwYWNrZXQgZW5kPSJyIj8+1SDzqQAAB2dJREFUeJztnG1sFMcdxp//7jl+OdsBjO00ChEmCTZqSAkJDqSlrutgjI9KNCIpTUKlVC2IM3yI+hKp+UDzqY3UqFLBl1hqFClJK6JKAZL4JdiOZacNoDa1jZTIEKilFBUwNdjGZ4x9u08/mNucz3tmd293D9T8Ps3O7sw8+3hm7r+zsxaS+ApAybSAm4VAPCEinjWypX1f0RSVKgoeAFAOyHIRFJPMF2ABABAYEZFxEhcBngJwUhGlP4uxnkMb9gx7pS0+IsRIuGzE5ramCj2g/YhkPURWisPeR0AXsJ+UFlVT33q/bueAmzo9MeKhfzRl3XFZe0oHwyJSmXaFpvCYUF4dD1z4U3f1i7G0a3PTiKquvYE8rXSnkD+HyNJ0xVmBwKBAXoqq519LxxDXjAh1RNbrYEQg9zsVkxbECeoSbt2462+OiqdrxNaPX86NRnN+L8AOT2daK5AEpCkayH2uu/rZSdtF4dCIzW1NFVog9peM9YIUEOgDtR+0bthzynIZp0bUHdlfIyIHRaTAgVY/GAO4peWxhi4rF8fv39ZPWl3H/q2KojTfxCYAQCEgrXUd+7faKWTZiFBn5AmBHACQbVua/2QL5ECo45XvWy1gaWhs6ox8F2SrQG5LX6N/EJyCyKbWmvCHKa+xOkfMRIixY4Dc7oFWH+AoqVemmkAtzRGb323K01Xtba9MKMjKxrriMqxadBdU8er5T24XUQ5Udb2eM99VgflO6rnay5h5UHKdewqK8ZvV30MwMDPlDI4P4/lPDiMau+ZBa/JgMDbxOwC7U12R8s8Q6oisB7jTA1UAgO3L1hgmAEBZfhE23/V1r5oDgHB9Z+OjqU6aGlHVtTeggxEvI8a7gwvn5C0xyXMNESGlsaprr+koMDUiGCvZ4XXUqJjMCQJvI3UBVuXHSn9sqic547pjv/BUUQbRhc+b9Yo5RgS14mf8epTOBAJZFtRKtiXnmwwNJeyHoAzTkJwxy4j6I40rAKzxTU7GkLWhI6/cl5gzu0cInvFVTwahom9PPJ5lBIGQv3IyByn1iceGEVva9xVBZKX/kjKEcFXoo4gRuBg/I1NUqkTcfeFzR24hau9cAdUkLgsG5j7ILitYjGfvXTsnX6OOD/4zgAtXx1zTJhCVk/q3ARwGEoyg4AG3w5mNd67Ak0tXW77+7uBC04hzBsEbZ467I8yoUr6B60Yk9ABZ7m4rwMEv+vGvK/9Nu57B8WEc/vcJFxTNwbhnwwgRVrjdytj0JF7ofS8tMwbHh/FC73sYnbrqojKD8njCMIJAkRctpWOGxyaAQEk8/WWPADxbgXJihtcmAAAohfFkQo/wdmXajhm+mAAAQuOefd0fYcUM30xIImFo8IofDY5NT+JXKczw3QSKcc+Jk+WoP60DV0zMyEhPEBoRWuJk6dmuFDPiZnw6cg6fjZzPyHAQYCie/jKypAyI4EG7lW1fVolHipei/9JZ/PH0UdjZnHZlehK//OSQ3SYNshQVeyqqUJZfhI5zJ50EXSfjiYQlK56CzTXDewuKsa3sIQAzq9B9l87i78Nf2BXjmO+U3oear83ERD8tWIyjFwcxNGlrqjNe+hhDQxGl366Qhdl5s45Lcv19N7wgO9dIC4DinHx7FZDGPRtGZDHWQ0BPX96tAUFNcpSe+LFhxKENe4YFtN0rblUE6G1eH74cP569QkVp8V9SZki+11lGqJr6lr9yMocW0N9MPJ71ouP9up0Dm9ojx0XwiJPK1xaXoSTHvwmzvLDUUTmCR49U7z6dmGfyHpARQBwZsXrREqxetMSROD8hlcbkvDkPXROBoT8TGLRS4dXYtBu6XGNs2sLOQvLM1cD5t5Oz5xjRXf1iTCAvWWn4s9FzvgZQ89Fz4TTORi/f8DqK/NZsp67pK/Koev61YKw0fKNNIjqJX/c1Y8FtuchRsyyLdpuJ2JSl3kCgL//S4tfNzqXcQ1XXvv9bCqQn47tqXYKATh3fbKsNH5uVf6M9VG0bdv8Vglc91ucnjckmJDLvClVe3uTPyFs/2iTxT05Nz7vn44bbCzd2RspV8vitvL0wpvLh5LjBOGt1C/IHNeGTFHmc4JTLCv3gGkUeT2VCIpYWb1trwh+Kjh8S1NLX5g8ENRE8Od+u20Qsr2K31Da8Q3AbAC82QroLOalAeaK5Jvyu1SK2P1Oo72isBnDwZp0zSIyQ3NJW29Bt7XoHnykAQMtjDV2iK2sI9Nkt6z3sVSiVVk1IxNELnubaXZ9PqLnrCERsrdZ6BAGd4B/0qdi65tpdnzupI+2P2+o7Gx+ljojM7DXIAOzVdQnPFyzNW9rp0Eimpabh44nA0MPU9R1Wn1pdgTwD8CdRdajSqQmJuPoBbFXX3kBQK9lGICyQdWlXaALBowJEourQgZvuA1gzNrXvWw6oTwMIQbhKIKqTeghqAvSS0qIF9DetBEe26vfaiERCH0UW6tdYBcpKEVaQUg5gMcBCyPWfYXIUkDERXgRwipQBgX4iKzDdfbj6uRGvtM0x4v+dr/5/xHX+BywfMF35GGAAAAAAAElFTkSuQmCC";

			// Token: 0x040000B4 RID: 180
			private static string QuestionBase64 = "iVBORw0KGgoAAAANSUhEUgAAABQAAAAWCAYAAADAQbwGAAABN2lDQ1BBZG9iZSBSR0IgKDE5OTgpAAAokZWPv0rDUBSHvxtFxaFWCOLgcCdRUGzVwYxJW4ogWKtDkq1JQ5ViEm6uf/oQjm4dXNx9AidHwUHxCXwDxamDQ4QMBYvf9J3fORzOAaNi152GUYbzWKt205Gu58vZF2aYAoBOmKV2q3UAECdxxBjf7wiA10277jTG+38yH6ZKAyNguxtlIYgK0L/SqQYxBMygn2oQD4CpTto1EE9AqZf7G1AKcv8ASsr1fBBfgNlzPR+MOcAMcl8BTB1da4Bakg7UWe9Uy6plWdLuJkEkjweZjs4zuR+HiUoT1dFRF8jvA2AxH2w3HblWtay99X/+PRHX82Vun0cIQCw9F1lBeKEuf1UYO5PrYsdwGQ7vYXpUZLs3cLcBC7dFtlqF8hY8Dn8AwMZP/fNTP8gAAAAJcEhZcwAACxMAAAsTAQCanBgAAAj9aVRYdFhNTDpjb20uYWRvYmUueG1wAAAAAAA8P3hwYWNrZXQgYmVnaW49Iu+7vyIgaWQ9Ilc1TTBNcENlaGlIenJlU3pOVGN6a2M5ZCI/PiA8eDp4bXBtZXRhIHhtbG5zOng9ImFkb2JlOm5zOm1ldGEvIiB4OnhtcHRrPSJBZG9iZSBYTVAgQ29yZSA1LjYtYzE0MiA3OS4xNjA5MjQsIDIwMTcvMDcvMTMtMDE6MDY6MzkgICAgICAgICI+IDxyZGY6UkRGIHhtbG5zOnJkZj0iaHR0cDovL3d3dy53My5vcmcvMTk5OS8wMi8yMi1yZGYtc3ludGF4LW5zIyI+IDxyZGY6RGVzY3JpcHRpb24gcmRmOmFib3V0PSIiIHhtbG5zOnhtcD0iaHR0cDovL25zLmFkb2JlLmNvbS94YXAvMS4wLyIgeG1sbnM6ZGM9Imh0dHA6Ly9wdXJsLm9yZy9kYy9lbGVtZW50cy8xLjEvIiB4bWxuczp4bXBNTT0iaHR0cDovL25zLmFkb2JlLmNvbS94YXAvMS4wL21tLyIgeG1sbnM6c3RFdnQ9Imh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC9zVHlwZS9SZXNvdXJjZUV2ZW50IyIgeG1sbnM6c3RSZWY9Imh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC9zVHlwZS9SZXNvdXJjZVJlZiMiIHhtbG5zOnBob3Rvc2hvcD0iaHR0cDovL25zLmFkb2JlLmNvbS9waG90b3Nob3AvMS4wLyIgeG1wOkNyZWF0b3JUb29sPSJBZG9iZSBQaG90b3Nob3AgQ0MgKFdpbmRvd3MpIiB4bXA6Q3JlYXRlRGF0ZT0iMjAyMi0xMC0wOFQxMDowNzoxNiswMzowMCIgeG1wOk1ldGFkYXRhRGF0ZT0iMjAyMi0xMC0wOFQxMjowOTo0NiswMzowMCIgeG1wOk1vZGlmeURhdGU9IjIwMjItMTAtMDhUMTI6MDk6NDYrMDM6MDAiIGRjOmZvcm1hdD0iaW1hZ2UvcG5nIiB4bXBNTTpJbnN0YW5jZUlEPSJ4bXAuaWlkOjFlYmE4Yjg0LWZhMGEtOWY0MS05OTE3LWIwN2U0ZjMxMTlhMiIgeG1wTU06RG9jdW1lbnRJRD0iYWRvYmU6ZG9jaWQ6cGhvdG9zaG9wOjFiZDVlYzRmLTNjOGQtN2M0NS1hZWMzLTI2NzE4YTZhNGI0YiIgeG1wTU06T3JpZ2luYWxEb2N1bWVudElEPSJ4bXAuZGlkOjcwZTcwODU1LWE2NzMtNDY0NC04MmMxLTE5MmVhNWM5YTJjZiIgcGhvdG9zaG9wOkNvbG9yTW9kZT0iMyI+IDx4bXBNTTpIaXN0b3J5PiA8cmRmOlNlcT4gPHJkZjpsaSBzdEV2dDphY3Rpb249ImNyZWF0ZWQiIHN0RXZ0Omluc3RhbmNlSUQ9InhtcC5paWQ6NzBlNzA4NTUtYTY3My00NjQ0LTgyYzEtMTkyZWE1YzlhMmNmIiBzdEV2dDp3aGVuPSIyMDIyLTEwLTA4VDEwOjA3OjE2KzAzOjAwIiBzdEV2dDpzb2Z0d2FyZUFnZW50PSJBZG9iZSBQaG90b3Nob3AgQ0MgKFdpbmRvd3MpIi8+IDxyZGY6bGkgc3RFdnQ6YWN0aW9uPSJzYXZlZCIgc3RFdnQ6aW5zdGFuY2VJRD0ieG1wLmlpZDo0Y2QwZDZjOC1hZjJiLTQ3NGYtYThlZS04NDQyYWIzMzMxNGQiIHN0RXZ0OndoZW49IjIwMjItMTAtMDhUMTI6MDk6NDYrMDM6MDAiIHN0RXZ0OnNvZnR3YXJlQWdlbnQ9IkFkb2JlIFBob3Rvc2hvcCBDQyAoV2luZG93cykiIHN0RXZ0OmNoYW5nZWQ9Ii8iLz4gPHJkZjpsaSBzdEV2dDphY3Rpb249ImNvbnZlcnRlZCIgc3RFdnQ6cGFyYW1ldGVycz0iZnJvbSBhcHBsaWNhdGlvbi92bmQuYWRvYmUucGhvdG9zaG9wIHRvIGltYWdlL3BuZyIvPiA8cmRmOmxpIHN0RXZ0OmFjdGlvbj0iZGVyaXZlZCIgc3RFdnQ6cGFyYW1ldGVycz0iY29udmVydGVkIGZyb20gYXBwbGljYXRpb24vdm5kLmFkb2JlLnBob3Rvc2hvcCB0byBpbWFnZS9wbmciLz4gPHJkZjpsaSBzdEV2dDphY3Rpb249InNhdmVkIiBzdEV2dDppbnN0YW5jZUlEPSJ4bXAuaWlkOjFlYmE4Yjg0LWZhMGEtOWY0MS05OTE3LWIwN2U0ZjMxMTlhMiIgc3RFdnQ6d2hlbj0iMjAyMi0xMC0wOFQxMjowOTo0NiswMzowMCIgc3RFdnQ6c29mdHdhcmVBZ2VudD0iQWRvYmUgUGhvdG9zaG9wIENDIChXaW5kb3dzKSIgc3RFdnQ6Y2hhbmdlZD0iLyIvPiA8L3JkZjpTZXE+IDwveG1wTU06SGlzdG9yeT4gPHhtcE1NOkRlcml2ZWRGcm9tIHN0UmVmOmluc3RhbmNlSUQ9InhtcC5paWQ6NGNkMGQ2YzgtYWYyYi00NzRmLWE4ZWUtODQ0MmFiMzMzMTRkIiBzdFJlZjpkb2N1bWVudElEPSJ4bXAuZGlkOjcwZTcwODU1LWE2NzMtNDY0NC04MmMxLTE5MmVhNWM5YTJjZiIgc3RSZWY6b3JpZ2luYWxEb2N1bWVudElEPSJ4bXAuZGlkOjcwZTcwODU1LWE2NzMtNDY0NC04MmMxLTE5MmVhNWM5YTJjZiIvPiA8cGhvdG9zaG9wOlRleHRMYXllcnM+IDxyZGY6QmFnPiA8cmRmOmxpIHBob3Rvc2hvcDpMYXllck5hbWU9Ij8iIHBob3Rvc2hvcDpMYXllclRleHQ9Ij8iLz4gPC9yZGY6QmFnPiA8L3Bob3Rvc2hvcDpUZXh0TGF5ZXJzPiA8L3JkZjpEZXNjcmlwdGlvbj4gPC9yZGY6UkRGPiA8L3g6eG1wbWV0YT4gPD94cGFja2V0IGVuZD0iciI/Pm3hzHgAAAEiSURBVDiNrZXhbYMwEEafrSxAR2AFOkI6Ah0hmcBihuAJwgh0hGaEsEJHgA3s/DCoBIxt0n4SEtadH3dn3yGstXilZQacgArIZpYG+EKZm2+b3IAdgR4ogHeUESgjgDNQAt9oWfm2ilWEWhbAHRhG2M/CfgKu4+qMMk0swunLU8rPcoBh4RsEzutVeOzMgDla5jFgs/GepHUNU6Rlj8tkQJm3ucl/ymFYyW9ZLn+L0N3NO5ADN5T5WLrsjbANwfYBtbwCR+CyBQPAWht/alHZWlhbiyrmmwrsbS3aFN94yq4VMzwn6lNKDd0VUab7L6ADuSsT1WudEtD+TonoEPXQssUN1Q74XM3HhcIRuqlcjqsC33zcBXxBMWADTD+jjoT5+AD4rb8zjOF5rwAAAABJRU5ErkJggg==";

			// Token: 0x040000B5 RID: 181
			private static string TooltipBase64 = "iVBORw0KGgoAAAANSUhEUgAAAAIAAAACCAYAAABytg0kAAAAAXNSR0IArs4c6QAAABRJREFUGFdjTE5O/s/AwMDACGMAAC3JBFO8wVSyAAAAAElFTkSuQmCC";

			// Token: 0x040000B6 RID: 182
			public static Texture2D Window = null;

			// Token: 0x040000B7 RID: 183
			public static Texture2D SettingsNormal = null;

			// Token: 0x040000B8 RID: 184
			public static Texture2D SettingsActive = null;

			// Token: 0x040000B9 RID: 185
			public static Texture2D StatusActive = null;

			// Token: 0x040000BA RID: 186
			public static Texture2D StatusInactive = null;

			// Token: 0x040000BB RID: 187
			public static Texture2D StatusNeedRestart = null;

			// Token: 0x040000BC RID: 188
			public static Texture2D WWW = null;

			// Token: 0x040000BD RID: 189
			public static Texture2D Updates = null;

			// Token: 0x040000BE RID: 190
			public static Texture2D Question = null;

			// Token: 0x040000BF RID: 191
			public static Texture2D Tooltip = null;
		}

		// Token: 0x0200002E RID: 46
		public class ModEntry
		{
			// Token: 0x17000028 RID: 40
			// (get) Token: 0x06000106 RID: 262 RVA: 0x00008761 File Offset: 0x00006961
			public Assembly Assembly
			{
				get
				{
					return this.mAssembly;
				}
			}

			/// <summary>
			/// Does the mod use a dll [0.26.0]
			/// </summary>
			// Token: 0x17000029 RID: 41
			// (get) Token: 0x06000107 RID: 263 RVA: 0x00008769 File Offset: 0x00006969
			public bool HasAssembly
			{
				get
				{
					return !string.IsNullOrEmpty(this.Info.AssemblyName) || !string.IsNullOrEmpty(this.Info.EntryMethod);
				}
			}

			/// <summary>
			/// Show button to reload the mod [0.14.0]
			/// </summary>
			// Token: 0x1700002A RID: 42
			// (get) Token: 0x06000108 RID: 264 RVA: 0x00008792 File Offset: 0x00006992
			// (set) Token: 0x06000109 RID: 265 RVA: 0x0000879A File Offset: 0x0000699A
			public bool CanReload { get; private set; }

			/// <summary>
			/// Has been launched at least once
			/// </summary>
			// Token: 0x1700002B RID: 43
			// (get) Token: 0x0600010A RID: 266 RVA: 0x000087A3 File Offset: 0x000069A3
			public bool Started
			{
				get
				{
					return this.mStarted;
				}
			}

			// Token: 0x1700002C RID: 44
			// (get) Token: 0x0600010B RID: 267 RVA: 0x000087AB File Offset: 0x000069AB
			public bool ErrorOnLoading
			{
				get
				{
					return this.mErrorOnLoading;
				}
			}

			/// <summary>
			/// Return TRUE if OnToggle exists
			/// </summary>
			// Token: 0x1700002D RID: 45
			// (get) Token: 0x0600010C RID: 268 RVA: 0x000087B3 File Offset: 0x000069B3
			public bool Toggleable
			{
				get
				{
					return this.OnToggle != null || !this.HasAssembly;
				}
			}

			/// <summary>
			/// Return TRUE if Assembly is loaded [0.13.1]
			/// </summary>
			// Token: 0x1700002E RID: 46
			// (get) Token: 0x0600010D RID: 269 RVA: 0x000087C8 File Offset: 0x000069C8
			public bool Loaded
			{
				get
				{
					return this.Assembly != null || (!this.HasAssembly && this.mStarted);
				}
			}

			/// <summary>
			/// Activates or deactivates the mod by calling OnToggle if present
			/// </summary>
			// Token: 0x1700002F RID: 47
			// (get) Token: 0x0600010E RID: 270 RVA: 0x000087E4 File Offset: 0x000069E4
			// (set) Token: 0x0600010F RID: 271 RVA: 0x000087EC File Offset: 0x000069EC
			public bool Active
			{
				get
				{
					return this.mActive;
				}
				set
				{
					if (value && !this.Loaded)
					{
						Stopwatch stopwatch = Stopwatch.StartNew();
						this.Load();
						this.Logger.NativeLog(string.Format("Loading time {0:f2} s.", (float)stopwatch.ElapsedMilliseconds / 1000f));
						return;
					}
					if (!this.mStarted || this.mErrorOnLoading)
					{
						return;
					}
					try
					{
						if (value)
						{
							if (!this.mActive)
							{
								if (this.OnToggle == null || this.OnToggle(this, true))
								{
									this.mActive = true;
									this.Logger.Log("Active.");
									UnityModManager.GameScripts.OnModToggle(this, true);
									if (UnityModManager.toggleModsListen != null)
									{
										UnityModManager.toggleModsListen(this, true);
									}
								}
								else
								{
									this.Logger.Log("Unsuccessfully.");
									this.Logger.NativeLog("OnToggle(true) failed.");
								}
							}
						}
						else if (!UnityModManager.forbidDisableMods)
						{
							if (this.mActive)
							{
								if ((this.OnToggle != null && this.OnToggle(this, false)) || !this.HasAssembly)
								{
									this.mActive = false;
									this.Logger.Log("Inactive.");
									UnityModManager.GameScripts.OnModToggle(this, false);
									if (UnityModManager.toggleModsListen != null)
									{
										UnityModManager.toggleModsListen(this, false);
									}
								}
								else if (this.OnToggle != null)
								{
									this.Logger.NativeLog("OnToggle(false) failed.");
								}
							}
						}
					}
					catch (Exception ex)
					{
						this.Logger.LogException("OnToggle", ex);
					}
				}
			}

			// Token: 0x06000110 RID: 272 RVA: 0x00008980 File Offset: 0x00006B80
			public ModEntry(UnityModManager.ModInfo info, string path)
			{
				this.Info = info;
				this.Path = path;
				this.Logger = new UnityModManager.ModEntry.ModLogger(this.Info.Id);
				this.Version = UnityModManager.ParseVersion(info.Version);
				this.ManagerVersion = ((!string.IsNullOrEmpty(info.ManagerVersion)) ? UnityModManager.ParseVersion(info.ManagerVersion) : ((!string.IsNullOrEmpty(UnityModManager.Config.MinimalManagerVersion)) ? UnityModManager.ParseVersion(UnityModManager.Config.MinimalManagerVersion) : new Version()));
				this.GameVersion = ((!string.IsNullOrEmpty(info.GameVersion)) ? UnityModManager.ParseVersion(info.GameVersion) : new Version());
				if (info.Requirements != null && info.Requirements.Length != 0)
				{
					Regex regex = new Regex("(.*)-(\\d+\\.\\d+\\.\\d+).*");
					foreach (string text in info.Requirements)
					{
						Match match = regex.Match(text);
						if (match.Success)
						{
							this.Requirements.Add(match.Groups[1].Value, UnityModManager.ParseVersion(match.Groups[2].Value));
						}
						else if (!this.Requirements.ContainsKey(text))
						{
							this.Requirements.Add(text, null);
						}
					}
				}
				if (info.LoadAfter != null && info.LoadAfter.Length != 0)
				{
					this.LoadAfter.AddRange(info.LoadAfter);
				}
			}

			// Token: 0x06000111 RID: 273 RVA: 0x00008B44 File Offset: 0x00006D44
			public bool Load()
			{
				if (this.Loaded)
				{
					return !this.mErrorOnLoading;
				}
				this.mErrorOnLoading = false;
				this.Logger.Log("Version '" + this.Info.Version + "'. Loading.");
				if (string.IsNullOrEmpty(this.Info.AssemblyName) && !string.IsNullOrEmpty(this.Info.EntryMethod))
				{
					this.mErrorOnLoading = true;
					this.Logger.Error("AssemblyName is null.");
				}
				if (!string.IsNullOrEmpty(this.Info.AssemblyName) && string.IsNullOrEmpty(this.Info.EntryMethod))
				{
					this.mErrorOnLoading = true;
					this.Logger.Error("EntryMethod is null.");
				}
				if (!string.IsNullOrEmpty(this.Info.ManagerVersion) && this.ManagerVersion > UnityModManager.GetVersion())
				{
					this.mErrorOnLoading = true;
					this.Logger.Error("Mod Manager must be version '" + this.Info.ManagerVersion + "' or higher.");
				}
				if (!string.IsNullOrEmpty(this.Info.GameVersion) && UnityModManager.gameVersion != UnityModManager.VER_0 && this.GameVersion > UnityModManager.gameVersion)
				{
					this.mErrorOnLoading = true;
					this.Logger.Error("Game must be version '" + this.Info.GameVersion + "' or higher.");
				}
				if (this.Requirements.Count > 0)
				{
					foreach (KeyValuePair<string, Version> keyValuePair in this.Requirements)
					{
						string key = keyValuePair.Key;
						UnityModManager.ModEntry modEntry = UnityModManager.FindMod(key);
						if (modEntry == null)
						{
							this.mErrorOnLoading = true;
							this.Logger.Error("Required mod '" + key + "' missing.");
						}
						else if (keyValuePair.Value != null && keyValuePair.Value > modEntry.Version)
						{
							this.mErrorOnLoading = true;
							this.Logger.Error(string.Format("Required mod '{0}' must be version '{1}' or higher.", key, keyValuePair.Value));
						}
						else if (!modEntry.Active)
						{
							modEntry.Enabled = true;
							modEntry.Active = true;
							if (!modEntry.Active)
							{
								this.Logger.Log("Required mod '" + key + "' inactive.");
							}
						}
					}
				}
				if (this.LoadAfter.Count > 0)
				{
					foreach (string text in this.LoadAfter)
					{
						UnityModManager.ModEntry modEntry2 = UnityModManager.FindMod(text);
						if (modEntry2 == null)
						{
							this.Logger.Log("Optional mod '" + text + "' not found.");
						}
						else if (!modEntry2.Active && modEntry2.Enabled)
						{
							modEntry2.Active = true;
							if (!modEntry2.Active)
							{
								this.Logger.Log("Optional mod '" + text + "' enabled, but inactive.");
							}
						}
					}
				}
				if (this.mErrorOnLoading)
				{
					return false;
				}
				if (!this.HasAssembly)
				{
					this.mStarted = true;
					this.Active = true;
					return true;
				}
				string text2 = global::System.IO.Path.Combine(this.Path, this.Info.AssemblyName);
				string text3 = text2.Replace(".dll", ".pdb");
				string text4 = string.Empty;
				string[] commandLineArgs = Environment.GetCommandLineArgs();
				int num = Array.IndexOf<string>(commandLineArgs, "--umm-" + this.Info.Id + "-assembly-path");
				if (num != -1 && commandLineArgs.Length > num + 1)
				{
					text2 = (text4 = commandLineArgs[num + 1]);
				}
				if (File.Exists(text2))
				{
					if (!string.IsNullOrEmpty(text4))
					{
						try
						{
							this.mAssembly = Assembly.LoadFrom(text2);
							this.mFirstLoading = false;
							goto IL_0842;
						}
						catch (Exception ex)
						{
							this.mErrorOnLoading = true;
							this.Logger.Error("Error loading file '" + text2 + "'.");
							this.Logger.LogException(ex);
							return false;
						}
					}
					try
					{
						string text5 = text2;
						string text6 = text3;
						bool flag = false;
						if (this.mFirstLoading)
						{
							ushort num2 = (ushort)((long)new FileInfo(text2).LastWriteTimeUtc.GetHashCode() + (long)UnityModManager.version.GetHashCode() + (long)this.ManagerVersion.GetHashCode()).GetHashCode();
							text5 = text2 + string.Format(".{0}.cache", num2);
							text6 = text5 + ".pdb";
							flag = File.Exists(text5);
							if (!flag)
							{
								foreach (string text7 in Directory.GetFiles(this.Path, "*.cache*"))
								{
									try
									{
										File.Delete(text7);
									}
									catch (Exception)
									{
									}
								}
							}
						}
						if (this.ManagerVersion >= UnityModManager.VER_0_13)
						{
							int i;
							if (this.mFirstLoading)
							{
								if (!flag)
								{
									bool flag2 = false;
									ModuleDefMD moduleDefMD = ModuleDefMD.Load(File.ReadAllBytes(text2), null);
									foreach (AssemblyRef assemblyRef in moduleDefMD.GetAssemblyRefs())
									{
										if (assemblyRef.FullName.StartsWith("0Harmony, Version=1."))
										{
											assemblyRef.Name = "0Harmony-1.2";
											flag2 = true;
										}
									}
									if (flag2)
									{
										moduleDefMD.Write(text5);
									}
									else
									{
										File.Copy(text2, text5, true);
									}
									if (File.Exists(text3))
									{
										File.Copy(text3, text6, true);
									}
								}
								this.mAssembly = Assembly.LoadFrom(text5);
								Type[] types = this.mAssembly.GetTypes();
								for (i = 0; i < types.Length; i++)
								{
									if (types[i].GetCustomAttributes(typeof(EnableReloadingAttribute), true).Any<object>())
									{
										this.CanReload = true;
										break;
									}
								}
								goto IL_0800;
							}
							ModuleDefMD moduleDefMD2 = ModuleDefMD.Load(File.ReadAllBytes(text2), null);
							AssemblyDef assembly = moduleDefMD2.Assembly;
							string text8 = assembly.Name;
							i = this.mReloaderCount + 1;
							this.mReloaderCount = i;
							assembly.Name = text8 + i.ToString();
							using (MemoryStream memoryStream = new MemoryStream())
							{
								moduleDefMD2.Write(memoryStream);
								if (File.Exists(text3))
								{
									this.mAssembly = Assembly.Load(memoryStream.ToArray(), File.ReadAllBytes(text3));
								}
								else
								{
									this.mAssembly = Assembly.Load(memoryStream.ToArray());
								}
								goto IL_0800;
							}
						}
						if (!flag)
						{
							bool flag3 = false;
							ModuleDefMD moduleDefMD3 = ModuleDefMD.Load(File.ReadAllBytes(text2), null);
							foreach (TypeRef typeRef in moduleDefMD3.GetTypeRefs())
							{
								if (typeRef.FullName == "UnityModManagerNet.UnityModManager")
								{
									typeRef.ResolutionScope = new AssemblyRefUser(UnityModManager.thisModuleDef.Assembly);
									flag3 = true;
								}
							}
							foreach (MemberRef memberRef in from member in moduleDefMD3.GetMemberRefs()
								where member.IsFieldRef
								select member)
							{
								if (memberRef.Name == "modsPath" && memberRef.Class.FullName == "UnityModManagerNet.UnityModManager")
								{
									memberRef.Name = "OldModsPath";
									flag3 = true;
								}
							}
							foreach (AssemblyRef assemblyRef2 in moduleDefMD3.GetAssemblyRefs())
							{
								if (assemblyRef2.FullName.StartsWith("0Harmony, Version=1."))
								{
									assemblyRef2.Name = "0Harmony-1.2";
									flag3 = true;
								}
							}
							if (flag3)
							{
								moduleDefMD3.Write(text5);
							}
							else
							{
								File.Copy(text2, text5, true);
							}
						}
						this.mAssembly = Assembly.LoadFile(text5);
						IL_0800:
						this.mFirstLoading = false;
					}
					catch (Exception ex2)
					{
						this.mErrorOnLoading = true;
						this.Logger.Error("Error loading file '" + text2 + "'.");
						this.Logger.LogException(ex2);
						return false;
					}
					IL_0842:
					try
					{
						object[] array = new object[] { this };
						Type[] array2 = new Type[] { typeof(UnityModManager.ModEntry) };
						if (this.FindMethod(this.Info.EntryMethod, array2, false) == null)
						{
							array = null;
							array2 = null;
						}
						object obj;
						if (!this.Invoke(this.Info.EntryMethod, out obj, array, array2) || (obj != null && !(bool)obj))
						{
							this.mErrorOnLoading = true;
							this.Logger.Log("Not loaded.");
						}
					}
					catch (Exception ex3)
					{
						this.mErrorOnLoading = true;
						this.Logger.Log(ex3.ToString());
						return false;
					}
					this.mStarted = true;
					if (!this.mErrorOnLoading)
					{
						this.Active = true;
						return true;
					}
					return false;
				}
				this.mErrorOnLoading = true;
				this.Logger.Error("File '" + text2 + "' not found.");
				return false;
			}

			// Token: 0x06000112 RID: 274 RVA: 0x0000957C File Offset: 0x0000777C
			internal void LoadSkins()
			{
				foreach (UnityModManager.TextureReplacer.Skin skin in this.Skins)
				{
					if (!UnityModManager.allSkins.Contains(skin))
					{
						UnityModManager.allSkins.Add(skin);
					}
					foreach (KeyValuePair<string, UnityModManager.TextureReplacer.Skin.texture> keyValuePair in skin.textures)
					{
						Texture2D texture2D = Utils.LoadTexture(keyValuePair.Value.Path);
						keyValuePair.Value.Texture = texture2D;
					}
				}
			}

			// Token: 0x06000113 RID: 275 RVA: 0x0000963C File Offset: 0x0000783C
			internal void Reload()
			{
				if (!this.mStarted || !this.CanReload)
				{
					return;
				}
				if (this.OnSaveGUI != null)
				{
					this.OnSaveGUI(this);
				}
				this.Logger.Log("Reloading...");
				if (this.Toggleable)
				{
					bool forbidDisableMods = UnityModManager.forbidDisableMods;
					UnityModManager.forbidDisableMods = false;
					this.Active = false;
					UnityModManager.forbidDisableMods = forbidDisableMods;
				}
				else
				{
					this.mActive = false;
				}
				try
				{
					if (!this.Active && (this.OnUnload == null || this.OnUnload(this)))
					{
						this.mCache.Clear();
						Type type = typeof(Traverse).Assembly.GetType("HarmonyLib.AccessCache");
						object value = typeof(Traverse).GetField("Cache", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
						foreach (string text in new string[] { "declaredFields", "declaredProperties", "declaredMethods", "inheritedFields", "inheritedProperties", "inheritedMethods" })
						{
							((IDictionary)type.GetField(text, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(value)).Clear();
						}
						Assembly assembly = this.Assembly;
						this.mAssembly = null;
						this.mStarted = false;
						this.mErrorOnLoading = false;
						this.OnToggle = null;
						this.OnGUI = null;
						this.OnFixedGUI = null;
						this.OnShowGUI = null;
						this.OnHideGUI = null;
						this.OnSaveGUI = null;
						this.OnUnload = null;
						this.OnUpdate = null;
						this.OnFixedUpdate = null;
						this.OnLateUpdate = null;
						this.CustomRequirements = null;
						if (this.Load())
						{
							foreach (Type type2 in assembly.GetTypes())
							{
								Type type3 = this.Assembly.GetType(type2.FullName);
								if (type3 != null)
								{
									foreach (FieldInfo fieldInfo in type2.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
									{
										if (fieldInfo.GetCustomAttributes(typeof(SaveOnReloadAttribute), true).Any<object>())
										{
											FieldInfo field = type3.GetField(fieldInfo.Name);
											if (field != null)
											{
												this.Logger.Log(string.Concat(new string[]
												{
													"Copying field '",
													fieldInfo.DeclaringType.Name,
													".",
													fieldInfo.Name,
													"'"
												}));
												try
												{
													if (fieldInfo.FieldType != field.FieldType)
													{
														if (fieldInfo.FieldType.IsEnum && field.FieldType.IsEnum)
														{
															field.SetValue(null, Convert.ToInt32(fieldInfo.GetValue(null)));
														}
														else if ((!fieldInfo.FieldType.IsClass || !field.FieldType.IsClass) && fieldInfo.FieldType.IsValueType && field.FieldType.IsValueType)
														{
														}
													}
													else
													{
														field.SetValue(null, fieldInfo.GetValue(null));
													}
												}
												catch (Exception ex)
												{
													this.Logger.Error(ex.ToString());
												}
											}
										}
									}
								}
							}
						}
						return;
					}
					if (this.Active)
					{
						this.Logger.Log("Must be deactivated.");
					}
				}
				catch (Exception ex2)
				{
					this.Logger.Error(ex2.ToString());
				}
				this.Logger.Log("Reloading canceled.");
			}

			// Token: 0x06000114 RID: 276 RVA: 0x000099F4 File Offset: 0x00007BF4
			public bool Invoke(string namespaceClassnameMethodname, out object result, object[] param = null, Type[] types = null)
			{
				result = null;
				try
				{
					MethodInfo methodInfo = this.FindMethod(namespaceClassnameMethodname, types, true);
					if (methodInfo != null)
					{
						result = methodInfo.Invoke(null, param);
						return true;
					}
				}
				catch (Exception ex)
				{
					this.Logger.Error("Error trying to call '" + namespaceClassnameMethodname + "'.");
					this.Logger.LogException(ex);
				}
				return false;
			}

			// Token: 0x06000115 RID: 277 RVA: 0x00009A60 File Offset: 0x00007C60
			private MethodInfo FindMethod(string namespaceClassnameMethodname, Type[] types, bool showLog = true)
			{
				long num = (long)namespaceClassnameMethodname.GetHashCode();
				if (types != null)
				{
					foreach (Type type in types)
					{
						num += (long)type.GetHashCode();
					}
				}
				MethodInfo method;
				if (!this.mCache.TryGetValue(num, out method))
				{
					if (this.mAssembly != null)
					{
						int num2 = namespaceClassnameMethodname.LastIndexOf('.');
						if (num2 != -1)
						{
							string text = namespaceClassnameMethodname.Substring(0, num2);
							string text2 = namespaceClassnameMethodname.Substring(num2 + 1);
							Type type2 = this.mAssembly.GetType(text);
							if (type2 != null)
							{
								if (types == null)
								{
									types = new Type[0];
								}
								method = type2.GetMethod(text2, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, types, null);
								if (method == null && showLog)
								{
									if (types.Length != 0)
									{
										UnityModManager.ModEntry.ModLogger logger = this.Logger;
										string[] array2 = new string[5];
										array2[0] = "Method '";
										array2[1] = namespaceClassnameMethodname;
										array2[2] = "[";
										array2[3] = string.Join(", ", types.Select<Type, string>((Type x) => x.Name).ToArray<string>());
										array2[4] = "]' not found.";
										logger.Log(string.Concat(array2));
									}
									else
									{
										this.Logger.Log("Method '" + namespaceClassnameMethodname + "' not found.");
									}
								}
							}
							else if (showLog)
							{
								this.Logger.Error("Class '" + text + "' not found.");
							}
						}
						else if (showLog)
						{
							this.Logger.Error("Function name error '" + namespaceClassnameMethodname + "'.");
						}
					}
					else if (showLog)
					{
						UnityModManager.Logger.Error(string.Concat(new string[]
						{
							"Can't find method '",
							namespaceClassnameMethodname,
							"'. Mod '",
							this.Info.Id,
							"' is not loaded."
						}));
					}
					this.mCache[num] = method;
				}
				return method;
			}

			/// <summary>
			/// Looks for a word match within boundaries and ignores case [0.26.0]
			/// </summary>
			// Token: 0x06000116 RID: 278 RVA: 0x00009C3E File Offset: 0x00007E3E
			public bool HasContentType(string str)
			{
				return !string.IsNullOrEmpty(this.Info.ContentType) && new Regex("\\b" + str + "\\b", RegexOptions.IgnoreCase).IsMatch(this.Info.ContentType);
			}

			// Token: 0x040000C0 RID: 192
			public readonly UnityModManager.ModInfo Info;

			/// <summary>
			/// Path to mod folder
			/// </summary>
			// Token: 0x040000C1 RID: 193
			public readonly string Path;

			// Token: 0x040000C2 RID: 194
			private Assembly mAssembly;

			/// <summary>
			/// Version of a mod
			/// </summary>
			// Token: 0x040000C3 RID: 195
			public readonly Version Version;

			/// <summary>
			/// Required UMM version
			/// </summary>
			// Token: 0x040000C4 RID: 196
			public readonly Version ManagerVersion;

			/// <summary>
			/// Required game version [0.15.0]
			/// </summary>
			// Token: 0x040000C5 RID: 197
			public readonly Version GameVersion;

			/// <summary>
			/// Not used
			/// </summary>
			// Token: 0x040000C6 RID: 198
			public Version NewestVersion;

			/// <summary>
			/// Required mods
			/// </summary>
			// Token: 0x040000C7 RID: 199
			public readonly Dictionary<string, Version> Requirements = new Dictionary<string, Version>();

			/// <summary>
			/// List of mods after which this mod should be loaded [0.22.5]
			/// </summary>
			// Token: 0x040000C8 RID: 200
			public readonly List<string> LoadAfter = new List<string>();

			/// <summary>
			/// Displayed in UMM UI. Add <color></color> tag to change colors. Can be used when custom verification game version [0.15.0]
			/// </summary>
			// Token: 0x040000C9 RID: 201
			public string CustomRequirements = string.Empty;

			// Token: 0x040000CA RID: 202
			public readonly UnityModManager.ModEntry.ModLogger Logger;

			/// <summary>
			/// Hotkey for quick access to the mod content [0.28.2]
			/// </summary>
			// Token: 0x040000CB RID: 203
			public KeyBinding Hotkey = new KeyBinding();

			/// <summary>
			/// Not used
			/// </summary>
			// Token: 0x040000CC RID: 204
			public bool HasUpdate;

			/// <summary>
			/// Called to unload old data for reloading mod [0.14.0]
			/// </summary>
			// Token: 0x040000CE RID: 206
			public Func<UnityModManager.ModEntry, bool> OnUnload;

			/// <summary>
			/// Called to activate / deactivate the mod
			/// </summary>
			// Token: 0x040000CF RID: 207
			public Func<UnityModManager.ModEntry, bool, bool> OnToggle;

			/// <summary>
			/// Called by MonoBehaviour.OnGUI when mod options are visible.
			/// </summary>
			// Token: 0x040000D0 RID: 208
			public Action<UnityModManager.ModEntry> OnGUI;

			/// <summary>
			/// Called by MonoBehaviour.OnGUI, always [0.21.0]
			/// </summary>
			// Token: 0x040000D1 RID: 209
			public Action<UnityModManager.ModEntry> OnFixedGUI;

			/// <summary>
			/// Called when opening mod GUI [0.16.0]
			/// </summary>
			// Token: 0x040000D2 RID: 210
			public Action<UnityModManager.ModEntry> OnShowGUI;

			/// <summary>
			/// Called when closing mod GUI [0.16.0]
			/// </summary>
			// Token: 0x040000D3 RID: 211
			public Action<UnityModManager.ModEntry> OnHideGUI;

			/// <summary>
			/// Called when the game closes
			/// </summary>
			// Token: 0x040000D4 RID: 212
			public Action<UnityModManager.ModEntry> OnSaveGUI;

			/// <summary>
			/// Called by MonoBehaviour.Update [0.13.0]
			/// </summary>
			// Token: 0x040000D5 RID: 213
			public Action<UnityModManager.ModEntry, float> OnUpdate;

			/// <summary>
			/// Called by MonoBehaviour.LateUpdate [0.13.0]
			/// </summary>
			// Token: 0x040000D6 RID: 214
			public Action<UnityModManager.ModEntry, float> OnLateUpdate;

			/// <summary>
			/// Called by MonoBehaviour.FixedUpdate [0.13.0]
			/// </summary>
			// Token: 0x040000D7 RID: 215
			public Action<UnityModManager.ModEntry, float> OnFixedUpdate;

			/// <summary>
			/// Called by SessionStartPoint usually after loading a new or saved game
			/// Must be preconfigured
			/// Check UnityModManager.IsSupportOnSessionStart before 
			/// [0.27.0]
			/// </summary>
			// Token: 0x040000D8 RID: 216
			public Action<UnityModManager.ModEntry> OnSessionStart;

			/// <summary>
			/// Called by SessionStopPoint
			/// Must be preconfigured
			/// Check UnityModManager.IsSupportOnSessionStop before 
			/// [0.27.0]
			/// </summary>
			// Token: 0x040000D9 RID: 217
			public Action<UnityModManager.ModEntry> OnSessionStop;

			// Token: 0x040000DA RID: 218
			private Dictionary<long, MethodInfo> mCache = new Dictionary<long, MethodInfo>();

			/// <summary>
			/// [0.28.0]
			/// </summary>
			// Token: 0x040000DB RID: 219
			internal readonly List<UnityModManager.TextureReplacer.Skin> Skins = new List<UnityModManager.TextureReplacer.Skin>();

			// Token: 0x040000DC RID: 220
			private bool mStarted;

			// Token: 0x040000DD RID: 221
			private bool mErrorOnLoading;

			/// <summary>
			/// UI checkbox
			/// </summary>
			// Token: 0x040000DE RID: 222
			public bool Enabled = true;

			// Token: 0x040000DF RID: 223
			private bool mFirstLoading = true;

			// Token: 0x040000E0 RID: 224
			private int mReloaderCount;

			// Token: 0x040000E1 RID: 225
			private bool mActive;

			// Token: 0x02000047 RID: 71
			public class ModLogger
			{
				// Token: 0x060001C1 RID: 449 RVA: 0x00010EDC File Offset: 0x0000F0DC
				public ModLogger(string Id)
				{
					this.Prefix = "[" + Id + "] ";
					this.PrefixError = "[" + Id + "] [Error] ";
					this.PrefixCritical = "[" + Id + "] [Critical] ";
					this.PrefixWarning = "[" + Id + "] [Warning] ";
					this.PrefixException = "[" + Id + "] [Exception] ";
				}

				// Token: 0x060001C2 RID: 450 RVA: 0x00010F5D File Offset: 0x0000F15D
				public void Log(string str)
				{
					UnityModManager.Logger.Log(str, this.Prefix);
				}

				// Token: 0x060001C3 RID: 451 RVA: 0x00010F6B File Offset: 0x0000F16B
				public void Error(string str)
				{
					UnityModManager.Logger.Log(str, this.PrefixError);
				}

				// Token: 0x060001C4 RID: 452 RVA: 0x00010F79 File Offset: 0x0000F179
				public void Critical(string str)
				{
					UnityModManager.Logger.Log(str, this.PrefixCritical);
				}

				// Token: 0x060001C5 RID: 453 RVA: 0x00010F87 File Offset: 0x0000F187
				public void Warning(string str)
				{
					UnityModManager.Logger.Log(str, this.PrefixWarning);
				}

				// Token: 0x060001C6 RID: 454 RVA: 0x00010F95 File Offset: 0x0000F195
				public void NativeLog(string str)
				{
					UnityModManager.Logger.NativeLog(str, this.Prefix);
				}

				/// <summary>
				/// [0.17.0]
				/// </summary>
				// Token: 0x060001C7 RID: 455 RVA: 0x00010FA3 File Offset: 0x0000F1A3
				public void LogException(string key, Exception e)
				{
					UnityModManager.Logger.LogException(key, e, this.PrefixException);
				}

				/// <summary>
				/// [0.17.0]
				/// </summary>
				// Token: 0x060001C8 RID: 456 RVA: 0x00010FB2 File Offset: 0x0000F1B2
				public void LogException(Exception e)
				{
					UnityModManager.Logger.LogException(null, e, this.PrefixException);
				}

				// Token: 0x04000153 RID: 339
				protected readonly string Prefix;

				// Token: 0x04000154 RID: 340
				protected readonly string PrefixError;

				// Token: 0x04000155 RID: 341
				protected readonly string PrefixCritical;

				// Token: 0x04000156 RID: 342
				protected readonly string PrefixWarning;

				// Token: 0x04000157 RID: 343
				protected readonly string PrefixException;
			}
		}

		// Token: 0x0200002F RID: 47
		public static class Logger
		{
			// Token: 0x06000117 RID: 279 RVA: 0x00009C7A File Offset: 0x00007E7A
			public static void NativeLog(string str)
			{
				UnityModManager.Logger.NativeLog(str, "[Manager] ");
			}

			// Token: 0x06000118 RID: 280 RVA: 0x00009C87 File Offset: 0x00007E87
			public static void NativeLog(string str, string prefix)
			{
				UnityModManager.Logger.Write(prefix + str, true);
			}

			// Token: 0x06000119 RID: 281 RVA: 0x00009C96 File Offset: 0x00007E96
			public static void Log(string str)
			{
				UnityModManager.Logger.Log(str, "[Manager] ");
			}

			// Token: 0x0600011A RID: 282 RVA: 0x00009CA3 File Offset: 0x00007EA3
			public static void Log(string str, string prefix)
			{
				UnityModManager.Logger.Write(prefix + str, false);
			}

			// Token: 0x0600011B RID: 283 RVA: 0x00009CB2 File Offset: 0x00007EB2
			public static void Error(string str)
			{
				UnityModManager.Logger.Error(str, "[Manager] [Error] ");
			}

			// Token: 0x0600011C RID: 284 RVA: 0x00009CBF File Offset: 0x00007EBF
			public static void Error(string str, string prefix)
			{
				UnityModManager.Logger.Write(prefix + str, false);
			}

			/// <summary>
			/// [0.17.0]
			/// </summary>
			// Token: 0x0600011D RID: 285 RVA: 0x00009CCE File Offset: 0x00007ECE
			public static void LogException(Exception e)
			{
				UnityModManager.Logger.LogException(null, e, "[Manager] [Exception] ");
			}

			/// <summary>
			/// [0.17.0]
			/// </summary>
			// Token: 0x0600011E RID: 286 RVA: 0x00009CDC File Offset: 0x00007EDC
			public static void LogException(string key, Exception e)
			{
				UnityModManager.Logger.LogException(key, e, "[Manager] [Exception] ");
			}

			/// <summary>
			/// [0.17.0]
			/// </summary>
			// Token: 0x0600011F RID: 287 RVA: 0x00009CEC File Offset: 0x00007EEC
			public static void LogException(string key, Exception e, string prefix)
			{
				if (string.IsNullOrEmpty(key))
				{
					UnityModManager.Logger.Write(prefix + e.GetType().Name + " - " + e.Message, false);
				}
				else
				{
					UnityModManager.Logger.Write(string.Concat(new string[]
					{
						prefix,
						key,
						": ",
						e.GetType().Name,
						" - ",
						e.Message
					}), false);
				}
				Console.WriteLine(e.ToString());
			}

			// Token: 0x06000120 RID: 288 RVA: 0x00009D70 File Offset: 0x00007F70
			private static void Write(string str, bool onlyNative = false)
			{
				if (str == null)
				{
					return;
				}
				Console.WriteLine(str);
				if (onlyNative)
				{
					return;
				}
				UnityModManager.Logger.buffer.Add(str);
				UnityModManager.Logger.history.Add(str);
				if (UnityModManager.Logger.history.Count >= UnityModManager.Logger.historyCapacity * 2)
				{
					string[] array = UnityModManager.Logger.history.Skip<string>(UnityModManager.Logger.historyCapacity).ToArray<string>();
					UnityModManager.Logger.history.Clear();
					UnityModManager.Logger.history.AddRange(array);
				}
			}

			// Token: 0x06000121 RID: 289 RVA: 0x00009DDE File Offset: 0x00007FDE
			internal static void Watcher(float dt)
			{
				if (UnityModManager.Logger.buffer.Count >= UnityModManager.Logger.bufferCapacity || UnityModManager.Logger.timer > 0.5f)
				{
					UnityModManager.Logger.WriteBuffers();
					return;
				}
				UnityModManager.Logger.timer += dt;
			}

			// Token: 0x06000122 RID: 290 RVA: 0x00009E10 File Offset: 0x00008010
			internal static void WriteBuffers()
			{
				try
				{
					if (UnityModManager.Logger.buffer.Count > 0 && !UnityModManager.Logger.hasErrors)
					{
						if (!File.Exists(UnityModManager.Logger.filepath))
						{
							using (File.Create(UnityModManager.Logger.filepath))
							{
							}
						}
						using (StreamWriter streamWriter = File.AppendText(UnityModManager.Logger.filepath))
						{
							foreach (string text in UnityModManager.Logger.buffer)
							{
								streamWriter.WriteLine(text);
							}
						}
					}
				}
				catch (UnauthorizedAccessException ex)
				{
					UnityModManager.Logger.hasErrors = true;
					Console.WriteLine("[Manager] [Exception] " + ex.ToString());
					Console.WriteLine("[Manager] Uncheck the read-only box from the UnityModManager folder.");
					UnityModManager.Logger.history.Add("[Manager] [Exception] " + ex.ToString());
					UnityModManager.Logger.history.Add("[Manager] Uncheck the read-only box from the UnityModManager folder.");
				}
				catch (Exception ex2)
				{
					UnityModManager.Logger.hasErrors = true;
					Console.WriteLine("[Manager] [Exception] " + ex2.ToString());
					UnityModManager.Logger.history.Add("[Manager] [Exception] " + ex2.ToString());
				}
				UnityModManager.Logger.buffer.Clear();
				UnityModManager.Logger.timer = 0f;
			}

			// Token: 0x06000123 RID: 291 RVA: 0x00009F88 File Offset: 0x00008188
			public static void Clear()
			{
				UnityModManager.Logger.buffer.Clear();
				UnityModManager.Logger.history.Clear();
				if (File.Exists(UnityModManager.Logger.filepath) && !UnityModManager.Logger.hasErrors)
				{
					try
					{
						File.Delete(UnityModManager.Logger.filepath);
					}
					catch (UnauthorizedAccessException ex)
					{
						UnityModManager.Logger.hasErrors = true;
						Console.WriteLine("[Manager] [Exception] " + ex.ToString());
						Console.WriteLine("[Manager] Uncheck the read-only box from the UnityModManager folder.");
						UnityModManager.Logger.history.Add("[Manager] [Exception] " + ex.ToString());
						UnityModManager.Logger.history.Add("[Manager] Uncheck the read-only box from the UnityModManager folder.");
					}
					catch (Exception ex2)
					{
						UnityModManager.Logger.hasErrors = true;
						Console.WriteLine("[Manager] [Exception] " + ex2.ToString());
						UnityModManager.Logger.history.Add("[Manager] [Exception] " + ex2.ToString());
					}
				}
			}

			// Token: 0x040000E2 RID: 226
			private const string Prefix = "[Manager] ";

			// Token: 0x040000E3 RID: 227
			private const string PrefixError = "[Manager] [Error] ";

			// Token: 0x040000E4 RID: 228
			private const string PrefixException = "[Manager] [Exception] ";

			// Token: 0x040000E5 RID: 229
			public static readonly string filepath = Path.Combine(Path.GetDirectoryName(typeof(UnityModManager.GameInfo).Assembly.Location), "Log.txt");

			// Token: 0x040000E6 RID: 230
			private static bool hasErrors;

			// Token: 0x040000E7 RID: 231
			private static int bufferCapacity = 100;

			// Token: 0x040000E8 RID: 232
			private static List<string> buffer = new List<string>(UnityModManager.Logger.bufferCapacity);

			// Token: 0x040000E9 RID: 233
			internal static int historyCapacity = 200;

			// Token: 0x040000EA RID: 234
			internal static List<string> history = new List<string>(UnityModManager.Logger.historyCapacity * 2);

			// Token: 0x040000EB RID: 235
			private static float timer;
		}

		// Token: 0x02000030 RID: 48
		public class ModInfo : IEquatable<UnityModManager.ModInfo>
		{
			// Token: 0x06000125 RID: 293 RVA: 0x0000A0DE File Offset: 0x000082DE
			public static implicit operator bool(UnityModManager.ModInfo exists)
			{
				return exists != null;
			}

			// Token: 0x06000126 RID: 294 RVA: 0x0000A0E4 File Offset: 0x000082E4
			public bool Equals(UnityModManager.ModInfo other)
			{
				return this.Id.Equals(other.Id);
			}

			// Token: 0x06000127 RID: 295 RVA: 0x0000A0F8 File Offset: 0x000082F8
			public override bool Equals(object obj)
			{
				if (obj == null)
				{
					return false;
				}
				UnityModManager.ModInfo modInfo = obj as UnityModManager.ModInfo;
				return modInfo != null && this.Equals(modInfo);
			}

			// Token: 0x06000128 RID: 296 RVA: 0x0000A11D File Offset: 0x0000831D
			public override int GetHashCode()
			{
				return this.Id.GetHashCode();
			}

			// Token: 0x040000EC RID: 236
			public string Id;

			// Token: 0x040000ED RID: 237
			public string DisplayName;

			// Token: 0x040000EE RID: 238
			public string Author;

			// Token: 0x040000EF RID: 239
			public string Version;

			// Token: 0x040000F0 RID: 240
			public string ManagerVersion;

			// Token: 0x040000F1 RID: 241
			public string GameVersion;

			// Token: 0x040000F2 RID: 242
			public string[] Requirements;

			// Token: 0x040000F3 RID: 243
			public string[] LoadAfter;

			// Token: 0x040000F4 RID: 244
			public string AssemblyName;

			// Token: 0x040000F5 RID: 245
			public string EntryMethod;

			// Token: 0x040000F6 RID: 246
			public string HomePage;

			// Token: 0x040000F7 RID: 247
			public string Repository;

			// Token: 0x040000F8 RID: 248
			public string ContentType;

			/// <summary>
			/// Used for RoR2 game [0.17.0]
			/// </summary>
			// Token: 0x040000F9 RID: 249
			[NonSerialized]
			public bool IsCheat = true;
		}

		/// <summary>
		/// [0.26.0]
		/// </summary>
		// Token: 0x02000031 RID: 49
		// (Invoke) Token: 0x0600012B RID: 299
		public delegate void ToggleModsListen(UnityModManager.ModEntry modEntry, bool result);

		// Token: 0x02000032 RID: 50
		public class ModSettings
		{
			/// <summary>
			/// By default, it will save the data to the Mods/%Name%/Settings.xml [0.31.1]
			/// </summary>
			/// <remarks>
			/// Before version [0.31.1] it was necessary to override
			/// </remarks>
			// Token: 0x0600012E RID: 302 RVA: 0x0000A139 File Offset: 0x00008339
			public virtual void Save(UnityModManager.ModEntry modEntry)
			{
				UnityModManager.ModSettings.Save<UnityModManager.ModSettings>(this, modEntry);
			}

			// Token: 0x0600012F RID: 303 RVA: 0x0000A142 File Offset: 0x00008342
			public virtual string GetPath(UnityModManager.ModEntry modEntry)
			{
				return Path.Combine(modEntry.Path, "Settings.xml");
			}

			// Token: 0x06000130 RID: 304 RVA: 0x0000A154 File Offset: 0x00008354
			public static void Save<T>(T data, UnityModManager.ModEntry modEntry) where T : UnityModManager.ModSettings, new()
			{
				UnityModManager.ModSettings.Save<T>(data, modEntry, null);
			}

			/// <summary>
			/// [0.20.0]
			/// </summary>
			// Token: 0x06000131 RID: 305 RVA: 0x0000A160 File Offset: 0x00008360
			public static void Save<T>(T data, UnityModManager.ModEntry modEntry, XmlAttributeOverrides attributes) where T : UnityModManager.ModSettings, new()
			{
				string path = data.GetPath(modEntry);
				try
				{
					using (StreamWriter streamWriter = new StreamWriter(path))
					{
						new XmlSerializer(data.GetType(), attributes).Serialize(streamWriter, data);
					}
				}
				catch (Exception ex)
				{
					modEntry.Logger.Error("Can't save " + path + ".");
					modEntry.Logger.LogException(ex);
				}
			}

			// Token: 0x06000132 RID: 306 RVA: 0x0000A1F4 File Offset: 0x000083F4
			public static T Load<T>(UnityModManager.ModEntry modEntry) where T : UnityModManager.ModSettings, new()
			{
				T t = new T();
				string path = t.GetPath(modEntry);
				if (File.Exists(path))
				{
					try
					{
						using (FileStream fileStream = File.OpenRead(path))
						{
							return (T)((object)new XmlSerializer(typeof(T)).Deserialize(fileStream));
						}
					}
					catch (Exception ex)
					{
						modEntry.Logger.Error("Can't read " + path + ".");
						modEntry.Logger.LogException(ex);
					}
					return t;
				}
				return t;
			}

			// Token: 0x06000133 RID: 307 RVA: 0x0000A298 File Offset: 0x00008498
			public static T Load<T>(UnityModManager.ModEntry modEntry, XmlAttributeOverrides attributes) where T : UnityModManager.ModSettings, new()
			{
				T t = new T();
				string path = t.GetPath(modEntry);
				if (File.Exists(path))
				{
					try
					{
						using (FileStream fileStream = File.OpenRead(path))
						{
							return (T)((object)new XmlSerializer(typeof(T), attributes).Deserialize(fileStream));
						}
					}
					catch (Exception ex)
					{
						modEntry.Logger.Error("Can't read " + path + ".");
						modEntry.Logger.LogException(ex);
					}
					return t;
				}
				return t;
			}
		}

		// Token: 0x02000033 RID: 51
		public class Repository
		{
			// Token: 0x040000FA RID: 250
			public UnityModManager.Repository.Release[] Releases;

			// Token: 0x02000049 RID: 73
			[Serializable]
			public class Release : IEquatable<UnityModManager.Repository.Release>
			{
				// Token: 0x060001CD RID: 461 RVA: 0x00010FE5 File Offset: 0x0000F1E5
				public bool Equals(UnityModManager.Repository.Release other)
				{
					return this.Id.Equals(other.Id);
				}

				// Token: 0x060001CE RID: 462 RVA: 0x00010FF8 File Offset: 0x0000F1F8
				public override bool Equals(object obj)
				{
					if (obj == null)
					{
						return false;
					}
					UnityModManager.Repository.Release release = obj as UnityModManager.Repository.Release;
					return release != null && this.Equals(release);
				}

				// Token: 0x060001CF RID: 463 RVA: 0x0001101D File Offset: 0x0000F21D
				public override int GetHashCode()
				{
					return this.Id.GetHashCode();
				}

				// Token: 0x0400015B RID: 347
				public string Id;

				// Token: 0x0400015C RID: 348
				public string Version;

				// Token: 0x0400015D RID: 349
				public string DownloadUrl;
			}
		}

		// Token: 0x02000034 RID: 52
		internal class TextureReplacer
		{
			// Token: 0x06000136 RID: 310 RVA: 0x0000A34C File Offset: 0x0000854C
			public static void Start()
			{
			}

			// Token: 0x0200004A RID: 74
			public class Skin
			{
				// Token: 0x060001D1 RID: 465 RVA: 0x00011032 File Offset: 0x0000F232
				public override string ToString()
				{
					return this.Name + " (" + this.modEntry.Info.DisplayName + ")";
				}

				// Token: 0x060001D2 RID: 466 RVA: 0x0001105C File Offset: 0x0000F25C
				public void WriteFile(string filePath)
				{
					try
					{
						File.WriteAllText(filePath, this.ToJson());
					}
					catch (Exception ex)
					{
						UnityModManager.Logger.Error(ex.ToString());
						UnityModManager.Logger.Error("Error file creating '" + filePath + "'.");
					}
				}

				// Token: 0x060001D3 RID: 467 RVA: 0x000110A8 File Offset: 0x0000F2A8
				public static UnityModManager.TextureReplacer.Skin ReadFile(string filePath)
				{
					UnityModManager.TextureReplacer.Skin skin;
					try
					{
						skin = File.ReadAllText(filePath).FromJson<UnityModManager.TextureReplacer.Skin>();
					}
					catch (Exception ex)
					{
						UnityModManager.Logger.Error(ex.ToString());
						UnityModManager.Logger.Error("Can't read file '" + filePath + "'.");
						skin = null;
					}
					return skin;
				}

				// Token: 0x060001D4 RID: 468 RVA: 0x000110F8 File Offset: 0x0000F2F8
				public static implicit operator bool(UnityModManager.TextureReplacer.Skin exists)
				{
					return exists != null;
				}

				// Token: 0x060001D5 RID: 469 RVA: 0x000110FE File Offset: 0x0000F2FE
				public bool Equals(UnityModManager.TextureReplacer.Skin other)
				{
					return this.Name.Equals(other.Name) && this.modEntry.Info.Equals(other.modEntry.Info);
				}

				// Token: 0x060001D6 RID: 470 RVA: 0x00011130 File Offset: 0x0000F330
				public override bool Equals(object obj)
				{
					if (obj == null)
					{
						return false;
					}
					UnityModManager.TextureReplacer.Skin skin = obj as UnityModManager.TextureReplacer.Skin;
					return skin != null && this.Equals(skin);
				}

				// Token: 0x060001D7 RID: 471 RVA: 0x00011155 File Offset: 0x0000F355
				public override int GetHashCode()
				{
					return this.Name.GetHashCode() + this.modEntry.Info.GetHashCode();
				}

				// Token: 0x0400015E RID: 350
				[IgnoreJson]
				public UnityModManager.ModEntry modEntry;

				// Token: 0x0400015F RID: 351
				public string Name;

				// Token: 0x04000160 RID: 352
				public string Tags;

				// Token: 0x04000161 RID: 353
				public UnityModManager.TextureReplacer.Skin.conditions Conditions;

				// Token: 0x04000162 RID: 354
				[IgnoreJson]
				public Dictionary<string, UnityModManager.TextureReplacer.Skin.texture> textures;

				// Token: 0x02000063 RID: 99
				public struct conditions
				{
					// Token: 0x17000041 RID: 65
					// (get) Token: 0x06000237 RID: 567 RVA: 0x00012214 File Offset: 0x00010414
					[IgnoreJson]
					public bool IsEmpty
					{
						get
						{
							return string.IsNullOrEmpty(this.MaterialName) && string.IsNullOrEmpty(this.ObjectName) && string.IsNullOrEmpty(this.ObjectComponent) && string.IsNullOrEmpty(this.Custom);
						}
					}

					// Token: 0x040001C5 RID: 453
					public string MaterialName;

					// Token: 0x040001C6 RID: 454
					public string ObjectName;

					// Token: 0x040001C7 RID: 455
					public string ObjectComponent;

					// Token: 0x040001C8 RID: 456
					public string Custom;
				}

				// Token: 0x02000064 RID: 100
				public class texture
				{
					// Token: 0x040001C9 RID: 457
					public string Path;

					// Token: 0x040001CA RID: 458
					public Texture2D Texture;

					// Token: 0x040001CB RID: 459
					public Texture2D Previous;
				}
			}
		}

		// Token: 0x02000035 RID: 53
		public class UI : MonoBehaviour
		{
			/// <summary>
			/// Single choice checkboxes popup. 
			/// </summary>
			/// <remarks>
			/// <para>[0.18.0]</para>
			/// </remarks>
			/// <returns>
			/// Returns true if the value has changed.
			/// </returns>
			// Token: 0x06000138 RID: 312 RVA: 0x0000A358 File Offset: 0x00008558
			public static bool PopupToggleGroup(ref int selected, string[] values, GUIStyle style = null, params GUILayoutOption[] buttonOption)
			{
				bool changed = false;
				int newSelected = selected;
				UnityModManager.UI.PopupToggleGroup(selected, values, delegate(int i)
				{
					changed = true;
					newSelected = i;
				}, style, buttonOption);
				selected = newSelected;
				return changed;
			}

			/// <summary>
			/// Single choice checkboxes popup. 
			/// </summary>
			/// <remarks>
			/// The <paramref name="title" /> must be unique.
			/// <para>[0.18.0]</para>
			/// </remarks>
			/// <returns>
			/// Returns true if the value has changed.
			/// </returns>
			// Token: 0x06000139 RID: 313 RVA: 0x0000A3A0 File Offset: 0x000085A0
			public static bool PopupToggleGroup(ref int selected, string[] values, string title, GUIStyle style = null, params GUILayoutOption[] buttonOption)
			{
				bool changed = false;
				int newSelected = selected;
				UnityModManager.UI.PopupToggleGroup(selected, values, delegate(int i)
				{
					changed = true;
					newSelected = i;
				}, title, style, buttonOption);
				selected = newSelected;
				return changed;
			}

			/// <summary>
			/// Single choice checkboxes popup. 
			/// </summary>
			/// <remarks>
			/// The <paramref name="unique" /> must be unique.
			/// <para>[0.22.15]</para>
			/// </remarks>
			/// <returns>
			/// Returns true if the value has changed.
			/// </returns>
			// Token: 0x0600013A RID: 314 RVA: 0x0000A3E8 File Offset: 0x000085E8
			public static bool PopupToggleGroup(ref int selected, string[] values, string title, int unique, GUIStyle style = null, params GUILayoutOption[] buttonOption)
			{
				bool changed = false;
				int newSelected = selected;
				UnityModManager.UI.PopupToggleGroup(selected, values, delegate(int i)
				{
					changed = true;
					newSelected = i;
				}, title, unique, style, buttonOption);
				selected = newSelected;
				return changed;
			}

			/// <summary>
			/// Single choice checkboxes popup. 
			/// </summary>
			/// <remarks>
			/// <para>[0.16.0]</para>
			/// </remarks>
			// Token: 0x0600013B RID: 315 RVA: 0x0000A432 File Offset: 0x00008632
			public static void PopupToggleGroup(int selected, string[] values, Action<int> onChange, GUIStyle style = null, params GUILayoutOption[] buttonOption)
			{
				UnityModManager.UI.PopupToggleGroup(selected, values, onChange, null, style, buttonOption);
			}

			/// <summary>
			/// Single choice checkboxes popup. 
			/// </summary>
			/// <remarks>
			/// The <paramref name="title" /> must be unique.
			/// <para>[0.16.0]</para>
			/// </remarks>
			// Token: 0x0600013C RID: 316 RVA: 0x0000A440 File Offset: 0x00008640
			public static void PopupToggleGroup(int selected, string[] values, Action<int> onChange, string title, GUIStyle style = null, params GUILayoutOption[] buttonOption)
			{
				UnityModManager.UI.PopupToggleGroup(selected, values, onChange, title, 0, style, buttonOption);
			}

			/// <summary>
			/// Single choice checkboxes popup. 
			/// </summary>
			/// <remarks>
			/// The <paramref name="unique" /> must be unique.
			/// <para>[0.22.15]</para>
			/// </remarks>
			// Token: 0x0600013D RID: 317 RVA: 0x0000A450 File Offset: 0x00008650
			public static void PopupToggleGroup(int selected, string[] values, Action<int> onChange, string title, int unique, GUIStyle style = null, params GUILayoutOption[] buttonOption)
			{
				if (values == null)
				{
					throw new ArgumentNullException("values");
				}
				if (onChange == null)
				{
					throw new ArgumentNullException("onChange");
				}
				if (values.Length == 0)
				{
					throw new IndexOutOfRangeException();
				}
				bool flag = false;
				if (selected >= values.Length)
				{
					selected = values.Length - 1;
					flag = true;
				}
				else if (selected < 0)
				{
					selected = 0;
					flag = true;
				}
				UnityModManager.UI.PopupToggleGroup_GUI popupToggleGroup_GUI = null;
				foreach (UnityModManager.UI.PopupWindow popupWindow in UnityModManager.UI.mPopupList)
				{
					UnityModManager.UI.PopupToggleGroup_GUI popupToggleGroup_GUI2 = popupWindow as UnityModManager.UI.PopupToggleGroup_GUI;
					if (popupToggleGroup_GUI2 != null && ((unique == 0 && popupToggleGroup_GUI2.title == title && popupToggleGroup_GUI2.values.SequenceEqual<string>(values)) || (unique != 0 && popupToggleGroup_GUI2.unique == unique && popupToggleGroup_GUI2.title == title)))
					{
						popupToggleGroup_GUI = popupToggleGroup_GUI2;
						break;
					}
				}
				if (popupToggleGroup_GUI == null)
				{
					popupToggleGroup_GUI = new UnityModManager.UI.PopupToggleGroup_GUI(values);
					popupToggleGroup_GUI.title = title;
					popupToggleGroup_GUI.unique = unique;
				}
				if (popupToggleGroup_GUI.newSelected != null && selected != popupToggleGroup_GUI.newSelected.Value && popupToggleGroup_GUI.newSelected.Value < values.Length)
				{
					selected = popupToggleGroup_GUI.newSelected.Value;
					flag = true;
				}
				popupToggleGroup_GUI.selected = selected;
				popupToggleGroup_GUI.newSelected = null;
				popupToggleGroup_GUI.Button(null, style, buttonOption);
				if (flag)
				{
					try
					{
						onChange(selected);
					}
					catch (Exception ex)
					{
						string text = "PopupToggleGroup: ";
						Type type = ex.GetType();
						UnityModManager.Logger.Error(text + ((type != null) ? type.ToString() : null) + " - " + ex.Message);
						Console.WriteLine(ex.ToString());
					}
				}
			}

			/// <summary>
			/// Multi choice checkboxes popup.
			/// </summary>
			/// <remarks>
			/// Use only with bits.
			/// <para>[0.31.0]</para>
			/// </remarks>
			/// <returns>
			/// Returns true if the value has changed.
			/// </returns>
			// Token: 0x0600013E RID: 318 RVA: 0x0000A5F0 File Offset: 0x000087F0
			public static bool PopupToggleMulti(ref int selected, Type enumType, GUIStyle style = null, params GUILayoutOption[] option)
			{
				bool changed = false;
				int newSelected = selected;
				UnityModManager.UI.PopupToggleMulti(selected, enumType, delegate(int i)
				{
					changed = true;
					newSelected = i;
				}, style, option);
				selected = newSelected;
				return changed;
			}

			/// <summary>
			/// Multi choice checkboxes popup.
			/// </summary>
			/// <remarks>
			/// Use only with bits. The <paramref name="title" /> must be unique.
			/// <para>[0.31.0]</para>
			/// </remarks>
			/// <returns>
			/// Returns true if the value has changed.
			/// </returns>
			// Token: 0x0600013F RID: 319 RVA: 0x0000A638 File Offset: 0x00008838
			public static bool PopupToggleMulti(ref int selected, Type enumType, string title, GUIStyle style = null, params GUILayoutOption[] option)
			{
				bool changed = false;
				int newSelected = selected;
				UnityModManager.UI.PopupToggleMulti(selected, enumType, delegate(int i)
				{
					changed = true;
					newSelected = i;
				}, title, style, option);
				selected = newSelected;
				return changed;
			}

			/// <summary>
			/// Multi choice checkboxes popup.
			/// </summary>
			/// <remarks>
			/// Use only with bits. The <paramref name="unique" /> must be unique.
			/// <para>[0.31.0]</para>
			/// </remarks>
			/// <returns>
			/// Returns true if the value has changed.
			/// </returns>
			// Token: 0x06000140 RID: 320 RVA: 0x0000A680 File Offset: 0x00008880
			public static bool PopupToggleMulti(ref int selected, Type enumType, string title, int unique, GUIStyle style = null, params GUILayoutOption[] option)
			{
				bool changed = false;
				int newSelected = selected;
				UnityModManager.UI.PopupToggleMulti(selected, enumType, delegate(int i)
				{
					changed = true;
					newSelected = i;
				}, title, unique, style, option);
				selected = newSelected;
				return changed;
			}

			/// <summary>
			/// Multi choice checkboxes popup.
			/// </summary>
			/// <remarks>
			/// Use only with bits.
			/// <para>[0.31.0]</para>
			/// </remarks>
			// Token: 0x06000141 RID: 321 RVA: 0x0000A6CA File Offset: 0x000088CA
			public static void PopupToggleMulti(int selected, Type enumType, Action<int> onChange, GUIStyle style = null, params GUILayoutOption[] option)
			{
				UnityModManager.UI.PopupToggleMulti(selected, Enum.GetNames(enumType), Enum.GetValues(enumType).Cast<int>().ToArray<int>(), onChange, style, option);
			}

			/// <summary>
			/// Multi choice checkboxes popup.
			/// </summary>
			/// <remarks>
			/// Use only with bits. The <paramref name="title" /> must be unique.
			/// <para>[0.31.0]</para>
			/// </remarks>
			// Token: 0x06000142 RID: 322 RVA: 0x0000A6EC File Offset: 0x000088EC
			public static void PopupToggleMulti(int selected, Type enumType, Action<int> onChange, string title, GUIStyle style = null, params GUILayoutOption[] option)
			{
				UnityModManager.UI.PopupToggleMulti(selected, Enum.GetNames(enumType), Enum.GetValues(enumType).Cast<int>().ToArray<int>(), onChange, title, style, option);
			}

			/// <summary>
			/// Multi choice checkboxes popup.
			/// </summary>
			/// <remarks>
			/// Use only with bits. The <paramref name="unique" /> must be unique.
			/// <para>[0.31.0]</para>
			/// </remarks>
			// Token: 0x06000143 RID: 323 RVA: 0x0000A710 File Offset: 0x00008910
			public static void PopupToggleMulti(int selected, Type enumType, Action<int> onChange, string title, int unique, GUIStyle style = null, params GUILayoutOption[] option)
			{
				UnityModManager.UI.PopupToggleMulti(selected, Enum.GetNames(enumType), Enum.GetValues(enumType).Cast<int>().ToArray<int>(), onChange, title, unique, style, option);
			}

			/// <summary>
			/// Multi choice checkboxes popup.
			/// </summary>
			/// <remarks>
			/// Use only with bits.
			/// <para>[0.31.0]</para>
			/// </remarks>
			/// <returns>
			/// Returns true if the value has changed.
			/// </returns>
			// Token: 0x06000144 RID: 324 RVA: 0x0000A738 File Offset: 0x00008938
			public static bool PopupToggleMulti(ref int selected, string[] names, int[] flags, GUIStyle style = null, params GUILayoutOption[] option)
			{
				bool changed = false;
				int newSelected = selected;
				UnityModManager.UI.PopupToggleMulti(selected, names, flags, delegate(int i)
				{
					changed = true;
					newSelected = i;
				}, style, option);
				selected = newSelected;
				return changed;
			}

			/// <summary>
			/// Multi choice checkboxes popup.
			/// </summary>
			/// <remarks>
			/// Use only with bits. The <paramref name="title" /> must be unique.
			/// <para>[0.31.0]</para>
			/// </remarks>
			/// <returns>
			/// Returns true if the value has changed.
			/// </returns>
			// Token: 0x06000145 RID: 325 RVA: 0x0000A780 File Offset: 0x00008980
			public static bool PopupToggleMulti(ref int selected, string[] names, int[] flags, string title, GUIStyle style = null, params GUILayoutOption[] option)
			{
				bool changed = false;
				int newSelected = selected;
				UnityModManager.UI.PopupToggleMulti(selected, names, flags, delegate(int i)
				{
					changed = true;
					newSelected = i;
				}, title, style, option);
				selected = newSelected;
				return changed;
			}

			/// <summary>
			/// Multi choice checkboxes popup.
			/// </summary>
			/// <remarks>
			/// Use only with bits. The <paramref name="unique" /> must be unique.
			/// <para>[0.31.0]</para>
			/// </remarks>
			/// <returns>
			/// Returns true if the value has changed.
			/// </returns>
			// Token: 0x06000146 RID: 326 RVA: 0x0000A7CC File Offset: 0x000089CC
			public static bool PopupToggleMulti(ref int selected, string[] names, int[] flags, string title, int unique, GUIStyle style = null, params GUILayoutOption[] option)
			{
				bool changed = false;
				int newSelected = selected;
				UnityModManager.UI.PopupToggleMulti(selected, names, flags, delegate(int i)
				{
					changed = true;
					newSelected = i;
				}, title, unique, style, option);
				selected = newSelected;
				return changed;
			}

			/// <summary>
			/// Multi choice checkboxes popup.
			/// </summary>
			/// <remarks>
			/// Use only with bits.
			/// <para>[0.31.0]</para>
			/// </remarks>
			// Token: 0x06000147 RID: 327 RVA: 0x0000A818 File Offset: 0x00008A18
			public static void PopupToggleMulti(int selected, string[] names, int[] flags, Action<int> onChange, GUIStyle style = null, params GUILayoutOption[] option)
			{
				UnityModManager.UI.PopupToggleMulti(selected, names, flags, onChange, null, 0, style, option);
			}

			/// <summary>
			/// Multi choice checkboxes popup.
			/// </summary>
			/// <remarks>
			/// Use only with bits. The <paramref name="title" /> must be unique.
			/// <para>[0.31.0]</para>
			/// </remarks>
			// Token: 0x06000148 RID: 328 RVA: 0x0000A829 File Offset: 0x00008A29
			public static void PopupToggleMulti(int selected, string[] names, int[] flags, Action<int> onChange, string title, GUIStyle style = null, params GUILayoutOption[] option)
			{
				UnityModManager.UI.PopupToggleMulti(selected, names, flags, onChange, title, 0, style, option);
			}

			/// <summary>
			/// Multi choice checkboxes popup.
			/// </summary>
			/// <remarks>
			/// Use only with bits. The <paramref name="unique" /> must be unique.
			/// <para>[0.31.0]</para>
			/// </remarks>
			// Token: 0x06000149 RID: 329 RVA: 0x0000A83C File Offset: 0x00008A3C
			public static void PopupToggleMulti(int selected, string[] names, int[] flags, Action<int> onChange, string title, int unique, GUIStyle style = null, params GUILayoutOption[] buttonOption)
			{
				if (names == null)
				{
					throw new ArgumentNullException("names");
				}
				if (flags == null)
				{
					throw new ArgumentNullException("flags");
				}
				if (onChange == null)
				{
					throw new ArgumentNullException("onChange");
				}
				if (names.Length == 0 || flags.Length == 0 || names.Length != flags.Length)
				{
					throw new IndexOutOfRangeException();
				}
				int num = 0;
				foreach (int num2 in flags)
				{
					num |= num2;
				}
				bool flag = false;
				if (selected > num)
				{
					selected = num;
					flag = true;
				}
				else if (selected < 0)
				{
					selected = 0;
					flag = true;
				}
				UnityModManager.UI.PopupToggleMulti_GUI popupToggleMulti_GUI = null;
				foreach (UnityModManager.UI.PopupWindow popupWindow in UnityModManager.UI.mPopupList)
				{
					UnityModManager.UI.PopupToggleMulti_GUI popupToggleMulti_GUI2 = popupWindow as UnityModManager.UI.PopupToggleMulti_GUI;
					if (popupToggleMulti_GUI2 != null && ((unique == 0 && popupToggleMulti_GUI2.title == title && popupToggleMulti_GUI2.values.SequenceEqual<string>(names)) || (unique != 0 && popupToggleMulti_GUI2.unique == unique && popupToggleMulti_GUI2.title == title)))
					{
						popupToggleMulti_GUI = popupToggleMulti_GUI2;
						break;
					}
				}
				if (popupToggleMulti_GUI == null)
				{
					popupToggleMulti_GUI = new UnityModManager.UI.PopupToggleMulti_GUI(names, flags);
					popupToggleMulti_GUI.title = title;
					popupToggleMulti_GUI.unique = unique;
				}
				if (popupToggleMulti_GUI.newSelected != null && selected != popupToggleMulti_GUI.newSelected.Value && popupToggleMulti_GUI.newSelected.Value <= num)
				{
					selected = popupToggleMulti_GUI.newSelected.Value;
					flag = true;
				}
				popupToggleMulti_GUI.selected = selected;
				popupToggleMulti_GUI.newSelected = null;
				popupToggleMulti_GUI.Button(null, style, buttonOption);
				if (flag)
				{
					try
					{
						onChange(selected);
					}
					catch (Exception ex)
					{
						string text = "PopupToggleMulti: ";
						Type type = ex.GetType();
						UnityModManager.Logger.Error(text + ((type != null) ? type.ToString() : null) + " - " + ex.Message);
						Console.WriteLine(ex.ToString());
					}
				}
			}

			/// <summary>
			/// Single choice checkboxes [0.18.0]
			/// </summary>
			/// <returns>
			/// Returns true if the value has changed.
			/// </returns>
			// Token: 0x0600014A RID: 330 RVA: 0x0000AA1C File Offset: 0x00008C1C
			public static bool ToggleGroup(ref int selected, string[] values, GUIStyle style = null, params GUILayoutOption[] option)
			{
				bool changed = false;
				int newSelected = selected;
				UnityModManager.UI.ToggleGroup(selected, values, delegate(int i)
				{
					changed = true;
					newSelected = i;
				}, style, option);
				selected = newSelected;
				return changed;
			}

			/// <summary>
			/// Single choice checkboxes [0.16.0]
			/// </summary>
			// Token: 0x0600014B RID: 331 RVA: 0x0000AA64 File Offset: 0x00008C64
			public static void ToggleGroup(int selected, string[] values, Action<int> onChange, GUIStyle style = null, params GUILayoutOption[] option)
			{
				if (values == null)
				{
					throw new ArgumentNullException("values");
				}
				if (onChange == null)
				{
					throw new ArgumentNullException("onChange");
				}
				if (values.Length == 0)
				{
					throw new IndexOutOfRangeException();
				}
				bool flag = false;
				if (selected >= values.Length)
				{
					selected = values.Length - 1;
					flag = true;
				}
				else if (selected < 0)
				{
					selected = 0;
					flag = true;
				}
				int num = 0;
				foreach (string text in values)
				{
					bool flag2 = selected == num;
					if (GUILayout.Toggle(flag2, text, style ?? GUI.skin.toggle, option) && !flag2)
					{
						selected = num;
						flag = true;
					}
					num++;
				}
				if (flag)
				{
					try
					{
						onChange(selected);
					}
					catch (Exception ex)
					{
						string text2 = "ToggleGroup: ";
						Type type = ex.GetType();
						UnityModManager.Logger.Error(text2 + ((type != null) ? type.ToString() : null) + " - " + ex.Message);
						Console.WriteLine(ex.ToString());
					}
				}
			}

			/// <summary>
			/// Multi choice checkboxes.
			/// </summary>
			/// <remarks>
			/// Use only with bits.
			/// <para>[0.31.0]</para>
			/// </remarks>
			/// <returns>
			/// Returns true if the value has changed.
			/// </returns>
			// Token: 0x0600014C RID: 332 RVA: 0x0000AB54 File Offset: 0x00008D54
			public static bool ToggleMulti(ref int selected, Type enumType, GUIStyle style = null, params GUILayoutOption[] option)
			{
				bool changed = false;
				int newSelected = selected;
				UnityModManager.UI.ToggleMulti(selected, enumType, delegate(int i)
				{
					changed = true;
					newSelected = i;
				}, style, option);
				selected = newSelected;
				return changed;
			}

			/// <summary>
			/// Multi choice checkboxes.
			/// </summary>
			/// <remarks>
			/// Use only with bits.
			/// <para>[0.31.0]</para>
			/// </remarks>
			// Token: 0x0600014D RID: 333 RVA: 0x0000AB9A File Offset: 0x00008D9A
			public static void ToggleMulti(int selected, Type enumType, Action<int> onChange, GUIStyle style = null, params GUILayoutOption[] option)
			{
				UnityModManager.UI.ToggleMulti(selected, Enum.GetNames(enumType), Enum.GetValues(enumType).Cast<int>().ToArray<int>(), onChange, style, option);
			}

			/// <summary>
			/// Multi choice checkboxes.
			/// </summary>
			/// <remarks>
			/// Use only with bits.
			/// <para>[0.31.0]</para>
			/// </remarks>
			/// <returns>
			/// Returns true if the value has changed.
			/// </returns>
			// Token: 0x0600014E RID: 334 RVA: 0x0000ABBC File Offset: 0x00008DBC
			public static bool ToggleMulti(ref int selected, string[] names, int[] flags, GUIStyle style = null, params GUILayoutOption[] option)
			{
				bool changed = false;
				int newSelected = selected;
				UnityModManager.UI.ToggleMulti(selected, names, flags, delegate(int i)
				{
					changed = true;
					newSelected = i;
				}, style, option);
				selected = newSelected;
				return changed;
			}

			/// <summary>
			/// Multi choice checkboxes.
			/// </summary>
			/// <remarks>
			/// Use only with bits.
			/// <para>[0.31.0]</para>
			/// </remarks>
			// Token: 0x0600014F RID: 335 RVA: 0x0000AC04 File Offset: 0x00008E04
			public static void ToggleMulti(int selected, string[] names, int[] flags, Action<int> onChange, GUIStyle style = null, params GUILayoutOption[] option)
			{
				if (names == null)
				{
					throw new ArgumentNullException("names");
				}
				if (flags == null)
				{
					throw new ArgumentNullException("flags");
				}
				if (onChange == null)
				{
					throw new ArgumentNullException("onChange");
				}
				if (names.Length == 0 || flags.Length == 0 || names.Length != flags.Length)
				{
					throw new IndexOutOfRangeException();
				}
				int num = 0;
				foreach (int num2 in flags)
				{
					num |= num2;
				}
				bool flag = false;
				if (selected > num)
				{
					selected = num;
					flag = true;
				}
				else if (selected < 0)
				{
					selected = 0;
					flag = true;
				}
				int num3 = 0;
				foreach (string text in names)
				{
					bool flag2 = (selected & flags[num3]) == flags[num3];
					if (GUILayout.Toggle(flag2, text, style ?? GUI.skin.toggle, option) != flag2)
					{
						if ((selected & flags[num3]) == flags[num3])
						{
							selected ^= flags[num3];
						}
						else
						{
							selected |= flags[num3];
						}
						flag = true;
					}
					num3++;
				}
				if (flag)
				{
					try
					{
						onChange(selected);
					}
					catch (Exception ex)
					{
						string text2 = "MultiToggleGroup: ";
						Type type = ex.GetType();
						UnityModManager.Logger.Error(text2 + ((type != null) ? type.ToString() : null) + " - " + ex.Message);
						Console.WriteLine(ex.ToString());
					}
				}
			}

			// Token: 0x06000150 RID: 336 RVA: 0x0000AD4C File Offset: 0x00008F4C
			internal static bool Load()
			{
				if (UnityModManager.UI.Instance)
				{
					return true;
				}
				try
				{
					new GameObject(typeof(UnityModManager.UI).FullName, new Type[] { typeof(UnityModManager.UI) });
					return true;
				}
				catch (Exception ex)
				{
					Debug.LogException(ex);
				}
				return false;
			}

			// Token: 0x17000030 RID: 48
			// (get) Token: 0x06000151 RID: 337 RVA: 0x0000ADB0 File Offset: 0x00008FB0
			public static UnityModManager.UI Instance
			{
				get
				{
					return UnityModManager.UI.mInstance;
				}
			}

			// Token: 0x17000031 RID: 49
			// (get) Token: 0x06000152 RID: 338 RVA: 0x0000ADB7 File Offset: 0x00008FB7
			public bool Opened
			{
				get
				{
					return this.mOpened;
				}
			}

			// Token: 0x06000153 RID: 339 RVA: 0x0000ADC0 File Offset: 0x00008FC0
			private void Awake()
			{
				UnityModManager.Logger.Log("Spawning.");
				UnityModManager.UI.mInstance = this;
				Object.DontDestroyOnLoad(this);
				this.mWindowSize = this.ClampWindowSize(new Vector2(UnityModManager.Params.WindowWidth, UnityModManager.Params.WindowHeight));
				this.mExpectedWindowSize = this.mWindowSize;
				this.mUIScale = Mathf.Clamp(UnityModManager.Params.UIScale, 0.5f, 5f);
				this.mExpectedUIScale = this.mUIScale;
				UnityModManager.Textures.Init();
				this.mOSfonts = Font.GetOSInstalledFontNames();
				if (this.mOSfonts.Length == 0)
				{
					UnityModManager.Logger.Error("No compatible font found in OS. If you play through Wine, install winetricks allfonts.");
					UnityModManager.OpenUnityFileLog();
				}
				else
				{
					if (string.IsNullOrEmpty(UnityModManager.Params.UIFont))
					{
						UnityModManager.Params.UIFont = this.mDefaultFont;
					}
					if (!this.mOSfonts.Contains(UnityModManager.Params.UIFont))
					{
						UnityModManager.Params.UIFont = this.mOSfonts.First<string>();
					}
					this.mSelectedFont = Array.IndexOf<string>(this.mOSfonts, UnityModManager.Params.UIFont);
				}
				Harmony harmony = new Harmony("UnityModManager.UI");
				MethodInfo method = typeof(Screen).GetMethod("set_lockCursor");
				MethodInfo method2 = typeof(UnityModManager.Screen_lockCursor_Patch).GetMethod("Prefix", BindingFlags.Static | BindingFlags.NonPublic);
				harmony.Patch(method, new HarmonyMethod(method2), null, null, null);
			}

			// Token: 0x06000154 RID: 340 RVA: 0x0000AF18 File Offset: 0x00009118
			private void Start()
			{
				this.CalculateWindowPos();
				if (string.IsNullOrEmpty(UnityModManager.Config.UIStartingPoint))
				{
					this.FirstLaunch();
				}
				if (UnityModManager.Params.CheckUpdates == 2 || (UnityModManager.Params.CheckUpdates == 1 && UnityModManager.Params.LastUpdateCheck.DayOfYear != DateTime.Now.DayOfYear))
				{
					UnityModManager.CheckModUpdates();
				}
			}

			// Token: 0x06000155 RID: 341 RVA: 0x0000AF7F File Offset: 0x0000917F
			private void OnDestroy()
			{
				UnityModManager.Logger.Log("Destroying when exit.");
				UnityModManager.SaveSettingsAndParams();
				UnityModManager.Logger.WriteBuffers();
			}

			// Token: 0x06000156 RID: 342 RVA: 0x0000AF98 File Offset: 0x00009198
			private void Update()
			{
				if (this.Opened)
				{
					Cursor.lockState = 0;
					Cursor.visible = true;
				}
				try
				{
					KeyBinding.BindKeyboard();
				}
				catch (Exception ex)
				{
					UnityModManager.Logger.LogException("BindKeyboard", ex);
				}
				float deltaTime = Time.deltaTime;
				foreach (UnityModManager.ModEntry modEntry in UnityModManager.modEntries)
				{
					if (modEntry.Active && modEntry.OnUpdate != null)
					{
						try
						{
							modEntry.OnUpdate(modEntry, deltaTime);
						}
						catch (Exception ex2)
						{
							modEntry.Logger.LogException("OnUpdate", ex2);
						}
					}
				}
				if (UnityModManager.Params.Hotkey.Up() || UnityModManager.Param.DefaultHotkey.Up())
				{
					this.ToggleWindow();
				}
				if (this.mOpened && UnityModManager.Param.EscapeHotkey.Up())
				{
					this.ToggleWindow();
				}
				using (List<UnityModManager.ModEntry>.Enumerator enumerator = UnityModManager.modEntries.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						UnityModManager.ModEntry mod = enumerator.Current;
						if (mod.Active && mod.Hotkey.Up())
						{
							if (this.tabId == 0 && this.mOpened && this.mModFilter == mod.Info.DisplayName)
							{
								this.ToggleWindow(false);
								break;
							}
							this.tabId = 0;
							this.mModFilter = mod.Info.DisplayName;
							this.ToggleWindow(true);
							int num = UnityModManager.modEntries.FindIndex((UnityModManager.ModEntry x) => x.Info.Id == mod.Info.Id);
							if (num >= 0 && this.ShowModSettings != num)
							{
								this.ShowModSettings = num;
								break;
							}
							break;
						}
					}
				}
			}

			// Token: 0x06000157 RID: 343 RVA: 0x0000B1A0 File Offset: 0x000093A0
			private void FixedUpdate()
			{
				float fixedDeltaTime = Time.fixedDeltaTime;
				foreach (UnityModManager.ModEntry modEntry in UnityModManager.modEntries)
				{
					if (modEntry.Active && modEntry.OnFixedUpdate != null)
					{
						try
						{
							modEntry.OnFixedUpdate(modEntry, fixedDeltaTime);
						}
						catch (Exception ex)
						{
							modEntry.Logger.LogException("OnFixedUpdate", ex);
						}
					}
				}
			}

			// Token: 0x06000158 RID: 344 RVA: 0x0000B230 File Offset: 0x00009430
			private void LateUpdate()
			{
				float deltaTime = Time.deltaTime;
				foreach (UnityModManager.ModEntry modEntry in UnityModManager.modEntries)
				{
					if (modEntry.Active && modEntry.OnLateUpdate != null)
					{
						try
						{
							modEntry.OnLateUpdate(modEntry, deltaTime);
						}
						catch (Exception ex)
						{
							modEntry.Logger.LogException("OnLateUpdate", ex);
						}
					}
				}
				UnityModManager.Logger.Watcher(deltaTime);
			}

			// Token: 0x06000159 RID: 345 RVA: 0x0000B2C8 File Offset: 0x000094C8
			private void PrepareGUI()
			{
				UnityModManager.UI.window = new GUIStyle();
				UnityModManager.UI.window.name = "umm window";
				UnityModManager.UI.window.normal.background = UnityModManager.Textures.Window;
				UnityModManager.UI.window.normal.background.wrapMode = 0;
				UnityModManager.UI.h1 = new GUIStyle();
				UnityModManager.UI.h1.name = "umm h1";
				UnityModManager.UI.h1.normal.textColor = Color.white;
				UnityModManager.UI.h1.fontStyle = 1;
				UnityModManager.UI.h1.alignment = 4;
				UnityModManager.UI.h1.clipping = 0;
				UnityModManager.UI.h2 = new GUIStyle();
				UnityModManager.UI.h2.name = "umm h2";
				UnityModManager.UI.h2.normal.textColor = new Color(0.6f, 0.91f, 1f);
				UnityModManager.UI.h2.fontStyle = 1;
				UnityModManager.UI.h2.clipping = 0;
				UnityModManager.UI.bold = new GUIStyle(GUI.skin.label);
				UnityModManager.UI.bold.name = "umm bold";
				UnityModManager.UI.bold.normal.textColor = Color.white;
				UnityModManager.UI.bold.fontStyle = 1;
				UnityModManager.UI.bold.clipping = 0;
				UnityModManager.UI.button = new GUIStyle(GUI.skin.button);
				UnityModManager.UI.button.name = "umm button";
				UnityModManager.UI.button.clipping = 0;
				UnityModManager.UI.settings = new GUIStyle();
				UnityModManager.UI.settings.alignment = 4;
				UnityModManager.UI.settings.stretchHeight = true;
				UnityModManager.UI.status = new GUIStyle();
				UnityModManager.UI.status.alignment = 4;
				UnityModManager.UI.status.stretchHeight = true;
				UnityModManager.UI.www = new GUIStyle();
				UnityModManager.UI.www.alignment = 4;
				UnityModManager.UI.www.stretchHeight = true;
				UnityModManager.UI.updates = new GUIStyle();
				UnityModManager.UI.updates.alignment = 4;
				UnityModManager.UI.updates.stretchHeight = true;
				UnityModManager.UI.question = new GUIStyle();
				UnityModManager.UI.tooltipBox = new GUIStyle();
				UnityModManager.UI.tooltipBox.alignment = 4;
				UnityModManager.UI.tooltipBox.normal.textColor = Color.white;
				UnityModManager.UI.tooltipBox.normal.background = UnityModManager.Textures.Tooltip;
				UnityModManager.UI.tooltipBox.normal.background.SetPixels32(new Color32[4].Select<Color32, Color32>(delegate(Color32 x)
				{
					x..ctor(30, 30, 30, byte.MaxValue);
					return x;
				}).ToArray<Color32>());
				UnityModManager.UI.tooltipBox.normal.background.Apply();
				UnityModManager.UI.tooltipBox.hover = UnityModManager.UI.tooltipBox.normal;
				UnityModManager.UI.tooltipBox.border.left = 2;
				UnityModManager.UI.tooltipBox.border.right = 2;
				UnityModManager.UI.tooltipBox.border.top = 2;
				UnityModManager.UI.tooltipBox.border.bottom = 2;
				UnityModManager.UI.tooltipBox.richText = true;
			}

			// Token: 0x0600015A RID: 346 RVA: 0x0000B5B0 File Offset: 0x000097B0
			private void ScaleGUI()
			{
				GUI.skin.font = Font.CreateDynamicFontFromOSFont(UnityModManager.Params.UIFont, UnityModManager.UI.Scale(this.globalFontSize));
				GUI.skin.label.clipping = 0;
				GUI.skin.button.padding = new RectOffset(UnityModManager.UI.Scale(10), UnityModManager.UI.Scale(10), UnityModManager.UI.Scale(3), UnityModManager.UI.Scale(3));
				GUI.skin.horizontalSlider.fixedHeight = (float)UnityModManager.UI.Scale(12);
				GUI.skin.horizontalSlider.border = UnityModManager.UI.RectOffset(3, 0);
				GUI.skin.horizontalSlider.padding = UnityModManager.UI.RectOffset(UnityModManager.UI.Scale(-1), 0);
				GUI.skin.horizontalSlider.margin = UnityModManager.UI.RectOffset(UnityModManager.UI.Scale(4), UnityModManager.UI.Scale(8));
				GUI.skin.horizontalSliderThumb.fixedHeight = (float)UnityModManager.UI.Scale(12);
				GUI.skin.horizontalSliderThumb.border = UnityModManager.UI.RectOffset(4, 0);
				GUI.skin.horizontalSliderThumb.padding = UnityModManager.UI.RectOffset(UnityModManager.UI.Scale(7), 0);
				GUI.skin.horizontalSliderThumb.margin = UnityModManager.UI.RectOffset(0);
				GUI.skin.toggle.margin.left = UnityModManager.UI.Scale(10);
				UnityModManager.UI.window.padding = UnityModManager.UI.RectOffset(UnityModManager.UI.Scale(5));
				UnityModManager.UI.h1.fontSize = UnityModManager.UI.Scale(16);
				UnityModManager.UI.h1.margin = UnityModManager.UI.RectOffset(0, UnityModManager.UI.Scale(5));
				UnityModManager.UI.h2.fontSize = UnityModManager.UI.Scale(13);
				UnityModManager.UI.h2.margin = UnityModManager.UI.RectOffset(0, UnityModManager.UI.Scale(3));
				UnityModManager.UI.button.fontSize = UnityModManager.UI.Scale(13);
				UnityModManager.UI.button.padding = UnityModManager.UI.RectOffset(UnityModManager.UI.Scale(30), UnityModManager.UI.Scale(5));
				int num = 28;
				UnityModManager.UI.settings.fixedWidth = (float)UnityModManager.UI.Scale(24);
				UnityModManager.UI.settings.fixedHeight = (float)UnityModManager.UI.Scale(num);
				UnityModManager.UI.status.fixedWidth = (float)UnityModManager.UI.Scale(12);
				UnityModManager.UI.status.fixedHeight = (float)UnityModManager.UI.Scale(num);
				UnityModManager.UI.www.fixedWidth = (float)UnityModManager.UI.Scale(24);
				UnityModManager.UI.www.fixedHeight = (float)UnityModManager.UI.Scale(num);
				UnityModManager.UI.updates.fixedWidth = (float)UnityModManager.UI.Scale(26);
				UnityModManager.UI.updates.fixedHeight = (float)UnityModManager.UI.Scale(num);
				UnityModManager.UI.question.fixedWidth = (float)UnityModManager.UI.Scale(10);
				UnityModManager.UI.question.fixedHeight = (float)UnityModManager.UI.Scale(11);
				UnityModManager.UI.question.margin = UnityModManager.UI.RectOffset(0, 9);
				this.mColumns.Clear();
				foreach (UnityModManager.UI.Column column in this.mOriginColumns)
				{
					this.mColumns.Add(new UnityModManager.UI.Column
					{
						name = column.name,
						width = UnityModManager.UI.Scale(column.width),
						expand = column.expand,
						skip = column.skip
					});
				}
			}

			// Token: 0x0600015B RID: 347 RVA: 0x0000B8E4 File Offset: 0x00009AE4
			private void OnGUI()
			{
				if (!this.mInit)
				{
					this.mInit = true;
					this.PrepareGUI();
					this.ScaleGUI();
				}
				bool flag = false;
				if (UnityModManager.UI.mPopupList.Count > 0)
				{
					List<UnityModManager.UI.PopupWindow> list = new List<UnityModManager.UI.PopupWindow>(0);
					foreach (UnityModManager.UI.PopupWindow popupWindow in UnityModManager.UI.mPopupList)
					{
						popupWindow.DestroyCounter.Add(Time.frameCount);
						if (popupWindow.DestroyCounter.Count > 1)
						{
							list.Add(popupWindow);
						}
						else if (popupWindow.Opened && !flag)
						{
							popupWindow.Render();
							flag = true;
						}
					}
					foreach (UnityModManager.UI.PopupWindow popupWindow2 in list)
					{
						UnityModManager.UI.mPopupList.Remove(popupWindow2);
					}
				}
				if (UnityModManager.UI.Window_GUI.mList.Count > 0)
				{
					foreach (UnityModManager.UI.Window_GUI window_GUI in UnityModManager.UI.Window_GUI.mList)
					{
						if (window_GUI.Opened)
						{
							window_GUI.Render();
						}
					}
				}
				if (this.mOpened)
				{
					if (this.mCurrentResolution.width != Screen.currentResolution.width || this.mCurrentResolution.height != Screen.currentResolution.height)
					{
						this.mCurrentResolution = Screen.currentResolution;
						this.CalculateWindowPos();
					}
					if (this.mUIScaleChanged)
					{
						this.mUIScaleChanged = false;
						this.ScaleGUI();
					}
					Color backgroundColor = GUI.backgroundColor;
					Color color = GUI.color;
					GUI.backgroundColor = Color.white;
					GUI.color = Color.white;
					this.mWindowRect = GUILayout.Window(0, this.mWindowRect, new GUI.WindowFunction(this.WindowFunction), "", UnityModManager.UI.window, new GUILayoutOption[] { GUILayout.Height(this.mWindowSize.y) });
					this.mWindowRect.x = (float)((int)this.mWindowRect.x);
					this.mWindowRect.y = (float)((int)this.mWindowRect.y);
					GUI.backgroundColor = backgroundColor;
					GUI.color = color;
				}
				foreach (UnityModManager.ModEntry modEntry in UnityModManager.modEntries)
				{
					if (modEntry.Active && modEntry.OnFixedGUI != null)
					{
						try
						{
							modEntry.OnFixedGUI(modEntry);
						}
						catch (Exception ex)
						{
							modEntry.Logger.LogException("OnFixedGUI", ex);
						}
					}
				}
			}

			// Token: 0x17000032 RID: 50
			// (get) Token: 0x0600015C RID: 348 RVA: 0x0000BBC4 File Offset: 0x00009DC4
			// (set) Token: 0x0600015D RID: 349 RVA: 0x0000BBCC File Offset: 0x00009DCC
			private int ShowModSettings
			{
				get
				{
					return this.mShowModSettings;
				}
				set
				{
					Action<UnityModManager.ModEntry> action = delegate(UnityModManager.ModEntry mod)
					{
						if (mod.Active && mod.OnHideGUI != null && mod.OnGUI != null)
						{
							try
							{
								mod.OnHideGUI(mod);
							}
							catch (ExitGUIException)
							{
							}
							catch (Exception ex)
							{
								mod.Logger.LogException("OnHideGUI", ex);
							}
						}
					};
					Action<UnityModManager.ModEntry> action2 = delegate(UnityModManager.ModEntry mod)
					{
						if (mod.Active && mod.OnShowGUI != null && mod.OnGUI != null)
						{
							try
							{
								mod.OnShowGUI(mod);
							}
							catch (ExitGUIException)
							{
							}
							catch (Exception ex2)
							{
								mod.Logger.LogException("OnShowGUI", ex2);
							}
						}
					};
					this.mShowModSettings = value;
					if (this.mShowModSettings != this.mPreviousShowModSettings)
					{
						if (this.mShowModSettings == -1)
						{
							action(UnityModManager.modEntries[this.mPreviousShowModSettings]);
						}
						else if (this.mPreviousShowModSettings == -1)
						{
							action2(UnityModManager.modEntries[this.mShowModSettings]);
						}
						else
						{
							action(UnityModManager.modEntries[this.mPreviousShowModSettings]);
							action2(UnityModManager.modEntries[this.mShowModSettings]);
						}
						this.mPreviousShowModSettings = this.mShowModSettings;
					}
				}
			}

			// Token: 0x0600015E RID: 350 RVA: 0x0000BCA8 File Offset: 0x00009EA8
			public static int Scale(int value)
			{
				if (!UnityModManager.UI.Instance)
				{
					return value;
				}
				return (int)((float)value * UnityModManager.UI.Instance.mUIScale);
			}

			// Token: 0x0600015F RID: 351 RVA: 0x0000BCC6 File Offset: 0x00009EC6
			public static float Scale(float value)
			{
				if (!UnityModManager.UI.Instance)
				{
					return value;
				}
				return value * UnityModManager.UI.Instance.mUIScale;
			}

			// Token: 0x06000160 RID: 352 RVA: 0x0000BCE4 File Offset: 0x00009EE4
			private void CalculateWindowPos()
			{
				this.mWindowSize = this.ClampWindowSize(this.mWindowSize);
				this.mWindowRect = new Rect((float)((Screen.width - (int)this.mWindowSize.x) / 2), (float)(Screen.height - (int)this.mWindowSize.y) / 2f, 0f, 0f);
			}

			// Token: 0x06000161 RID: 353 RVA: 0x0000BD48 File Offset: 0x00009F48
			private Vector2 ClampWindowSize(Vector2 orig)
			{
				return new Vector2((float)Mathf.Clamp((int)orig.x, Mathf.Min(960, Screen.width), Screen.width), (float)Mathf.Clamp((int)orig.y, Mathf.Min(720, Screen.height), Screen.height));
			}

			// Token: 0x06000162 RID: 354 RVA: 0x0000BD9C File Offset: 0x00009F9C
			private void WindowFunction(int windowId)
			{
				if (Event.current.type == 7)
				{
					this.mTooltip = null;
				}
				if (KeyBinding.Ctrl())
				{
					GUI.DragWindow(new Rect(0f, 0f, 10000f, 10000f));
				}
				GUI.DragWindow(new Rect(0f, 0f, 10000f, 20f));
				UnityAction unityAction = delegate
				{
				};
				string text = "Mod Manager ";
				Version version = UnityModManager.version;
				GUILayout.Label(text + ((version != null) ? version.ToString() : null), UnityModManager.UI.h1, new GUILayoutOption[0]);
				GUILayout.Space(3f);
				GUILayout.BeginHorizontal(new GUILayoutOption[0]);
				int num = this.tabId;
				num = GUILayout.Toolbar(num, this.tabs, UnityModManager.UI.button, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				if (num != this.tabId)
				{
					this.tabId = num;
				}
				GUILayout.FlexibleSpace();
				if (this.tabId == 0)
				{
					GUILayout.Label("Filter:", new GUILayoutOption[0]);
					this.mModFilter = GUILayout.TextField(this.mModFilter, new GUILayoutOption[]
					{
						GUILayout.Width((float)UnityModManager.UI.Scale(150)),
						GUILayout.Height((float)UnityModManager.UI.Scale(20))
					});
					if (GUILayout.Button("X", UnityModManager.UI.button, new GUILayoutOption[]
					{
						GUILayout.Width((float)UnityModManager.UI.Scale(20)),
						GUILayout.Height((float)UnityModManager.UI.Scale(20))
					}))
					{
						this.mModFilter = "";
					}
				}
				GUILayout.EndHorizontal();
				GUILayout.Space(5f);
				if (this.mScrollPosition.Length != this.tabs.Length)
				{
					this.mScrollPosition = new Vector2[this.tabs.Length];
				}
				this.DrawTab(this.tabId, ref unityAction);
				GUILayout.FlexibleSpace();
				GUILayout.Space(5f);
				GUILayout.BeginHorizontal(new GUILayoutOption[0]);
				if (GUILayout.Button("Close", UnityModManager.UI.button, new GUILayoutOption[] { GUILayout.ExpandWidth(false) }))
				{
					this.ToggleWindow();
				}
				if (GUILayout.Button("Save", UnityModManager.UI.button, new GUILayoutOption[] { GUILayout.ExpandWidth(false) }))
				{
					UnityModManager.SaveSettingsAndParams();
				}
				unityAction.Invoke();
				GUILayout.EndHorizontal();
				if (this.mTooltip == null || Event.current.type != 7)
				{
					GUI.Box(new Rect(-9999f, 0f, 0f, 0f), "");
					return;
				}
				Vector2 vector = UnityModManager.UI.tooltipBox.CalcSize(this.mTooltip) + Vector2.one * 10f;
				Vector2 mousePosition = Event.current.mousePosition;
				if (vector.x + mousePosition.x < this.mWindowRect.width)
				{
					GUI.Box(new Rect(mousePosition.x + 20f, mousePosition.y - 25f, vector.x, vector.y), this.mTooltip.text, UnityModManager.UI.tooltipBox);
					return;
				}
				GUI.Box(new Rect(mousePosition.x - vector.x, mousePosition.y - 25f, vector.x, vector.y), this.mTooltip.text, UnityModManager.UI.tooltipBox);
			}

			// Token: 0x06000163 RID: 355 RVA: 0x0000C0F0 File Offset: 0x0000A2F0
			private void DrawTab(int tabId, ref UnityAction buttons)
			{
				GUILayoutOption guilayoutOption = GUILayout.MinWidth(this.mWindowSize.x);
				string text = this.tabs[tabId];
				if (text == "Mods")
				{
					this.mScrollPosition[tabId] = GUILayout.BeginScrollView(this.mScrollPosition[tabId], new GUILayoutOption[]
					{
						guilayoutOption,
						GUILayout.ExpandHeight(false)
					});
					float amountWidth = this.mColumns.Where<UnityModManager.UI.Column>((UnityModManager.UI.Column x) => !x.skip).Sum<UnityModManager.UI.Column>((UnityModManager.UI.Column x) => x.width);
					float expandWidth = this.mColumns.Where<UnityModManager.UI.Column>((UnityModManager.UI.Column x) => x.expand && !x.skip).Sum<UnityModManager.UI.Column>((UnityModManager.UI.Column x) => x.width);
					List<UnityModManager.ModEntry> modEntries = UnityModManager.modEntries;
					GUILayoutOption[] array = this.mColumns.Select<UnityModManager.UI.Column, GUILayoutOption>(delegate(UnityModManager.UI.Column x)
					{
						if (!x.expand)
						{
							return GUILayout.Width(x.width);
						}
						return GUILayout.Width(x.width / expandWidth * (this.mWindowSize.x - 60f + expandWidth - amountWidth));
					}).ToArray<GUILayoutOption>();
					GUILayout.BeginVertical("box", new GUILayoutOption[0]);
					GUILayout.BeginHorizontal("box", new GUILayoutOption[0]);
					for (int m = 0; m < this.mColumns.Count; m++)
					{
						if (!this.mColumns[m].skip)
						{
							GUILayout.Label(this.mColumns[m].name, new GUILayoutOption[] { array[m] });
						}
					}
					GUILayout.EndHorizontal();
					int j = 0;
					int count = modEntries.Count;
					while (j < count)
					{
						if (string.IsNullOrEmpty(this.mModFilter) || modEntries[j].Info.DisplayName.ToLower().Contains(this.mModFilter.ToLower()))
						{
							int num = -1;
							GUILayout.BeginVertical("box", new GUILayoutOption[0]);
							GUILayout.BeginHorizontal(new GUILayoutOption[0]);
							GUILayout.BeginHorizontal(new GUILayoutOption[] { array[++num] });
							if (modEntries[j].OnGUI != null || modEntries[j].CanReload)
							{
								if (GUILayout.Button(modEntries[j].Info.DisplayName, GUI.skin.label, new GUILayoutOption[] { GUILayout.ExpandWidth(true) }))
								{
									this.ShowModSettings = ((this.ShowModSettings == j) ? (-1) : j);
								}
								if (GUILayout.Button((this.ShowModSettings == j) ? UnityModManager.Textures.SettingsActive : UnityModManager.Textures.SettingsNormal, UnityModManager.UI.settings, new GUILayoutOption[0]))
								{
									this.ShowModSettings = ((this.ShowModSettings == j) ? (-1) : j);
								}
							}
							else
							{
								GUILayout.Label(modEntries[j].Info.DisplayName, new GUILayoutOption[0]);
							}
							if (!string.IsNullOrEmpty(modEntries[j].Info.HomePage))
							{
								GUILayout.Space(10f);
								if (GUILayout.Button(UnityModManager.Textures.WWW, UnityModManager.UI.www, new GUILayoutOption[0]))
								{
									Application.OpenURL(modEntries[j].Info.HomePage);
								}
							}
							if (modEntries[j].NewestVersion != null)
							{
								GUILayout.Space(10f);
								GUILayout.Box(UnityModManager.Textures.Updates, UnityModManager.UI.updates, new GUILayoutOption[0]);
							}
							GUILayout.Space(20f);
							GUILayout.EndHorizontal();
							GUILayout.BeginHorizontal(new GUILayoutOption[] { array[++num] });
							GUILayout.Label(modEntries[j].Info.Version, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
							GUILayout.EndHorizontal();
							if (modEntries[j].ManagerVersion > UnityModManager.GetVersion())
							{
								GUILayout.Label("<color=\"#CD5C5C\">Manager-" + modEntries[j].Info.ManagerVersion + "</color>", new GUILayoutOption[] { array[++num] });
							}
							else if (UnityModManager.gameVersion != UnityModManager.VER_0 && modEntries[j].GameVersion > UnityModManager.gameVersion)
							{
								GUILayout.Label("<color=\"#CD5C5C\">Game-" + modEntries[j].Info.GameVersion + "</color>", new GUILayoutOption[] { array[++num] });
							}
							else if (modEntries[j].Requirements.Count > 0)
							{
								GUILayout.BeginHorizontal(new GUILayoutOption[] { array[++num] });
								UnityModManager.UI.mJoinList.Clear();
								foreach (KeyValuePair<string, Version> keyValuePair in modEntries[j].Requirements)
								{
									string key = keyValuePair.Key;
									UnityModManager.ModEntry modEntry = UnityModManager.FindMod(key);
									UnityModManager.UI.mJoinList.Add(((modEntry == null || (keyValuePair.Value != null && keyValuePair.Value > modEntry.Version) || !modEntry.Active) && modEntries[j].Active) ? ("<color=\"#CD5C5C\">" + key + "</color> ") : key);
								}
								GUILayout.Label(string.Join(", ", UnityModManager.UI.mJoinList.ToArray()), new GUILayoutOption[0]);
								GUILayout.EndHorizontal();
							}
							else if (!string.IsNullOrEmpty(modEntries[j].CustomRequirements))
							{
								GUILayout.Label(modEntries[j].CustomRequirements, new GUILayoutOption[] { array[++num] });
							}
							else
							{
								GUILayout.Label("-", new GUILayoutOption[] { array[++num] });
							}
							if (!UnityModManager.forbidDisableMods)
							{
								bool flag = modEntries[j].Enabled;
								flag = GUILayout.Toggle(flag, "", new GUILayoutOption[] { array[++num] });
								if (flag != modEntries[j].Enabled)
								{
									modEntries[j].Enabled = flag;
									if (modEntries[j].Toggleable)
									{
										modEntries[j].Active = flag;
									}
									else if (flag && !modEntries[j].Loaded)
									{
										modEntries[j].Active = flag;
									}
								}
							}
							else
							{
								GUILayout.Label("", new GUILayoutOption[] { array[++num] });
							}
							if (modEntries[j].Active)
							{
								GUILayout.Box(modEntries[j].Enabled ? UnityModManager.Textures.StatusActive : UnityModManager.Textures.StatusNeedRestart, UnityModManager.UI.status, new GUILayoutOption[0]);
							}
							else
							{
								GUILayout.Box((!modEntries[j].Enabled) ? UnityModManager.Textures.StatusInactive : UnityModManager.Textures.StatusNeedRestart, UnityModManager.UI.status, new GUILayoutOption[0]);
							}
							if (modEntries[j].ErrorOnLoading)
							{
								GUILayout.Label("!!!", new GUILayoutOption[0]);
							}
							GUILayout.EndHorizontal();
							if (this.ShowModSettings == j)
							{
								if (modEntries[j].CanReload)
								{
									GUILayout.Label("Debug", UnityModManager.UI.h2, new GUILayoutOption[0]);
									if (GUILayout.Button("Reload", UnityModManager.UI.button, new GUILayoutOption[] { GUILayout.ExpandWidth(false) }))
									{
										modEntries[j].Reload();
									}
									GUILayout.Space(5f);
								}
								if (modEntries[j].Active && modEntries[j].OnGUI != null)
								{
									GUILayout.Label("Options", UnityModManager.UI.h2, new GUILayoutOption[0]);
									try
									{
										modEntries[j].OnGUI(modEntries[j]);
									}
									catch (Exception ex)
									{
										modEntries[j].Logger.LogException("OnGUI", ex);
										this.ShowModSettings = -1;
										GUIUtility.ExitGUI();
									}
								}
							}
							GUILayout.EndVertical();
						}
						j++;
					}
					GUILayout.EndVertical();
					GUILayout.EndScrollView();
					GUILayout.Space(10f);
					GUILayout.BeginHorizontal(new GUILayoutOption[0]);
					GUILayout.Space(10f);
					GUILayout.Box(UnityModManager.Textures.SettingsNormal, UnityModManager.UI.settings, new GUILayoutOption[0]);
					GUILayout.Space(3f);
					GUILayout.Label("Options", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
					GUILayout.Space(15f);
					GUILayout.Box(UnityModManager.Textures.WWW, UnityModManager.UI.www, new GUILayoutOption[0]);
					GUILayout.Space(3f);
					GUILayout.Label("Home page", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
					GUILayout.Space(15f);
					GUILayout.Box(UnityModManager.Textures.Updates, UnityModManager.UI.updates, new GUILayoutOption[0]);
					GUILayout.Space(3f);
					GUILayout.Label("Available update", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
					GUILayout.Space(15f);
					GUILayout.Box(UnityModManager.Textures.StatusActive, UnityModManager.UI.status, new GUILayoutOption[0]);
					GUILayout.Space(3f);
					GUILayout.Label("Active", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
					GUILayout.Space(10f);
					GUILayout.Box(UnityModManager.Textures.StatusInactive, UnityModManager.UI.status, new GUILayoutOption[0]);
					GUILayout.Space(3f);
					GUILayout.Label("Inactive", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
					GUILayout.Space(10f);
					GUILayout.Box(UnityModManager.Textures.StatusNeedRestart, UnityModManager.UI.status, new GUILayoutOption[0]);
					GUILayout.Space(3f);
					GUILayout.Label("Need restart", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
					GUILayout.Space(10f);
					GUILayout.Label("!!!", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
					GUILayout.Space(3f);
					GUILayout.Label("Errors", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
					GUILayout.Space(10f);
					GUILayout.Label("[CTRL + LClick]", UnityModManager.UI.bold, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
					GUILayout.Space(3f);
					GUILayout.Label("Drag window", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
					GUILayout.EndHorizontal();
					bool changed = GUI.changed;
					return;
				}
				if (text == "Logs")
				{
					bool flag2 = false;
					if (Event.current.type == 7)
					{
						flag2 = this.mScrollPositionMax == this.mScrollPosition[tabId];
					}
					this.mScrollPosition[tabId] = GUILayout.BeginScrollView(this.mScrollPosition[tabId], new GUILayoutOption[] { guilayoutOption });
					GUILayout.BeginVertical("box", new GUILayoutOption[0]);
					int count2 = UnityModManager.Logger.history.Count;
					for (int k = Mathf.Max(0, count2 - UnityModManager.Logger.historyCapacity); k < count2; k++)
					{
						GUILayout.Label(UnityModManager.Logger.history[k], new GUILayoutOption[0]);
					}
					GUILayout.EndVertical();
					float num2 = 0f;
					if (Event.current.type == 7)
					{
						Rect lastRect = GUILayoutUtility.GetLastRect();
						num2 = lastRect.height + lastRect.y * 2f;
					}
					GUILayout.EndScrollView();
					if (Event.current.type == 7)
					{
						this.mScrollPositionMax = new Vector2(0f, num2 - GUILayoutUtility.GetLastRect().height);
						if (flag2)
						{
							this.mScrollPosition[tabId] = this.mScrollPositionMax;
						}
					}
					buttons = (UnityAction)Delegate.Combine(buttons, new UnityAction(delegate
					{
						if (GUILayout.Button("Clear", UnityModManager.UI.button, new GUILayoutOption[] { GUILayout.ExpandWidth(false) }))
						{
							UnityModManager.Logger.Clear();
						}
						if (GUILayout.Button("Open detailed log", UnityModManager.UI.button, new GUILayoutOption[] { GUILayout.ExpandWidth(false) }))
						{
							UnityModManager.OpenUnityFileLog();
						}
					}));
					return;
				}
				if (!(text == "Settings"))
				{
					return;
				}
				this.mScrollPosition[tabId] = GUILayout.BeginScrollView(this.mScrollPosition[tabId], new GUILayoutOption[] { guilayoutOption });
				GUILayout.BeginVertical("box", new GUILayoutOption[0]);
				GUILayout.BeginHorizontal(new GUILayoutOption[0]);
				GUILayout.Label("Hotkey (default Ctrl+F10)", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				UnityModManager.UI.DrawKeybindingSmart(UnityModManager.Params.Hotkey, "UMM Hotkey", null, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				GUILayout.EndHorizontal();
				GUILayout.Space(5f);
				GUILayout.BeginHorizontal(new GUILayoutOption[0]);
				GUILayout.Label("Check updates", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				UnityModManager.UI.ToggleGroup(UnityModManager.Params.CheckUpdates, UnityModManager.UI.mCheckUpdateStrings, delegate(int i)
				{
					UnityModManager.Params.CheckUpdates = i;
				}, null, new GUILayoutOption[]
				{
					GUILayout.ExpandWidth(false),
					GUILayout.ExpandHeight(true)
				});
				GUILayout.EndHorizontal();
				GUILayout.Space(5f);
				GUILayout.BeginHorizontal(new GUILayoutOption[0]);
				GUILayout.Label("Show this window on startup", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				UnityModManager.UI.ToggleGroup(UnityModManager.Params.ShowOnStart, UnityModManager.UI.mShowOnStartStrings, delegate(int i)
				{
					UnityModManager.Params.ShowOnStart = i;
				}, null, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				GUILayout.EndHorizontal();
				GUILayout.Space(5f);
				GUILayout.BeginVertical("box", new GUILayoutOption[0]);
				GUILayout.Label("Window size", UnityModManager.UI.bold, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				GUILayout.BeginHorizontal(new GUILayoutOption[0]);
				GUILayout.Label("Width ", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				this.mExpectedWindowSize.x = GUILayout.HorizontalSlider(this.mExpectedWindowSize.x, (float)Mathf.Min(Screen.width, 960), (float)Screen.width, new GUILayoutOption[] { GUILayout.Width(200f) });
				GUILayout.Label(" " + this.mExpectedWindowSize.x.ToString("f0") + " px ", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal(new GUILayoutOption[0]);
				GUILayout.Label("Height", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				this.mExpectedWindowSize.y = GUILayout.HorizontalSlider(this.mExpectedWindowSize.y, (float)Mathf.Min(Screen.height, 720), (float)Screen.height, new GUILayoutOption[] { GUILayout.Width(200f) });
				GUILayout.Label(" " + this.mExpectedWindowSize.y.ToString("f0") + " px ", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				GUILayout.EndHorizontal();
				if (GUILayout.Button("Apply", UnityModManager.UI.button, new GUILayoutOption[] { GUILayout.ExpandWidth(false) }))
				{
					this.mWindowSize.x = (float)((int)this.mExpectedWindowSize.x);
					this.mWindowSize.y = (float)((int)this.mExpectedWindowSize.y);
					this.CalculateWindowPos();
					UnityModManager.Params.WindowWidth = this.mWindowSize.x;
					UnityModManager.Params.WindowHeight = this.mWindowSize.y;
				}
				GUILayout.EndVertical();
				GUILayout.Space(5f);
				GUILayout.BeginVertical("box", new GUILayoutOption[0]);
				GUILayout.Label("UI", UnityModManager.UI.bold, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				GUILayout.Label("Font", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				UnityModManager.UI.PopupToggleGroup(ref this.mSelectedFont, this.mOSfonts, null, GUI.skin.button, new GUILayoutOption[] { GUILayout.Width(200f) });
				GUILayout.BeginHorizontal(new GUILayoutOption[0]);
				GUILayout.Label("Scale", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				this.mExpectedUIScale = GUILayout.HorizontalSlider(this.mExpectedUIScale, 0.5f, 5f, new GUILayoutOption[] { GUILayout.Width(200f) });
				GUILayout.Label(" " + this.mExpectedUIScale.ToString("f2"), new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				GUILayout.EndHorizontal();
				if (GUILayout.Button("Apply", UnityModManager.UI.button, new GUILayoutOption[] { GUILayout.ExpandWidth(false) }) && (this.mUIScale != this.mExpectedUIScale || this.mOSfonts[this.mSelectedFont] != UnityModManager.Params.UIFont))
				{
					this.mUIScaleChanged = true;
					this.mUIScale = this.mExpectedUIScale;
					UnityModManager.Params.UIScale = this.mUIScale;
					UnityModManager.Params.UIFont = this.mOSfonts[this.mSelectedFont];
				}
				GUILayout.EndVertical();
				GUILayout.Space(5f);
				GUILayout.BeginVertical("box", new GUILayoutOption[0]);
				GUILayout.Label("Mods Hotkeys", UnityModManager.UI.bold, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				List<UnityModManager.ModEntry> modEntries2 = UnityModManager.modEntries;
				int l = 0;
				int count3 = modEntries2.Count;
				while (l < count3)
				{
					GUILayout.BeginHorizontal(new GUILayoutOption[0]);
					GUILayout.Label(modEntries2[l].Info.DisplayName ?? "", new GUILayoutOption[] { GUILayout.Width(200f) });
					UnityModManager.UI.DrawKeybindingSmart(modEntries2[l].Hotkey, "Hotkey", null, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
					GUILayout.EndHorizontal();
					GUILayout.Space(5f);
					l++;
				}
				GUILayout.EndVertical();
				GUILayout.EndVertical();
				GUILayout.EndScrollView();
			}

			// Token: 0x17000033 RID: 51
			// (get) Token: 0x06000164 RID: 356 RVA: 0x0000D30C File Offset: 0x0000B50C
			// (set) Token: 0x06000165 RID: 357 RVA: 0x0000D314 File Offset: 0x0000B514
			internal bool GameCursorVisible { get; set; }

			// Token: 0x17000034 RID: 52
			// (get) Token: 0x06000166 RID: 358 RVA: 0x0000D31D File Offset: 0x0000B51D
			// (set) Token: 0x06000167 RID: 359 RVA: 0x0000D325 File Offset: 0x0000B525
			internal CursorLockMode GameCursorLockMode { get; set; }

			// Token: 0x06000168 RID: 360 RVA: 0x0000D330 File Offset: 0x0000B530
			public void FirstLaunch()
			{
				if (!this.mFirstLaunched)
				{
					if (UnityModManager.Params.ShowOnStart == 0)
					{
						if (UnityModManager.modEntries.All<UnityModManager.ModEntry>((UnityModManager.ModEntry x) => !x.ErrorOnLoading))
						{
							return;
						}
					}
					this.ToggleWindow(true);
					return;
				}
			}

			// Token: 0x06000169 RID: 361 RVA: 0x0000D384 File Offset: 0x0000B584
			public void ToggleWindow()
			{
				this.ToggleWindow(!this.mOpened);
			}

			// Token: 0x0600016A RID: 362 RVA: 0x0000D398 File Offset: 0x0000B598
			public void ToggleWindow(bool open)
			{
				if (open == this.mOpened)
				{
					return;
				}
				if (open)
				{
					this.mFirstLaunched = true;
				}
				if (!open)
				{
					int showModSettings = this.ShowModSettings;
					this.ShowModSettings = -1;
					this.mShowModSettings = showModSettings;
				}
				else
				{
					this.ShowModSettings = this.mShowModSettings;
				}
				try
				{
					this.mOpened = open;
					this.BlockGameUI(open);
					if (open)
					{
						this.GameCursorLockMode = Cursor.lockState;
						this.GameCursorVisible = Cursor.visible;
						Cursor.visible = true;
						Cursor.lockState = 0;
					}
					else
					{
						Cursor.visible = this.GameCursorVisible;
						Cursor.lockState = this.GameCursorLockMode;
					}
					UnityModManager.GameScripts.OnToggleWindow(open);
				}
				catch (Exception ex)
				{
					UnityModManager.Logger.LogException("ToggleWindow", ex);
				}
			}

			// Token: 0x0600016B RID: 363 RVA: 0x0000D454 File Offset: 0x0000B654
			private void BlockGameUI(bool value)
			{
				if (value)
				{
					this.mCanvas = new GameObject("UMM blocking UI", new Type[]
					{
						typeof(Canvas),
						typeof(GraphicRaycaster)
					});
					Canvas component = this.mCanvas.GetComponent<Canvas>();
					component.renderMode = 0;
					component.sortingOrder = 32767;
					Object.DontDestroyOnLoad(this.mCanvas);
					GameObject gameObject = new GameObject("Image", new Type[] { typeof(Image) });
					gameObject.transform.SetParent(this.mCanvas.transform);
					RectTransform component2 = gameObject.GetComponent<RectTransform>();
					component2.anchorMin = new Vector2(0f, 0f);
					component2.anchorMax = new Vector2(1f, 1f);
					component2.offsetMin = Vector2.zero;
					component2.offsetMax = Vector2.zero;
					gameObject.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.3f);
					return;
				}
				if (this.mCanvas)
				{
					Object.Destroy(this.mCanvas);
				}
			}

			// Token: 0x0600016C RID: 364 RVA: 0x0000D572 File Offset: 0x0000B772
			private static RectOffset RectOffset(int value)
			{
				return new RectOffset(value, value, value, value);
			}

			// Token: 0x0600016D RID: 365 RVA: 0x0000D57D File Offset: 0x0000B77D
			private static RectOffset RectOffset(int x, int y)
			{
				return new RectOffset(x, x, y, y);
			}

			// Token: 0x0600016E RID: 366 RVA: 0x0000D588 File Offset: 0x0000B788
			public static int GetNextWindowId()
			{
				return ++UnityModManager.UI.mLastWindowId;
			}

			/// <summary>
			/// Renders question mark with a tooltip [0.25.0]
			/// </summary>
			// Token: 0x0600016F RID: 367 RVA: 0x0000D597 File Offset: 0x0000B797
			public static void RenderTooltip(string str, GUIStyle style = null, params GUILayoutOption[] options)
			{
				UnityModManager.UI.BeginTooltip(str);
				UnityModManager.UI.EndTooltip(str, style, options);
			}

			/// <summary>
			/// Call after any GUILayout [0.28.2]
			/// </summary>
			// Token: 0x06000170 RID: 368 RVA: 0x0000D5A8 File Offset: 0x0000B7A8
			public static void Tooltip(string str)
			{
				if (Event.current.type == 7 && GUILayoutUtility.GetLastRect().Contains(Event.current.mousePosition))
				{
					UnityModManager.UI.ShowTooltip(str);
				}
			}

			// Token: 0x06000171 RID: 369 RVA: 0x0000D5E1 File Offset: 0x0000B7E1
			[Obsolete("Use DrawKeybindingSmart.")]
			public static bool DrawKeybinding(ref KeyBinding key, GUIStyle style = null, params GUILayoutOption[] option)
			{
				return UnityModManager.UI.DrawKeybinding(ref key, null, style, option);
			}

			/// <summary>
			/// [0.22.8]
			/// </summary>
			/// <returns>
			/// Returns true if the value has changed.
			/// </returns>
			// Token: 0x06000172 RID: 370 RVA: 0x0000D5EC File Offset: 0x0000B7EC
			[Obsolete("Use DrawKeybindingSmart.")]
			public static bool DrawKeybinding(ref KeyBinding key, string title, GUIStyle style = null, params GUILayoutOption[] option)
			{
				return UnityModManager.UI.DrawKeybinding(ref key, title, 0, style, option);
			}

			/// <summary>
			/// [0.22.15]
			/// </summary>
			/// <returns>
			/// Returns true if the value has changed.
			/// </returns>
			// Token: 0x06000173 RID: 371 RVA: 0x0000D5F8 File Offset: 0x0000B7F8
			[Obsolete("Use DrawKeybindingSmart.")]
			public static bool DrawKeybinding(ref KeyBinding key, string title, int unique, GUIStyle style = null, params GUILayoutOption[] option)
			{
				bool flag = false;
				if (key == null)
				{
					key = new KeyBinding();
				}
				GUILayout.BeginHorizontal(new GUILayoutOption[0]);
				byte[] array = new byte[] { 1, 2, 4 };
				string[] array2 = new string[] { "Ctrl", "Shift", "Alt" };
				byte b = key.modifiers;
				for (int i = 0; i < array.Length; i++)
				{
					if (GUILayout.Toggle((b & array[i]) > 0, array2[i], new GUILayoutOption[] { GUILayout.ExpandWidth(false) }))
					{
						b |= array[i];
					}
					else if ((b & array[i]) != 0)
					{
						b ^= array[i];
					}
				}
				GUILayout.Label(" + ", new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				int index = key.Index;
				if (UnityModManager.UI.PopupToggleGroup(ref index, KeyBinding.KeysName, title, unique, style, option))
				{
					key.Change((KeyCode)Enum.Parse(typeof(KeyCode), KeyBinding.KeysCode[index]), b);
					flag = true;
				}
				if (key.modifiers != b)
				{
					key.modifiers = b;
					flag = true;
				}
				GUILayout.EndHorizontal();
				return flag;
			}

			/// <summary>
			/// [0.27.5]
			/// </summary>
			// Token: 0x06000174 RID: 372 RVA: 0x0000D71A File Offset: 0x0000B91A
			public static void DrawKeybindingSmart(KeyBinding key, string title, GUIStyle style = null, params GUILayoutOption[] option)
			{
				UnityModManager.UI.DrawKeybindingSmart(key, title, null, false, style, option);
			}

			/// <summary>
			/// [0.27.5]
			/// </summary>
			// Token: 0x06000175 RID: 373 RVA: 0x0000D727 File Offset: 0x0000B927
			public static void DrawKeybindingSmart(KeyBinding key, string title, Action<KeyBinding> onChange, GUIStyle style = null, params GUILayoutOption[] option)
			{
				UnityModManager.UI.DrawKeybindingSmart(key, title, onChange, false, style, option);
			}

			/// <summary>
			/// [0.27.5]
			/// </summary>
			// Token: 0x06000176 RID: 374 RVA: 0x0000D738 File Offset: 0x0000B938
			public static void DrawKeybindingSmart(KeyBinding key, string title, Action<KeyBinding> onChange, bool disableModifiers, GUIStyle style = null, params GUILayoutOption[] option)
			{
				if (key == null)
				{
					if (onChange == null)
					{
						throw new ArgumentNullException("key");
					}
					key = new KeyBinding();
				}
				if (GUILayout.Button(key.ToString(), style ?? GUI.skin.button, option))
				{
					KeyBinding newKey = new KeyBinding();
					newKey.Change(key.keyCode, key.modifiers);
					bool changing = false;
					UnityModManager.UI.ShowWindow(delegate(UnityModManager.UI.Window_GUI window)
					{
						if (changing && Event.current.isKey)
						{
							if (Event.current.keyCode == 306 || Event.current.keyCode == 305)
							{
								if (newKey.keyCode == null && Event.current.type == 5)
								{
									KeyBinding newKey7 = newKey;
									newKey7.modifiers ^= 1;
									newKey.keyCode = Event.current.keyCode;
									changing = false;
								}
								if (Event.current.type == 4)
								{
									KeyBinding newKey2 = newKey;
									newKey2.modifiers |= 1;
								}
							}
							else if (Event.current.keyCode == 304 || Event.current.keyCode == 303)
							{
								if (newKey.keyCode == null && Event.current.type == 5)
								{
									KeyBinding newKey3 = newKey;
									newKey3.modifiers ^= 2;
									newKey.keyCode = Event.current.keyCode;
									changing = false;
								}
								if (Event.current.type == 4)
								{
									KeyBinding newKey4 = newKey;
									newKey4.modifiers |= 2;
								}
							}
							else if (Event.current.keyCode == 308 || Event.current.keyCode == 307)
							{
								if (newKey.keyCode == null && Event.current.type == 5)
								{
									KeyBinding newKey5 = newKey;
									newKey5.modifiers ^= 4;
									newKey.keyCode = Event.current.keyCode;
									changing = false;
								}
								if (Event.current.type == 4)
								{
									KeyBinding newKey6 = newKey;
									newKey6.modifiers |= 4;
								}
							}
							else if (Event.current.keyCode != null && Event.current.type == 5)
							{
								newKey.keyCode = Event.current.keyCode;
								changing = false;
							}
							if (!changing & disableModifiers)
							{
								newKey.modifiers = 0;
							}
						}
						GUILayout.Label(string.Format("{0}", changing ? "Press key..." : newKey), GUI.skin.box, new GUILayoutOption[] { GUILayout.ExpandWidth(true) });
						GUILayout.BeginHorizontal(new GUILayoutOption[0]);
						if (GUILayout.Button("Assign", UnityModManager.UI.button, new GUILayoutOption[0]))
						{
							newKey.Change(0, 0);
							changing = true;
						}
						if (GUILayout.Button("Save", UnityModManager.UI.button, new GUILayoutOption[0]))
						{
							if (key.keyCode != newKey.keyCode || key.modifiers != newKey.modifiers)
							{
								key.Change(newKey.keyCode, newKey.modifiers);
								Action<KeyBinding> onChange2 = onChange;
								if (onChange2 != null)
								{
									onChange2(key);
								}
							}
							window.Close();
						}
						if (GUILayout.Button("Close", UnityModManager.UI.button, new GUILayoutOption[0]))
						{
							window.Close();
						}
						GUILayout.EndHorizontal();
					}, title, 6334331, null);
				}
			}

			/// <summary>
			/// [0.18.0]
			/// </summary>
			/// <returns>
			/// Returns true if the value has changed.
			/// </returns>
			// Token: 0x06000177 RID: 375 RVA: 0x0000D7F8 File Offset: 0x0000B9F8
			public static bool DrawVector(ref Vector2 vec, GUIStyle style = null, params GUILayoutOption[] option)
			{
				float[] array = new float[] { vec.x, vec.y };
				string[] array2 = new string[] { "x", "y" };
				if (UnityModManager.UI.DrawFloatMultiField(ref array, array2, style, option))
				{
					vec = new Vector2(array[0], array[1]);
					return true;
				}
				return false;
			}

			/// <summary>
			/// [0.18.0]
			/// </summary>
			/// <returns>
			/// Returns result via onChange.
			/// </returns>
			// Token: 0x06000178 RID: 376 RVA: 0x0000D855 File Offset: 0x0000BA55
			public static void DrawVector(Vector2 vec, Action<Vector2> onChange, GUIStyle style = null, params GUILayoutOption[] option)
			{
				if (onChange == null)
				{
					throw new ArgumentNullException("onChange");
				}
				if (UnityModManager.UI.DrawVector(ref vec, style, option))
				{
					onChange(vec);
				}
			}

			/// <summary>
			/// [0.18.0]
			/// </summary>
			/// <returns>
			/// Returns true if the value has changed.
			/// </returns>
			// Token: 0x06000179 RID: 377 RVA: 0x0000D878 File Offset: 0x0000BA78
			public static bool DrawVector(ref Vector3 vec, GUIStyle style = null, params GUILayoutOption[] option)
			{
				float[] array = new float[] { vec.x, vec.y, vec.z };
				string[] array2 = new string[] { "x", "y", "z" };
				if (UnityModManager.UI.DrawFloatMultiField(ref array, array2, style, option))
				{
					vec = new Vector3(array[0], array[1], array[2]);
					return true;
				}
				return false;
			}

			/// <summary>
			/// [0.18.0]
			/// </summary>
			/// <returns>
			/// Returns result via onChange.
			/// </returns>
			// Token: 0x0600017A RID: 378 RVA: 0x0000D8E9 File Offset: 0x0000BAE9
			public static void DrawVector(Vector3 vec, Action<Vector3> onChange, GUIStyle style = null, params GUILayoutOption[] option)
			{
				if (onChange == null)
				{
					throw new ArgumentNullException("onChange");
				}
				if (UnityModManager.UI.DrawVector(ref vec, style, option))
				{
					onChange(vec);
				}
			}

			/// <summary>
			/// [0.18.0]
			/// </summary>
			/// <returns>
			/// Returns true if the value has changed.
			/// </returns>
			// Token: 0x0600017B RID: 379 RVA: 0x0000D90C File Offset: 0x0000BB0C
			public static bool DrawVector(ref Vector4 vec, GUIStyle style = null, params GUILayoutOption[] option)
			{
				float[] array = new float[] { vec.x, vec.y, vec.z, vec.w };
				string[] array2 = new string[] { "x", "y", "z", "w" };
				if (UnityModManager.UI.DrawFloatMultiField(ref array, array2, style, option))
				{
					vec = new Vector4(array[0], array[1], array[2], array[3]);
					return true;
				}
				return false;
			}

			/// <summary>
			/// [0.18.0]
			/// </summary>
			/// <returns>
			/// Returns result via onChange.
			/// </returns>
			// Token: 0x0600017C RID: 380 RVA: 0x0000D991 File Offset: 0x0000BB91
			public static void DrawVector(Vector4 vec, Action<Vector4> onChange, GUIStyle style = null, params GUILayoutOption[] option)
			{
				if (onChange == null)
				{
					throw new ArgumentNullException("onChange");
				}
				if (UnityModManager.UI.DrawVector(ref vec, style, option))
				{
					onChange(vec);
				}
			}

			/// <summary>
			/// [0.18.0]
			/// </summary>
			/// <returns>
			/// Returns true if the value has changed.
			/// </returns>
			// Token: 0x0600017D RID: 381 RVA: 0x0000D9B4 File Offset: 0x0000BBB4
			public static bool DrawColor(ref Color vec, GUIStyle style = null, params GUILayoutOption[] option)
			{
				float[] array = new float[] { vec.r, vec.g, vec.b, vec.a };
				string[] array2 = new string[] { "r", "g", "b", "a" };
				if (UnityModManager.UI.DrawFloatMultiField(ref array, array2, style, option))
				{
					vec = new Color(array[0], array[1], array[2], array[3]);
					return true;
				}
				return false;
			}

			/// <summary>
			/// [0.18.0]
			/// </summary>
			/// <returns>
			/// Returns result via onChange.
			/// </returns>
			// Token: 0x0600017E RID: 382 RVA: 0x0000DA39 File Offset: 0x0000BC39
			public static void DrawColor(Color vec, Action<Color> onChange, GUIStyle style = null, params GUILayoutOption[] option)
			{
				if (onChange == null)
				{
					throw new ArgumentNullException("onChange");
				}
				if (UnityModManager.UI.DrawColor(ref vec, style, option))
				{
					onChange(vec);
				}
			}

			/// <summary>
			/// [0.29.0]
			/// </summary>
			/// <returns>
			/// Returns true if the value has changed.
			/// </returns>
			// Token: 0x0600017F RID: 383 RVA: 0x0000DA5C File Offset: 0x0000BC5C
			public static bool DrawVector(ref Vector2i vec, GUIStyle style = null, params GUILayoutOption[] option)
			{
				int[] array = new int[] { vec.x, vec.y };
				string[] array2 = new string[] { "x", "y" };
				if (UnityModManager.UI.DrawIntMultiField(ref array, array2, style, option))
				{
					vec = new Vector2i(array[0], array[1]);
					return true;
				}
				return false;
			}

			/// <summary>
			/// [0.29.0]
			/// </summary>
			/// <returns>
			/// Returns result via onChange.
			/// </returns>
			// Token: 0x06000180 RID: 384 RVA: 0x0000DAB9 File Offset: 0x0000BCB9
			public static void DrawVector(Vector2i vec, Action<Vector2i> onChange, GUIStyle style = null, params GUILayoutOption[] option)
			{
				if (onChange == null)
				{
					throw new ArgumentNullException("onChange");
				}
				if (UnityModManager.UI.DrawVector(ref vec, style, option))
				{
					onChange(vec);
				}
			}

			/// <summary>
			/// [0.29.0]
			/// </summary>
			/// <returns>
			/// Returns true if the value has changed.
			/// </returns>
			// Token: 0x06000181 RID: 385 RVA: 0x0000DADC File Offset: 0x0000BCDC
			public static bool DrawVector(ref Vector3i vec, GUIStyle style = null, params GUILayoutOption[] option)
			{
				int[] array = new int[] { vec.x, vec.y, vec.z };
				string[] array2 = new string[] { "x", "y", "z" };
				if (UnityModManager.UI.DrawIntMultiField(ref array, array2, style, option))
				{
					vec = new Vector3i(array[0], array[1], array[2]);
					return true;
				}
				return false;
			}

			/// <summary>
			/// [0.29.0]
			/// </summary>
			/// <returns>
			/// Returns result via onChange.
			/// </returns>
			// Token: 0x06000182 RID: 386 RVA: 0x0000DB4D File Offset: 0x0000BD4D
			public static void DrawVector(Vector3i vec, Action<Vector3i> onChange, GUIStyle style = null, params GUILayoutOption[] option)
			{
				if (onChange == null)
				{
					throw new ArgumentNullException("onChange");
				}
				if (UnityModManager.UI.DrawVector(ref vec, style, option))
				{
					onChange(vec);
				}
			}

			/// <summary>
			/// [0.18.0]
			/// </summary>
			/// <returns>
			/// Returns true if the value has changed.
			/// </returns>
			// Token: 0x06000183 RID: 387 RVA: 0x0000DB70 File Offset: 0x0000BD70
			public static bool DrawFloatMultiField(ref float[] values, string[] labels, GUIStyle style = null, params GUILayoutOption[] option)
			{
				if (values == null || values.Length == 0)
				{
					throw new ArgumentNullException("values");
				}
				if (labels == null || labels.Length == 0)
				{
					throw new ArgumentNullException("labels");
				}
				if (values.Length != labels.Length)
				{
					throw new ArgumentOutOfRangeException("labels");
				}
				bool flag = false;
				float[] array = new float[values.Length];
				for (int i = 0; i < values.Length; i++)
				{
					GUILayout.BeginHorizontal(new GUILayoutOption[0]);
					GUILayout.Label(labels[i], new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
					string text = GUILayout.TextField(values[i].ToString("f6"), style ?? GUI.skin.textField, option);
					GUILayout.EndHorizontal();
					float num;
					if (string.IsNullOrEmpty(text))
					{
						array[i] = 0f;
					}
					else if (float.TryParse(text, NumberStyles.Any, NumberFormatInfo.CurrentInfo, out num))
					{
						array[i] = num;
					}
					else
					{
						array[i] = 0f;
					}
					if (array[i] != values[i])
					{
						flag = true;
					}
				}
				values = array;
				return flag;
			}

			/// <summary>
			/// [0.19.0]
			/// </summary>
			/// <returns>
			/// Returns true if the value has changed.
			/// </returns>
			// Token: 0x06000184 RID: 388 RVA: 0x0000DC6C File Offset: 0x0000BE6C
			public static bool DrawFloatField(ref float value, string label, GUIStyle style = null, params GUILayoutOption[] option)
			{
				float num = value;
				GUILayout.Label(label, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				string text = GUILayout.TextField(value.ToString("f6"), style ?? GUI.skin.textField, option);
				float num2;
				if (string.IsNullOrEmpty(text))
				{
					value = 0f;
				}
				else if (float.TryParse(text, NumberStyles.Float, NumberFormatInfo.CurrentInfo, out num2))
				{
					value = num2;
				}
				else
				{
					value = 0f;
				}
				return value != num;
			}

			/// <summary>
			/// [0.19.0]
			/// </summary>
			/// <returns>
			/// Returns result via onChange.
			/// </returns>
			// Token: 0x06000185 RID: 389 RVA: 0x0000DCEB File Offset: 0x0000BEEB
			public static void DrawFloatField(float value, string label, Action<float> onChange, GUIStyle style = null, params GUILayoutOption[] option)
			{
				if (onChange == null)
				{
					throw new ArgumentNullException("onChange");
				}
				if (UnityModManager.UI.DrawFloatField(ref value, label, style, option))
				{
					onChange(value);
				}
			}

			/// <summary>
			/// [0.28.1]
			/// </summary>
			/// <returns>
			/// Returns true if the value has changed.
			/// </returns>
			// Token: 0x06000186 RID: 390 RVA: 0x0000DD10 File Offset: 0x0000BF10
			public static bool DrawIntMultiField(ref int[] values, string[] labels, GUIStyle style = null, params GUILayoutOption[] option)
			{
				if (values == null || values.Length == 0)
				{
					throw new ArgumentNullException("values");
				}
				if (labels == null || labels.Length == 0)
				{
					throw new ArgumentNullException("labels");
				}
				if (values.Length != labels.Length)
				{
					throw new ArgumentOutOfRangeException("labels");
				}
				bool flag = false;
				int[] array = new int[values.Length];
				for (int i = 0; i < values.Length; i++)
				{
					GUILayout.BeginHorizontal(new GUILayoutOption[0]);
					GUILayout.Label(labels[i], new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
					string text = GUILayout.TextField(values[i].ToString(), style ?? GUI.skin.textField, option);
					GUILayout.EndHorizontal();
					int num;
					if (string.IsNullOrEmpty(text))
					{
						array[i] = 0;
					}
					else if (int.TryParse(text, NumberStyles.Integer, NumberFormatInfo.CurrentInfo, out num))
					{
						array[i] = num;
					}
					else
					{
						array[i] = 0;
					}
					if (array[i] != values[i])
					{
						flag = true;
					}
				}
				values = array;
				return flag;
			}

			/// <summary>
			/// [0.19.0]
			/// </summary>
			/// <returns>
			/// Returns true if the value has changed.
			/// </returns>
			// Token: 0x06000187 RID: 391 RVA: 0x0000DDFC File Offset: 0x0000BFFC
			public static bool DrawIntField(ref int value, string label, GUIStyle style = null, params GUILayoutOption[] option)
			{
				int num = value;
				GUILayout.Label(label, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
				string text = GUILayout.TextField(value.ToString(), style ?? GUI.skin.textField, option);
				int num2;
				if (string.IsNullOrEmpty(text))
				{
					value = 0;
				}
				else if (int.TryParse(text, NumberStyles.Integer, NumberFormatInfo.CurrentInfo, out num2))
				{
					value = num2;
				}
				else
				{
					value = 0;
				}
				return value != num;
			}

			/// <summary>
			/// [0.19.0]
			/// </summary>
			/// <returns>
			/// Returns result via onChange.
			/// </returns>
			// Token: 0x06000188 RID: 392 RVA: 0x0000DE6A File Offset: 0x0000C06A
			public static void DrawIntField(int value, string label, Action<int> onChange, GUIStyle style = null, params GUILayoutOption[] option)
			{
				if (onChange == null)
				{
					throw new ArgumentNullException("onChange");
				}
				if (UnityModManager.UI.DrawIntField(ref value, label, style, option))
				{
					onChange(value);
				}
			}

			/// <summary>
			/// # is a feature of [0.24.2]
			/// </summary>
			// Token: 0x06000189 RID: 393 RVA: 0x0000DE90 File Offset: 0x0000C090
			private static bool DependsOn(string str, object container, Type type, UnityModManager.ModEntry mod)
			{
				string[] array = str.Split(new char[] { '|' });
				if (array.Length != 2)
				{
					throw new Exception("VisibleOn/InvisibleOn(" + str + ") must have 2 params, name and value, e.g (FieldName|True) or (#PropertyName|True).");
				}
				if (!str.StartsWith("#"))
				{
					FieldInfo field = type.GetField(array[0], BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					if (field == null)
					{
						throw new Exception("Field '" + array[0] + "' not found. Insert # at the beginning for properties.");
					}
					if (!field.FieldType.IsPrimitive && !field.FieldType.IsEnum)
					{
						throw new Exception("Type '" + field.FieldType.Name + "' is not supported.");
					}
					object obj = null;
					if (field.FieldType.IsEnum)
					{
						try
						{
							obj = Enum.Parse(field.FieldType, array[1]);
							if (obj == null)
							{
								throw new Exception("Value '" + array[1] + "' cannot be parsed.");
							}
							goto IL_015A;
						}
						catch (Exception ex)
						{
							mod.Logger.Log("Parse value VisibleOn/InvisibleOn(" + str + ")");
							throw ex;
						}
					}
					if (field.FieldType == typeof(string))
					{
						obj = array[1];
					}
					else
					{
						try
						{
							obj = Convert.ChangeType(array[1], field.FieldType);
							if (obj == null)
							{
								throw new Exception("Value '" + array[1] + "' cannot be parsed.");
							}
						}
						catch (Exception ex2)
						{
							mod.Logger.Log("Parse value VisibleOn/InvisibleOn(" + str + ")");
							throw ex2;
						}
					}
					IL_015A:
					return field.GetValue(container).GetHashCode() == obj.GetHashCode();
				}
				else
				{
					array[0] = array[0].TrimStart(new char[] { '#' });
					PropertyInfo property = type.GetProperty(array[0], BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					if (property == null)
					{
						throw new Exception("Property '" + array[0] + "' not found.");
					}
					if (!property.PropertyType.IsPrimitive && !property.PropertyType.IsEnum)
					{
						throw new Exception("Type '" + property.PropertyType.Name + "' is not supported.");
					}
					object obj2 = null;
					if (property.PropertyType.IsEnum)
					{
						try
						{
							obj2 = Enum.Parse(property.PropertyType, array[1]);
							if (obj2 == null)
							{
								throw new Exception("Value '" + array[1] + "' cannot be parsed.");
							}
							goto IL_02A7;
						}
						catch (Exception ex3)
						{
							mod.Logger.Log("Parse value VisibleOn/InvisibleOn(" + str + ")");
							throw ex3;
						}
					}
					if (property.PropertyType == typeof(string))
					{
						obj2 = array[1];
					}
					else
					{
						try
						{
							obj2 = Convert.ChangeType(array[1], property.PropertyType);
							if (obj2 == null)
							{
								throw new Exception("Value '" + array[1] + "' cannot be parsed.");
							}
						}
						catch (Exception ex4)
						{
							mod.Logger.Log("Parse value VisibleOn/InvisibleOn(" + str + ")");
							throw ex4;
						}
					}
					IL_02A7:
					return property.GetValue(container, null).GetHashCode() == obj2.GetHashCode();
				}
			}

			// Token: 0x0600018A RID: 394 RVA: 0x0000E190 File Offset: 0x0000C390
			private static void BeginTooltip(string tooltip)
			{
			}

			// Token: 0x0600018B RID: 395 RVA: 0x0000E194 File Offset: 0x0000C394
			private static void EndTooltip(string tooltip, GUIStyle style = null, params GUILayoutOption[] options)
			{
				if (!string.IsNullOrEmpty(tooltip))
				{
					GUILayout.Box(UnityModManager.Textures.Question, style ?? UnityModManager.UI.question, options);
					if (Event.current.type == 7 && GUILayoutUtility.GetLastRect().Contains(Event.current.mousePosition))
					{
						UnityModManager.UI.ShowTooltip(tooltip);
					}
				}
			}

			// Token: 0x0600018C RID: 396 RVA: 0x0000E1EA File Offset: 0x0000C3EA
			private static void BeginHorizontalTooltip(DrawAttribute a)
			{
				if (!string.IsNullOrEmpty(a.Tooltip) && a.Vertical)
				{
					GUILayout.BeginHorizontal(new GUILayoutOption[0]);
				}
			}

			// Token: 0x0600018D RID: 397 RVA: 0x0000E20C File Offset: 0x0000C40C
			private static void EndHorizontalTooltip(DrawAttribute a)
			{
				if (!string.IsNullOrEmpty(a.Tooltip))
				{
					GUILayout.Box(UnityModManager.Textures.Question, UnityModManager.UI.question, new GUILayoutOption[0]);
					if (Event.current.type == 7 && GUILayoutUtility.GetLastRect().Contains(Event.current.mousePosition))
					{
						UnityModManager.UI.ShowTooltip(a.Tooltip);
					}
					if (a.Vertical)
					{
						GUILayout.EndHorizontal();
					}
				}
			}

			// Token: 0x0600018E RID: 398 RVA: 0x0000E279 File Offset: 0x0000C479
			private static void ShowTooltip(string str)
			{
				UnityModManager.UI.Instance.mTooltip = new GUIContent(str);
			}

			// Token: 0x0600018F RID: 399 RVA: 0x0000E28C File Offset: 0x0000C48C
			private static bool Draw(object container, Type type, UnityModManager.ModEntry mod, DrawFieldMask defaultMask, int unique)
			{
				bool changed = false;
				List<GUILayoutOption> list = new List<GUILayoutOption>();
				DrawFieldMask drawFieldMask = defaultMask;
				object[] array = type.GetCustomAttributes(typeof(DrawFieldsAttribute), false);
				int i;
				for (i = 0; i < array.Length; i++)
				{
					drawFieldMask = ((DrawFieldsAttribute)array[i]).Mask;
				}
				FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				i = 0;
				while (i < fields.Length)
				{
					FieldInfo f = fields[i];
					DrawAttribute drawAttribute = new DrawAttribute();
					object[] customAttributes = f.GetCustomAttributes(typeof(DrawAttribute), false);
					if (customAttributes.Length != 0)
					{
						foreach (DrawAttribute drawAttribute in customAttributes)
						{
							drawAttribute.Width = ((drawAttribute.Width != 0) ? UnityModManager.UI.Scale(drawAttribute.Width) : 0);
							drawAttribute.Height = ((drawAttribute.Height != 0) ? UnityModManager.UI.Scale(drawAttribute.Height) : 0);
						}
						if (drawAttribute.Type != DrawType.Ignore)
						{
							if (!string.IsNullOrEmpty(drawAttribute.VisibleOn))
							{
								if (UnityModManager.UI.DependsOn(drawAttribute.VisibleOn, container, type, mod))
								{
									goto IL_022F;
								}
							}
							else if (string.IsNullOrEmpty(drawAttribute.InvisibleOn) || !UnityModManager.UI.DependsOn(drawAttribute.InvisibleOn, container, type, mod))
							{
								goto IL_022F;
							}
						}
					}
					else if ((drawFieldMask & DrawFieldMask.OnlyDrawAttr) == DrawFieldMask.Any && ((drawFieldMask & DrawFieldMask.SkipNotSerialized) == DrawFieldMask.Any || !f.IsNotSerialized) && (((drawFieldMask & DrawFieldMask.Public) > DrawFieldMask.Any && f.IsPublic) || ((drawFieldMask & DrawFieldMask.Serialized) > DrawFieldMask.Any && f.GetCustomAttributes(typeof(SerializeField), false).Length != 0) || ((drawFieldMask & DrawFieldMask.Public) == DrawFieldMask.Any && (drawFieldMask & DrawFieldMask.Serialized) == DrawFieldMask.Any)))
					{
						array = f.GetCustomAttributes(typeof(RangeAttribute), false);
						int j = 0;
						if (j >= array.Length)
						{
							goto IL_022F;
						}
						RangeAttribute rangeAttribute = (RangeAttribute)array[j];
						drawAttribute.Type = DrawType.Slider;
						drawAttribute.Min = (double)rangeAttribute.min;
						drawAttribute.Max = (double)rangeAttribute.max;
						goto IL_022F;
					}
					IL_2130:
					i++;
					continue;
					IL_022F:
					List<DrawPropertyAttribute> list2 = new List<DrawPropertyAttribute>();
					List<DrawPropertyAttribute> list3 = new List<DrawPropertyAttribute>();
					foreach (PropertyAttribute propertyAttribute in from PropertyAttribute x in from x in f.GetCustomAttributes(false)
							where x is PropertyAttribute
							select x
						orderby x.order
						select x)
					{
						SpaceAttribute spaceAttribute = propertyAttribute as SpaceAttribute;
						if (spaceAttribute != null)
						{
							list2.Add(new DrawSpaceAttribute(spaceAttribute.height));
						}
						else
						{
							HeaderAttribute headerAttribute = propertyAttribute as HeaderAttribute;
							if (headerAttribute != null)
							{
								list2.Add(new DrawHeaderAttribute(headerAttribute.header)
								{
									Bold = true
								});
							}
							else
							{
								OpenningDrawPropertyAttribute openningDrawPropertyAttribute = propertyAttribute as OpenningDrawPropertyAttribute;
								if (openningDrawPropertyAttribute != null)
								{
									list2.Add(openningDrawPropertyAttribute);
								}
								else
								{
									ClosingDrawPropertyAttribute closingDrawPropertyAttribute = propertyAttribute as ClosingDrawPropertyAttribute;
									if (closingDrawPropertyAttribute != null)
									{
										list3.Add(closingDrawPropertyAttribute);
									}
									else
									{
										DrawPropertyAttribute drawPropertyAttribute = propertyAttribute as DrawPropertyAttribute;
										if (drawPropertyAttribute != null)
										{
											list2.Add(drawPropertyAttribute);
										}
									}
								}
							}
						}
					}
					string text = ((drawAttribute.Label == null) ? f.Name : drawAttribute.Label);
					if (((f.FieldType.IsClass && !f.FieldType.IsArray && !typeof(Delegate).IsAssignableFrom(f.FieldType)) || (f.FieldType.IsValueType && !f.FieldType.IsPrimitive && !f.FieldType.IsEnum)) && !Array.Exists<Type>(UnityModManager.UI.specialTypes, (Type x) => x == f.FieldType))
					{
						defaultMask = drawFieldMask;
						array = f.GetCustomAttributes(typeof(DrawFieldsAttribute), false);
						for (int j = 0; j < array.Length; j++)
						{
							defaultMask = ((DrawFieldsAttribute)array[j]).Mask;
						}
						foreach (DrawPropertyAttribute drawPropertyAttribute2 in list2)
						{
							drawPropertyAttribute2.Draw();
						}
						bool flag = drawAttribute.Box || (drawAttribute.Collapsible && UnityModManager.UI.collapsibleStates.Exists((int x) => x == f.MetadataToken));
						bool flag2 = f.GetCustomAttributes(typeof(HorizontalAttribute), false).Length != 0 || f.FieldType.GetCustomAttributes(typeof(HorizontalAttribute), false).Length != 0;
						if (flag2)
						{
							GUILayout.BeginHorizontal(flag ? "box" : "", new GUILayoutOption[0]);
							flag = false;
						}
						if (drawAttribute.Collapsible)
						{
							GUILayout.BeginHorizontal(new GUILayoutOption[0]);
						}
						if (!string.IsNullOrEmpty(text))
						{
							UnityModManager.UI.BeginHorizontalTooltip(drawAttribute);
							GUILayout.Label(text, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
							UnityModManager.UI.EndHorizontalTooltip(drawAttribute);
						}
						bool flag3 = true;
						if (drawAttribute.Collapsible)
						{
							if (!string.IsNullOrEmpty(text))
							{
								GUILayout.Space(5f);
							}
							flag3 = UnityModManager.UI.collapsibleStates.Exists((int x) => x == f.MetadataToken);
							if (GUILayout.Button(flag3 ? "Hide" : "Show", new GUILayoutOption[] { GUILayout.ExpandWidth(false) }))
							{
								if (flag3)
								{
									UnityModManager.UI.collapsibleStates.Remove(f.MetadataToken);
								}
								else
								{
									UnityModManager.UI.collapsibleStates.Add(f.MetadataToken);
								}
							}
							GUILayout.EndHorizontal();
						}
						if (flag3)
						{
							if (flag)
							{
								GUILayout.BeginVertical("box", new GUILayoutOption[0]);
							}
							object value = f.GetValue(container);
							if (!typeof(Object).IsAssignableFrom(f.FieldType))
							{
								goto IL_0677;
							}
							Object @object = value as Object;
							if (@object == null)
							{
								goto IL_0677;
							}
							GUILayout.Label(@object.name, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
							IL_06DB:
							if (flag)
							{
								GUILayout.EndVertical();
								goto IL_06E4;
							}
							goto IL_06E4;
							IL_0677:
							if (UnityModManager.UI.Draw(value, f.FieldType, mod, defaultMask, (f.Name.GetHashCode() + drawAttribute.Unique != 0) ? drawAttribute.Unique : unique))
							{
								changed = true;
								f.SetValue(container, value);
								goto IL_06DB;
							}
							goto IL_06DB;
						}
						IL_06E4:
						if (flag2)
						{
							GUILayout.EndHorizontal();
						}
						using (List<DrawPropertyAttribute>.Enumerator enumerator2 = list3.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								DrawPropertyAttribute drawPropertyAttribute3 = enumerator2.Current;
								drawPropertyAttribute3.Draw();
							}
							goto IL_2130;
						}
					}
					list.Clear();
					if (drawAttribute.Type == DrawType.Auto)
					{
						if (Array.Exists<Type>(UnityModManager.UI.fieldTypes, (Type x) => x == f.FieldType))
						{
							drawAttribute.Type = DrawType.Field;
						}
						else if (Array.Exists<Type>(UnityModManager.UI.toggleTypes, (Type x) => x == f.FieldType))
						{
							drawAttribute.Type = DrawType.Toggle;
						}
						else if (f.FieldType.IsEnum)
						{
							if (f.FieldType.GetCustomAttributes(typeof(FlagsAttribute), false).Length == 0)
							{
								drawAttribute.Type = DrawType.PopupList;
							}
							else
							{
								drawAttribute.Type = DrawType.PopupToggleMulti;
							}
						}
						else if (f.FieldType == typeof(KeyBinding))
						{
							drawAttribute.Type = DrawType.KeyBinding;
						}
						else if (typeof(Delegate).IsAssignableFrom(f.FieldType) && f.FieldType.IsGenericType && f.FieldType.GetGenericArguments()[0] == type && f.FieldType.GetGenericArguments().Count<Type>() == 1)
						{
							drawAttribute.Type = DrawType.CustomGUI;
						}
					}
					foreach (DrawPropertyAttribute drawPropertyAttribute4 in list2)
					{
						drawPropertyAttribute4.Draw();
					}
					if (drawAttribute.Type == DrawType.Field)
					{
						if (!Array.Exists<Type>(UnityModManager.UI.fieldTypes, (Type x) => x == f.FieldType) && !f.FieldType.IsArray)
						{
							throw new Exception(string.Format("Type {0} can't be drawn as {1}", f.FieldType, DrawType.Field));
						}
						list.Add((drawAttribute.Width != 0) ? GUILayout.Width((float)drawAttribute.Width) : GUILayout.Width((float)UnityModManager.UI.Scale(100)));
						list.Add((drawAttribute.Height != 0) ? GUILayout.Height((float)drawAttribute.Height) : GUILayout.Height((float)UnityModManager.UI.Scale(drawAttribute.TextArea ? ((int)UnityModManager.UI.drawHeight * 3) : ((int)UnityModManager.UI.drawHeight))));
						if (f.FieldType == typeof(Vector2))
						{
							if (drawAttribute.Vertical)
							{
								GUILayout.BeginVertical(new GUILayoutOption[0]);
							}
							else
							{
								GUILayout.BeginHorizontal(new GUILayoutOption[0]);
							}
							UnityModManager.UI.BeginHorizontalTooltip(drawAttribute);
							GUILayout.Label(text, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
							UnityModManager.UI.EndHorizontalTooltip(drawAttribute);
							if (!drawAttribute.Vertical)
							{
								GUILayout.Space((float)UnityModManager.UI.Scale(5));
							}
							Vector2 vector = (Vector2)f.GetValue(container);
							if (UnityModManager.UI.DrawVector(ref vector, null, list.ToArray()))
							{
								f.SetValue(container, vector);
								changed = true;
							}
							if (drawAttribute.Vertical)
							{
								GUILayout.EndVertical();
							}
							else
							{
								if (!drawAttribute.NoFlexibleSpace)
								{
									GUILayout.FlexibleSpace();
								}
								GUILayout.EndHorizontal();
							}
						}
						else if (f.FieldType == typeof(Vector3))
						{
							if (drawAttribute.Vertical)
							{
								GUILayout.BeginVertical(new GUILayoutOption[0]);
							}
							else
							{
								GUILayout.BeginHorizontal(new GUILayoutOption[0]);
							}
							UnityModManager.UI.BeginHorizontalTooltip(drawAttribute);
							GUILayout.Label(text, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
							UnityModManager.UI.EndHorizontalTooltip(drawAttribute);
							if (!drawAttribute.Vertical)
							{
								GUILayout.Space((float)UnityModManager.UI.Scale(5));
							}
							Vector3 vector2 = (Vector3)f.GetValue(container);
							if (UnityModManager.UI.DrawVector(ref vector2, null, list.ToArray()))
							{
								f.SetValue(container, vector2);
								changed = true;
							}
							if (drawAttribute.Vertical)
							{
								GUILayout.EndVertical();
							}
							else
							{
								if (!drawAttribute.NoFlexibleSpace)
								{
									GUILayout.FlexibleSpace();
								}
								GUILayout.EndHorizontal();
							}
						}
						else if (f.FieldType == typeof(Vector4))
						{
							if (drawAttribute.Vertical)
							{
								GUILayout.BeginVertical(new GUILayoutOption[0]);
							}
							else
							{
								GUILayout.BeginHorizontal(new GUILayoutOption[0]);
							}
							UnityModManager.UI.BeginHorizontalTooltip(drawAttribute);
							GUILayout.Label(text, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
							UnityModManager.UI.EndHorizontalTooltip(drawAttribute);
							if (!drawAttribute.Vertical)
							{
								GUILayout.Space((float)UnityModManager.UI.Scale(5));
							}
							Vector4 vector3 = (Vector4)f.GetValue(container);
							if (UnityModManager.UI.DrawVector(ref vector3, null, list.ToArray()))
							{
								f.SetValue(container, vector3);
								changed = true;
							}
							if (drawAttribute.Vertical)
							{
								GUILayout.EndVertical();
							}
							else
							{
								if (!drawAttribute.NoFlexibleSpace)
								{
									GUILayout.FlexibleSpace();
								}
								GUILayout.EndHorizontal();
							}
						}
						else if (f.FieldType == typeof(Color))
						{
							if (drawAttribute.Vertical)
							{
								GUILayout.BeginVertical(new GUILayoutOption[0]);
							}
							else
							{
								GUILayout.BeginHorizontal(new GUILayoutOption[0]);
							}
							UnityModManager.UI.BeginHorizontalTooltip(drawAttribute);
							GUILayout.Label(text, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
							UnityModManager.UI.EndHorizontalTooltip(drawAttribute);
							if (!drawAttribute.Vertical)
							{
								GUILayout.Space((float)UnityModManager.UI.Scale(5));
							}
							Color color = (Color)f.GetValue(container);
							if (UnityModManager.UI.DrawColor(ref color, null, list.ToArray()))
							{
								f.SetValue(container, color);
								changed = true;
							}
							if (drawAttribute.Vertical)
							{
								GUILayout.EndVertical();
							}
							else
							{
								if (!drawAttribute.NoFlexibleSpace)
								{
									GUILayout.FlexibleSpace();
								}
								GUILayout.EndHorizontal();
							}
						}
						else if (f.FieldType == typeof(Vector2i))
						{
							if (drawAttribute.Vertical)
							{
								GUILayout.BeginVertical(new GUILayoutOption[0]);
							}
							else
							{
								GUILayout.BeginHorizontal(new GUILayoutOption[0]);
							}
							UnityModManager.UI.BeginHorizontalTooltip(drawAttribute);
							GUILayout.Label(text, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
							UnityModManager.UI.EndHorizontalTooltip(drawAttribute);
							if (!drawAttribute.Vertical)
							{
								GUILayout.Space((float)UnityModManager.UI.Scale(5));
							}
							Vector2i vector2i = (Vector2i)f.GetValue(container);
							if (UnityModManager.UI.DrawVector(ref vector2i, null, list.ToArray()))
							{
								f.SetValue(container, vector2i);
								changed = true;
							}
							if (drawAttribute.Vertical)
							{
								GUILayout.EndVertical();
							}
							else
							{
								if (!drawAttribute.NoFlexibleSpace)
								{
									GUILayout.FlexibleSpace();
								}
								GUILayout.EndHorizontal();
							}
						}
						else if (f.FieldType == typeof(Vector3i))
						{
							if (drawAttribute.Vertical)
							{
								GUILayout.BeginVertical(new GUILayoutOption[0]);
							}
							else
							{
								GUILayout.BeginHorizontal(new GUILayoutOption[0]);
							}
							UnityModManager.UI.BeginHorizontalTooltip(drawAttribute);
							GUILayout.Label(text, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
							UnityModManager.UI.EndHorizontalTooltip(drawAttribute);
							if (!drawAttribute.Vertical)
							{
								GUILayout.Space((float)UnityModManager.UI.Scale(5));
							}
							Vector3i vector3i = (Vector3i)f.GetValue(container);
							if (UnityModManager.UI.DrawVector(ref vector3i, null, list.ToArray()))
							{
								f.SetValue(container, vector3i);
								changed = true;
							}
							if (drawAttribute.Vertical)
							{
								GUILayout.EndVertical();
							}
							else
							{
								if (!drawAttribute.NoFlexibleSpace)
								{
									GUILayout.FlexibleSpace();
								}
								GUILayout.EndHorizontal();
							}
						}
						else
						{
							object value2 = f.GetValue(container);
							Type type2 = null;
							object[] array2 = null;
							if (f.FieldType.IsArray)
							{
								IEnumerable enumerable = value2 as IEnumerable;
								if (enumerable != null)
								{
									array2 = enumerable.Cast<object>().ToArray<object>();
									type2 = value2.GetType().GetElementType();
								}
							}
							else
							{
								array2 = new object[] { value2 };
								type2 = value2.GetType();
							}
							if (array2 == null)
							{
								goto IL_2130;
							}
							bool flag4 = false;
							drawAttribute.Vertical = drawAttribute.Vertical || f.FieldType.IsArray;
							if (drawAttribute.Vertical)
							{
								GUILayout.BeginVertical(new GUILayoutOption[0]);
							}
							else
							{
								GUILayout.BeginHorizontal(new GUILayoutOption[0]);
							}
							if (f.FieldType.IsArray)
							{
								GUILayout.BeginHorizontal(new GUILayoutOption[0]);
								UnityModManager.UI.BeginTooltip(drawAttribute.Tooltip);
								GUILayout.Label(text, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
								UnityModManager.UI.EndTooltip(drawAttribute.Tooltip, null, new GUILayoutOption[0]);
								GUILayout.Space((float)UnityModManager.UI.Scale(5));
								if (GUILayout.Button("+", new GUILayoutOption[] { GUILayout.ExpandWidth(false) }))
								{
									Array.Resize<object>(ref array2, Math.Min(array2.Length + 1, int.MaxValue));
									array2[array2.Length - 1] = Convert.ChangeType("0", type2);
									flag4 = true;
									changed = true;
								}
								if (GUILayout.Button("-", new GUILayoutOption[] { GUILayout.ExpandWidth(false) }))
								{
									Array.Resize<object>(ref array2, Math.Max(array2.Length - 1, 0));
									flag4 = true;
									changed = true;
								}
								GUILayout.EndHorizontal();
							}
							else
							{
								UnityModManager.UI.BeginHorizontalTooltip(drawAttribute);
								GUILayout.Label(text, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
								UnityModManager.UI.EndHorizontalTooltip(drawAttribute);
							}
							if (!drawAttribute.Vertical)
							{
								GUILayout.Space((float)UnityModManager.UI.Scale(5));
							}
							if (array2.Length != 0)
							{
								bool flag5 = type2 == typeof(float) || type2 == typeof(double);
								for (int l = 0; l < array2.Length; l++)
								{
									string text2 = array2[l].ToString();
									double num;
									if (drawAttribute.Precision >= 0 && flag5 && double.TryParse(text2, NumberStyles.Float, NumberFormatInfo.CurrentInfo, out num))
									{
										text2 = num.ToString(string.Format("f{0}", drawAttribute.Precision));
									}
									if (f.FieldType.IsArray)
									{
										GUILayout.BeginHorizontal(new GUILayoutOption[0]);
										GUILayout.Label(string.Format("  [{0}] ", l), new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
									}
									if (type2 == typeof(string))
									{
										list.Add(GUILayout.ExpandWidth(true));
									}
									string text3;
									if (type2 == typeof(string))
									{
										if (drawAttribute.TextArea)
										{
											text3 = GUILayout.TextArea(text2, drawAttribute.MaxLength, list.ToArray());
										}
										else
										{
											text3 = GUILayout.TextField(text2, drawAttribute.MaxLength, list.ToArray());
										}
									}
									else
									{
										text3 = GUILayout.TextField(text2, list.ToArray());
									}
									if (f.FieldType.IsArray)
									{
										GUILayout.EndHorizontal();
									}
									if (text3 != text2)
									{
										if (type2 != typeof(string))
										{
											double num2;
											if (string.IsNullOrEmpty(text3))
											{
												text3 = "0";
											}
											else if (double.TryParse(text3, NumberStyles.Float, NumberFormatInfo.CurrentInfo, out num2))
											{
												num2 = Math.Max(num2, drawAttribute.Min);
												num2 = Math.Min(num2, drawAttribute.Max);
												text3 = num2.ToString();
											}
											else
											{
												text3 = "0";
											}
										}
										array2[l] = Convert.ChangeType(text3, type2);
										changed = true;
										flag4 = true;
									}
								}
							}
							if (flag4)
							{
								if (f.FieldType.IsArray)
								{
									if (type2 == typeof(float))
									{
										f.SetValue(container, Array.ConvertAll<object, float>(array2, (object x) => (float)x));
									}
									else if (type2 == typeof(int))
									{
										f.SetValue(container, Array.ConvertAll<object, int>(array2, (object x) => (int)x));
									}
									else if (type2 == typeof(long))
									{
										f.SetValue(container, Array.ConvertAll<object, long>(array2, (object x) => (long)x));
									}
									else if (type2 == typeof(double))
									{
										f.SetValue(container, Array.ConvertAll<object, double>(array2, (object x) => (double)x));
									}
									else if (type2 == typeof(string))
									{
										f.SetValue(container, Array.ConvertAll<object, string>(array2, (object x) => (string)x));
									}
								}
								else
								{
									f.SetValue(container, array2[0]);
								}
							}
							if (drawAttribute.Vertical)
							{
								GUILayout.EndVertical();
							}
							else
							{
								GUILayout.EndHorizontal();
							}
						}
					}
					else if (drawAttribute.Type == DrawType.Slider)
					{
						if (!Array.Exists<Type>(UnityModManager.UI.sliderTypes, (Type x) => x == f.FieldType))
						{
							throw new Exception(string.Format("Type {0} can't be drawn as {1}", f.FieldType, DrawType.Slider));
						}
						list.Add((drawAttribute.Width != 0) ? GUILayout.Width((float)drawAttribute.Width) : GUILayout.Width((float)UnityModManager.UI.Scale(200)));
						list.Add((drawAttribute.Height != 0) ? GUILayout.Height((float)drawAttribute.Height) : GUILayout.Height((float)UnityModManager.UI.Scale((int)UnityModManager.UI.drawHeight)));
						if (drawAttribute.Vertical)
						{
							GUILayout.BeginVertical(new GUILayoutOption[0]);
						}
						else
						{
							GUILayout.BeginHorizontal(new GUILayoutOption[0]);
						}
						UnityModManager.UI.BeginHorizontalTooltip(drawAttribute);
						GUILayout.Label(text, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
						UnityModManager.UI.EndHorizontalTooltip(drawAttribute);
						if (!drawAttribute.Vertical)
						{
							GUILayout.Space((float)UnityModManager.UI.Scale(5));
						}
						double num3;
						if (!double.TryParse(f.GetValue(container).ToString(), NumberStyles.Float, NumberFormatInfo.CurrentInfo, out num3))
						{
							num3 = 0.0;
						}
						if (drawAttribute.Vertical)
						{
							GUILayout.BeginHorizontal(new GUILayoutOption[0]);
						}
						float num4 = (float)num3;
						float num5 = GUILayout.HorizontalSlider(num4, (float)drawAttribute.Min, (float)drawAttribute.Max, list.ToArray());
						if (!drawAttribute.Vertical)
						{
							GUILayout.Space((float)UnityModManager.UI.Scale(5));
						}
						GUILayout.Label(num5.ToString(), new GUILayoutOption[]
						{
							GUILayout.ExpandWidth(false),
							GUILayout.Height((float)UnityModManager.UI.Scale((int)UnityModManager.UI.drawHeight))
						});
						if (drawAttribute.Vertical)
						{
							GUILayout.EndHorizontal();
						}
						if (drawAttribute.Vertical)
						{
							GUILayout.EndVertical();
						}
						else
						{
							GUILayout.EndHorizontal();
						}
						if (num5 != num4)
						{
							if ((f.FieldType == typeof(float) || f.FieldType == typeof(double)) && drawAttribute.Precision >= 0)
							{
								num5 = (float)Math.Round((double)num5, drawAttribute.Precision);
							}
							f.SetValue(container, Convert.ChangeType(num5, f.FieldType));
							changed = true;
						}
					}
					else if (drawAttribute.Type == DrawType.Toggle)
					{
						if (!Array.Exists<Type>(UnityModManager.UI.toggleTypes, (Type x) => x == f.FieldType))
						{
							throw new Exception(string.Format("Type {0} can't be drawn as {1}", f.FieldType, DrawType.Toggle));
						}
						list.Add(GUILayout.ExpandWidth(false));
						list.Add((drawAttribute.Height != 0) ? GUILayout.Height((float)drawAttribute.Height) : GUILayout.Height((float)UnityModManager.UI.Scale((int)UnityModManager.UI.drawHeight)));
						if (drawAttribute.Vertical)
						{
							GUILayout.BeginVertical(new GUILayoutOption[0]);
						}
						else
						{
							GUILayout.BeginHorizontal(new GUILayoutOption[0]);
						}
						UnityModManager.UI.BeginHorizontalTooltip(drawAttribute);
						GUILayout.Label(text, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
						UnityModManager.UI.EndHorizontalTooltip(drawAttribute);
						bool flag6 = (bool)f.GetValue(container);
						bool flag7 = GUILayout.Toggle(flag6, "", list.ToArray());
						if (drawAttribute.Vertical)
						{
							GUILayout.EndVertical();
						}
						else
						{
							GUILayout.EndHorizontal();
						}
						if (flag7 != flag6)
						{
							f.SetValue(container, Convert.ChangeType(flag7, f.FieldType));
							changed = true;
						}
					}
					else if (drawAttribute.Type == DrawType.ToggleGroup)
					{
						if (!f.FieldType.IsEnum)
						{
							throw new Exception(string.Format("Type {0} can't be drawn as {1}", f.FieldType, DrawType.ToggleGroup));
						}
						list.Add(GUILayout.ExpandWidth(false));
						list.Add((drawAttribute.Height != 0) ? GUILayout.Height((float)drawAttribute.Height) : GUILayout.Height((float)UnityModManager.UI.Scale((int)UnityModManager.UI.drawHeight)));
						if (drawAttribute.Vertical)
						{
							GUILayout.BeginVertical(new GUILayoutOption[0]);
						}
						else
						{
							GUILayout.BeginHorizontal(new GUILayoutOption[0]);
						}
						UnityModManager.UI.BeginHorizontalTooltip(drawAttribute);
						GUILayout.Label(text, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
						UnityModManager.UI.EndHorizontalTooltip(drawAttribute);
						if (!drawAttribute.Vertical)
						{
							GUILayout.Space((float)UnityModManager.UI.Scale(5));
						}
						string[] names = Enum.GetNames(f.FieldType);
						Array values = Enum.GetValues(f.FieldType);
						object value3 = f.GetValue(container);
						int num6 = Array.IndexOf(values, value3);
						if (UnityModManager.UI.ToggleGroup(ref num6, names, null, list.ToArray()))
						{
							object obj = Enum.Parse(f.FieldType, names[num6]);
							f.SetValue(container, obj);
							changed = true;
						}
						if (drawAttribute.Vertical)
						{
							GUILayout.EndVertical();
						}
						else
						{
							GUILayout.EndHorizontal();
						}
					}
					else if (drawAttribute.Type == DrawType.ToggleMulti)
					{
						if (!f.FieldType.IsEnum)
						{
							throw new Exception(string.Format("Type {0} can't be drawn as {1}", f.FieldType, DrawType.ToggleMulti));
						}
						list.Add(GUILayout.ExpandWidth(false));
						list.Add((drawAttribute.Height != 0) ? GUILayout.Height((float)drawAttribute.Height) : GUILayout.Height((float)UnityModManager.UI.Scale((int)UnityModManager.UI.drawHeight)));
						if (drawAttribute.Vertical)
						{
							GUILayout.BeginVertical(new GUILayoutOption[0]);
						}
						else
						{
							GUILayout.BeginHorizontal(new GUILayoutOption[0]);
						}
						UnityModManager.UI.BeginHorizontalTooltip(drawAttribute);
						GUILayout.Label(text, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
						UnityModManager.UI.EndHorizontalTooltip(drawAttribute);
						if (!drawAttribute.Vertical)
						{
							GUILayout.Space((float)UnityModManager.UI.Scale(5));
						}
						int num7 = (int)f.GetValue(container);
						if (UnityModManager.UI.ToggleMulti(ref num7, f.FieldType, null, list.ToArray()))
						{
							f.SetValue(container, num7);
							changed = true;
						}
						if (drawAttribute.Vertical)
						{
							GUILayout.EndVertical();
						}
						else
						{
							GUILayout.EndHorizontal();
						}
					}
					else if (drawAttribute.Type == DrawType.PopupToggleMulti)
					{
						if (!f.FieldType.IsEnum)
						{
							throw new Exception(string.Format("Type {0} can't be drawn as {1}", f.FieldType, DrawType.PopupToggleMulti));
						}
						list.Add(GUILayout.ExpandWidth(false));
						list.Add((drawAttribute.Height != 0) ? GUILayout.Height((float)drawAttribute.Height) : GUILayout.Height((float)UnityModManager.UI.Scale((int)UnityModManager.UI.drawHeight)));
						if (drawAttribute.Vertical)
						{
							GUILayout.BeginVertical(new GUILayoutOption[0]);
						}
						else
						{
							GUILayout.BeginHorizontal(new GUILayoutOption[0]);
						}
						UnityModManager.UI.BeginHorizontalTooltip(drawAttribute);
						GUILayout.Label(text, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
						UnityModManager.UI.EndHorizontalTooltip(drawAttribute);
						if (!drawAttribute.Vertical)
						{
							GUILayout.Space((float)UnityModManager.UI.Scale(5));
						}
						int num8 = (int)f.GetValue(container);
						if (UnityModManager.UI.PopupToggleMulti(ref num8, f.FieldType, text, (drawAttribute.Unique != 0) ? drawAttribute.Unique : unique, null, list.ToArray()))
						{
							f.SetValue(container, num8);
							changed = true;
						}
						if (drawAttribute.Vertical)
						{
							GUILayout.EndVertical();
						}
						else
						{
							GUILayout.EndHorizontal();
						}
					}
					else if (drawAttribute.Type == DrawType.PopupList)
					{
						if (!f.FieldType.IsEnum)
						{
							throw new Exception(string.Format("Type {0} can't be drawn as {1}", f.FieldType, DrawType.PopupList));
						}
						list.Add(GUILayout.ExpandWidth(false));
						list.Add((drawAttribute.Height != 0) ? GUILayout.Height((float)drawAttribute.Height) : GUILayout.Height((float)UnityModManager.UI.Scale((int)UnityModManager.UI.drawHeight)));
						if (drawAttribute.Vertical)
						{
							GUILayout.BeginVertical(new GUILayoutOption[0]);
						}
						else
						{
							GUILayout.BeginHorizontal(new GUILayoutOption[0]);
						}
						UnityModManager.UI.BeginHorizontalTooltip(drawAttribute);
						GUILayout.Label(text, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
						UnityModManager.UI.EndHorizontalTooltip(drawAttribute);
						if (!drawAttribute.Vertical)
						{
							GUILayout.Space((float)UnityModManager.UI.Scale(5));
						}
						string[] names2 = Enum.GetNames(f.FieldType);
						Array values2 = Enum.GetValues(f.FieldType);
						object value4 = f.GetValue(container);
						int num9 = Array.IndexOf(values2, value4);
						if (UnityModManager.UI.PopupToggleGroup(ref num9, names2, text, (drawAttribute.Unique != 0) ? drawAttribute.Unique : unique, null, list.ToArray()))
						{
							object obj2 = Enum.Parse(f.FieldType, names2[num9]);
							f.SetValue(container, obj2);
							changed = true;
						}
						if (drawAttribute.Vertical)
						{
							GUILayout.EndVertical();
						}
						else
						{
							GUILayout.EndHorizontal();
						}
					}
					else if (drawAttribute.Type == DrawType.KeyBinding || drawAttribute.Type == DrawType.KeyBindingNoMod)
					{
						if (f.FieldType != typeof(KeyBinding))
						{
							throw new Exception(string.Format("Type {0} can't be drawn as {1}", f.FieldType, DrawType.KeyBinding));
						}
						if (drawAttribute.Vertical)
						{
							GUILayout.BeginVertical(new GUILayoutOption[0]);
						}
						else
						{
							GUILayout.BeginHorizontal(new GUILayoutOption[0]);
						}
						UnityModManager.UI.BeginHorizontalTooltip(drawAttribute);
						GUILayout.Label(text, new GUILayoutOption[] { GUILayout.ExpandWidth(false) });
						UnityModManager.UI.EndHorizontalTooltip(drawAttribute);
						if (!drawAttribute.Vertical)
						{
							GUILayout.Space((float)UnityModManager.UI.Scale(5));
						}
						KeyBinding keyBinding = (KeyBinding)f.GetValue(container);
						if (keyBinding == null)
						{
							keyBinding = new KeyBinding();
						}
						UnityModManager.UI.DrawKeybindingSmart(keyBinding, text, delegate(KeyBinding k)
						{
							f.SetValue(container, k);
							changed = true;
						}, drawAttribute.Type == DrawType.KeyBindingNoMod, null, list.ToArray());
						if (drawAttribute.Vertical)
						{
							GUILayout.EndVertical();
						}
						else
						{
							if (!drawAttribute.NoFlexibleSpace)
							{
								GUILayout.FlexibleSpace();
							}
							GUILayout.EndHorizontal();
						}
					}
					else if (drawAttribute.Type == DrawType.CustomGUI)
					{
						if (!typeof(Delegate).IsAssignableFrom(f.FieldType))
						{
							throw new Exception(string.Format("Type {0} can't be called as {1}", f.FieldType, DrawType.CustomGUI));
						}
						if (f.FieldType.IsGenericType && (f.FieldType.GetGenericArguments()[0] != type || f.FieldType.GetGenericArguments().Count<Type>() > 1))
						{
							throw new Exception(string.Format("Type {0} must have one argument of type {1}", f.FieldType, type));
						}
						Delegate @delegate = (Delegate)f.GetValue(container);
						if (@delegate != null)
						{
							if (f.FieldType.IsGenericType)
							{
								@delegate.DynamicInvoke(new object[] { container });
							}
							else
							{
								@delegate.DynamicInvoke(new object[0]);
							}
						}
					}
					foreach (DrawPropertyAttribute drawPropertyAttribute5 in list3)
					{
						drawPropertyAttribute5.Draw();
					}
					goto IL_2130;
				}
				return changed;
			}

			/// <summary>
			/// Renders fields [0.18.0]
			/// </summary>
			// Token: 0x06000190 RID: 400 RVA: 0x00010420 File Offset: 0x0000E620
			public static void DrawFields<T>(ref T container, UnityModManager.ModEntry mod, DrawFieldMask defaultMask, Action onChange = null) where T : new()
			{
				UnityModManager.UI.DrawFields<T>(ref container, mod, 0, defaultMask, onChange);
			}

			/// <summary>
			/// Renders fields [0.22.15]
			/// </summary>
			// Token: 0x06000191 RID: 401 RVA: 0x0001042C File Offset: 0x0000E62C
			public static void DrawFields<T>(ref T container, UnityModManager.ModEntry mod, int unique, DrawFieldMask defaultMask, Action onChange = null) where T : new()
			{
				object obj = container;
				if (UnityModManager.UI.Draw(obj, typeof(T), mod, defaultMask, unique))
				{
					container = (T)((object)obj);
					if (onChange != null)
					{
						try
						{
							onChange();
						}
						catch (Exception ex)
						{
							mod.Logger.LogException(ex);
						}
					}
				}
			}

			/// <summary>
			/// Creates and displays window. Caches by title or unique. (deferred) []
			/// </summary>
			// Token: 0x06000192 RID: 402 RVA: 0x00010494 File Offset: 0x0000E694
			internal static void ShowWindow(Action<UnityModManager.UI.Window_GUI> onGui, string title, int unique, UnityModManager.UI.WindowParams windowParams = null)
			{
				UnityModManager.UI.ShowWindow(onGui, null, title, unique, windowParams);
			}

			/// <summary>
			/// Creates and displays window. Caches by title or unique saving window parameters. (deferred) []
			/// </summary>
			// Token: 0x06000193 RID: 403 RVA: 0x000104A0 File Offset: 0x0000E6A0
			internal static void ShowWindow(Action<UnityModManager.UI.Window_GUI> onGui, Action onClose, string title, int unique, UnityModManager.UI.WindowParams windowParams = null)
			{
				if (onGui == null)
				{
					throw new ArgumentNullException("onGui");
				}
				UnityModManager.UI.Window_GUI window_GUI = null;
				foreach (UnityModManager.UI.Window_GUI window_GUI2 in UnityModManager.UI.Window_GUI.mList)
				{
					if ((unique == 0 && window_GUI2.title == title) || (unique != 0 && window_GUI2.unique == unique))
					{
						window_GUI2.Close();
						window_GUI = window_GUI2;
						window_GUI.title = title;
						window_GUI.onGui = onGui;
						window_GUI.onClose = onClose;
						break;
					}
				}
				if (window_GUI == null)
				{
					window_GUI = new UnityModManager.UI.Window_GUI(onGui, onClose, title, unique, windowParams);
				}
				window_GUI.Opened = true;
			}

			// Token: 0x040000FB RID: 251
			private static readonly List<UnityModManager.UI.PopupWindow> mPopupList = new List<UnityModManager.UI.PopupWindow>();

			// Token: 0x040000FC RID: 252
			private static UnityModManager.UI mInstance = null;

			// Token: 0x040000FD RID: 253
			public static GUIStyle window = null;

			// Token: 0x040000FE RID: 254
			public static GUIStyle h1 = null;

			// Token: 0x040000FF RID: 255
			public static GUIStyle h2 = null;

			// Token: 0x04000100 RID: 256
			public static GUIStyle bold = null;

			/// <summary>
			/// [0.13.1]
			/// </summary>
			// Token: 0x04000101 RID: 257
			public static GUIStyle button = null;

			// Token: 0x04000102 RID: 258
			private static GUIStyle settings = null;

			// Token: 0x04000103 RID: 259
			private static GUIStyle status = null;

			// Token: 0x04000104 RID: 260
			private static GUIStyle www = null;

			// Token: 0x04000105 RID: 261
			private static GUIStyle updates = null;

			// Token: 0x04000106 RID: 262
			private static GUIStyle question = null;

			// Token: 0x04000107 RID: 263
			private static GUIStyle tooltipBox = null;

			// Token: 0x04000108 RID: 264
			private bool mFirstLaunched;

			// Token: 0x04000109 RID: 265
			private bool mInit;

			// Token: 0x0400010A RID: 266
			private bool mOpened;

			// Token: 0x0400010B RID: 267
			private Rect mWindowRect = new Rect(0f, 0f, 0f, 0f);

			// Token: 0x0400010C RID: 268
			private Vector2 mWindowSize = Vector2.zero;

			// Token: 0x0400010D RID: 269
			private Vector2 mExpectedWindowSize = Vector2.zero;

			// Token: 0x0400010E RID: 270
			private Resolution mCurrentResolution;

			// Token: 0x0400010F RID: 271
			private GUIContent mTooltip;

			// Token: 0x04000110 RID: 272
			private float mUIScale = 1f;

			// Token: 0x04000111 RID: 273
			private float mExpectedUIScale = 1f;

			// Token: 0x04000112 RID: 274
			private bool mUIScaleChanged;

			// Token: 0x04000113 RID: 275
			private string[] mOSfonts;

			// Token: 0x04000114 RID: 276
			private string mDefaultFont = "Arial";

			// Token: 0x04000115 RID: 277
			private int mSelectedFont;

			// Token: 0x04000116 RID: 278
			private string mModFilter = "";

			// Token: 0x04000117 RID: 279
			public int globalFontSize = 13;

			// Token: 0x04000118 RID: 280
			public int tabId;

			// Token: 0x04000119 RID: 281
			public string[] tabs = new string[] { "Mods", "Logs", "Settings" };

			// Token: 0x0400011A RID: 282
			private List<UnityModManager.UI.Column> mOriginColumns = new List<UnityModManager.UI.Column>
			{
				new UnityModManager.UI.Column
				{
					name = "Name",
					width = 200f,
					expand = true
				},
				new UnityModManager.UI.Column
				{
					name = "Version",
					width = 60f
				},
				new UnityModManager.UI.Column
				{
					name = "Requirements",
					width = 150f,
					expand = true
				},
				new UnityModManager.UI.Column
				{
					name = "On/Off",
					width = 50f
				},
				new UnityModManager.UI.Column
				{
					name = "Status",
					width = 50f
				}
			};

			// Token: 0x0400011B RID: 283
			private List<UnityModManager.UI.Column> mColumns = new List<UnityModManager.UI.Column>();

			// Token: 0x0400011C RID: 284
			private Vector2[] mScrollPosition = new Vector2[0];

			// Token: 0x0400011D RID: 285
			private Vector2 mScrollPositionMax;

			// Token: 0x0400011E RID: 286
			private int mPreviousShowModSettings = -1;

			// Token: 0x0400011F RID: 287
			private int mShowModSettings = -1;

			// Token: 0x04000120 RID: 288
			private static List<string> mJoinList = new List<string>();

			// Token: 0x04000121 RID: 289
			private static string[] mCheckUpdateStrings = new string[] { "Disabled", "Once a day", "Everytime" };

			// Token: 0x04000122 RID: 290
			private static string[] mShowOnStartStrings = new string[] { "No", "Yes" };

			// Token: 0x04000123 RID: 291
			[Obsolete]
			private static string[] mHotkeyNames = new string[] { "CTRL+F10", "ScrollLock", "Num *", "~" };

			// Token: 0x04000126 RID: 294
			private GameObject mCanvas;

			// Token: 0x04000127 RID: 295
			private static int mLastWindowId = 0;

			// Token: 0x04000128 RID: 296
			private static Type[] fieldTypes = new Type[]
			{
				typeof(int),
				typeof(long),
				typeof(float),
				typeof(double),
				typeof(int[]),
				typeof(long[]),
				typeof(float[]),
				typeof(double[]),
				typeof(Vector2),
				typeof(Vector3),
				typeof(Vector4),
				typeof(Color),
				typeof(string),
				typeof(string[]),
				typeof(Vector2i),
				typeof(Vector3i)
			};

			// Token: 0x04000129 RID: 297
			private static Type[] sliderTypes = new Type[]
			{
				typeof(int),
				typeof(long),
				typeof(float),
				typeof(double)
			};

			// Token: 0x0400012A RID: 298
			private static Type[] toggleTypes = new Type[] { typeof(bool) };

			// Token: 0x0400012B RID: 299
			private static Type[] specialTypes = new Type[]
			{
				typeof(Vector2),
				typeof(Vector3),
				typeof(Vector4),
				typeof(Color),
				typeof(KeyBinding),
				typeof(string),
				typeof(Vector2i),
				typeof(Vector3i)
			};

			// Token: 0x0400012C RID: 300
			private static float drawHeight = 22f;

			// Token: 0x0400012D RID: 301
			private static List<int> collapsibleStates = new List<int>();

			// Token: 0x0200004B RID: 75
			private class PopupWindow
			{
				// Token: 0x17000039 RID: 57
				// (get) Token: 0x060001D9 RID: 473 RVA: 0x0001117B File Offset: 0x0000F37B
				// (set) Token: 0x060001DA RID: 474 RVA: 0x00011183 File Offset: 0x0000F383
				public HashSet<int> DestroyCounter { get; set; } = new HashSet<int>();

				// Token: 0x060001DB RID: 475 RVA: 0x0001118C File Offset: 0x0000F38C
				public PopupWindow()
				{
					this.mId = UnityModManager.UI.GetNextWindowId();
					UnityModManager.UI.mPopupList.Add(this);
				}

				// Token: 0x1700003A RID: 58
				// (get) Token: 0x060001DC RID: 476 RVA: 0x000111B5 File Offset: 0x0000F3B5
				internal bool Recalculating
				{
					get
					{
						return this.mRecalculateFrame == Time.frameCount;
					}
				}

				// Token: 0x1700003B RID: 59
				// (get) Token: 0x060001DD RID: 477 RVA: 0x000111C4 File Offset: 0x0000F3C4
				// (set) Token: 0x060001DE RID: 478 RVA: 0x000111CC File Offset: 0x0000F3CC
				public bool Opened
				{
					get
					{
						return this.mOpened;
					}
					set
					{
						this.mOpened = value;
						if (value)
						{
							this.Reset();
						}
					}
				}

				// Token: 0x060001DF RID: 479 RVA: 0x000111DE File Offset: 0x0000F3DE
				public void Reset()
				{
					this.mRecalculateFrame = Time.frameCount;
					this.mWindowRect = new Rect(-9000f, 0f, 0f, 0f);
				}

				// Token: 0x060001E0 RID: 480 RVA: 0x0001120C File Offset: 0x0000F40C
				public virtual void Render()
				{
					if (this.Recalculating)
					{
						this.mWindowRect = GUILayout.Window(this.mId, this.mWindowRect, new GUI.WindowFunction(this.WindowFunction), "", UnityModManager.UI.window, new GUILayoutOption[0]);
						if (this.mWindowRect.width > 0f)
						{
							this.mWidth = (int)Math.Min(Math.Max(this.mWindowRect.width, 250f), (float)(Screen.width - 100));
							this.mHeight = (int)Math.Min(this.mWindowRect.height, (float)(Screen.height - 100));
							this.mWindowRect.x = (float)(Math.Max(Screen.width - this.mWidth, 0) / 2);
							this.mWindowRect.y = (float)(Math.Max(Screen.height - this.mHeight, 0) / 2);
							return;
						}
					}
					else
					{
						this.mWindowRect = GUILayout.Window(this.mId, this.mWindowRect, new GUI.WindowFunction(this.WindowFunction), "", UnityModManager.UI.window, new GUILayoutOption[]
						{
							GUILayout.Width((float)this.mWidth),
							GUILayout.Height((float)(this.mHeight + 20))
						});
						GUI.BringWindowToFront(this.mId);
					}
				}

				// Token: 0x060001E1 RID: 481 RVA: 0x00011358 File Offset: 0x0000F558
				public virtual void WindowFunction(int windowId)
				{
					throw new NotImplementedException();
				}

				// Token: 0x04000164 RID: 356
				internal const int MARGIN = 100;

				// Token: 0x04000165 RID: 357
				internal int mId;

				// Token: 0x04000166 RID: 358
				internal Rect mWindowRect;

				// Token: 0x04000167 RID: 359
				internal Vector2 mScrollPosition;

				// Token: 0x04000168 RID: 360
				internal int mWidth;

				// Token: 0x04000169 RID: 361
				internal int mHeight;

				// Token: 0x0400016A RID: 362
				internal int mRecalculateFrame;

				// Token: 0x0400016B RID: 363
				internal bool mOpened;
			}

			// Token: 0x0200004C RID: 76
			private class PopupToggleGroup_GUI : UnityModManager.UI.PopupWindow
			{
				// Token: 0x060001E2 RID: 482 RVA: 0x0001135F File Offset: 0x0000F55F
				public PopupToggleGroup_GUI(string[] values)
				{
					this.values = values;
				}

				// Token: 0x060001E3 RID: 483 RVA: 0x00011370 File Offset: 0x0000F570
				public void Button(string text = null, GUIStyle style = null, params GUILayoutOption[] option)
				{
					base.DestroyCounter.Clear();
					if (GUILayout.Button(text ?? this.values[this.selected], style ?? GUI.skin.button, option))
					{
						if (!base.Opened)
						{
							foreach (UnityModManager.UI.PopupWindow popupWindow in UnityModManager.UI.mPopupList)
							{
								popupWindow.Opened = false;
							}
							base.Opened = true;
							return;
						}
						base.Opened = false;
					}
				}

				// Token: 0x060001E4 RID: 484 RVA: 0x0001140C File Offset: 0x0000F60C
				public override void WindowFunction(int windowId)
				{
					if (this.title != null)
					{
						GUILayout.Label(this.title, UnityModManager.UI.h1, new GUILayoutOption[0]);
					}
					if (!base.Recalculating)
					{
						this.mScrollPosition = GUILayout.BeginScrollView(this.mScrollPosition, new GUILayoutOption[0]);
					}
					if (this.values != null)
					{
						int num = 0;
						foreach (string text in this.values)
						{
							if (GUILayout.Button((num == this.selected) ? ("<b>" + text + "</b>") : text, new GUILayoutOption[0]))
							{
								this.newSelected = new int?(num);
								base.Opened = false;
							}
							num++;
						}
					}
					if (!base.Recalculating)
					{
						GUILayout.EndScrollView();
					}
				}

				// Token: 0x0400016C RID: 364
				public int? newSelected;

				// Token: 0x0400016D RID: 365
				public int selected;

				// Token: 0x0400016E RID: 366
				public readonly string[] values;

				// Token: 0x0400016F RID: 367
				public string title;

				// Token: 0x04000170 RID: 368
				public int unique;
			}

			// Token: 0x0200004D RID: 77
			private class PopupToggleMulti_GUI : UnityModManager.UI.PopupWindow
			{
				// Token: 0x060001E5 RID: 485 RVA: 0x000114C6 File Offset: 0x0000F6C6
				public PopupToggleMulti_GUI(string[] values, int[] flags)
				{
					this.values = values;
					this.flags = flags;
				}

				// Token: 0x060001E6 RID: 486 RVA: 0x000114DC File Offset: 0x0000F6DC
				public void Button(string text = null, GUIStyle style = null, params GUILayoutOption[] option)
				{
					base.DestroyCounter.Clear();
					int num = -1;
					int num2 = 0;
					int num3 = 0;
					foreach (int num4 in this.flags)
					{
						if ((this.selected & num4) == num4)
						{
							num = ((num >= 0) ? num : num3);
							num2++;
						}
						num3++;
					}
					if (GUILayout.Button(text ?? ((num2 >= 2) ? string.Format("{0} and {1} more", this.values[num], num2 - 1) : ((num2 == 1) ? this.values[num] : "None")), style ?? GUI.skin.button, option))
					{
						if (!base.Opened)
						{
							foreach (UnityModManager.UI.PopupWindow popupWindow in UnityModManager.UI.mPopupList)
							{
								popupWindow.Opened = false;
							}
							base.Opened = true;
							return;
						}
						base.Opened = false;
					}
				}

				// Token: 0x060001E7 RID: 487 RVA: 0x000115E4 File Offset: 0x0000F7E4
				public override void WindowFunction(int windowId)
				{
					if (this.title != null)
					{
						GUILayout.Label(this.title, UnityModManager.UI.h1, new GUILayoutOption[0]);
					}
					if (!base.Recalculating)
					{
						this.mScrollPosition = GUILayout.BeginScrollView(this.mScrollPosition, new GUILayoutOption[0]);
					}
					if (this.values != null && this.flags != null)
					{
						int num = 0;
						foreach (string text in this.values)
						{
							bool flag = (this.selected & this.flags[num]) == this.flags[num];
							if (GUILayout.Toggle(flag, text, new GUILayoutOption[0]) != flag)
							{
								if ((this.selected & this.flags[num]) == this.flags[num])
								{
									this.newSelected = new int?(this.selected ^ this.flags[num]);
								}
								else
								{
									this.newSelected = new int?(this.selected | this.flags[num]);
								}
							}
							num++;
						}
					}
					if (!base.Recalculating)
					{
						GUILayout.EndScrollView();
					}
					if (GUILayout.Button("Close", UnityModManager.UI.button, new GUILayoutOption[0]))
					{
						base.Opened = false;
					}
				}

				// Token: 0x04000171 RID: 369
				public int? newSelected;

				// Token: 0x04000172 RID: 370
				public int selected;

				// Token: 0x04000173 RID: 371
				public readonly string[] values;

				// Token: 0x04000174 RID: 372
				public readonly int[] flags;

				// Token: 0x04000175 RID: 373
				public string title;

				// Token: 0x04000176 RID: 374
				public int unique;
			}

			// Token: 0x0200004E RID: 78
			private class Column
			{
				// Token: 0x04000177 RID: 375
				public string name;

				// Token: 0x04000178 RID: 376
				public float width;

				// Token: 0x04000179 RID: 377
				public bool expand;

				// Token: 0x0400017A RID: 378
				public bool skip;
			}

			// Token: 0x0200004F RID: 79
			internal class WindowParams
			{
				// Token: 0x1700003C RID: 60
				// (get) Token: 0x060001E9 RID: 489 RVA: 0x00011718 File Offset: 0x0000F918
				// (set) Token: 0x060001EA RID: 490 RVA: 0x00011720 File Offset: 0x0000F920
				public int? Width { get; set; }

				// Token: 0x1700003D RID: 61
				// (get) Token: 0x060001EB RID: 491 RVA: 0x00011729 File Offset: 0x0000F929
				// (set) Token: 0x060001EC RID: 492 RVA: 0x00011731 File Offset: 0x0000F931
				public int? Height { get; set; }
			}

			// Token: 0x02000050 RID: 80
			internal class Window_GUI
			{
				// Token: 0x1700003E RID: 62
				// (get) Token: 0x060001EE RID: 494 RVA: 0x00011742 File Offset: 0x0000F942
				private bool Recalculating
				{
					get
					{
						return this.mRecalculateFrame == Time.frameCount;
					}
				}

				// Token: 0x1700003F RID: 63
				// (get) Token: 0x060001EF RID: 495 RVA: 0x00011751 File Offset: 0x0000F951
				// (set) Token: 0x060001F0 RID: 496 RVA: 0x00011759 File Offset: 0x0000F959
				public bool Opened
				{
					get
					{
						return this.mOpened;
					}
					internal set
					{
						this.mOpened = value;
						if (value)
						{
							this.Reset();
						}
					}
				}

				// Token: 0x17000040 RID: 64
				// (get) Token: 0x060001F1 RID: 497 RVA: 0x0001176B File Offset: 0x0000F96B
				// (set) Token: 0x060001F2 RID: 498 RVA: 0x00011773 File Offset: 0x0000F973
				public UnityModManager.UI.WindowParams Params { get; internal set; }

				// Token: 0x060001F3 RID: 499 RVA: 0x0001177C File Offset: 0x0000F97C
				public Window_GUI(Action<UnityModManager.UI.Window_GUI> onGui, Action onClose, string title, int unique, UnityModManager.UI.WindowParams @params = null)
				{
					this.mId = UnityModManager.UI.GetNextWindowId();
					UnityModManager.UI.Window_GUI.mList.Add(this);
					this.onGui = onGui;
					this.onClose = onClose;
					this.unique = unique;
					this.title = title;
					this.Params = @params ?? new UnityModManager.UI.WindowParams();
				}

				// Token: 0x060001F4 RID: 500 RVA: 0x000117E0 File Offset: 0x0000F9E0
				public void Render()
				{
					if (this.Recalculating)
					{
						this.mWindowRect = GUILayout.Window(this.mId, this.mWindowRect, new GUI.WindowFunction(this.WindowFunction), "", UnityModManager.UI.window, new GUILayoutOption[0]);
						if (this.mWindowRect.width > 0f)
						{
							int? num = this.Params.Width;
							this.mWidth = (int)Math.Min((num != null) ? ((float)num.GetValueOrDefault()) : this.mWindowRect.width, (float)(Screen.width - 100));
							num = this.Params.Height;
							this.mHeight = (int)Math.Min((num != null) ? ((float)num.GetValueOrDefault()) : this.mWindowRect.height, (float)(Screen.height - 100));
							this.mWindowRect.x = (float)(Math.Max(Screen.width - this.mWidth, 0) / 2);
							this.mWindowRect.y = (float)(Math.Max(Screen.height - this.mHeight, 0) / 2);
							return;
						}
					}
					else
					{
						this.mWindowRect = GUILayout.Window(this.mId, this.mWindowRect, new GUI.WindowFunction(this.WindowFunction), "", UnityModManager.UI.window, new GUILayoutOption[]
						{
							GUILayout.Width((float)this.mWidth),
							GUILayout.Height((float)(this.mHeight + 10))
						});
						GUI.BringWindowToFront(this.mId);
					}
				}

				// Token: 0x060001F5 RID: 501 RVA: 0x00011960 File Offset: 0x0000FB60
				private void WindowFunction(int windowId)
				{
					if (this.title != null)
					{
						GUILayout.Label(this.title, UnityModManager.UI.h1, new GUILayoutOption[0]);
					}
					if (!this.Recalculating)
					{
						this.mScrollPosition = GUILayout.BeginScrollView(this.mScrollPosition, new GUILayoutOption[0]);
					}
					this.onGui(this);
					if (!this.Recalculating)
					{
						GUILayout.EndScrollView();
					}
				}

				// Token: 0x060001F6 RID: 502 RVA: 0x000119C3 File Offset: 0x0000FBC3
				internal void Reset()
				{
					this.mRecalculateFrame = Time.frameCount;
					this.mWindowRect = new Rect(-9000f, 0f, 0f, 0f);
				}

				/// <summary>
				/// []
				/// </summary>
				// Token: 0x060001F7 RID: 503 RVA: 0x000119F0 File Offset: 0x0000FBF0
				public void Close()
				{
					if (!this.Opened)
					{
						return;
					}
					this.Opened = false;
					if (this.onClose != null)
					{
						try
						{
							this.onClose();
						}
						catch (Exception ex)
						{
							string text = "Window.OnClose: ";
							Type type = ex.GetType();
							UnityModManager.Logger.Error(text + ((type != null) ? type.ToString() : null) + " - " + ex.Message);
							Console.WriteLine(ex.ToString());
						}
					}
				}

				// Token: 0x0400017D RID: 381
				internal static readonly List<UnityModManager.UI.Window_GUI> mList = new List<UnityModManager.UI.Window_GUI>();

				// Token: 0x0400017E RID: 382
				internal readonly HashSet<int> mDestroyCounter = new HashSet<int>();

				// Token: 0x0400017F RID: 383
				private const int MARGIN = 50;

				// Token: 0x04000180 RID: 384
				private int mId;

				// Token: 0x04000181 RID: 385
				private Rect mWindowRect;

				// Token: 0x04000182 RID: 386
				private Vector2 mScrollPosition;

				// Token: 0x04000183 RID: 387
				private int mWidth;

				// Token: 0x04000184 RID: 388
				private int mHeight;

				// Token: 0x04000185 RID: 389
				private int mRecalculateFrame;

				// Token: 0x04000186 RID: 390
				private bool mOpened;

				// Token: 0x04000188 RID: 392
				internal string title;

				// Token: 0x04000189 RID: 393
				internal int unique;

				// Token: 0x0400018A RID: 394
				internal Action<UnityModManager.UI.Window_GUI> onGui;

				// Token: 0x0400018B RID: 395
				internal Action onClose;
			}
		}

		// Token: 0x02000036 RID: 54
		private static class Screen_lockCursor_Patch
		{
			// Token: 0x06000196 RID: 406 RVA: 0x00010970 File Offset: 0x0000EB70
			private static bool Prefix(bool value)
			{
				if (UnityModManager.UI.Instance != null && UnityModManager.UI.Instance.Opened)
				{
					if (value)
					{
						UnityModManager.UI.Instance.GameCursorVisible = false;
						UnityModManager.UI.Instance.GameCursorLockMode = 1;
					}
					else
					{
						UnityModManager.UI.Instance.GameCursorLockMode = 0;
						UnityModManager.UI.Instance.GameCursorVisible = true;
					}
					Cursor.visible = true;
					Cursor.lockState = 0;
					return false;
				}
				return true;
			}
		}

		// Token: 0x02000037 RID: 55
		public class NexusModInfo
		{
			// Token: 0x0400012E RID: 302
			public string name;

			// Token: 0x0400012F RID: 303
			public int mod_id;

			// Token: 0x04000130 RID: 304
			public string domain_name;

			// Token: 0x04000131 RID: 305
			public string version;
		}

		// Token: 0x02000038 RID: 56
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04000132 RID: 306
			public static AssemblyLoadEventHandler <0>__OnLoad;

			// Token: 0x04000133 RID: 307
			public static ResolveEventHandler <1>__CurrentDomain_AssemblyResolve;

			// Token: 0x04000134 RID: 308
			public static UnityAction<string, string> <2>__ParseRepository;

			// Token: 0x04000135 RID: 309
			public static UnityAction<string, string> <3>__ParseNexus;
		}
	}
}
