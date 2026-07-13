using System;
using System.Globalization;

namespace System.Text
{
	// Token: 0x0200026A RID: 618
	public sealed class DecoderExceptionFallbackBuffer : DecoderFallbackBuffer
	{
		// Token: 0x06001C5F RID: 7263 RVA: 0x0006B202 File Offset: 0x00069402
		public override bool Fallback(byte[] bytesUnknown, int index)
		{
			this.Throw(bytesUnknown, index);
			return true;
		}

		// Token: 0x06001C60 RID: 7264 RVA: 0x00015ED5 File Offset: 0x000140D5
		public override char GetNextChar()
		{
			return '\0';
		}

		// Token: 0x06001C61 RID: 7265 RVA: 0x00015ED5 File Offset: 0x000140D5
		public override bool MovePrevious()
		{
			return false;
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06001C62 RID: 7266 RVA: 0x00015ED5 File Offset: 0x000140D5
		public override int Remaining
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06001C63 RID: 7267 RVA: 0x0006B210 File Offset: 0x00069410
		private void Throw(byte[] bytesUnknown, int index)
		{
			StringBuilder stringBuilder = new StringBuilder(bytesUnknown.Length * 3);
			int num = 0;
			while (num < bytesUnknown.Length && num < 20)
			{
				stringBuilder.Append("[");
				stringBuilder.Append(bytesUnknown[num].ToString("X2", CultureInfo.InvariantCulture));
				stringBuilder.Append("]");
				num++;
			}
			if (num == 20)
			{
				stringBuilder.Append(" ...");
			}
			throw new DecoderFallbackException(Environment.GetResourceString("Unable to translate bytes {0} at index {1} from specified code page to Unicode.", new object[] { stringBuilder, index }), bytesUnknown, index);
		}
	}
}
