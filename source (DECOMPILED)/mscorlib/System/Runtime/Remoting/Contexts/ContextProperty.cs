using System;
using System.Runtime.InteropServices;
using Unity;

namespace System.Runtime.Remoting.Contexts
{
	// Token: 0x0200077F RID: 1919
	[ComVisible(true)]
	public class ContextProperty
	{
		// Token: 0x06004F1A RID: 20250 RVA: 0x0011D601 File Offset: 0x0011B801
		private ContextProperty(string name, object prop)
		{
			this.name = name;
			this.prop = prop;
		}

		// Token: 0x17000D31 RID: 3377
		// (get) Token: 0x06004F1B RID: 20251 RVA: 0x0011D617 File Offset: 0x0011B817
		public virtual string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000D32 RID: 3378
		// (get) Token: 0x06004F1C RID: 20252 RVA: 0x0011D61F File Offset: 0x0011B81F
		public virtual object Property
		{
			get
			{
				return this.prop;
			}
		}

		// Token: 0x06004F1D RID: 20253 RVA: 0x0001FB35 File Offset: 0x0001DD35
		internal ContextProperty()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04002A2B RID: 10795
		private string name;

		// Token: 0x04002A2C RID: 10796
		private object prop;
	}
}
