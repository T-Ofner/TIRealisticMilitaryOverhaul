using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace HarmonyLib
{
	// Token: 0x0200008B RID: 139
	public class ReversePatcher
	{
		// Token: 0x060002AF RID: 687 RVA: 0x0000F735 File Offset: 0x0000D935
		public ReversePatcher(Harmony instance, MethodBase original, HarmonyMethod standin)
		{
			this.instance = instance;
			this.original = original;
			this.standin = standin;
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000F754 File Offset: 0x0000D954
		public MethodInfo Patch(HarmonyReversePatchType type = HarmonyReversePatchType.Original)
		{
			if (this.original == null)
			{
				throw new NullReferenceException("Null method for " + this.instance.Id);
			}
			this.standin.reversePatchType = new HarmonyReversePatchType?(type);
			MethodInfo transpiler = ReversePatcher.GetTranspiler(this.standin.method);
			return PatchFunctions.ReversePatch(this.standin, this.original, transpiler);
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000F7B8 File Offset: 0x0000D9B8
		internal static MethodInfo GetTranspiler(MethodInfo method)
		{
			string methodName = method.Name;
			Type declaringType = method.DeclaringType;
			List<MethodInfo> declaredMethods = AccessTools.GetDeclaredMethods(declaringType);
			Type ici = typeof(IEnumerable<CodeInstruction>);
			return declaredMethods.FirstOrDefault<MethodInfo>((MethodInfo m) => !(m.ReturnType != ici) && m.Name.StartsWith("<" + methodName + ">"));
		}

		// Token: 0x040001A6 RID: 422
		private readonly Harmony instance;

		// Token: 0x040001A7 RID: 423
		private readonly MethodBase original;

		// Token: 0x040001A8 RID: 424
		private readonly HarmonyMethod standin;
	}
}
