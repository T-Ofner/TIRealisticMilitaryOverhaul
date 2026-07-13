using System;

namespace Mono.CompilerServices.SymbolWriter
{
	// Token: 0x02000321 RID: 801
	internal struct CapturedScope
	{
		// Token: 0x06001413 RID: 5139 RVA: 0x0004003A File Offset: 0x0003E23A
		public CapturedScope(int scope, string captured_name)
		{
			this.Scope = scope;
			this.CapturedName = captured_name;
		}

		// Token: 0x06001414 RID: 5140 RVA: 0x0004004A File Offset: 0x0003E24A
		internal CapturedScope(MyBinaryReader reader)
		{
			this.Scope = reader.ReadLeb128();
			this.CapturedName = reader.ReadString();
		}

		// Token: 0x06001415 RID: 5141 RVA: 0x00040064 File Offset: 0x0003E264
		internal void Write(MyBinaryWriter bw)
		{
			bw.WriteLeb128(this.Scope);
			bw.Write(this.CapturedName);
		}

		// Token: 0x06001416 RID: 5142 RVA: 0x0004007E File Offset: 0x0003E27E
		public override string ToString()
		{
			return string.Format("[CapturedScope {0}:{1}]", this.Scope, this.CapturedName);
		}

		// Token: 0x04000A2D RID: 2605
		public readonly int Scope;

		// Token: 0x04000A2E RID: 2606
		public readonly string CapturedName;
	}
}
