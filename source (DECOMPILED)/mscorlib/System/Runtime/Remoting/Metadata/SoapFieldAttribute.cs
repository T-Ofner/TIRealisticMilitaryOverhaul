using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata
{
	// Token: 0x020007C8 RID: 1992
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Field)]
	public sealed class SoapFieldAttribute : SoapAttribute
	{
		// Token: 0x17000D88 RID: 3464
		// (get) Token: 0x06005058 RID: 20568 RVA: 0x0011FABA File Offset: 0x0011DCBA
		// (set) Token: 0x06005059 RID: 20569 RVA: 0x0011FAC2 File Offset: 0x0011DCC2
		public int Order
		{
			get
			{
				return this._order;
			}
			set
			{
				this._order = value;
			}
		}

		// Token: 0x17000D89 RID: 3465
		// (get) Token: 0x0600505A RID: 20570 RVA: 0x0011FACB File Offset: 0x0011DCCB
		// (set) Token: 0x0600505B RID: 20571 RVA: 0x0011FAD3 File Offset: 0x0011DCD3
		public string XmlElementName
		{
			get
			{
				return this._elementName;
			}
			set
			{
				this._isElement = value != null;
				this._elementName = value;
			}
		}

		// Token: 0x0600505C RID: 20572 RVA: 0x0011FAE6 File Offset: 0x0011DCE6
		public bool IsInteropXmlElement()
		{
			return this._isElement;
		}

		// Token: 0x0600505D RID: 20573 RVA: 0x0011FAF0 File Offset: 0x0011DCF0
		internal override void SetReflectionObject(object reflectionObject)
		{
			FieldInfo fieldInfo = (FieldInfo)reflectionObject;
			if (this._elementName == null)
			{
				this._elementName = fieldInfo.Name;
			}
		}

		// Token: 0x04002A7B RID: 10875
		private int _order;

		// Token: 0x04002A7C RID: 10876
		private string _elementName;

		// Token: 0x04002A7D RID: 10877
		private bool _isElement;
	}
}
