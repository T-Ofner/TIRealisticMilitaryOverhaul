using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007DF RID: 2015
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapMonthDay : ISoapXsd
	{
		// Token: 0x060050FD RID: 20733 RVA: 0x00002111 File Offset: 0x00000311
		public SoapMonthDay()
		{
		}

		// Token: 0x060050FE RID: 20734 RVA: 0x001207CB File Offset: 0x0011E9CB
		public SoapMonthDay(DateTime value)
		{
			this._value = value;
		}

		// Token: 0x17000DB6 RID: 3510
		// (get) Token: 0x060050FF RID: 20735 RVA: 0x001207DA File Offset: 0x0011E9DA
		// (set) Token: 0x06005100 RID: 20736 RVA: 0x001207E2 File Offset: 0x0011E9E2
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

		// Token: 0x17000DB7 RID: 3511
		// (get) Token: 0x06005101 RID: 20737 RVA: 0x001207EB File Offset: 0x0011E9EB
		public static string XsdType
		{
			get
			{
				return "gMonthDay";
			}
		}

		// Token: 0x06005102 RID: 20738 RVA: 0x001207F2 File Offset: 0x0011E9F2
		public string GetXsdType()
		{
			return SoapMonthDay.XsdType;
		}

		// Token: 0x06005103 RID: 20739 RVA: 0x001207F9 File Offset: 0x0011E9F9
		public static SoapMonthDay Parse(string value)
		{
			return new SoapMonthDay(DateTime.ParseExact(value, SoapMonthDay._datetimeFormats, null, DateTimeStyles.None));
		}

		// Token: 0x06005104 RID: 20740 RVA: 0x0012080D File Offset: 0x0011EA0D
		public override string ToString()
		{
			return this._value.ToString("--MM-dd", CultureInfo.InvariantCulture);
		}

		// Token: 0x04002AAB RID: 10923
		private static readonly string[] _datetimeFormats = new string[] { "--MM-dd", "--MM-ddzzz" };

		// Token: 0x04002AAC RID: 10924
		private DateTime _value;
	}
}
