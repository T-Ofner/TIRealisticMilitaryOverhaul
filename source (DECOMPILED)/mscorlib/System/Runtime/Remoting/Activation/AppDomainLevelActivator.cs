using System;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Activation
{
	// Token: 0x020007BC RID: 1980
	internal class AppDomainLevelActivator : IActivator
	{
		// Token: 0x06005023 RID: 20515 RVA: 0x0011F76C File Offset: 0x0011D96C
		public AppDomainLevelActivator(string activationUrl, IActivator next)
		{
			this._activationUrl = activationUrl;
			this._next = next;
		}

		// Token: 0x17000D75 RID: 3445
		// (get) Token: 0x06005024 RID: 20516 RVA: 0x00059248 File Offset: 0x00057448
		public ActivatorLevel Level
		{
			get
			{
				return ActivatorLevel.AppDomain;
			}
		}

		// Token: 0x17000D76 RID: 3446
		// (get) Token: 0x06005025 RID: 20517 RVA: 0x0011F782 File Offset: 0x0011D982
		// (set) Token: 0x06005026 RID: 20518 RVA: 0x0011F78A File Offset: 0x0011D98A
		public IActivator NextActivator
		{
			get
			{
				return this._next;
			}
			set
			{
				this._next = value;
			}
		}

		// Token: 0x06005027 RID: 20519 RVA: 0x0011F794 File Offset: 0x0011D994
		public IConstructionReturnMessage Activate(IConstructionCallMessage ctorCall)
		{
			IActivator activator = (IActivator)RemotingServices.Connect(typeof(IActivator), this._activationUrl);
			ctorCall.Activator = ctorCall.Activator.NextActivator;
			IConstructionReturnMessage constructionReturnMessage;
			try
			{
				constructionReturnMessage = activator.Activate(ctorCall);
			}
			catch (Exception ex)
			{
				return new ConstructionResponse(ex, ctorCall);
			}
			ObjRef objRef = (ObjRef)constructionReturnMessage.ReturnValue;
			if (RemotingServices.GetIdentityForUri(objRef.URI) != null)
			{
				throw new RemotingException("Inconsistent state during activation; there may be two proxies for the same object");
			}
			object obj;
			Identity orCreateClientIdentity = RemotingServices.GetOrCreateClientIdentity(objRef, null, out obj);
			RemotingServices.SetMessageTargetIdentity(ctorCall, orCreateClientIdentity);
			return constructionReturnMessage;
		}

		// Token: 0x04002A72 RID: 10866
		private string _activationUrl;

		// Token: 0x04002A73 RID: 10867
		private IActivator _next;
	}
}
