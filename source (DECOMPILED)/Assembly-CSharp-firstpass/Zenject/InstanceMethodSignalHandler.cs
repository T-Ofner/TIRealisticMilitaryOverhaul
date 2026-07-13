using System;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000136 RID: 310
	public class InstanceMethodSignalHandler<THandler> : InstanceMethodSignalHandlerBase<THandler>
	{
		// Token: 0x060006B1 RID: 1713 RVA: 0x00012080 File Offset: 0x00010280
		[Inject]
		public InstanceMethodSignalHandler(BindingId signalId, SignalManager manager, InjectContext lookupContext, Func<THandler, Action> methodGetter)
			: base(signalId, manager, lookupContext)
		{
			this._methodGetter = methodGetter;
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x00012093 File Offset: 0x00010293
		protected override void InternalExecute(THandler handler, object[] args)
		{
			Assert.That(args.IsEmpty<object>());
			this._methodGetter(handler)();
		}

		// Token: 0x040001A9 RID: 425
		private readonly Func<THandler, Action> _methodGetter;
	}
}
