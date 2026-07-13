using System;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000159 RID: 345
	public class StaticMethodSignalHandler<TParam1> : SignalHandlerBase
	{
		// Token: 0x06000752 RID: 1874 RVA: 0x00013B00 File Offset: 0x00011D00
		public StaticMethodSignalHandler(BindingId signalId, SignalManager manager, Action<TParam1> method)
			: base(signalId, manager)
		{
			this._method = method;
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x00013B11 File Offset: 0x00011D11
		public override void Execute(object[] args)
		{
			Assert.That(args.IsLength<object>(1));
			base.ValidateParameter<TParam1>(args[0]);
			this._method((TParam1)((object)args[0]));
		}

		// Token: 0x040001D7 RID: 471
		private readonly Action<TParam1> _method;
	}
}
