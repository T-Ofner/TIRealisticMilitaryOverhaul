using System;

namespace Iced.Intel
{
	// Token: 0x0200062E RID: 1582
	internal enum OpKind
	{
		// Token: 0x04003241 RID: 12865
		Register,
		// Token: 0x04003242 RID: 12866
		NearBranch16,
		// Token: 0x04003243 RID: 12867
		NearBranch32,
		// Token: 0x04003244 RID: 12868
		NearBranch64,
		// Token: 0x04003245 RID: 12869
		FarBranch16,
		// Token: 0x04003246 RID: 12870
		FarBranch32,
		// Token: 0x04003247 RID: 12871
		Immediate8,
		// Token: 0x04003248 RID: 12872
		Immediate8_2nd,
		// Token: 0x04003249 RID: 12873
		Immediate16,
		// Token: 0x0400324A RID: 12874
		Immediate32,
		// Token: 0x0400324B RID: 12875
		Immediate64,
		// Token: 0x0400324C RID: 12876
		Immediate8to16,
		// Token: 0x0400324D RID: 12877
		Immediate8to32,
		// Token: 0x0400324E RID: 12878
		Immediate8to64,
		// Token: 0x0400324F RID: 12879
		Immediate32to64,
		// Token: 0x04003250 RID: 12880
		MemorySegSI,
		// Token: 0x04003251 RID: 12881
		MemorySegESI,
		// Token: 0x04003252 RID: 12882
		MemorySegRSI,
		// Token: 0x04003253 RID: 12883
		MemorySegDI,
		// Token: 0x04003254 RID: 12884
		MemorySegEDI,
		// Token: 0x04003255 RID: 12885
		MemorySegRDI,
		// Token: 0x04003256 RID: 12886
		MemoryESDI,
		// Token: 0x04003257 RID: 12887
		MemoryESEDI,
		// Token: 0x04003258 RID: 12888
		MemoryESRDI,
		// Token: 0x04003259 RID: 12889
		Memory
	}
}
