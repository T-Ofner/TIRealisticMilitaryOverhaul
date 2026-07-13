using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Activation;
using System.Security;

namespace System.Runtime.Remoting.Contexts
{
	// Token: 0x0200077E RID: 1918
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Class)]
	[Serializable]
	public class ContextAttribute : Attribute, IContextAttribute, IContextProperty
	{
		// Token: 0x06004F12 RID: 20242 RVA: 0x0011D538 File Offset: 0x0011B738
		public ContextAttribute(string name)
		{
			this.AttributeName = name;
		}

		// Token: 0x17000D30 RID: 3376
		// (get) Token: 0x06004F13 RID: 20243 RVA: 0x0011D547 File Offset: 0x0011B747
		public virtual string Name
		{
			[SecurityCritical]
			get
			{
				return this.AttributeName;
			}
		}

		// Token: 0x06004F14 RID: 20244 RVA: 0x0011D54F File Offset: 0x0011B74F
		public override bool Equals(object o)
		{
			return o != null && o is ContextAttribute && !(((ContextAttribute)o).AttributeName != this.AttributeName);
		}

		// Token: 0x06004F15 RID: 20245 RVA: 0x00002194 File Offset: 0x00000394
		[SecurityCritical]
		public virtual void Freeze(Context newContext)
		{
		}

		// Token: 0x06004F16 RID: 20246 RVA: 0x0011D57B File Offset: 0x0011B77B
		public override int GetHashCode()
		{
			if (this.AttributeName == null)
			{
				return 0;
			}
			return this.AttributeName.GetHashCode();
		}

		// Token: 0x06004F17 RID: 20247 RVA: 0x0011D592 File Offset: 0x0011B792
		[SecurityCritical]
		public virtual void GetPropertiesForNewContext(IConstructionCallMessage ctorMsg)
		{
			if (ctorMsg == null)
			{
				throw new ArgumentNullException("ctorMsg");
			}
			ctorMsg.ContextProperties.Add(this);
		}

		// Token: 0x06004F18 RID: 20248 RVA: 0x0011D5B0 File Offset: 0x0011B7B0
		[SecurityCritical]
		public virtual bool IsContextOK(Context ctx, IConstructionCallMessage ctorMsg)
		{
			if (ctorMsg == null)
			{
				throw new ArgumentNullException("ctorMsg");
			}
			if (ctx == null)
			{
				throw new ArgumentNullException("ctx");
			}
			if (!ctorMsg.ActivationType.IsContextful)
			{
				return true;
			}
			IContextProperty property = ctx.GetProperty(this.AttributeName);
			return property != null && this == property;
		}

		// Token: 0x06004F19 RID: 20249 RVA: 0x00003B29 File Offset: 0x00001D29
		[SecurityCritical]
		public virtual bool IsNewContextOK(Context newCtx)
		{
			return true;
		}

		// Token: 0x04002A2A RID: 10794
		protected string AttributeName;
	}
}
