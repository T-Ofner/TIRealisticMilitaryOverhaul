using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x0200066D RID: 1645
	[ComVisible(true)]
	public abstract class MaskGenerationMethod
	{
		// Token: 0x060046B1 RID: 18097
		[ComVisible(true)]
		public abstract byte[] GenerateMask(byte[] rgbSeed, int cbReturn);
	}
}
