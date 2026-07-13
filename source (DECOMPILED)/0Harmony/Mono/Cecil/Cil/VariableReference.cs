using System;

namespace Mono.Cecil.Cil
{
	// Token: 0x0200030C RID: 780
	internal abstract class VariableReference
	{
		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x060013BF RID: 5055 RVA: 0x0003EABF File Offset: 0x0003CCBF
		// (set) Token: 0x060013C0 RID: 5056 RVA: 0x0003EAC7 File Offset: 0x0003CCC7
		public TypeReference VariableType
		{
			get
			{
				return this.variable_type;
			}
			set
			{
				this.variable_type = value;
			}
		}

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x060013C1 RID: 5057 RVA: 0x0003EAD0 File Offset: 0x0003CCD0
		public int Index
		{
			get
			{
				return this.index;
			}
		}

		// Token: 0x060013C2 RID: 5058 RVA: 0x0003EAD8 File Offset: 0x0003CCD8
		internal VariableReference(TypeReference variable_type)
		{
			this.variable_type = variable_type;
		}

		// Token: 0x060013C3 RID: 5059
		public abstract VariableDefinition Resolve();

		// Token: 0x060013C4 RID: 5060 RVA: 0x0003EAEE File Offset: 0x0003CCEE
		public override string ToString()
		{
			if (this.index >= 0)
			{
				return "V_" + this.index.ToString();
			}
			return string.Empty;
		}

		// Token: 0x040009D8 RID: 2520
		internal int index = -1;

		// Token: 0x040009D9 RID: 2521
		protected TypeReference variable_type;
	}
}
