using System;
using System.Runtime.InteropServices;
using Mono.Security.Cryptography;

namespace System.Security.Cryptography
{
	// Token: 0x02000670 RID: 1648
	[ComVisible(true)]
	public class PKCS1MaskGenerationMethod : MaskGenerationMethod
	{
		// Token: 0x060046CB RID: 18123 RVA: 0x000F9263 File Offset: 0x000F7463
		public PKCS1MaskGenerationMethod()
		{
			this.HashNameValue = "SHA1";
		}

		// Token: 0x17000BF7 RID: 3063
		// (get) Token: 0x060046CC RID: 18124 RVA: 0x000F9276 File Offset: 0x000F7476
		// (set) Token: 0x060046CD RID: 18125 RVA: 0x000F927E File Offset: 0x000F747E
		public string HashName
		{
			get
			{
				return this.HashNameValue;
			}
			set
			{
				this.HashNameValue = value;
				if (this.HashNameValue == null)
				{
					this.HashNameValue = "SHA1";
				}
			}
		}

		// Token: 0x060046CE RID: 18126 RVA: 0x000F929A File Offset: 0x000F749A
		public override byte[] GenerateMask(byte[] rgbSeed, int cbReturn)
		{
			return PKCS1.MGF1(HashAlgorithm.Create(this.HashNameValue), rgbSeed, cbReturn);
		}

		// Token: 0x04002466 RID: 9318
		private string HashNameValue;
	}
}
