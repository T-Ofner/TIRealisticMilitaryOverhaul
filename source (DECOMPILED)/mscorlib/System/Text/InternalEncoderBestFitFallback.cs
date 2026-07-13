using System;

namespace System.Text
{
	// Token: 0x02000272 RID: 626
	[Serializable]
	internal class InternalEncoderBestFitFallback : EncoderFallback
	{
		// Token: 0x06001CA9 RID: 7337 RVA: 0x0006C163 File Offset: 0x0006A363
		internal InternalEncoderBestFitFallback(Encoding encoding)
		{
			this.encoding = encoding;
			this.bIsMicrosoftBestFitFallback = true;
		}

		// Token: 0x06001CAA RID: 7338 RVA: 0x0006C179 File Offset: 0x0006A379
		public override EncoderFallbackBuffer CreateFallbackBuffer()
		{
			return new InternalEncoderBestFitFallbackBuffer(this);
		}

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06001CAB RID: 7339 RVA: 0x00003B29 File Offset: 0x00001D29
		public override int MaxCharCount
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06001CAC RID: 7340 RVA: 0x0006C184 File Offset: 0x0006A384
		public override bool Equals(object value)
		{
			InternalEncoderBestFitFallback internalEncoderBestFitFallback = value as InternalEncoderBestFitFallback;
			return internalEncoderBestFitFallback != null && this.encoding.CodePage == internalEncoderBestFitFallback.encoding.CodePage;
		}

		// Token: 0x06001CAD RID: 7341 RVA: 0x0006C1B5 File Offset: 0x0006A3B5
		public override int GetHashCode()
		{
			return this.encoding.CodePage;
		}

		// Token: 0x04000FDC RID: 4060
		internal Encoding encoding;

		// Token: 0x04000FDD RID: 4061
		internal char[] arrayBestFit;
	}
}
