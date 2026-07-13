using System;

namespace Zenject
{
	// Token: 0x02000147 RID: 327
	public abstract class SignalBase : ISignalBase
	{
		// Token: 0x060006F0 RID: 1776 RVA: 0x00012A1B File Offset: 0x00010C1B
		[Inject]
		private void Construct(SignalManager manager, SignalSettings settings, BindInfo bindInfo)
		{
			this._manager = manager;
			this.SignalId = new BindingId(base.GetType(), bindInfo.Identifier);
			this.Settings = settings;
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060006F1 RID: 1777 RVA: 0x00012A42 File Offset: 0x00010C42
		// (set) Token: 0x060006F2 RID: 1778 RVA: 0x00012A4A File Offset: 0x00010C4A
		private protected BindingId SignalId { protected get; private set; }

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060006F3 RID: 1779 RVA: 0x00012A53 File Offset: 0x00010C53
		// (set) Token: 0x060006F4 RID: 1780 RVA: 0x00012A5B File Offset: 0x00010C5B
		private protected SignalSettings Settings { protected get; private set; }

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060006F5 RID: 1781 RVA: 0x00012A64 File Offset: 0x00010C64
		protected SignalManager Manager
		{
			get
			{
				return this._manager;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060006F6 RID: 1782 RVA: 0x00012A6C File Offset: 0x00010C6C
		public int NumHandlers
		{
			get
			{
				return this._manager.GetNumHandlers(this.SignalId);
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060006F7 RID: 1783 RVA: 0x00012A7F File Offset: 0x00010C7F
		public bool HasHandler
		{
			get
			{
				return this._manager.IsHandlerRegistered(this.SignalId);
			}
		}

		// Token: 0x040001B9 RID: 441
		private SignalManager _manager;
	}
}
