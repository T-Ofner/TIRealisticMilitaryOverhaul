using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007D1 RID: 2001
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapDate : ISoapXsd
	{
		// Token: 0x06005090 RID: 20624 RVA: 0x00002111 File Offset: 0x00000311
		public SoapDate()
		{
		}

		// Token: 0x06005091 RID: 20625 RVA: 0x0011FDDD File Offset: 0x0011DFDD
		public SoapDate(DateTime value)
		{
			this._value = value;
		}

		// Token: 0x06005092 RID: 20626 RVA: 0x0011FDEC File Offset: 0x0011DFEC
		public SoapDate(DateTime value, int sign)
		{
			this._value = value;
			this._sign = sign;
		}

		// Token: 0x17000D9D RID: 3485
		// (get) Token: 0x06005093 RID: 20627 RVA: 0x0011FE02 File Offset: 0x0011E002
		// (set) Token: 0x06005094 RID: 20628 RVA: 0x0011FE0A File Offset: 0x0011E00A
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

		// Token: 0x17000D9E RID: 3486
		// (get) Token: 0x06005095 RID: 20629 RVA: 0x0011FE13 File Offset: 0x0011E013
		// (set) Token: 0x06005096 RID: 20630 RVA: 0x0011FE1B File Offset: 0x0011E01B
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

		// Token: 0x17000D9F RID: 3487
		// (get) Token: 0x06005097 RID: 20631 RVA: 0x0011FE24 File Offset: 0x0011E024
		public static string XsdType
		{
			get
			{
				return "date";
			}
		}

		// Token: 0x06005098 RID: 20632 RVA: 0x0011FE2B File Offset: 0x0011E02B
		public string GetXsdType()
		{
			return SoapDate.XsdType;
		}

		// Token: 0x06005099 RID: 20633 RVA: 0x0011FE34 File Offset: 0x0011E034
		public static SoapDate Parse(string value)
		{
			SoapDate soapDate = new SoapDate(DateTime.ParseExact(value, SoapDate._datetimeFormats, null, DateTimeStyles.None));
			if (value.StartsWith("-"))
			{
				soapDate.Sign = -1;
			}
			else
			{
				soapDate.Sign = 0;
			}
			return soapDate;
		}

		// Token: 0x0600509A RID: 20634 RVA: 0x0011FE72 File Offset: 0x0011E072
		public override string ToString()
		{
			if (this._sign >= 0)
			{
				return this._value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
			}
			return this._value.ToString("'-'yyyy-MM-dd", CultureInfo.InvariantCulture);
		}

		// Token: 0x04002A9A RID: 10906
		private static readonly string[] _datetimeFormats = new string[] { "yyyy-MM-dd", "'+'yyyy-MM-dd", "'-'yyyy-MM-dd", "yyyy-MM-ddzzz", "'+'yyyy-MM-ddzzz", "'-'yyyy-MM-ddzzz" };

		// Token: 0x04002A9B RID: 10907
		private int _sign;

		// Token: 0x04002A9C RID: 10908
		private DateTime _value;
	}
}
