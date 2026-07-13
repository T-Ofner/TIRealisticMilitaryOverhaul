using System;
using ModestTree;

namespace Zenject
{
	// Token: 0x0200015A RID: 346
	public class StaticMethodSignalHandler<TParam1, TParam2> : SignalHandlerBase
	{
		// Token: 0x06000754 RID: 1876 RVA: 0x00013B3B File Offset: 0x00011D3B
		public StaticMethodSignalHandler(BindingId signalId, SignalManager manager, Action<TParam1, TParam2> method)
			: base(signalId, manager)
		{
			this._method = method;
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x00013B4C File Offset: 0x00011D4C
		public override void Execute(object[] args)
		{
			Assert.That(args.IsLength<object>(2));
			base.ValidateParameter<TParam1>(args[0]);
			base.ValidateParameter<TParam2>(args[1]);
			this._method((TParam1)((object)args[0]), (TParam2)((object)args[1]));
		}

		// Token: 0x040001D8 RID: 472
		private readonly Action<TParam1, TParam2> _method;
	}
}
