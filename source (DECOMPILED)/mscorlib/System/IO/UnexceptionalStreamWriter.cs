using System;
using System.Text;

namespace System.IO
{
	// Token: 0x020003E5 RID: 997
	internal class UnexceptionalStreamWriter : StreamWriter
	{
		// Token: 0x06002EF1 RID: 12017 RVA: 0x000A81D0 File Offset: 0x000A63D0
		public UnexceptionalStreamWriter(Stream stream, Encoding encoding)
			: base(stream, encoding, 1024, true)
		{
		}

		// Token: 0x06002EF2 RID: 12018 RVA: 0x000A81E0 File Offset: 0x000A63E0
		public override void Flush()
		{
			try
			{
				base.Flush();
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06002EF3 RID: 12019 RVA: 0x000A8208 File Offset: 0x000A6408
		public override void Write(char[] buffer, int index, int count)
		{
			try
			{
				base.Write(buffer, index, count);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06002EF4 RID: 12020 RVA: 0x000A8234 File Offset: 0x000A6434
		public override void Write(char value)
		{
			try
			{
				base.Write(value);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06002EF5 RID: 12021 RVA: 0x000A8260 File Offset: 0x000A6460
		public override void Write(char[] value)
		{
			try
			{
				base.Write(value);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06002EF6 RID: 12022 RVA: 0x000A828C File Offset: 0x000A648C
		public override void Write(string value)
		{
			try
			{
				base.Write(value);
			}
			catch (Exception)
			{
			}
		}
	}
}
