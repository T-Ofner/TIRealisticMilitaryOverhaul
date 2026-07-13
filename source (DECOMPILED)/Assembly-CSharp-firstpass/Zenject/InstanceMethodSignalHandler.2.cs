using System;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000137 RID: 311
	public class InstanceMethodSignalHandler<TParam1, THandler> : InstanceMethodSignalHandlerBase<THandler>
	{
		// Token: 0x060006B3 RID: 1715 RVA: 0x000120B1 File Offset: 0x000102B1
		[Inject]
		public InstanceMethodSignalHandler(BindingId signalId, SignalManager manager, InjectContext lookupContext, Func<THandler, Action<TParam1>> methodGetter)
			: base(signalId, manager, lookupContext)
		{
			this._methodGetter = methodGetter;
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x000120C4 File Offset: 0x000102C4
		protected override void InternalExecute(THandler handler, object[] args)
		{
			Assert.That(args.IsLength<object>(1));
			base.ValidateParameter<TParam1>(args[0]);
			this._methodGetter(handler)((TParam1)((object)args[0]));
		}

		// Token: 0x040001AA RID: 426
		private readonly Func<THandler, Action<TParam1>> _methodGetter;
	}
}
