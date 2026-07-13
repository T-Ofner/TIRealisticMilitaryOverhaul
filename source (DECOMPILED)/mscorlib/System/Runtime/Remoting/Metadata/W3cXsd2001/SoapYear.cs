using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007ED RID: 2029
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapYear : ISoapXsd
	{
		// Token: 0x06005175 RID: 20853 RVA: 0x00002111 File Offset: 0x00000311
		public SoapYear()
		{
		}

		// Token: 0x06005176 RID: 20854 RVA: 0x00120DD3 File Offset: 0x0011EFD3
		public SoapYear(DateTime value)
		{
			this._value = value;
		}

		// Token: 0x06005177 RID: 20855 RVA: 0x00120DE2 File Offset: 0x0011EFE2
		public SoapYear(DateTime value, int sign)
		{
			this._value = value;
			this._sign = sign;
		}

		// Token: 0x17000DD4 RID: 3540
		// (get) Token: 0x06005178 RID: 20856 RVA: 0x00120DF8 File Offset: 0x0011EFF8
		// (set) Token: 0x06005179 RID: 20857 RVA: 0x00120E00 File Offset: 0x0011F000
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

		// Token: 0x17000DD5 RID: 3541
		// (get) Token: 0x0600517A RID: 20858 RVA: 0x00120E09 File Offset: 0x0011F009
		// (set) Token: 0x0600517B RID: 20859 RVA: 0x00120E11 File Offset: 0x0011F011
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

		// Token: 0x17000DD6 RID: 3542
		// (get) Token: 0x0600517C RID: 20860 RVA: 0x00120E1A File Offset: 0x0011F01A
		public static string XsdType
		{
			get
			{
				return "gYear";
			}
		}

		// Token: 0x0600517D RID: 20861 RVA: 0x00120E21 File Offset: 0x0011F021
		public string GetXsdType()
		{
			return SoapYear.XsdType;
		}

		// Token: 0x0600517E RID: 20862 RVA: 0x00120E28 File Offset: 0x0011F028
		public static SoapYear Parse(string value)
		{
			SoapYear soapYear = new SoapYear(DateTime.ParseExact(value, SoapYear._datetimeFormats, null, DateTimeStyles.None));
			if (value.StartsWith("-"))
			{
				soapYear.Sign = -1;
			}
			else
			{
				soapYear.Sign = 0;
			}
			return soapYear;
		}

		// Token: 0x0600517F RID: 20863 RVA: 0x00120E66 File Offset: 0x0011F066
		public override string ToString()
		{
			if (this._sign >= 0)
			{
				return this._value.ToString("yyyy", CultureInfo.InvariantCulture);
			}
			return this._value.ToString("'-'yyyy", CultureInfo.InvariantCulture);
		}

		// Token: 0x04002ABD RID: 10941
		private static readonly string[] _datetimeFormats = new string[] { "yyyy", "'+'yyyy", "'-'yyyy", "yyyyzzz", "'+'yyyyzzz", "'-'yyyyzzz" };

		// Token: 0x04002ABE RID: 10942
		private int _sign;

		// Token: 0x04002ABF RID: 10943
		private DateTime _value;
	}
}
