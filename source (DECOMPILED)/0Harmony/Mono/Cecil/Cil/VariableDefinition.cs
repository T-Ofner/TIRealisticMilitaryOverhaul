using System;

namespace Mono.Cecil.Cil
{
	// Token: 0x0200030B RID: 779
	internal sealed class VariableDefinition : VariableReference
	{
		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x060013BC RID: 5052 RVA: 0x0003EAA9 File Offset: 0x0003CCA9
		public bool IsPinned
		{
			get
			{
				return this.variable_type.IsPinned;
			}
		}

		// Token: 0x060013BD RID: 5053 RVA: 0x0003EAB6 File Offset: 0x0003CCB6
		public VariableDefinition(TypeReference variableType)
			: base(variableType)
		{
		}

		// Token: 0x060013BE RID: 5054 RVA: 0x000190F4 File Offset: 0x000172F4
		public override VariableDefinition Resolve()
		{
			return this;
		}
	}
}
