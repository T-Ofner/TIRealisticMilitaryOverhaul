using System;
using ModestTree;

namespace Zenject
{
	// Token: 0x0200013A RID: 314
	public class InstanceMethodSignalHandler<TParam1, TParam2, TParam3, TParam4, THandler> : InstanceMethodSignalHandlerBase<THandler>
	{
		// Token: 0x060006B9 RID: 1721 RVA: 0x000121C5 File Offset: 0x000103C5
		[Inject]
		public InstanceMethodSignalHandler(BindingId signalId, SignalManager manager, InjectContext lookupContext, Func<THandler, Action<TParam1, TParam2, TParam3, TParam4>> methodGetter)
			: base(signalId, manager, lookupContext)
		{
			this._methodGetter = methodGetter;
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x000121D8 File Offset: 0x000103D8
		protected override void InternalExecute(THandler handler, object[] args)
		{
			Assert.That(args.IsLength<object>(4));
			base.ValidateParameter<TParam1>(args[0]);
			base.ValidateParameter<TParam2>(args[1]);
			base.ValidateParameter<TParam3>(args[2]);
			base.ValidateParameter<TParam4>(args[3]);
			this._methodGetter(handler)((TParam1)((object)args[0]), (TParam2)((object)args[1]), (TParam3)((object)args[2]), (TParam4)((object)args[3]));
		}

		// Token: 0x040001AD RID: 429
		private readonly Func<THandler, Action<TParam1, TParam2, TParam3, TParam4>> _methodGetter;
	}
}
