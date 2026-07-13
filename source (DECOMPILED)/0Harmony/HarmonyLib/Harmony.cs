using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace HarmonyLib
{
	// Token: 0x02000062 RID: 98
	public class Harmony
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x0000C25D File Offset: 0x0000A45D
		// (set) Token: 0x060001B4 RID: 436 RVA: 0x0000C265 File Offset: 0x0000A465
		public string Id { get; private set; }

		// Token: 0x060001B5 RID: 437 RVA: 0x0000C270 File Offset: 0x0000A470
		public Harmony(string id)
		{
			if (string.IsNullOrEmpty(id))
			{
				throw new ArgumentException("id cannot be null or empty");
			}
			try
			{
				string text = Environment.GetEnvironmentVariable("HARMONY_DEBUG");
				if (text != null && text.Length > 0)
				{
					text = text.Trim();
					Harmony.DEBUG = text == "1" || bool.Parse(text);
				}
			}
			catch
			{
			}
			if (Harmony.DEBUG)
			{
				Assembly assembly = typeof(Harmony).Assembly;
				Version version = assembly.GetName().Version;
				string text2 = assembly.Location;
				string text3 = Environment.Version.ToString();
				string text4 = Environment.OSVersion.Platform.ToString();
				if (string.IsNullOrEmpty(text2))
				{
					text2 = new Uri(assembly.CodeBase).LocalPath;
				}
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(57, 5);
				defaultInterpolatedStringHandler.AppendLiteral("### Harmony id=");
				defaultInterpolatedStringHandler.AppendFormatted(id);
				defaultInterpolatedStringHandler.AppendLiteral(", version=");
				defaultInterpolatedStringHandler.AppendFormatted<Version>(version);
				defaultInterpolatedStringHandler.AppendLiteral(", location=");
				defaultInterpolatedStringHandler.AppendFormatted(text2);
				defaultInterpolatedStringHandler.AppendLiteral(", env/clr=");
				defaultInterpolatedStringHandler.AppendFormatted(text3);
				defaultInterpolatedStringHandler.AppendLiteral(", platform=");
				defaultInterpolatedStringHandler.AppendFormatted(text4);
				FileLog.Log(defaultInterpolatedStringHandler.ToStringAndClear());
				MethodBase outsideCaller = AccessTools.GetOutsideCaller();
				if (outsideCaller.DeclaringType != null)
				{
					Assembly assembly2 = outsideCaller.DeclaringType.Assembly;
					text2 = assembly2.Location;
					if (string.IsNullOrEmpty(text2))
					{
						text2 = new Uri(assembly2.CodeBase).LocalPath;
					}
					FileLog.Log("### Started from " + outsideCaller.FullDescription() + ", location " + text2);
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
					defaultInterpolatedStringHandler.AppendLiteral("### At ");
					defaultInterpolatedStringHandler.AppendFormatted<DateTime>(DateTime.Now, "yyyy-MM-dd hh.mm.ss");
					FileLog.Log(defaultInterpolatedStringHandler.ToStringAndClear());
				}
			}
			this.Id = id;
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0000C464 File Offset: 0x0000A664
		public void PatchAll()
		{
			MethodBase method = new StackTrace().GetFrame(1).GetMethod();
			Assembly assembly = method.ReflectedType.Assembly;
			this.PatchAll(assembly);
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0000C495 File Offset: 0x0000A695
		public PatchProcessor CreateProcessor(MethodBase original)
		{
			return new PatchProcessor(this, original);
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0000C49E File Offset: 0x0000A69E
		public PatchClassProcessor CreateClassProcessor(Type type)
		{
			return new PatchClassProcessor(this, type);
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0000C4A7 File Offset: 0x0000A6A7
		public ReversePatcher CreateReversePatcher(MethodBase original, HarmonyMethod standin)
		{
			return new ReversePatcher(this, original, standin);
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0000C4B1 File Offset: 0x0000A6B1
		public void PatchAll(Assembly assembly)
		{
			AccessTools.GetTypesFromAssembly(assembly).Do<Type>(delegate(Type type)
			{
				this.CreateClassProcessor(type).Patch();
			});
		}

		// Token: 0x060001BB RID: 443 RVA: 0x0000C4CC File Offset: 0x0000A6CC
		public void PatchAllUncategorized()
		{
			MethodBase method = new StackTrace().GetFrame(1).GetMethod();
			Assembly assembly = method.ReflectedType.Assembly;
			this.PatchAllUncategorized(assembly);
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0000C500 File Offset: 0x0000A700
		public void PatchAllUncategorized(Assembly assembly)
		{
			PatchClassProcessor[] array = AccessTools.GetTypesFromAssembly(assembly).Select<Type, PatchClassProcessor>(new Func<Type, PatchClassProcessor>(this.CreateClassProcessor)).ToArray<PatchClassProcessor>();
			array.DoIf<PatchClassProcessor>((PatchClassProcessor patchClass) => string.IsNullOrEmpty(patchClass.Category), delegate(PatchClassProcessor patchClass)
			{
				patchClass.Patch();
			});
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0000C570 File Offset: 0x0000A770
		public void PatchCategory(string category)
		{
			MethodBase method = new StackTrace().GetFrame(1).GetMethod();
			Assembly assembly = method.ReflectedType.Assembly;
			this.PatchCategory(assembly, category);
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0000C5A4 File Offset: 0x0000A7A4
		public void PatchCategory(Assembly assembly, string category)
		{
			AccessTools.GetTypesFromAssembly(assembly).Where<Type>(delegate(Type type)
			{
				List<HarmonyMethod> fromType = HarmonyMethodExtensions.GetFromType(type);
				HarmonyMethod harmonyMethod = HarmonyMethod.Merge(fromType);
				return harmonyMethod.category == category;
			}).Do<Type>(delegate(Type type)
			{
				this.CreateClassProcessor(type).Patch();
			});
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0000C5F0 File Offset: 0x0000A7F0
		public MethodInfo Patch(MethodBase original, HarmonyMethod prefix = null, HarmonyMethod postfix = null, HarmonyMethod transpiler = null, HarmonyMethod finalizer = null)
		{
			PatchProcessor patchProcessor = this.CreateProcessor(original);
			patchProcessor.AddPrefix(prefix);
			patchProcessor.AddPostfix(postfix);
			patchProcessor.AddTranspiler(transpiler);
			patchProcessor.AddFinalizer(finalizer);
			return patchProcessor.Patch();
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0000C62D File Offset: 0x0000A82D
		public static MethodInfo ReversePatch(MethodBase original, HarmonyMethod standin, MethodInfo transpiler = null)
		{
			return PatchFunctions.ReversePatch(standin, original, transpiler);
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0000C638 File Offset: 0x0000A838
		public void UnpatchAll(string harmonyID = null)
		{
			Harmony.<>c__DisplayClass17_0 CS$<>8__locals1 = new Harmony.<>c__DisplayClass17_0();
			CS$<>8__locals1.harmonyID = harmonyID;
			CS$<>8__locals1.<>4__this = this;
			List<MethodBase> list = Harmony.GetAllPatchedMethods().ToList<MethodBase>();
			using (List<MethodBase>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					MethodBase original = enumerator.Current;
					bool flag = original.HasMethodBody();
					Patches patchInfo2 = Harmony.GetPatchInfo(original);
					if (flag)
					{
						patchInfo2.Postfixes.DoIf<Patch>(new Func<Patch, bool>(CS$<>8__locals1.<UnpatchAll>g__IDCheck|0), delegate(Patch patchInfo)
						{
							CS$<>8__locals1.<>4__this.Unpatch(original, patchInfo.PatchMethod);
						});
						patchInfo2.Prefixes.DoIf<Patch>(new Func<Patch, bool>(CS$<>8__locals1.<UnpatchAll>g__IDCheck|0), delegate(Patch patchInfo)
						{
							CS$<>8__locals1.<>4__this.Unpatch(original, patchInfo.PatchMethod);
						});
					}
					patchInfo2.Transpilers.DoIf<Patch>(new Func<Patch, bool>(CS$<>8__locals1.<UnpatchAll>g__IDCheck|0), delegate(Patch patchInfo)
					{
						CS$<>8__locals1.<>4__this.Unpatch(original, patchInfo.PatchMethod);
					});
					if (flag)
					{
						patchInfo2.Finalizers.DoIf<Patch>(new Func<Patch, bool>(CS$<>8__locals1.<UnpatchAll>g__IDCheck|0), delegate(Patch patchInfo)
						{
							CS$<>8__locals1.<>4__this.Unpatch(original, patchInfo.PatchMethod);
						});
					}
				}
			}
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000C77C File Offset: 0x0000A97C
		public void Unpatch(MethodBase original, HarmonyPatchType type, string harmonyID = "*")
		{
			PatchProcessor patchProcessor = this.CreateProcessor(original);
			patchProcessor.Unpatch(type, harmonyID);
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000C79C File Offset: 0x0000A99C
		public void Unpatch(MethodBase original, MethodInfo patch)
		{
			PatchProcessor patchProcessor = this.CreateProcessor(original);
			patchProcessor.Unpatch(patch);
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000C7BC File Offset: 0x0000A9BC
		public void UnpatchCategory(string category)
		{
			MethodBase method = new StackTrace().GetFrame(1).GetMethod();
			Assembly assembly = method.ReflectedType.Assembly;
			this.UnpatchCategory(assembly, category);
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0000C7F0 File Offset: 0x0000A9F0
		public void UnpatchCategory(Assembly assembly, string category)
		{
			AccessTools.GetTypesFromAssembly(assembly).Where<Type>(delegate(Type type)
			{
				List<HarmonyMethod> fromType = HarmonyMethodExtensions.GetFromType(type);
				HarmonyMethod harmonyMethod = HarmonyMethod.Merge(fromType);
				return harmonyMethod.category == category;
			}).Do<Type>(delegate(Type type)
			{
				this.CreateClassProcessor(type).Unpatch();
			});
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000C83C File Offset: 0x0000AA3C
		public static bool HasAnyPatches(string harmonyID)
		{
			IEnumerable<MethodBase> allPatchedMethods = Harmony.GetAllPatchedMethods();
			Func<MethodBase, Patches> func;
			if ((func = Harmony.<>O.<0>__GetPatchInfo) == null)
			{
				func = (Harmony.<>O.<0>__GetPatchInfo = new Func<MethodBase, Patches>(Harmony.GetPatchInfo));
			}
			return allPatchedMethods.Select<MethodBase, Patches>(func).Any<Patches>((Patches info) => info.Owners.Contains(harmonyID));
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000C88C File Offset: 0x0000AA8C
		public static Patches GetPatchInfo(MethodBase method)
		{
			return PatchProcessor.GetPatchInfo(method);
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0000C894 File Offset: 0x0000AA94
		public IEnumerable<MethodBase> GetPatchedMethods()
		{
			return from original in Harmony.GetAllPatchedMethods()
				where Harmony.GetPatchInfo(original).Owners.Contains(this.Id)
				select original;
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0000C8AC File Offset: 0x0000AAAC
		public static IEnumerable<MethodBase> GetAllPatchedMethods()
		{
			return PatchProcessor.GetAllPatchedMethods();
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000C8B3 File Offset: 0x0000AAB3
		public static MethodBase GetOriginalMethod(MethodInfo replacement)
		{
			if (replacement == null)
			{
				throw new ArgumentNullException("replacement");
			}
			return HarmonySharedState.GetRealMethod(replacement, false);
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000C8D0 File Offset: 0x0000AAD0
		public static MethodBase GetMethodFromStackframe(StackFrame frame)
		{
			if (frame == null)
			{
				throw new ArgumentNullException("frame");
			}
			return HarmonySharedState.GetStackFrameMethod(frame, true);
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0000C8E7 File Offset: 0x0000AAE7
		public static MethodBase GetOriginalMethodFromStackframe(StackFrame frame)
		{
			if (frame == null)
			{
				throw new ArgumentNullException("frame");
			}
			return HarmonySharedState.GetStackFrameMethod(frame, false);
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0000C8FE File Offset: 0x0000AAFE
		public static Dictionary<string, Version> VersionInfo(out Version currentVersion)
		{
			return PatchProcessor.VersionInfo(out currentVersion);
		}

		// Token: 0x0400011C RID: 284
		public static bool DEBUG;

		// Token: 0x02000063 RID: 99
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x0400011D RID: 285
			public static Func<MethodBase, Patches> <0>__GetPatchInfo;
		}
	}
}
