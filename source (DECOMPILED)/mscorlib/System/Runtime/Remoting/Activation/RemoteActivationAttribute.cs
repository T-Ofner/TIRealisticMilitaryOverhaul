using System;
using System.Collections;
using System.Runtime.Remoting.Contexts;

namespace System.Runtime.Remoting.Activation
{
	// Token: 0x020007C2 RID: 1986
	internal class RemoteActivationAttribute : Attribute, IContextAttribute
	{
		// Token: 0x0600503C RID: 20540 RVA: 0x00002180 File Offset: 0x00000380
		public RemoteActivationAttribute()
		{
		}

		// Token: 0x0600503D RID: 20541 RVA: 0x0011F8E0 File Offset: 0x0011DAE0
		public RemoteActivationAttribute(IList contextProperties)
		{
			this._contextProperties = contextProperties;
		}

		// Token: 0x0600503E RID: 20542 RVA: 0x00015ED5 File Offset: 0x000140D5
		public bool IsContextOK(Context ctx, IConstructionCallMessage ctor)
		{
			return false;
		}

		// Token: 0x0600503F RID: 20543 RVA: 0x0011F8F0 File Offset: 0x0011DAF0
		public void GetPropertiesForNewContext(IConstructionCallMessage ctor)
		{
			if (this._contextProperties != null)
			{
				foreach (object obj in this._contextProperties)
				{
					ctor.ContextProperties.Add(obj);
				}
			}
		}

		// Token: 0x04002A75 RID: 10869
		private IList _contextProperties;
	}
}
