using System;

namespace Mono.CompilerServices.SymbolWriter
{
	// Token: 0x02000322 RID: 802
	internal struct ScopeVariable
	{
		// Token: 0x06001417 RID: 5143 RVA: 0x0004009B File Offset: 0x0003E29B
		public ScopeVariable(int scope, int index)
		{
			this.Scope = scope;
			this.Index = index;
		}

		// Token: 0x06001418 RID: 5144 RVA: 0x000400AB File Offset: 0x0003E2AB
		internal ScopeVariable(MyBinaryReader reader)
		{
			this.Scope = reader.ReadLeb128();
			this.Index = reader.ReadLeb128();
		}

		// Token: 0x06001419 RID: 5145 RVA: 0x000400C5 File Offset: 0x0003E2C5
		internal void Write(MyBinaryWriter bw)
		{
			bw.WriteLeb128(this.Scope);
			bw.WriteLeb128(this.Index);
		}

		// Token: 0x0600141A RID: 5146 RVA: 0x000400DF File Offset: 0x0003E2DF
		public override string ToString()
		{
			return string.Format("[ScopeVariable {0}:{1}]", this.Scope, this.Index);
		}

		// Token: 0x04000A2F RID: 2607
		public readonly int Scope;

		// Token: 0x04000A30 RID: 2608
		public readonly int Index;
	}
}
