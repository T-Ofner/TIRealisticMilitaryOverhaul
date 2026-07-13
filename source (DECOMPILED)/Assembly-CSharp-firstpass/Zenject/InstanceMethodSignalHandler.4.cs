using System;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000139 RID: 313
	public class InstanceMethodSignalHandler<TParam1, TParam2, TParam3, THandler> : InstanceMethodSignalHandlerBase<THandler>
	{
		// Token: 0x060006B7 RID: 1719 RVA: 0x00012154 File Offset: 0x00010354
		[Inject]
		public InstanceMethodSignalHandler(BindingId signalId, SignalManager manager, InjectContext lookupContext, Func<THandler, Action<TParam1, TParam2, TParam3>> methodGetter)
			: base(signalId, manager, lookupContext)
		{
			this._methodGetter = methodGetter;
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x00012168 File Offset: 0x00010368
		protected override void InternalExecute(THandler handler, object[] args)
		{
			Assert.That(args.IsLength<object>(3));
			base.ValidateParameter<TParam1>(args[0]);
			base.ValidateParameter<TParam2>(args[1]);
			base.ValidateParameter<TParam3>(args[2]);
			this._methodGetter(handler)((TParam1)((object)args[0]), (TParam2)((object)args[1]), (TParam3)((object)args[2]));
		}

		// Token: 0x040001AC RID: 428
		private readonly Func<THandler, Action<TParam1, TParam2, TParam3>> _methodGetter;
	}
}
