using System;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002EF RID: 751
	internal struct VariableIndex
	{
		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06001335 RID: 4917 RVA: 0x0003DBE4 File Offset: 0x0003BDE4
		public int Index
		{
			get
			{
				if (this.variable != null)
				{
					return this.variable.Index;
				}
				if (this.index != null)
				{
					return this.index.Value;
				}
				throw new NotSupportedException();
			}
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06001336 RID: 4918 RVA: 0x0003DC18 File Offset: 0x0003BE18
		internal bool IsResolved
		{
			get
			{
				return this.variable != null;
			}
		}

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06001337 RID: 4919 RVA: 0x0003DC23 File Offset: 0x0003BE23
		internal VariableDefinition ResolvedVariable
		{
			get
			{
				return this.variable;
			}
		}

		// Token: 0x06001338 RID: 4920 RVA: 0x0003DC2B File Offset: 0x0003BE2B
		public VariableIndex(VariableDefinition variable)
		{
			if (variable == null)
			{
				throw new ArgumentNullException("variable");
			}
			this.variable = variable;
			this.index = null;
		}

		// Token: 0x06001339 RID: 4921 RVA: 0x0003DC4E File Offset: 0x0003BE4E
		public VariableIndex(int index)
		{
			this.variable = null;
			this.index = new int?(index);
		}

		// Token: 0x0400098E RID: 2446
		private readonly VariableDefinition variable;

		// Token: 0x0400098F RID: 2447
		private readonly int? index;
	}
}
