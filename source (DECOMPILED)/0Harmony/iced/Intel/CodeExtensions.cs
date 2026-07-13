using System;

namespace Iced.Intel
{
	// Token: 0x02000600 RID: 1536
	internal static class CodeExtensions
	{
		// Token: 0x06001F92 RID: 8082 RVA: 0x00064715 File Offset: 0x00062915
		internal static bool IgnoresSegment(this Code code)
		{
			return code - Code.Lea_r16_m <= 2 || code - Code.Bndcl_bnd_rm32 <= 3 || code - Code.Bndmk_bnd_m32 <= 3;
		}

		// Token: 0x06001F93 RID: 8083 RVA: 0x00064738 File Offset: 0x00062938
		internal static bool IgnoresIndex(this Code code)
		{
			return code == Code.Bndldx_bnd_mib || code == Code.Bndstx_mib_bnd;
		}

		// Token: 0x06001F94 RID: 8084 RVA: 0x0006474D File Offset: 0x0006294D
		internal static bool IsTileStrideIndex(this Code code)
		{
			return code - Code.VEX_Tileloaddt1_tmm_sibmem <= 2;
		}
	}
}
