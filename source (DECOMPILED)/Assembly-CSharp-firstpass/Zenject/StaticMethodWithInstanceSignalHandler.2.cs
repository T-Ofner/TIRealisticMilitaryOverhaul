using System;
using ModestTree;

namespace Zenject
{
	// Token: 0x0200015E RID: 350
	public class StaticMethodWithInstanceSignalHandler<TParam1, THandler> : InstanceMethodSignalHandlerBase<THandler>
	{
		// Token: 0x0600075C RID: 1884 RVA: 0x00013C94 File Offset: 0x00011E94
		[Inject]
		public StaticMethodWithInstanceSignalHandler(BindingId signalId, SignalManager manager, InjectContext lookupContext, Action<THandler, TParam1> method)
			: base(signalId, manager, lookupContext)
		{
			this._method = method;
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x00013CA7 File Offset: 0x00011EA7
		protected override void InternalExecute(THandler handler, object[] args)
		{
			Assert.That(args.IsLength<object>(1));
			base.ValidateParameter<TParam1>(args[0]);
			this._method(handler, (TParam1)((object)args[0]));
		}

		// Token: 0x040001DC RID: 476
		private readonly Action<THandler, TParam1> _method;
	}
}
