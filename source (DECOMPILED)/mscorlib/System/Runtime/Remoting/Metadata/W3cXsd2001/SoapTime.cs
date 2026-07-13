using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007EB RID: 2027
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapTime : ISoapXsd
	{
		// Token: 0x06005164 RID: 20836 RVA: 0x00002111 File Offset: 0x00000311
		public SoapTime()
		{
		}

		// Token: 0x06005165 RID: 20837 RVA: 0x00120C54 File Offset: 0x0011EE54
		public SoapTime(DateTime value)
		{
			this._value = value;
		}

		// Token: 0x17000DD0 RID: 3536
		// (get) Token: 0x06005166 RID: 20838 RVA: 0x00120C63 File Offset: 0x0011EE63
		// (set) Token: 0x06005167 RID: 20839 RVA: 0x00120C6B File Offset: 0x0011EE6B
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

		// Token: 0x17000DD1 RID: 3537
		// (get) Token: 0x06005168 RID: 20840 RVA: 0x00120C74 File Offset: 0x0011EE74
		public static string XsdType
		{
			get
			{
				return "time";
			}
		}

		// Token: 0x06005169 RID: 20841 RVA: 0x00120C7B File Offset: 0x0011EE7B
		public string GetXsdType()
		{
			return SoapTime.XsdType;
		}

		// Token: 0x0600516A RID: 20842 RVA: 0x00120C82 File Offset: 0x0011EE82
		public static SoapTime Parse(string value)
		{
			return new SoapTime(DateTime.ParseExact(value, SoapTime._datetimeFormats, null, DateTimeStyles.None));
		}

		// Token: 0x0600516B RID: 20843 RVA: 0x00120C96 File Offset: 0x0011EE96
		public override string ToString()
		{
			return this._value.ToString("HH:mm:ss.fffffffzzz", CultureInfo.InvariantCulture);
		}

		// Token: 0x04002ABA RID: 10938
		private static readonly string[] _datetimeFormats = new string[]
		{
			"HH:mm:ss", "HH:mm:ss.f", "HH:mm:ss.ff", "HH:mm:ss.fff", "HH:mm:ss.ffff", "HH:mm:ss.fffff", "HH:mm:ss.ffffff", "HH:mm:ss.fffffff", "HH:mm:sszzz", "HH:mm:ss.fzzz",
			"HH:mm:ss.ffzzz", "HH:mm:ss.fffzzz", "HH:mm:ss.ffffzzz", "HH:mm:ss.fffffzzz", "HH:mm:ss.ffffffzzz", "HH:mm:ss.fffffffzzz", "HH:mm:ssZ", "HH:mm:ss.fZ", "HH:mm:ss.ffZ", "HH:mm:ss.fffZ",
			"HH:mm:ss.ffffZ", "HH:mm:ss.fffffZ", "HH:mm:ss.ffffffZ", "HH:mm:ss.fffffffZ"
		};

		// Token: 0x04002ABB RID: 10939
		private DateTime _value;
	}
}
