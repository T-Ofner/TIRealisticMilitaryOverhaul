using System;
using ModestTree;
using ModestTree.Util;

namespace Zenject
{
	// Token: 0x02000161 RID: 353
	public class StaticMethodWithInstanceSignalHandler<TParam1, TParam2, TParam3, TParam4, THandler> : InstanceMethodSignalHandlerBase<THandler>
	{
		// Token: 0x06000762 RID: 1890 RVA: 0x00013D8C File Offset: 0x00011F8C
		[Inject]
		public StaticMethodWithInstanceSignalHandler(BindingId signalId, SignalManager manager, InjectContext lookupContext, global::ModestTree.Util.Action<THandler, TParam1, TParam2, TParam3, TParam4> method)
			: base(signalId, manager, lookupContext)
		{
			this._method = method;
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x00013DA0 File Offset: 0x00011FA0
		protected override void InternalExecute(THandler handler, object[] args)
		{
			Assert.That(args.IsLength<object>(4));
			base.ValidateParameter<TParam1>(args[0]);
			base.ValidateParameter<TParam2>(args[1]);
			base.ValidateParameter<TParam3>(args[2]);
			base.ValidateParameter<TParam4>(args[3]);
			this._method(handler, (TParam1)((object)args[0]), (TParam2)((object)args[1]), (TParam3)((object)args[2]), (TParam4)((object)args[3]));
		}

		// Token: 0x040001DF RID: 479
		private readonly global::ModestTree.Util.Action<THandler, TParam1, TParam2, TParam3, TParam4> _method;
	}
}
