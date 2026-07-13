using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007DE RID: 2014
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapMonth : ISoapXsd
	{
		// Token: 0x060050F4 RID: 20724 RVA: 0x00002111 File Offset: 0x00000311
		public SoapMonth()
		{
		}

		// Token: 0x060050F5 RID: 20725 RVA: 0x00120755 File Offset: 0x0011E955
		public SoapMonth(DateTime value)
		{
			this._value = value;
		}

		// Token: 0x17000DB4 RID: 3508
		// (get) Token: 0x060050F6 RID: 20726 RVA: 0x00120764 File Offset: 0x0011E964
		// (set) Token: 0x060050F7 RID: 20727 RVA: 0x0012076C File Offset: 0x0011E96C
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

		// Token: 0x17000DB5 RID: 3509
		// (get) Token: 0x060050F8 RID: 20728 RVA: 0x00120775 File Offset: 0x0011E975
		public static string XsdType
		{
			get
			{
				return "gMonth";
			}
		}

		// Token: 0x060050F9 RID: 20729 RVA: 0x0012077C File Offset: 0x0011E97C
		public string GetXsdType()
		{
			return SoapMonth.XsdType;
		}

		// Token: 0x060050FA RID: 20730 RVA: 0x00120783 File Offset: 0x0011E983
		public static SoapMonth Parse(string value)
		{
			return new SoapMonth(DateTime.ParseExact(value, SoapMonth._datetimeFormats, null, DateTimeStyles.None));
		}

		// Token: 0x060050FB RID: 20731 RVA: 0x00120797 File Offset: 0x0011E997
		public override string ToString()
		{
			return this._value.ToString("--MM--", CultureInfo.InvariantCulture);
		}

		// Token: 0x04002AA9 RID: 10921
		private static readonly string[] _datetimeFormats = new string[] { "--MM--", "--MM--zzz" };

		// Token: 0x04002AAA RID: 10922
		private DateTime _value;
	}
}
