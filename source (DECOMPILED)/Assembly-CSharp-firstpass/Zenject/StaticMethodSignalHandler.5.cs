using System;
using ModestTree;

namespace Zenject
{
	// Token: 0x0200015C RID: 348
	public class StaticMethodSignalHandler<TParam1, TParam2, TParam3, TParam4> : SignalHandlerBase
	{
		// Token: 0x06000758 RID: 1880 RVA: 0x00013BEF File Offset: 0x00011DEF
		public StaticMethodSignalHandler(BindingId signalId, SignalManager manager, Action<TParam1, TParam2, TParam3, TParam4> method)
			: base(signalId, manager)
		{
			this._method = method;
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x00013C00 File Offset: 0x00011E00
		public override void Execute(object[] args)
		{
			Assert.That(args.IsLength<object>(4));
			base.ValidateParameter<TParam1>(args[0]);
			base.ValidateParameter<TParam2>(args[1]);
			base.ValidateParameter<TParam3>(args[2]);
			base.ValidateParameter<TParam4>(args[3]);
			this._method((TParam1)((object)args[0]), (TParam2)((object)args[1]), (TParam3)((object)args[2]), (TParam4)((object)args[3]));
		}

		// Token: 0x040001DA RID: 474
		private readonly Action<TParam1, TParam2, TParam3, TParam4> _method;
	}
}
