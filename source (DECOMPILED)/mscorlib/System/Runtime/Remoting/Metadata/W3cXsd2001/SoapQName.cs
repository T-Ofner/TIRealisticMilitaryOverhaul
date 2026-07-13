using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata.W3cXsd2001
{
	// Token: 0x020007EA RID: 2026
	[ComVisible(true)]
	[Serializable]
	public sealed class SoapQName : ISoapXsd
	{
		// Token: 0x06005156 RID: 20822 RVA: 0x00002111 File Offset: 0x00000311
		public SoapQName()
		{
		}

		// Token: 0x06005157 RID: 20823 RVA: 0x00120B4E File Offset: 0x0011ED4E
		public SoapQName(string value)
		{
			this._name = value;
		}

		// Token: 0x06005158 RID: 20824 RVA: 0x00120B5D File Offset: 0x0011ED5D
		public SoapQName(string key, string name)
		{
			this._key = key;
			this._name = name;
		}

		// Token: 0x06005159 RID: 20825 RVA: 0x00120B73 File Offset: 0x0011ED73
		public SoapQName(string key, string name, string namespaceValue)
		{
			this._key = key;
			this._name = name;
			this._namespace = namespaceValue;
		}

		// Token: 0x17000DCC RID: 3532
		// (get) Token: 0x0600515A RID: 20826 RVA: 0x00120B90 File Offset: 0x0011ED90
		// (set) Token: 0x0600515B RID: 20827 RVA: 0x00120B98 File Offset: 0x0011ED98
		public string Key
		{
			get
			{
				return this._key;
			}
			set
			{
				this._key = value;
			}
		}

		// Token: 0x17000DCD RID: 3533
		// (get) Token: 0x0600515C RID: 20828 RVA: 0x00120BA1 File Offset: 0x0011EDA1
		// (set) Token: 0x0600515D RID: 20829 RVA: 0x00120BA9 File Offset: 0x0011EDA9
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x17000DCE RID: 3534
		// (get) Token: 0x0600515E RID: 20830 RVA: 0x00120BB2 File Offset: 0x0011EDB2
		// (set) Token: 0x0600515F RID: 20831 RVA: 0x00120BBA File Offset: 0x0011EDBA
		public string Namespace
		{
			get
			{
				return this._namespace;
			}
			set
			{
				this._namespace = value;
			}
		}

		// Token: 0x17000DCF RID: 3535
		// (get) Token: 0x06005160 RID: 20832 RVA: 0x00120BC3 File Offset: 0x0011EDC3
		public static string XsdType
		{
			get
			{
				return "QName";
			}
		}

		// Token: 0x06005161 RID: 20833 RVA: 0x00120BCA File Offset: 0x0011EDCA
		public string GetXsdType()
		{
			return SoapQName.XsdType;
		}

		// Token: 0x06005162 RID: 20834 RVA: 0x00120BD4 File Offset: 0x0011EDD4
		public static SoapQName Parse(string value)
		{
			SoapQName soapQName = new SoapQName();
			int num = value.IndexOf(':');
			if (num != -1)
			{
				soapQName.Key = value.Substring(0, num);
				soapQName.Name = value.Substring(num + 1);
			}
			else
			{
				soapQName.Name = value;
			}
			return soapQName;
		}

		// Token: 0x06005163 RID: 20835 RVA: 0x00120C1B File Offset: 0x0011EE1B
		public override string ToString()
		{
			if (this._key == null || this._key == "")
			{
				return this._name;
			}
			return this._key + ":" + this._name;
		}

		// Token: 0x04002AB7 RID: 10935
		private string _name;

		// Token: 0x04002AB8 RID: 10936
		private string _key;

		// Token: 0x04002AB9 RID: 10937
		private string _namespace;
	}
}
