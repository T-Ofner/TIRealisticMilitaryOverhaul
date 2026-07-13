using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Iced.Intel;

namespace MonoMod.Core.Utils
{
	// Token: 0x020004CF RID: 1231
	[NullableContext(1)]
	[Nullable(0)]
	internal static class IcedExtensions
	{
		// Token: 0x06001B0D RID: 6925 RVA: 0x00003BBE File Offset: 0x00001DBE
		[Obsolete("This method is not supported.", true)]
		public static string FormatInsns(this IList<Instruction> insns)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001B0E RID: 6926 RVA: 0x00003BBE File Offset: 0x00001DBE
		[Obsolete("This method is not supported.", true)]
		public static string FormatInsns(this InstructionList insns)
		{
			throw new NotSupportedException();
		}
	}
}
