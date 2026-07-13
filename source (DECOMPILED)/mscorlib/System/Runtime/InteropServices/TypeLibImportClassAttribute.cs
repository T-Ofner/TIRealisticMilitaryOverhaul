using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008AD RID: 2221
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Interface, Inherited = false)]
	public sealed class TypeLibImportClassAttribute : Attribute
	{
		// Token: 0x060054EB RID: 21739 RVA: 0x001286E6 File Offset: 0x001268E6
		public TypeLibImportClassAttribute(Type importClass)
		{
			this._importClassName = importClass.ToString();
		}

		// Token: 0x17000ED5 RID: 3797
		// (get) Token: 0x060054EC RID: 21740 RVA: 0x001286FA File Offset: 0x001268FA
		public string Value
		{
			get
			{
				return this._importClassName;
			}
		}

		// Token: 0x04002C06 RID: 11270
		internal string _importClassName;
	}
}
