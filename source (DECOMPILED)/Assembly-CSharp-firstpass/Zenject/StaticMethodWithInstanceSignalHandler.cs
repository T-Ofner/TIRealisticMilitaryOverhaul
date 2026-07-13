using System;
using ModestTree;

namespace Zenject
{
	// Token: 0x0200015D RID: 349
	public class StaticMethodWithInstanceSignalHandler<THandler> : InstanceMethodSignalHandlerBase<THandler>
	{
		// Token: 0x0600075A RID: 1882 RVA: 0x00013C68 File Offset: 0x00011E68
		[Inject]
		public StaticMethodWithInstanceSignalHandler(BindingId signalId, SignalManager manager, InjectContext lookupContext, Action<THandler> method)
			: base(signalId, manager, lookupContext)
		{
			this._method = method;
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x00013C7B File Offset: 0x00011E7B
		protected override void InternalExecute(THandler handler, object[] args)
		{
			Assert.That(args.IsEmpty<object>());
			this._method(handler);
		}

		// Token: 0x040001DB RID: 475
		private readonly Action<THandler> _method;
	}
}
