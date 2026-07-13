using System;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000158 RID: 344
	public class StaticMethodSignalHandler : SignalHandlerBase
	{
		// Token: 0x06000750 RID: 1872 RVA: 0x00013AD7 File Offset: 0x00011CD7
		public StaticMethodSignalHandler(BindingId signalId, SignalManager manager, Action method)
			: base(signalId, manager)
		{
			this._method = method;
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x00013AE8 File Offset: 0x00011CE8
		public override void Execute(object[] args)
		{
			Assert.That(args.IsEmpty<object>());
			this._method();
		}

		// Token: 0x040001D6 RID: 470
		private readonly Action _method;
	}
}
