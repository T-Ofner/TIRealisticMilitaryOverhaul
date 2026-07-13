using System;
using System.Runtime.Remoting.Contexts;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Activation
{
	// Token: 0x020007BE RID: 1982
	[Serializable]
	internal class ContextLevelActivator : IActivator
	{
		// Token: 0x0600502D RID: 20525 RVA: 0x0011F83F File Offset: 0x0011DA3F
		public ContextLevelActivator(IActivator next)
		{
			this.m_NextActivator = next;
		}

		// Token: 0x17000D79 RID: 3449
		// (get) Token: 0x0600502E RID: 20526 RVA: 0x00058EC1 File Offset: 0x000570C1
		public ActivatorLevel Level
		{
			get
			{
				return ActivatorLevel.Context;
			}
		}

		// Token: 0x17000D7A RID: 3450
		// (get) Token: 0x0600502F RID: 20527 RVA: 0x0011F84E File Offset: 0x0011DA4E
		// (set) Token: 0x06005030 RID: 20528 RVA: 0x0011F856 File Offset: 0x0011DA56
		public IActivator NextActivator
		{
			get
			{
				return this.m_NextActivator;
			}
			set
			{
				this.m_NextActivator = value;
			}
		}

		// Token: 0x06005031 RID: 20529 RVA: 0x0011F860 File Offset: 0x0011DA60
		public IConstructionReturnMessage Activate(IConstructionCallMessage ctorCall)
		{
			ServerIdentity serverIdentity = RemotingServices.CreateContextBoundObjectIdentity(ctorCall.ActivationType);
			RemotingServices.SetMessageTargetIdentity(ctorCall, serverIdentity);
			ConstructionCall constructionCall = ctorCall as ConstructionCall;
			if (constructionCall == null || !constructionCall.IsContextOk)
			{
				serverIdentity.Context = Context.CreateNewContext(ctorCall);
				Context context = Context.SwitchToContext(serverIdentity.Context);
				try
				{
					return this.m_NextActivator.Activate(ctorCall);
				}
				finally
				{
					Context.SwitchToContext(context);
				}
			}
			return this.m_NextActivator.Activate(ctorCall);
		}

		// Token: 0x04002A74 RID: 10868
		private IActivator m_NextActivator;
	}
}
