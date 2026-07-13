using System;

namespace System.Text
{
	// Token: 0x02000267 RID: 615
	[Serializable]
	internal sealed class InternalDecoderBestFitFallback : DecoderFallback
	{
		// Token: 0x06001C4C RID: 7244 RVA: 0x0006AF1B File Offset: 0x0006911B
		internal InternalDecoderBestFitFallback(Encoding encoding)
		{
			this.encoding = encoding;
			this.bIsMicrosoftBestFitFallback = true;
		}

		// Token: 0x06001C4D RID: 7245 RVA: 0x0006AF39 File Offset: 0x00069139
		public override DecoderFallbackBuffer CreateFallbackBuffer()
		{
			return new InternalDecoderBestFitFallbackBuffer(this);
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06001C4E RID: 7246 RVA: 0x00003B29 File Offset: 0x00001D29
		public override int MaxCharCount
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06001C4F RID: 7247 RVA: 0x0006AF44 File Offset: 0x00069144
		public override bool Equals(object value)
		{
			InternalDecoderBestFitFallback internalDecoderBestFitFallback = value as InternalDecoderBestFitFallback;
			return internalDecoderBestFitFallback != null && this.encoding.CodePage == internalDecoderBestFitFallback.encoding.CodePage;
		}

		// Token: 0x06001C50 RID: 7248 RVA: 0x0006AF75 File Offset: 0x00069175
		public override int GetHashCode()
		{
			return this.encoding.CodePage;
		}

		// Token: 0x04000FC2 RID: 4034
		internal Encoding encoding;

		// Token: 0x04000FC3 RID: 4035
		internal char[] arrayBestFit;

		// Token: 0x04000FC4 RID: 4036
		internal char cReplacement = '?';
	}
}
