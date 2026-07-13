using System;

namespace Mono.CompilerServices.SymbolWriter
{
	// Token: 0x0200031F RID: 799
	internal struct CapturedVariable
	{
		// Token: 0x0600140F RID: 5135 RVA: 0x0003FFB4 File Offset: 0x0003E1B4
		public CapturedVariable(string name, string captured_name, CapturedVariable.CapturedKind kind)
		{
			this.Name = name;
			this.CapturedName = captured_name;
			this.Kind = kind;
		}

		// Token: 0x06001410 RID: 5136 RVA: 0x0003FFCB File Offset: 0x0003E1CB
		internal CapturedVariable(MyBinaryReader reader)
		{
			this.Name = reader.ReadString();
			this.CapturedName = reader.ReadString();
			this.Kind = (CapturedVariable.CapturedKind)reader.ReadByte();
		}

		// Token: 0x06001411 RID: 5137 RVA: 0x0003FFF1 File Offset: 0x0003E1F1
		internal void Write(MyBinaryWriter bw)
		{
			bw.Write(this.Name);
			bw.Write(this.CapturedName);
			bw.Write((byte)this.Kind);
		}

		// Token: 0x06001412 RID: 5138 RVA: 0x00040017 File Offset: 0x0003E217
		public override string ToString()
		{
			return string.Format("[CapturedVariable {0}:{1}:{2}]", this.Name, this.CapturedName, this.Kind);
		}

		// Token: 0x04000A26 RID: 2598
		public readonly string Name;

		// Token: 0x04000A27 RID: 2599
		public readonly string CapturedName;

		// Token: 0x04000A28 RID: 2600
		public readonly CapturedVariable.CapturedKind Kind;

		// Token: 0x02000320 RID: 800
		public enum CapturedKind : byte
		{
			// Token: 0x04000A2A RID: 2602
			Local,
			// Token: 0x04000A2B RID: 2603
			Parameter,
			// Token: 0x04000A2C RID: 2604
			This
		}
	}
}
