using System;
using System.Reflection;
using System.Text.RegularExpressions;
using HarmonyLib;
using UnityEngine;

namespace UnityModManagerNet
{
	// Token: 0x0200000D RID: 13
	public class Injector
	{
		// Token: 0x0600004E RID: 78 RVA: 0x00005010 File Offset: 0x00003210
		public static void Run(bool doorstop = false)
		{
			if (UnityModManager.initialized)
			{
				return;
			}
			try
			{
				Injector._Run(doorstop);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				UnityModManager.OpenUnityFileLog();
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x0000504C File Offset: 0x0000324C
		private static void _Run(bool doorstop)
		{
			Console.WriteLine();
			Console.WriteLine();
			UnityModManager.Logger.Log("Injection...");
			if (!UnityModManager.Initialize())
			{
				UnityModManager.Logger.Log("Cancel start due to an error.");
				UnityModManager.OpenUnityFileLog();
				return;
			}
			Fixes.Apply();
			if (!string.IsNullOrEmpty(UnityModManager.Config.UIStartingPoint) && UnityModManager.Config.UIStartingPoint != UnityModManager.Config.StartingPoint)
			{
				Type type;
				MethodInfo methodInfo;
				string text;
				if (!Injector.TryGetEntryPoint(UnityModManager.Config.UIStartingPoint, out type, out methodInfo, out text))
				{
					UnityModManager.OpenUnityFileLog();
					return;
				}
				bool flag = text == "before";
				Harmony harmony = new Harmony("UnityModManager");
				MethodInfo method = typeof(Injector).GetMethod("Prefix_Show", BindingFlags.Static | BindingFlags.NonPublic);
				MethodInfo method2 = typeof(Injector).GetMethod("Postfix_Show", BindingFlags.Static | BindingFlags.NonPublic);
				harmony.Patch(methodInfo, flag ? new HarmonyMethod(method) : null, (!flag) ? new HarmonyMethod(method2) : null, null, null);
			}
			else
			{
				Injector.startUiWithManager = true;
			}
			if (!string.IsNullOrEmpty(UnityModManager.Config.StartingPoint))
			{
				if (!doorstop && UnityModManager.Config.StartingPoint == UnityModManager.Config.EntryPoint)
				{
					UnityModManager.Start();
					if (Injector.startUiWithManager)
					{
						Injector.RunUI();
					}
				}
				else
				{
					Type type2;
					MethodInfo methodInfo2;
					string text2;
					if (!Injector.TryGetEntryPoint(UnityModManager.Config.StartingPoint, out type2, out methodInfo2, out text2))
					{
						UnityModManager.Logger.Log("Injection canceled.");
						UnityModManager.OpenUnityFileLog();
						return;
					}
					bool flag2 = text2 == "before";
					Harmony harmony2 = new Harmony("UnityModManager");
					MethodInfo method3 = typeof(Injector).GetMethod("Prefix_Start", BindingFlags.Static | BindingFlags.NonPublic);
					MethodInfo method4 = typeof(Injector).GetMethod("Postfix_Start", BindingFlags.Static | BindingFlags.NonPublic);
					harmony2.Patch(methodInfo2, flag2 ? new HarmonyMethod(method3) : null, (!flag2) ? new HarmonyMethod(method4) : null, null, null);
					UnityModManager.Logger.Log("Injection successful.");
				}
			}
			else
			{
				if (Injector.startUiWithManager)
				{
					UnityModManager.Logger.Error("Can't start UI. UIStartingPoint is not defined.");
					UnityModManager.OpenUnityFileLog();
					return;
				}
				UnityModManager.Start();
			}
			if (!string.IsNullOrEmpty(UnityModManager.Config.TextureReplacingPoint))
			{
				Type type3;
				MethodInfo methodInfo3;
				string text3;
				if (Injector.TryGetEntryPoint(UnityModManager.Config.TextureReplacingPoint, out type3, out methodInfo3, out text3))
				{
					bool flag3 = text3 == "before";
					Harmony harmony3 = new Harmony("UnityModManager");
					MethodInfo method5 = typeof(Injector).GetMethod("Prefix_TextureReplacing", BindingFlags.Static | BindingFlags.NonPublic);
					MethodInfo method6 = typeof(Injector).GetMethod("Postfix_TextureReplacing", BindingFlags.Static | BindingFlags.NonPublic);
					harmony3.Patch(methodInfo3, flag3 ? new HarmonyMethod(method5) : null, (!flag3) ? new HarmonyMethod(method6) : null, null, null);
				}
				else
				{
					UnityModManager.OpenUnityFileLog();
				}
			}
			if (!string.IsNullOrEmpty(UnityModManager.Config.SessionStartPoint))
			{
				Type type4;
				MethodInfo methodInfo4;
				string text4;
				if (Injector.TryGetEntryPoint(UnityModManager.Config.SessionStartPoint, out type4, out methodInfo4, out text4))
				{
					bool flag4 = text4 == "before";
					Harmony harmony4 = new Harmony("UnityModManager");
					MethodInfo method7 = typeof(Injector).GetMethod("Prefix_SessionStart", BindingFlags.Static | BindingFlags.NonPublic);
					MethodInfo method8 = typeof(Injector).GetMethod("Postfix_SessionStart", BindingFlags.Static | BindingFlags.NonPublic);
					harmony4.Patch(methodInfo4, flag4 ? new HarmonyMethod(method7) : null, (!flag4) ? new HarmonyMethod(method8) : null, null, null);
				}
				else
				{
					UnityModManager.Config.SessionStartPoint = null;
					UnityModManager.OpenUnityFileLog();
				}
			}
			if (!string.IsNullOrEmpty(UnityModManager.Config.SessionStopPoint))
			{
				Type type5;
				MethodInfo methodInfo5;
				string text5;
				if (Injector.TryGetEntryPoint(UnityModManager.Config.SessionStopPoint, out type5, out methodInfo5, out text5))
				{
					bool flag5 = text5 == "before";
					Harmony harmony5 = new Harmony("UnityModManager");
					MethodInfo method9 = typeof(Injector).GetMethod("Prefix_SessionStop", BindingFlags.Static | BindingFlags.NonPublic);
					MethodInfo method10 = typeof(Injector).GetMethod("Postfix_SessionStop", BindingFlags.Static | BindingFlags.NonPublic);
					harmony5.Patch(methodInfo5, flag5 ? new HarmonyMethod(method9) : null, (!flag5) ? new HarmonyMethod(method10) : null, null, null);
					return;
				}
				UnityModManager.Config.SessionStopPoint = null;
				UnityModManager.OpenUnityFileLog();
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00005446 File Offset: 0x00003646
		private static void RunUI()
		{
			if (!UnityModManager.UI.Load())
			{
				UnityModManager.Logger.Error("Can't load UI.");
			}
			UnityModManager.UI.Instance.FirstLaunch();
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00005463 File Offset: 0x00003663
		private static void Prefix_Start()
		{
			UnityModManager.Start();
			if (Injector.startUiWithManager)
			{
				Injector.RunUI();
			}
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00005476 File Offset: 0x00003676
		private static void Postfix_Start()
		{
			UnityModManager.Start();
			if (Injector.startUiWithManager)
			{
				Injector.RunUI();
			}
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00005489 File Offset: 0x00003689
		private static void Prefix_Show()
		{
			if (!UnityModManager.UI.Load())
			{
				UnityModManager.Logger.Error("Can't load UI.");
			}
			if (!UnityModManager.UI.Instance)
			{
				UnityModManager.Logger.Error("UnityModManager.UI does not exist.");
				return;
			}
			UnityModManager.UI.Instance.FirstLaunch();
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000054BD File Offset: 0x000036BD
		private static void Postfix_Show()
		{
			if (!UnityModManager.UI.Load())
			{
				UnityModManager.Logger.Error("Can't load UI.");
			}
			if (!UnityModManager.UI.Instance)
			{
				UnityModManager.Logger.Error("UnityModManager.UI does not exist.");
				return;
			}
			UnityModManager.UI.Instance.FirstLaunch();
		}

		// Token: 0x06000055 RID: 85 RVA: 0x000054F1 File Offset: 0x000036F1
		private static void Prefix_TextureReplacing()
		{
		}

		// Token: 0x06000056 RID: 86 RVA: 0x000054F3 File Offset: 0x000036F3
		private static void Postfix_TextureReplacing()
		{
		}

		// Token: 0x06000057 RID: 87 RVA: 0x000054F8 File Offset: 0x000036F8
		private static void Prefix_SessionStart()
		{
			foreach (UnityModManager.ModEntry modEntry in UnityModManager.modEntries)
			{
				if (modEntry.Active && modEntry.OnSessionStart != null)
				{
					try
					{
						modEntry.OnSessionStart(modEntry);
					}
					catch (Exception ex)
					{
						modEntry.Logger.LogException("OnSessionStart", ex);
					}
				}
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00005584 File Offset: 0x00003784
		private static void Postfix_SessionStart()
		{
			Injector.Prefix_SessionStart();
		}

		// Token: 0x06000059 RID: 89 RVA: 0x0000558C File Offset: 0x0000378C
		private static void Prefix_SessionStop()
		{
			foreach (UnityModManager.ModEntry modEntry in UnityModManager.modEntries)
			{
				if (modEntry.Active && modEntry.OnSessionStop != null)
				{
					try
					{
						modEntry.OnSessionStop(modEntry);
					}
					catch (Exception ex)
					{
						modEntry.Logger.LogException("OnSessionStop", ex);
					}
				}
			}
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00005618 File Offset: 0x00003818
		private static void Postfix_SessionStop()
		{
			Injector.Prefix_SessionStop();
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00005620 File Offset: 0x00003820
		internal static bool TryGetEntryPoint(string str, out Type foundClass, out MethodInfo foundMethod, out string insertionPlace)
		{
			foundClass = null;
			foundMethod = null;
			insertionPlace = null;
			string text;
			string text2;
			string text3;
			string text4;
			if (Injector.TryParseEntryPoint(str, out text, out text2, out text3, out text4))
			{
				foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
				{
					if (assembly.ManifestModule.Name == text)
					{
						return Injector.TryGetEntryPoint(assembly, str, out foundClass, out foundMethod, out insertionPlace);
					}
				}
				try
				{
					return Injector.TryGetEntryPoint(Assembly.Load(text), str, out foundClass, out foundMethod, out insertionPlace);
				}
				catch (Exception ex)
				{
					UnityModManager.Logger.Error("File '" + text + "' cant't be loaded.");
					UnityModManager.Logger.LogException(ex);
				}
				return false;
			}
			return false;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000056D4 File Offset: 0x000038D4
		internal static bool TryGetEntryPoint(Assembly assembly, string str, out Type foundClass, out MethodInfo foundMethod, out string insertionPlace)
		{
			foundClass = null;
			foundMethod = null;
			string text;
			string text2;
			string text3;
			if (!Injector.TryParseEntryPoint(str, out text, out text2, out text3, out insertionPlace))
			{
				return false;
			}
			foundClass = assembly.GetType(text2);
			if (foundClass == null)
			{
				UnityModManager.Logger.Error("Class '" + text2 + "' not found.");
				return false;
			}
			foundMethod = foundClass.GetMethod(text3, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (foundMethod == null)
			{
				UnityModManager.Logger.Error("Method '" + text3 + "' not found.");
				return false;
			}
			return true;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00005748 File Offset: 0x00003948
		internal static bool TryParseEntryPoint(string str, out string assembly, out string @class, out string method, out string insertionPlace)
		{
			assembly = string.Empty;
			@class = string.Empty;
			method = string.Empty;
			insertionPlace = string.Empty;
			Regex regex = new Regex("(?:(?<=\\[)(?'assembly'.+(?>\\.dll))(?=\\]))|(?:(?'class'[\\w|\\.]+)(?=\\.))|(?:(?<=\\.)(?'func'\\w+))|(?:(?<=\\:)(?'mod'\\w+))", RegexOptions.IgnoreCase);
			MatchCollection matchCollection = regex.Matches(str);
			string[] groupNames = regex.GetGroupNames();
			if (matchCollection.Count > 0)
			{
				foreach (object obj in matchCollection)
				{
					Match match = (Match)obj;
					foreach (string text in groupNames)
					{
						if (match.Groups[text].Success)
						{
							if (!(text == "assembly"))
							{
								if (!(text == "class"))
								{
									if (!(text == "func"))
									{
										if (text == "mod")
										{
											insertionPlace = match.Groups[text].Value.ToLower();
										}
									}
									else
									{
										method = match.Groups[text].Value;
										if (method == "ctor")
										{
											method = ".ctor";
										}
										else if (method == "cctor")
										{
											method = ".cctor";
										}
									}
								}
								else
								{
									@class = match.Groups[text].Value;
								}
							}
							else
							{
								assembly = match.Groups[text].Value;
							}
						}
					}
				}
			}
			bool flag = false;
			if (string.IsNullOrEmpty(assembly))
			{
				flag = true;
				UnityModManager.Logger.Error("Assembly name not found.");
			}
			if (string.IsNullOrEmpty(@class))
			{
				flag = true;
				UnityModManager.Logger.Error("Class name not found.");
			}
			if (string.IsNullOrEmpty(method))
			{
				flag = true;
				UnityModManager.Logger.Error("Method name not found.");
			}
			if (flag)
			{
				UnityModManager.Logger.Error("Error parsing EntryPoint '" + str + "'.");
				return false;
			}
			return true;
		}

		// Token: 0x04000023 RID: 35
		private static bool startUiWithManager;
	}
}
