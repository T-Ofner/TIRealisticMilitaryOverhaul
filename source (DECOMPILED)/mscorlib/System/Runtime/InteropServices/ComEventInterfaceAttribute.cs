using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008CE RID: 2254
	[AttributeUsage(AttributeTargets.Interface, Inherited = false)]
	[ComVisible(true)]
	public sealed class ComEventInterfaceAttribute : Attribute
	{
		// Token: 0x06005533 RID: 21811 RVA: 0x00128CB3 File Offset: 0x00126EB3
		public ComEventInterfaceAttribute(Type SourceInterface, Type EventProvider)
		{
			this._SourceInterface = SourceInterface;
			this._EventProvider = EventProvider;
		}

		// Token: 0x17000EE8 RID: 3816
		// (get) Token: 0x06005534 RID: 21812 RVA: 0x00128CC9 File Offset: 0x00126EC9
		public Type SourceInterface
		{
			get
			{
				return this._SourceInterface;
			}
		}

		// Token: 0x17000EE9 RID: 3817
		// (get) Token: 0x06005535 RID: 21813 RVA: 0x00128CD1 File Offset: 0x00126ED1
		public Type EventProvider
		{
			get
			{
				return this._EventProvider;
			}
		}

		// Token: 0x04002CB0 RID: 11440
		internal Type _SourceInterface;

		// Token: 0x04002CB1 RID: 11441
		internal Type _EventProvider;
	}
}
