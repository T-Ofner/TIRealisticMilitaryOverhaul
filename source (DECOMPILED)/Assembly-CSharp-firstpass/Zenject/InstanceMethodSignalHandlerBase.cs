using System;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000135 RID: 309
	public abstract class InstanceMethodSignalHandlerBase<THandler> : SignalHandlerBase
	{
		// Token: 0x060006AD RID: 1709 RVA: 0x00011FD5 File Offset: 0x000101D5
		[Inject]
		public InstanceMethodSignalHandlerBase(BindingId signalId, SignalManager manager, InjectContext lookupContext)
			: base(signalId, manager)
		{
			Assert.IsEqual(lookupContext.MemberType, typeof(THandler));
			this._lookupContext = lookupContext;
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x00011FFB File Offset: 0x000101FB
		public override void Validate()
		{
			this._lookupContext.Container.ResolveAll(this._lookupContext);
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x00012014 File Offset: 0x00010214
		public override void Execute(object[] args)
		{
			foreach (object obj in this._lookupContext.Container.ResolveAll(this._lookupContext))
			{
				this.InternalExecute((THandler)((object)obj), args);
			}
		}

		// Token: 0x060006B0 RID: 1712
		protected abstract void InternalExecute(THandler handler, object[] args);

		// Token: 0x040001A8 RID: 424
		private readonly InjectContext _lookupContext;
	}
}
