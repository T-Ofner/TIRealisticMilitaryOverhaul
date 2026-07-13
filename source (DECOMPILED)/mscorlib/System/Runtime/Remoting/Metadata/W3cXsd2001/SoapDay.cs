using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007D3 RID: 2003
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapDay : ISoapXsd
	{
		// Token: 0x060050A1 RID: 20641 RVA: 0x00002111 File Offset: 0x00000311
		public SoapDay()
		{
		}

		// Token: 0x060050A2 RID: 20642 RVA: 0x0011FFF8 File Offset: 0x0011E1F8
		public SoapDay(DateTime value)
		{
			this._value = value;
		}

		// Token: 0x17000DA1 RID: 3489
		// (get) Token: 0x060050A3 RID: 20643 RVA: 0x00120007 File Offset: 0x0011E207
		// (set) Token: 0x060050A4 RID: 20644 RVA: 0x0012000F File Offset: 0x0011E20F
		public DateTime Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
			}
		}

		// Token: 0x17000DA2 RID: 3490
		// (get) Token: 0x060050A5 RID: 20645 RVA: 0x00120018 File Offset: 0x0011E218
		public static string XsdType
		{
			get
			{
				return "gDay";
			}
		}

		// Token: 0x060050A6 RID: 20646 RVA: 0x0012001F File Offset: 0x0011E21F
		public string GetXsdType()
		{
			return SoapDay.XsdType;
		}

		// Token: 0x060050A7 RID: 20647 RVA: 0x00120026 File Offset: 0x0011E226
		public static SoapDay Parse(string value)
		{
			return new SoapDay(DateTime.ParseExact(value, SoapDay._datetimeFormats, null, DateTimeStyles.None));
		}

		// Token: 0x060050A8 RID: 20648 RVA: 0x0012003A File Offset: 0x0011E23A
		public override string ToString()
		{
			return this._value.ToString("---dd", CultureInfo.InvariantCulture);
		}

		// Token: 0x04002A9E RID: 10910
		private static readonly string[] _datetimeFormats = new string[] { "---dd", "---ddzzz" };

		// Token: 0x04002A9F RID: 10911
		private DateTime _value;
	}
}
