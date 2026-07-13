using System;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000160 RID: 352
	public class StaticMethodWithInstanceSignalHandler<TParam1, TParam2, TParam3, THandler> : InstanceMethodSignalHandlerBase<THandler>
	{
		// Token: 0x06000760 RID: 1888 RVA: 0x00013D21 File Offset: 0x00011F21
		[Inject]
		public StaticMethodWithInstanceSignalHandler(BindingId signalId, SignalManager manager, InjectContext lookupContext, Action<THandler, TParam1, TParam2, TParam3> method)
			: base(signalId, manager, lookupContext)
		{
			this._method = method;
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x00013D34 File Offset: 0x00011F34
		protected override void InternalExecute(THandler handler, object[] args)
		{
			Assert.That(args.IsLength<object>(3));
			base.ValidateParameter<TParam1>(args[0]);
			base.ValidateParameter<TParam2>(args[1]);
			base.ValidateParameter<TParam3>(args[2]);
			this._method(handler, (TParam1)((object)args[0]), (TParam2)((object)args[1]), (TParam3)((object)args[2]));
		}

		// Token: 0x040001DE RID: 478
		private readonly Action<THandler, TParam1, TParam2, TParam3> _method;
	}
}
