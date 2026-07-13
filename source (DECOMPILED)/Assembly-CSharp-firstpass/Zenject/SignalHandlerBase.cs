using System;
using ModestTree;

namespace Zenject
{
	// Token: 0x0200014C RID: 332
	public abstract class SignalHandlerBase : ISignalHandler, IDisposable, IInitializable, IValidatable
	{
		// Token: 0x0600071A RID: 1818 RVA: 0x00012E57 File Offset: 0x00011057
		[Inject]
		public SignalHandlerBase(BindingId signalId, SignalManager manager)
		{
			this._manager = manager;
			this._signalId = signalId;
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x00012E6D File Offset: 0x0001106D
		public void Initialize()
		{
			this._manager.Register(this._signalId, this);
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x00012E81 File Offset: 0x00011081
		public void Dispose()
		{
			this._manager.Unregister(this._signalId, this);
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x00012E95 File Offset: 0x00011095
		protected void ValidateParameter<T>(object value)
		{
			if (value == null)
			{
				Assert.That(!typeof(T).IsValueType());
				return;
			}
			Assert.That(value.GetType().DerivesFromOrEqual<T>());
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x00012EC2 File Offset: 0x000110C2
		public virtual void Validate()
		{
		}

		// Token: 0x0600071F RID: 1823
		public abstract void Execute(object[] args);

		// Token: 0x040001BF RID: 447
		private readonly SignalManager _manager;

		// Token: 0x040001C0 RID: 448
		private readonly BindingId _signalId;
	}
}
