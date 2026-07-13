using System;
using System.Collections.Generic;

namespace HarmonyLib
{
	// Token: 0x020001A7 RID: 423
	public static class CodeInstructionsExtensions
	{
		// Token: 0x06000720 RID: 1824 RVA: 0x000172EF File Offset: 0x000154EF
		public static bool Matches(this IEnumerable<CodeInstruction> instructions, CodeMatch[] matches)
		{
			return new CodeMatcher(instructions, null).MatchStartForward(matches).IsValid;
		}
	}
}
