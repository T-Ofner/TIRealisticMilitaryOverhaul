using System;
using System.Runtime.Serialization;

namespace System.Text
{
	// Token: 0x0200026B RID: 619
	[Serializable]
	public sealed class DecoderFallbackException : ArgumentException
	{
		// Token: 0x06001C65 RID: 7269 RVA: 0x0006B2AD File Offset: 0x000694AD
		public DecoderFallbackException()
			: base(Environment.GetResourceString("Value does not fall within the expected range."))
		{
			base.SetErrorCode(-2147024809);
		}

		// Token: 0x06001C66 RID: 7270 RVA: 0x0006B2CA File Offset: 0x000694CA
		public DecoderFallbackException(string message)
			: base(message)
		{
			base.SetErrorCode(-2147024809);
		}

		// Token: 0x06001C67 RID: 7271 RVA: 0x0006B2DE File Offset: 0x000694DE
		public DecoderFallbackException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2147024809);
		}

		// Token: 0x06001C68 RID: 7272 RVA: 0x00032A15 File Offset: 0x00030C15
		internal DecoderFallbackException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x06001C69 RID: 7273 RVA: 0x0006B2F3 File Offset: 0x000694F3
		public DecoderFallbackException(string message, byte[] bytesUnknown, int index)
			: base(message)
		{
			this.bytesUnknown = bytesUnknown;
			this.index = index;
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06001C6A RID: 7274 RVA: 0x0006B30A File Offset: 0x0006950A
		public byte[] BytesUnknown
		{
			get
			{
				return this.bytesUnknown;
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06001C6B RID: 7275 RVA: 0x0006B312 File Offset: 0x00069512
		public int Index
		{
			get
			{
				return this.index;
			}
		}

		// Token: 0x04000FCA RID: 4042
		private byte[] bytesUnknown;

		// Token: 0x04000FCB RID: 4043
		private int index;
	}
}
