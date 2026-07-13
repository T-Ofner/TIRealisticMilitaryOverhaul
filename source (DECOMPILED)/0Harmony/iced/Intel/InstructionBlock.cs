using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Iced.Intel
{
	// Token: 0x020005F8 RID: 1528
	[NullableContext(1)]
	[Nullable(0)]
	internal readonly struct InstructionBlock
	{
		// Token: 0x06001F76 RID: 8054 RVA: 0x00063F01 File Offset: 0x00062101
		public InstructionBlock(CodeWriter codeWriter, IList<Instruction> instructions, ulong rip)
		{
			if (codeWriter == null)
			{
				throw new ArgumentNullException("codeWriter");
			}
			this.CodeWriter = codeWriter;
			if (instructions == null)
			{
				throw new ArgumentNullException("instructions");
			}
			this.Instructions = instructions;
			this.RIP = rip;
		}

		// Token: 0x040015AD RID: 5549
		public readonly CodeWriter CodeWriter;

		// Token: 0x040015AE RID: 5550
		public readonly IList<Instruction> Instructions;

		// Token: 0x040015AF RID: 5551
		public readonly ulong RIP;
	}
}
