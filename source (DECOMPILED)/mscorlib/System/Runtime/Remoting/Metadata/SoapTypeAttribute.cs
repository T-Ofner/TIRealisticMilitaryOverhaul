using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata
{
	// Token: 0x020007CC RID: 1996
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface)]
	[ComVisible(true)]
	public sealed class SoapTypeAttribute : SoapAttribute
	{
		// Token: 0x17000D90 RID: 3472
		// (get) Token: 0x0600506E RID: 20590 RVA: 0x0011FC11 File Offset: 0x0011DE11
		// (set) Token: 0x0600506F RID: 20591 RVA: 0x0011FC19 File Offset: 0x0011DE19
		public SoapOption SoapOptions
		{
			get
			{
				return this._soapOption;
			}
			set
			{
				this._soapOption = value;
			}
		}

		// Token: 0x17000D91 RID: 3473
		// (get) Token: 0x06005070 RID: 20592 RVA: 0x0011FC22 File Offset: 0x0011DE22
		// (set) Token: 0x06005071 RID: 20593 RVA: 0x0011FC2A File Offset: 0x0011DE2A
		public override bool UseAttribute
		{
			get
			{
				return this._useAttribute;
			}
			set
			{
				this._useAttribute = value;
			}
		}

		// Token: 0x17000D92 RID: 3474
		// (get) Token: 0x06005072 RID: 20594 RVA: 0x0011FC33 File Offset: 0x0011DE33
		// (set) Token: 0x06005073 RID: 20595 RVA: 0x0011FC3B File Offset: 0x0011DE3B
		public string XmlElementName
		{
			get
			{
				return this._xmlElementName;
			}
			set
			{
				this._isElement = value != null;
				this._xmlElementName = value;
			}
		}

		// Token: 0x17000D93 RID: 3475
		// (get) Token: 0x06005074 RID: 20596 RVA: 0x0011FC4E File Offset: 0x0011DE4E
		// (set) Token: 0x06005075 RID: 20597 RVA: 0x0011FC56 File Offset: 0x0011DE56
		public XmlFieldOrderOption XmlFieldOrder
		{
			get
			{
				return this._xmlFieldOrder;
			}
			set
			{
				this._xmlFieldOrder = value;
			}
		}

		// Token: 0x17000D94 RID: 3476
		// (get) Token: 0x06005076 RID: 20598 RVA: 0x0011FC5F File Offset: 0x0011DE5F
		// (set) Token: 0x06005077 RID: 20599 RVA: 0x0011FC67 File Offset: 0x0011DE67
		public override string XmlNamespace
		{
			get
			{
				return this._xmlNamespace;
			}
			set
			{
				this._isElement = value != null;
				this._xmlNamespace = value;
			}
		}

		// Token: 0x17000D95 RID: 3477
		// (get) Token: 0x06005078 RID: 20600 RVA: 0x0011FC7A File Offset: 0x0011DE7A
		// (set) Token: 0x06005079 RID: 20601 RVA: 0x0011FC82 File Offset: 0x0011DE82
		public string XmlTypeName
		{
			get
			{
				return this._xmlTypeName;
			}
			set
			{
				this._isType = value != null;
				this._xmlTypeName = value;
			}
		}

		// Token: 0x17000D96 RID: 3478
		// (get) Token: 0x0600507A RID: 20602 RVA: 0x0011FC95 File Offset: 0x0011DE95
		// (set) Token: 0x0600507B RID: 20603 RVA: 0x0011FC9D File Offset: 0x0011DE9D
		public string XmlTypeNamespace
		{
			get
			{
				return this._xmlTypeNamespace;
			}
			set
			{
				this._isType = value != null;
				this._xmlTypeNamespace = value;
			}
		}

		// Token: 0x17000D97 RID: 3479
		// (get) Token: 0x0600507C RID: 20604 RVA: 0x0011FCB0 File Offset: 0x0011DEB0
		internal bool IsInteropXmlElement
		{
			get
			{
				return this._isElement;
			}
		}

		// Token: 0x17000D98 RID: 3480
		// (get) Token: 0x0600507D RID: 20605 RVA: 0x0011FCB8 File Offset: 0x0011DEB8
		internal bool IsInteropXmlType
		{
			get
			{
				return this._isType;
			}
		}

		// Token: 0x0600507E RID: 20606 RVA: 0x0011FCC0 File Offset: 0x0011DEC0
		internal override void SetReflectionObject(object reflectionObject)
		{
			Type type = (Type)reflectionObject;
			if (this._xmlElementName == null)
			{
				this._xmlElementName = type.Name;
			}
			if (this._xmlTypeName == null)
			{
				this._xmlTypeName = type.Name;
			}
			if (this._xmlTypeNamespace == null)
			{
				string text;
				if (type.Assembly == typeof(object).Assembly)
				{
					text = string.Empty;
				}
				else
				{
					text = type.Assembly.GetName().Name;
				}
				this._xmlTypeNamespace = SoapServices.CodeXmlNamespaceForClrTypeNamespace(type.Namespace, text);
			}
			if (this._xmlNamespace == null)
			{
				this._xmlNamespace = this._xmlTypeNamespace;
			}
		}

		// Token: 0x04002A8B RID: 10891
		private SoapOption _soapOption;

		// Token: 0x04002A8C RID: 10892
		private bool _useAttribute;

		// Token: 0x04002A8D RID: 10893
		private string _xmlElementName;

		// Token: 0x04002A8E RID: 10894
		private XmlFieldOrderOption _xmlFieldOrder;

		// Token: 0x04002A8F RID: 10895
		private string _xmlNamespace;

		// Token: 0x04002A90 RID: 10896
		private string _xmlTypeName;

		// Token: 0x04002A91 RID: 10897
		private string _xmlTypeNamespace;

		// Token: 0x04002A92 RID: 10898
		private bool _isType;

		// Token: 0x04002A93 RID: 10899
		private bool _isElement;
	}
}
