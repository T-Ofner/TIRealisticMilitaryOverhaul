using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Iced.Intel
{
	// Token: 0x02000622 RID: 1570
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class InstructionListDebugView
	{
		// Token: 0x060021DC RID: 8668 RVA: 0x0006DF66 File Offset: 0x0006C166
		public InstructionListDebugView(InstructionList list)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			this.list = list;
		}

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x060021DD RID: 8669 RVA: 0x0006DF84 File Offset: 0x0006C184
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public Instruction[] Items
		{
			get
			{
				return this.list.ToArray();
			}
		}

		// Token: 0x04002A21 RID: 10785
		private readonly InstructionList list;
	}
}
