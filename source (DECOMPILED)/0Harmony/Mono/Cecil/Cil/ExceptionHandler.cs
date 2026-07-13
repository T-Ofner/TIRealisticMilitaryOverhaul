using System;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002D0 RID: 720
	internal sealed class ExceptionHandler
	{
		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06001235 RID: 4661 RVA: 0x0003A3E6 File Offset: 0x000385E6
		// (set) Token: 0x06001236 RID: 4662 RVA: 0x0003A3EE File Offset: 0x000385EE
		public Instruction TryStart
		{
			get
			{
				return this.try_start;
			}
			set
			{
				this.try_start = value;
			}
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06001237 RID: 4663 RVA: 0x0003A3F7 File Offset: 0x000385F7
		// (set) Token: 0x06001238 RID: 4664 RVA: 0x0003A3FF File Offset: 0x000385FF
		public Instruction TryEnd
		{
			get
			{
				return this.try_end;
			}
			set
			{
				this.try_end = value;
			}
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06001239 RID: 4665 RVA: 0x0003A408 File Offset: 0x00038608
		// (set) Token: 0x0600123A RID: 4666 RVA: 0x0003A410 File Offset: 0x00038610
		public Instruction FilterStart
		{
			get
			{
				return this.filter_start;
			}
			set
			{
				this.filter_start = value;
			}
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x0600123B RID: 4667 RVA: 0x0003A419 File Offset: 0x00038619
		// (set) Token: 0x0600123C RID: 4668 RVA: 0x0003A421 File Offset: 0x00038621
		public Instruction HandlerStart
		{
			get
			{
				return this.handler_start;
			}
			set
			{
				this.handler_start = value;
			}
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x0600123D RID: 4669 RVA: 0x0003A42A File Offset: 0x0003862A
		// (set) Token: 0x0600123E RID: 4670 RVA: 0x0003A432 File Offset: 0x00038632
		public Instruction HandlerEnd
		{
			get
			{
				return this.handler_end;
			}
			set
			{
				this.handler_end = value;
			}
		}

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x0600123F RID: 4671 RVA: 0x0003A43B File Offset: 0x0003863B
		// (set) Token: 0x06001240 RID: 4672 RVA: 0x0003A443 File Offset: 0x00038643
		public TypeReference CatchType
		{
			get
			{
				return this.catch_type;
			}
			set
			{
				this.catch_type = value;
			}
		}

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06001241 RID: 4673 RVA: 0x0003A44C File Offset: 0x0003864C
		// (set) Token: 0x06001242 RID: 4674 RVA: 0x0003A454 File Offset: 0x00038654
		public ExceptionHandlerType HandlerType
		{
			get
			{
				return this.handler_type;
			}
			set
			{
				this.handler_type = value;
			}
		}

		// Token: 0x06001243 RID: 4675 RVA: 0x0003A45D File Offset: 0x0003865D
		public ExceptionHandler(ExceptionHandlerType handlerType)
		{
			this.handler_type = handlerType;
		}

		// Token: 0x0400080D RID: 2061
		private Instruction try_start;

		// Token: 0x0400080E RID: 2062
		private Instruction try_end;

		// Token: 0x0400080F RID: 2063
		private Instruction filter_start;

		// Token: 0x04000810 RID: 2064
		private Instruction handler_start;

		// Token: 0x04000811 RID: 2065
		private Instruction handler_end;

		// Token: 0x04000812 RID: 2066
		private TypeReference catch_type;

		// Token: 0x04000813 RID: 2067
		private ExceptionHandlerType handler_type;
	}
}
