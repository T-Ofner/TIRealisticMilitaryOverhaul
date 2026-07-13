using System;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000138 RID: 312
	public class InstanceMethodSignalHandler<TParam1, TParam2, THandler> : InstanceMethodSignalHandlerBase<THandler>
	{
		// Token: 0x060006B5 RID: 1717 RVA: 0x000120F4 File Offset: 0x000102F4
		[Inject]
		public InstanceMethodSignalHandler(BindingId signalId, SignalManager manager, InjectContext lookupContext, Func<THandler, Action<TParam1, TParam2>> methodGetter)
			: base(signalId, manager, lookupContext)
		{
			this._methodGetter = methodGetter;
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x00012108 File Offset: 0x00010308
		protected override void InternalExecute(THandler handler, object[] args)
		{
			Assert.That(args.IsLength<object>(2));
			base.ValidateParameter<TParam1>(args[0]);
			base.ValidateParameter<TParam2>(args[1]);
			this._methodGetter(handler)((TParam1)((object)args[0]), (TParam2)((object)args[1]));
		}

		// Token: 0x040001AB RID: 427
		private readonly Func<THandler, Action<TParam1, TParam2>> _methodGetter;
	}
}
