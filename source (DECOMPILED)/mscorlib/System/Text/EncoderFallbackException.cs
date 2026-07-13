using System;
using System.Runtime.Serialization;

namespace System.Text
{
	// Token: 0x02000276 RID: 630
	[Serializable]
	public sealed class EncoderFallbackException : ArgumentException
	{
		// Token: 0x06001CC2 RID: 7362 RVA: 0x0006B2AD File Offset: 0x000694AD
		public EncoderFallbackException()
			: base(Environment.GetResourceString("Value does not fall within the expected range."))
		{
			base.SetErrorCode(-2147024809);
		}

		// Token: 0x06001CC3 RID: 7363 RVA: 0x0006B2CA File Offset: 0x000694CA
		public EncoderFallbackException(string message)
			: base(message)
		{
			base.SetErrorCode(-2147024809);
		}

		// Token: 0x06001CC4 RID: 7364 RVA: 0x0006B2DE File Offset: 0x000694DE
		public EncoderFallbackException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2147024809);
		}

		// Token: 0x06001CC5 RID: 7365 RVA: 0x00032A15 File Offset: 0x00030C15
		internal EncoderFallbackException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x06001CC6 RID: 7366 RVA: 0x0006C585 File Offset: 0x0006A785
		internal EncoderFallbackException(string message, char charUnknown, int index)
			: base(message)
		{
			this.charUnknown = charUnknown;
			this.index = index;
		}

		// Token: 0x06001CC7 RID: 7367 RVA: 0x0006C59C File Offset: 0x0006A79C
		internal EncoderFallbackException(string message, char charUnknownHigh, char charUnknownLow, int index)
			: base(message)
		{
			if (!char.IsHighSurrogate(charUnknownHigh))
			{
				throw new ArgumentOutOfRangeException("charUnknownHigh", Environment.GetResourceString("Valid values are between {0} and {1}, inclusive.", new object[] { 55296, 56319 }));
			}
			if (!char.IsLowSurrogate(charUnknownLow))
			{
				throw new ArgumentOutOfRangeException("charUnknownLow", Environment.GetResourceString("Valid values are between {0} and {1}, inclusive.", new object[] { 56320, 57343 }));
			}
			this.charUnknownHigh = charUnknownHigh;
			this.charUnknownLow = charUnknownLow;
			this.index = index;
		}

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06001CC8 RID: 7368 RVA: 0x0006C640 File Offset: 0x0006A840
		public char CharUnknown
		{
			get
			{
				return this.charUnknown;
			}
		}

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06001CC9 RID: 7369 RVA: 0x0006C648 File Offset: 0x0006A848
		public char CharUnknownHigh
		{
			get
			{
				return this.charUnknownHigh;
			}
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06001CCA RID: 7370 RVA: 0x0006C650 File Offset: 0x0006A850
		public char CharUnknownLow
		{
			get
			{
				return this.charUnknownLow;
			}
		}

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06001CCB RID: 7371 RVA: 0x0006C658 File Offset: 0x0006A858
		public int Index
		{
			get
			{
				return this.index;
			}
		}

		// Token: 0x06001CCC RID: 7372 RVA: 0x0006C660 File Offset: 0x0006A860
		public bool IsUnknownSurrogate()
		{
			return this.charUnknownHigh > '\0';
		}

		// Token: 0x04000FE3 RID: 4067
		private char charUnknown;

		// Token: 0x04000FE4 RID: 4068
		private char charUnknownHigh;

		// Token: 0x04000FE5 RID: 4069
		private char charUnknownLow;

		// Token: 0x04000FE6 RID: 4070
		private int index;
	}
}
