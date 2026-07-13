using System;

namespace System.Text
{
	// Token: 0x02000274 RID: 628
	[Serializable]
	public sealed class EncoderExceptionFallback : EncoderFallback
	{
		// Token: 0x06001CB8 RID: 7352 RVA: 0x0006C47B File Offset: 0x0006A67B
		public override EncoderFallbackBuffer CreateFallbackBuffer()
		{
			return new EncoderExceptionFallbackBuffer();
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06001CB9 RID: 7353 RVA: 0x00015ED5 File Offset: 0x000140D5
		public override int MaxCharCount
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06001CBA RID: 7354 RVA: 0x0006C482 File Offset: 0x0006A682
		public override bool Equals(object value)
		{
			return value is EncoderExceptionFallback;
		}

		// Token: 0x06001CBB RID: 7355 RVA: 0x0006C48F File Offset: 0x0006A68F
		public override int GetHashCode()
		{
			return 654;
		}
	}
}
