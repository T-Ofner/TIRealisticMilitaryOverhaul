using System;
using ModestTree;

namespace Zenject
{
	// Token: 0x0200015F RID: 351
	public class StaticMethodWithInstanceSignalHandler<TParam1, TParam2, THandler> : InstanceMethodSignalHandlerBase<THandler>
	{
		// Token: 0x0600075E RID: 1886 RVA: 0x00013CD2 File Offset: 0x00011ED2
		[Inject]
		public StaticMethodWithInstanceSignalHandler(BindingId signalId, SignalManager manager, InjectContext lookupContext, Action<THandler, TParam1, TParam2> method)
			: base(signalId, manager, lookupContext)
		{
			this._method = method;
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x00013CE5 File Offset: 0x00011EE5
		protected override void InternalExecute(THandler handler, object[] args)
		{
			Assert.That(args.IsLength<object>(2));
			base.ValidateParameter<TParam1>(args[0]);
			base.ValidateParameter<TParam2>(args[1]);
			this._method(handler, (TParam1)((object)args[0]), (TParam2)((object)args[1]));
		}

		// Token: 0x040001DD RID: 477
		private readonly Action<THandler, TParam1, TParam2> _method;
	}
}
