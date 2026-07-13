using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Serialization.Formatters
{
	// Token: 0x02000703 RID: 1795
	[ComVisible(true)]
	[Serializable]
	public class SoapMessage : ISoapMessage
	{
		// Token: 0x17000CB5 RID: 3253
		// (get) Token: 0x06004B4E RID: 19278 RVA: 0x0010CD84 File Offset: 0x0010AF84
		// (set) Token: 0x06004B4F RID: 19279 RVA: 0x0010CD8C File Offset: 0x0010AF8C
		public string[] ParamNames
		{
			get
			{
				return this.paramNames;
			}
			set
			{
				this.paramNames = value;
			}
		}

		// Token: 0x17000CB6 RID: 3254
		// (get) Token: 0x06004B50 RID: 19280 RVA: 0x0010CD95 File Offset: 0x0010AF95
		// (set) Token: 0x06004B51 RID: 19281 RVA: 0x0010CD9D File Offset: 0x0010AF9D
		public object[] ParamValues
		{
			get
			{
				return this.paramValues;
			}
			set
			{
				this.paramValues = value;
			}
		}

		// Token: 0x17000CB7 RID: 3255
		// (get) Token: 0x06004B52 RID: 19282 RVA: 0x0010CDA6 File Offset: 0x0010AFA6
		// (set) Token: 0x06004B53 RID: 19283 RVA: 0x0010CDAE File Offset: 0x0010AFAE
		public Type[] ParamTypes
		{
			get
			{
				return this.paramTypes;
			}
			set
			{
				this.paramTypes = value;
			}
		}

		// Token: 0x17000CB8 RID: 3256
		// (get) Token: 0x06004B54 RID: 19284 RVA: 0x0010CDB7 File Offset: 0x0010AFB7
		// (set) Token: 0x06004B55 RID: 19285 RVA: 0x0010CDBF File Offset: 0x0010AFBF
		public string MethodName
		{
			get
			{
				return this.methodName;
			}
			set
			{
				this.methodName = value;
			}
		}

		// Token: 0x17000CB9 RID: 3257
		// (get) Token: 0x06004B56 RID: 19286 RVA: 0x0010CDC8 File Offset: 0x0010AFC8
		// (set) Token: 0x06004B57 RID: 19287 RVA: 0x0010CDD0 File Offset: 0x0010AFD0
		public string XmlNameSpace
		{
			get
			{
				return this.xmlNameSpace;
			}
			set
			{
				this.xmlNameSpace = value;
			}
		}

		// Token: 0x17000CBA RID: 3258
		// (get) Token: 0x06004B58 RID: 19288 RVA: 0x0010CDD9 File Offset: 0x0010AFD9
		// (set) Token: 0x06004B59 RID: 19289 RVA: 0x0010CDE1 File Offset: 0x0010AFE1
		public Header[] Headers
		{
			get
			{
				return this.headers;
			}
			set
			{
				this.headers = value;
			}
		}

		// Token: 0x0400274B RID: 10059
		internal string[] paramNames;

		// Token: 0x0400274C RID: 10060
		internal object[] paramValues;

		// Token: 0x0400274D RID: 10061
		internal Type[] paramTypes;

		// Token: 0x0400274E RID: 10062
		internal string methodName;

		// Token: 0x0400274F RID: 10063
		internal string xmlNameSpace;

		// Token: 0x04002750 RID: 10064
		internal Header[] headers;
	}
}
