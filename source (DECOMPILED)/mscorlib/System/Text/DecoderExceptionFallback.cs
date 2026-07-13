using System;

namespace System.Text
{
	// Token: 0x02000269 RID: 617
	[Serializable]
	public sealed class DecoderExceptionFallback : DecoderFallback
	{
		// Token: 0x06001C5B RID: 7259 RVA: 0x0006B1E7 File Offset: 0x000693E7
		public override DecoderFallbackBuffer CreateFallbackBuffer()
		{
			return new DecoderExceptionFallbackBuffer();
		}

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06001C5C RID: 7260 RVA: 0x00015ED5 File Offset: 0x000140D5
		public override int MaxCharCount
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06001C5D RID: 7261 RVA: 0x0006B1EE File Offset: 0x000693EE
		public override bool Equals(object value)
		{
			return value is DecoderExceptionFallback;
		}

		// Token: 0x06001C5E RID: 7262 RVA: 0x0006B1FB File Offset: 0x000693FB
		public override int GetHashCode()
		{
			return 879;
		}
	}
}
