using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007EE RID: 2030
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapYearMonth : ISoapXsd
	{
		// Token: 0x06005181 RID: 20865 RVA: 0x00002111 File Offset: 0x00000311
		public SoapYearMonth()
		{
		}

		// Token: 0x06005182 RID: 20866 RVA: 0x00120ED9 File Offset: 0x0011F0D9
		public SoapYearMonth(DateTime value)
		{
			this._value = value;
		}

		// Token: 0x06005183 RID: 20867 RVA: 0x00120EE8 File Offset: 0x0011F0E8
		public SoapYearMonth(DateTime value, int sign)
		{
			this._value = value;
			this._sign = sign;
		}

		// Token: 0x17000DD7 RID: 3543
		// (get) Token: 0x06005184 RID: 20868 RVA: 0x00120EFE File Offset: 0x0011F0FE
		// (set) Token: 0x06005185 RID: 20869 RVA: 0x00120F06 File Offset: 0x0011F106
		public int Sign
		{
			get
			{
				return this._sign;
			}
			set
			{
				this._sign = value;
			}
		}

		// Token: 0x17000DD8 RID: 3544
		// (get) Token: 0x06005186 RID: 20870 RVA: 0x00120F0F File Offset: 0x0011F10F
		// (set) Token: 0x06005187 RID: 20871 RVA: 0x00120F17 File Offset: 0x0011F117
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

		// Token: 0x17000DD9 RID: 3545
		// (get) Token: 0x06005188 RID: 20872 RVA: 0x00120F20 File Offset: 0x0011F120
		public static string XsdType
		{
			get
			{
				return "gYearMonth";
			}
		}

		// Token: 0x06005189 RID: 20873 RVA: 0x00120F27 File Offset: 0x0011F127
		public string GetXsdType()
		{
			return SoapYearMonth.XsdType;
		}

		// Token: 0x0600518A RID: 20874 RVA: 0x00120F30 File Offset: 0x0011F130
		public static SoapYearMonth Parse(string value)
		{
			SoapYearMonth soapYearMonth = new SoapYearMonth(DateTime.ParseExact(value, SoapYearMonth._datetimeFormats, null, DateTimeStyles.None));
			if (value.StartsWith("-"))
			{
				soapYearMonth.Sign = -1;
			}
			else
			{
				soapYearMonth.Sign = 0;
			}
			return soapYearMonth;
		}

		// Token: 0x0600518B RID: 20875 RVA: 0x00120F6E File Offset: 0x0011F16E
		public override string ToString()
		{
			if (this._sign >= 0)
			{
				return this._value.ToString("yyyy-MM", CultureInfo.InvariantCulture);
			}
			return this._value.ToString("'-'yyyy-MM", CultureInfo.InvariantCulture);
		}

		// Token: 0x04002AC0 RID: 10944
		private static readonly string[] _datetimeFormats = new string[] { "yyyy-MM", "'+'yyyy-MM", "'-'yyyy-MM", "yyyy-MMzzz", "'+'yyyy-MMzzz", "'-'yyyy-MMzzz" };

		// Token: 0x04002AC1 RID: 10945
		private int _sign;

		// Token: 0x04002AC2 RID: 10946
		private DateTime _value;
	}
}
