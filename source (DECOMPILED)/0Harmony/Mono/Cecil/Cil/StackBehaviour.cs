using System;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002DA RID: 730
	internal enum StackBehaviour
	{
		// Token: 0x04000853 RID: 2131
		Pop0,
		// Token: 0x04000854 RID: 2132
		Pop1,
		// Token: 0x04000855 RID: 2133
		Pop1_pop1,
		// Token: 0x04000856 RID: 2134
		Popi,
		// Token: 0x04000857 RID: 2135
		Popi_pop1,
		// Token: 0x04000858 RID: 2136
		Popi_popi,
		// Token: 0x04000859 RID: 2137
		Popi_popi8,
		// Token: 0x0400085A RID: 2138
		Popi_popi_popi,
		// Token: 0x0400085B RID: 2139
		Popi_popr4,
		// Token: 0x0400085C RID: 2140
		Popi_popr8,
		// Token: 0x0400085D RID: 2141
		Popref,
		// Token: 0x0400085E RID: 2142
		Popref_pop1,
		// Token: 0x0400085F RID: 2143
		Popref_popi,
		// Token: 0x04000860 RID: 2144
		Popref_popi_popi,
		// Token: 0x04000861 RID: 2145
		Popref_popi_popi8,
		// Token: 0x04000862 RID: 2146
		Popref_popi_popr4,
		// Token: 0x04000863 RID: 2147
		Popref_popi_popr8,
		// Token: 0x04000864 RID: 2148
		Popref_popi_popref,
		// Token: 0x04000865 RID: 2149
		PopAll,
		// Token: 0x04000866 RID: 2150
		Push0,
		// Token: 0x04000867 RID: 2151
		Push1,
		// Token: 0x04000868 RID: 2152
		Push1_push1,
		// Token: 0x04000869 RID: 2153
		Pushi,
		// Token: 0x0400086A RID: 2154
		Pushi8,
		// Token: 0x0400086B RID: 2155
		Pushr4,
		// Token: 0x0400086C RID: 2156
		Pushr8,
		// Token: 0x0400086D RID: 2157
		Pushref,
		// Token: 0x0400086E RID: 2158
		Varpop,
		// Token: 0x0400086F RID: 2159
		Varpush
	}
}
