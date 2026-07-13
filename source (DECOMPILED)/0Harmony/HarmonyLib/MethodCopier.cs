using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

namespace HarmonyLib
{
	// Token: 0x02000021 RID: 33
	internal class MethodCopier
	{
		// Token: 0x060000A8 RID: 168 RVA: 0x00005504 File Offset: 0x00003704
		internal MethodCopier(MethodBase fromMethod, ILGenerator toILGenerator, LocalBuilder[] existingVariables = null)
		{
			if (fromMethod == null)
			{
				throw new ArgumentNullException("fromMethod");
			}
			this.reader = new MethodBodyReader(fromMethod, toILGenerator);
			this.reader.DeclareVariables(existingVariables);
			this.reader.GenerateInstructions();
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00005554 File Offset: 0x00003754
		internal void SetDebugging(bool debug)
		{
			this.reader.SetDebugging(debug);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00005562 File Offset: 0x00003762
		internal void AddTranspiler(MethodInfo transpiler)
		{
			this.transpilers.Add(transpiler);
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00005570 File Offset: 0x00003770
		internal List<CodeInstruction> Finalize(Emitter emitter, List<Label> endLabels, out bool hasReturnCode, out bool methodEndsInDeadCode)
		{
			return this.reader.FinalizeILCodes(emitter, this.transpilers, endLabels, out hasReturnCode, out methodEndsInDeadCode);
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00005588 File Offset: 0x00003788
		internal static List<CodeInstruction> GetInstructions(ILGenerator generator, MethodBase method, int maxTranspilers)
		{
			if (generator == null)
			{
				throw new ArgumentNullException("generator");
			}
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			LocalBuilder[] array = MethodPatcher.DeclareOriginalLocalVariables(generator, method);
			MethodCopier methodCopier = new MethodCopier(method, generator, array);
			Patches patchInfo = Harmony.GetPatchInfo(method);
			if (patchInfo != null)
			{
				List<MethodInfo> sortedPatchMethods = PatchFunctions.GetSortedPatchMethods(method, patchInfo.Transpilers.ToArray<Patch>(), false);
				int num = 0;
				while (num < maxTranspilers && num < sortedPatchMethods.Count)
				{
					methodCopier.AddTranspiler(sortedPatchMethods[num]);
					num++;
				}
			}
			bool flag;
			bool flag2;
			return methodCopier.Finalize(null, null, out flag, out flag2);
		}

		// Token: 0x04000058 RID: 88
		private readonly MethodBodyReader reader;

		// Token: 0x04000059 RID: 89
		private readonly List<MethodInfo> transpilers = new List<MethodInfo>();
	}
}
