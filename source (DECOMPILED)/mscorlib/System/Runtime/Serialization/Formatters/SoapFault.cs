using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Metadata;
using System.Security;

namespace System.Runtime.Serialization.Formatters
{
	// Token: 0x02000701 RID: 1793
	[ComVisible(true)]
	[SoapType(Embedded = true)]
	[Serializable]
	public sealed class SoapFault : ISerializable
	{
		// Token: 0x06004B39 RID: 19257 RVA: 0x00002111 File Offset: 0x00000311
		public SoapFault()
		{
		}

		// Token: 0x06004B3A RID: 19258 RVA: 0x0010CB66 File Offset: 0x0010AD66
		public SoapFault(string faultCode, string faultString, string faultActor, ServerFault serverFault)
		{
			this.faultCode = faultCode;
			this.faultString = faultString;
			this.faultActor = faultActor;
			this.detail = serverFault;
		}

		// Token: 0x06004B3B RID: 19259 RVA: 0x0010CB8C File Offset: 0x0010AD8C
		internal SoapFault(SerializationInfo info, StreamingContext context)
		{
			SerializationInfoEnumerator enumerator = info.GetEnumerator();
			while (enumerator.MoveNext())
			{
				string name = enumerator.Name;
				object value = enumerator.Value;
				if (string.Compare(name, "faultCode", true, CultureInfo.InvariantCulture) == 0)
				{
					int num = ((string)value).IndexOf(':');
					if (num > -1)
					{
						this.faultCode = ((string)value).Substring(num + 1);
					}
					else
					{
						this.faultCode = (string)value;
					}
				}
				else if (string.Compare(name, "faultString", true, CultureInfo.InvariantCulture) == 0)
				{
					this.faultString = (string)value;
				}
				else if (string.Compare(name, "faultActor", true, CultureInfo.InvariantCulture) == 0)
				{
					this.faultActor = (string)value;
				}
				else if (string.Compare(name, "detail", true, CultureInfo.InvariantCulture) == 0)
				{
					this.detail = value;
				}
			}
		}

		// Token: 0x06004B3C RID: 19260 RVA: 0x0010CC6C File Offset: 0x0010AE6C
		[SecurityCritical]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.AddValue("faultcode", "SOAP-ENV:" + this.faultCode);
			info.AddValue("faultstring", this.faultString);
			if (this.faultActor != null)
			{
				info.AddValue("faultactor", this.faultActor);
			}
			info.AddValue("detail", this.detail, typeof(object));
		}

		// Token: 0x17000CAD RID: 3245
		// (get) Token: 0x06004B3D RID: 19261 RVA: 0x0010CCD9 File Offset: 0x0010AED9
		// (set) Token: 0x06004B3E RID: 19262 RVA: 0x0010CCE1 File Offset: 0x0010AEE1
		public string FaultCode
		{
			get
			{
				return this.faultCode;
			}
			set
			{
				this.faultCode = value;
			}
		}

		// Token: 0x17000CAE RID: 3246
		// (get) Token: 0x06004B3F RID: 19263 RVA: 0x0010CCEA File Offset: 0x0010AEEA
		// (set) Token: 0x06004B40 RID: 19264 RVA: 0x0010CCF2 File Offset: 0x0010AEF2
		public string FaultString
		{
			get
			{
				return this.faultString;
			}
			set
			{
				this.faultString = value;
			}
		}

		// Token: 0x17000CAF RID: 3247
		// (get) Token: 0x06004B41 RID: 19265 RVA: 0x0010CCFB File Offset: 0x0010AEFB
		// (set) Token: 0x06004B42 RID: 19266 RVA: 0x0010CD03 File Offset: 0x0010AF03
		public string FaultActor
		{
			get
			{
				return this.faultActor;
			}
			set
			{
				this.faultActor = value;
			}
		}

		// Token: 0x17000CB0 RID: 3248
		// (get) Token: 0x06004B43 RID: 19267 RVA: 0x0010CD0C File Offset: 0x0010AF0C
		// (set) Token: 0x06004B44 RID: 19268 RVA: 0x0010CD14 File Offset: 0x0010AF14
		public object Detail
		{
			get
			{
				return this.detail;
			}
			set
			{
				this.detail = value;
			}
		}

		// Token: 0x04002743 RID: 10051
		private string faultCode;

		// Token: 0x04002744 RID: 10052
		private string faultString;

		// Token: 0x04002745 RID: 10053
		private string faultActor;

		// Token: 0x04002746 RID: 10054
		[SoapField(Embedded = true)]
		private object detail;
	}
}
