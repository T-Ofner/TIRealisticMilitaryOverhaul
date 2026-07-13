using System;

namespace HarmonyLib
{
	// Token: 0x02000061 RID: 97
	public class ExceptionBlock
	{
		// Token: 0x060001B2 RID: 434 RVA: 0x0000C239 File Offset: 0x0000A439
		public ExceptionBlock(ExceptionBlockType blockType, Type catchType = null)
		{
			this.blockType = blockType;
			this.catchType = catchType ?? typeof(object);
		}

		// Token: 0x04000119 RID: 281
		public ExceptionBlockType blockType;

		// Token: 0x0400011A RID: 282
		public Type catchType;
	}
}
