using System;
using System.Security;

namespace System.Text
{
	// Token: 0x02000270 RID: 624
	public sealed class DecoderReplacementFallbackBuffer : DecoderFallbackBuffer
	{
		// Token: 0x06001C95 RID: 7317 RVA: 0x0006BC23 File Offset: 0x00069E23
		public DecoderReplacementFallbackBuffer(DecoderReplacementFallback fallback)
		{
			this.strDefault = fallback.DefaultString;
		}

		// Token: 0x06001C96 RID: 7318 RVA: 0x0006BC45 File Offset: 0x00069E45
		public override bool Fallback(byte[] bytesUnknown, int index)
		{
			if (this.fallbackCount >= 1)
			{
				base.ThrowLastBytesRecursive(bytesUnknown);
			}
			if (this.strDefault.Length == 0)
			{
				return false;
			}
			this.fallbackCount = this.strDefault.Length;
			this.fallbackIndex = -1;
			return true;
		}

		// Token: 0x06001C97 RID: 7319 RVA: 0x0006BC80 File Offset: 0x00069E80
		public override char GetNextChar()
		{
			this.fallbackCount--;
			this.fallbackIndex++;
			if (this.fallbackCount < 0)
			{
				return '\0';
			}
			if (this.fallbackCount == 2147483647)
			{
				this.fallbackCount = -1;
				return '\0';
			}
			return this.strDefault[this.fallbackIndex];
		}

		// Token: 0x06001C98 RID: 7320 RVA: 0x0006BCDB File Offset: 0x00069EDB
		public override bool MovePrevious()
		{
			if (this.fallbackCount >= -1 && this.fallbackIndex >= 0)
			{
				this.fallbackIndex--;
				this.fallbackCount++;
				return true;
			}
			return false;
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06001C99 RID: 7321 RVA: 0x0006BD0E File Offset: 0x00069F0E
		public override int Remaining
		{
			get
			{
				if (this.fallbackCount >= 0)
				{
					return this.fallbackCount;
				}
				return 0;
			}
		}

		// Token: 0x06001C9A RID: 7322 RVA: 0x0006BD21 File Offset: 0x00069F21
		[SecuritySafeCritical]
		public override void Reset()
		{
			this.fallbackCount = -1;
			this.fallbackIndex = -1;
			this.byteStart = null;
		}

		// Token: 0x06001C9B RID: 7323 RVA: 0x0006BD39 File Offset: 0x00069F39
		[SecurityCritical]
		internal unsafe override int InternalFallback(byte[] bytes, byte* pBytes)
		{
			return this.strDefault.Length;
		}

		// Token: 0x04000FD7 RID: 4055
		private string strDefault;

		// Token: 0x04000FD8 RID: 4056
		private int fallbackCount = -1;

		// Token: 0x04000FD9 RID: 4057
		private int fallbackIndex = -1;
	}
}
