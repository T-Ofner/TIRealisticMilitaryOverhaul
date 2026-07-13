using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Mono.Cecil.Cil;

namespace MonoMod.Cil
{
	// Token: 0x02000847 RID: 2119
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class ILLabel
	{
		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x0600297C RID: 10620 RVA: 0x0008B33F File Offset: 0x0008953F
		// (set) Token: 0x0600297D RID: 10621 RVA: 0x0008B347 File Offset: 0x00089547
		[Nullable(2)]
		public Instruction Target
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x0600297E RID: 10622 RVA: 0x0008B350 File Offset: 0x00089550
		public IEnumerable<Instruction> Branches
		{
			get
			{
				return this.Context.Instrs.Where<Instruction>((Instruction i) => i.Operand == this);
			}
		}

		// Token: 0x0600297F RID: 10623 RVA: 0x0008B36E File Offset: 0x0008956E
		internal ILLabel(ILContext context)
		{
			this.Context = context;
			this.Context._Labels.Add(this);
		}

		// Token: 0x06002980 RID: 10624 RVA: 0x0008B38E File Offset: 0x0008958E
		internal ILLabel(ILContext context, [Nullable(2)] Instruction target)
			: this(context)
		{
			this.Target = target;
		}

		// Token: 0x0400397B RID: 14715
		private readonly ILContext Context;
	}
}
