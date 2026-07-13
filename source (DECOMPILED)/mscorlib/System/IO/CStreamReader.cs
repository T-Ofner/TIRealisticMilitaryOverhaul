using System;
using System.Runtime.InteropServices;
using System.Text;

namespace System.IO
{
	// Token: 0x020003E6 RID: 998
	internal class CStreamReader : StreamReader
	{
		// Token: 0x06002EF7 RID: 12023 RVA: 0x000A82B8 File Offset: 0x000A64B8
		public CStreamReader(Stream stream, Encoding encoding)
			: base(stream, encoding)
		{
			this.driver = (TermInfoDriver)ConsoleDriver.driver;
		}

		// Token: 0x06002EF8 RID: 12024 RVA: 0x000A82D4 File Offset: 0x000A64D4
		public override int Peek()
		{
			try
			{
				return base.Peek();
			}
			catch (IOException)
			{
			}
			return -1;
		}

		// Token: 0x06002EF9 RID: 12025 RVA: 0x000A8300 File Offset: 0x000A6500
		public override int Read()
		{
			try
			{
				return (int)Console.ReadKey().KeyChar;
			}
			catch (IOException)
			{
			}
			return -1;
		}

		// Token: 0x06002EFA RID: 12026 RVA: 0x000A8334 File Offset: 0x000A6534
		public override int Read([In] [Out] char[] dest, int index, int count)
		{
			if (dest == null)
			{
				throw new ArgumentNullException("dest");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index", "< 0");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count", "< 0");
			}
			if (index > dest.Length - count)
			{
				throw new ArgumentException("index + count > dest.Length");
			}
			try
			{
				return this.driver.Read(dest, index, count);
			}
			catch (IOException)
			{
			}
			return 0;
		}

		// Token: 0x06002EFB RID: 12027 RVA: 0x000A83B4 File Offset: 0x000A65B4
		public override string ReadLine()
		{
			try
			{
				return this.driver.ReadLine();
			}
			catch (IOException)
			{
			}
			return null;
		}

		// Token: 0x06002EFC RID: 12028 RVA: 0x000A83E8 File Offset: 0x000A65E8
		public override string ReadToEnd()
		{
			try
			{
				return this.driver.ReadToEnd();
			}
			catch (IOException)
			{
			}
			return null;
		}

		// Token: 0x04001855 RID: 6229
		private TermInfoDriver driver;
	}
}
