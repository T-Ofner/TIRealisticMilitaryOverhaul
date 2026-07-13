using System;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x020003E2 RID: 994
	[UsedByNativeCode]
	public struct PlatformKeywordSet
	{
		// Token: 0x0600222D RID: 8749 RVA: 0x00039E34 File Offset: 0x00038034
		private ulong ComputeKeywordMask(BuiltinShaderDefine define)
		{
			return (ulong)(1L << (int)((define % (BuiltinShaderDefine)64) & BuiltinShaderDefine.SHADER_API_GLES30));
		}

		// Token: 0x0600222E RID: 8750 RVA: 0x00039E50 File Offset: 0x00038050
		public bool IsEnabled(BuiltinShaderDefine define)
		{
			return (this.m_Bits & this.ComputeKeywordMask(define)) > 0UL;
		}

		// Token: 0x0600222F RID: 8751 RVA: 0x00039E74 File Offset: 0x00038074
		public void Enable(BuiltinShaderDefine define)
		{
			this.m_Bits |= this.ComputeKeywordMask(define);
		}

		// Token: 0x06002230 RID: 8752 RVA: 0x00039E8B File Offset: 0x0003808B
		public void Disable(BuiltinShaderDefine define)
		{
			this.m_Bits &= ~this.ComputeKeywordMask(define);
		}

		// Token: 0x04000CAE RID: 3246
		private const int k_SizeInBits = 64;

		// Token: 0x04000CAF RID: 3247
		internal ulong m_Bits;
	}
}
