using System;
using ModestTree;

namespace Zenject
{
	// Token: 0x0200015B RID: 347
	public class StaticMethodSignalHandler<TParam1, TParam2, TParam3> : SignalHandlerBase
	{
		// Token: 0x06000756 RID: 1878 RVA: 0x00013B87 File Offset: 0x00011D87
		public StaticMethodSignalHandler(BindingId signalId, SignalManager manager, Action<TParam1, TParam2, TParam3> method)
			: base(signalId, manager)
		{
			this._method = method;
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x00013B98 File Offset: 0x00011D98
		public override void Execute(object[] args)
		{
			Assert.That(args.IsLength<object>(3));
			base.ValidateParameter<TParam1>(args[0]);
			base.ValidateParameter<TParam2>(args[1]);
			base.ValidateParameter<TParam3>(args[2]);
			this._method((TParam1)((object)args[0]), (TParam2)((object)args[1]), (TParam3)((object)args[2]));
		}

		// Token: 0x040001D9 RID: 473
		private readonly Action<TParam1, TParam2, TParam3> _method;
	}
}
