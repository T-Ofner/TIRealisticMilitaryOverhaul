using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata
{
	// Token: 0x020007C9 RID: 1993
	[AttributeUsage(AttributeTargets.Method)]
	[ComVisible(true)]
	public sealed class SoapMethodAttribute : SoapAttribute
	{
		// Token: 0x17000D8A RID: 3466
		// (get) Token: 0x0600505F RID: 20575 RVA: 0x0011FB18 File Offset: 0x0011DD18
		// (set) Token: 0x06005060 RID: 20576 RVA: 0x0011FB20 File Offset: 0x0011DD20
		public string ResponseXmlElementName
		{
			get
			{
				return this._responseElement;
			}
			set
			{
				this._responseElement = value;
			}
		}

		// Token: 0x17000D8B RID: 3467
		// (get) Token: 0x06005061 RID: 20577 RVA: 0x0011FB29 File Offset: 0x0011DD29
		// (set) Token: 0x06005062 RID: 20578 RVA: 0x0011FB31 File Offset: 0x0011DD31
		public string ResponseXmlNamespace
		{
			get
			{
				return this._responseNamespace;
			}
			set
			{
				this._responseNamespace = value;
			}
		}

		// Token: 0x17000D8C RID: 3468
		// (get) Token: 0x06005063 RID: 20579 RVA: 0x0011FB3A File Offset: 0x0011DD3A
		// (set) Token: 0x06005064 RID: 20580 RVA: 0x0011FB42 File Offset: 0x0011DD42
		public string ReturnXmlElementName
		{
			get
			{
				return this._returnElement;
			}
			set
			{
				this._returnElement = value;
			}
		}

		// Token: 0x17000D8D RID: 3469
		// (get) Token: 0x06005065 RID: 20581 RVA: 0x0011FB4B File Offset: 0x0011DD4B
		// (set) Token: 0x06005066 RID: 20582 RVA: 0x0011FB53 File Offset: 0x0011DD53
		public string SoapAction
		{
			get
			{
				return this._soapAction;
			}
			set
			{
				this._soapAction = value;
			}
		}

		// Token: 0x17000D8E RID: 3470
		// (get) Token: 0x06005067 RID: 20583 RVA: 0x0011FB5C File Offset: 0x0011DD5C
		// (set) Token: 0x06005068 RID: 20584 RVA: 0x0011FB64 File Offset: 0x0011DD64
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

		// Token: 0x17000D8F RID: 3471
		// (get) Token: 0x06005069 RID: 20585 RVA: 0x0011FB6D File Offset: 0x0011DD6D
		// (set) Token: 0x0600506A RID: 20586 RVA: 0x0011FB75 File Offset: 0x0011DD75
		public override string XmlNamespace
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

		// Token: 0x0600506B RID: 20587 RVA: 0x0011FB80 File Offset: 0x0011DD80
		internal override void SetReflectionObject(object reflectionObject)
		{
			MethodBase methodBase = (MethodBase)reflectionObject;
			if (this._responseElement == null)
			{
				this._responseElement = methodBase.Name + "Response";
			}
			if (this._responseNamespace == null)
			{
				this._responseNamespace = SoapServices.GetXmlNamespaceForMethodResponse(methodBase);
			}
			if (this._returnElement == null)
			{
				this._returnElement = "return";
			}
			if (this._soapAction == null)
			{
				this._soapAction = SoapServices.GetXmlNamespaceForMethodCall(methodBase) + "#" + methodBase.Name;
			}
			if (this._namespace == null)
			{
				this._namespace = SoapServices.GetXmlNamespaceForMethodCall(methodBase);
			}
		}

		// Token: 0x04002A7E RID: 10878
		private string _responseElement;

		// Token: 0x04002A7F RID: 10879
		private string _responseNamespace;

		// Token: 0x04002A80 RID: 10880
		private string _returnElement;

		// Token: 0x04002A81 RID: 10881
		private string _soapAction;

		// Token: 0x04002A82 RID: 10882
		private bool _useAttribute;

		// Token: 0x04002A83 RID: 10883
		private string _namespace;
	}
}
