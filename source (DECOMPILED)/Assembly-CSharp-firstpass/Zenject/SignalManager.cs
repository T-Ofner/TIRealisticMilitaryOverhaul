using System;
using System.Collections.Generic;
using System.Linq;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000157 RID: 343
	public class SignalManager : ILateDisposable
	{
		// Token: 0x06000748 RID: 1864 RVA: 0x000139B3 File Offset: 0x00011BB3
		public int GetNumHandlers(BindingId signalType)
		{
			return this.GetList(signalType).Count<ISignalHandler>();
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x000139C1 File Offset: 0x00011BC1
		public bool IsHandlerRegistered(BindingId signalType)
		{
			return this.GetList(signalType).Count > 0;
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x000139D4 File Offset: 0x00011BD4
		private List<ISignalHandler> GetList(BindingId signalType)
		{
			List<ISignalHandler> list;
			if (!this._signalHandlers.TryGetValue(signalType, out list))
			{
				list = new List<ISignalHandler>();
				this._signalHandlers.Add(signalType, list);
			}
			return list;
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x00013A05 File Offset: 0x00011C05
		public void Register(BindingId signalType, ISignalHandler handler)
		{
			this.GetList(signalType).Add(handler);
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x00013A14 File Offset: 0x00011C14
		public void Unregister(BindingId signalType, ISignalHandler handler)
		{
			this.GetList(signalType).RemoveWithConfirm(handler);
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x00013A23 File Offset: 0x00011C23
		public void LateDispose()
		{
			Assert.Warn(this._signalHandlers.Values.SelectMany<List<ISignalHandler>, ISignalHandler>((List<ISignalHandler> x) => x).IsEmpty<ISignalHandler>(), "Found signals still registered on SignalManager");
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x00013A64 File Offset: 0x00011C64
		public bool Trigger(BindingId signalType, object[] args)
		{
			List<ISignalHandler> list = this.GetList(signalType);
			if (list.Count == 0)
			{
				return false;
			}
			foreach (ISignalHandler signalHandler in list)
			{
				signalHandler.Execute(args);
			}
			return true;
		}

		// Token: 0x040001D5 RID: 469
		private readonly Dictionary<BindingId, List<ISignalHandler>> _signalHandlers = new Dictionary<BindingId, List<ISignalHandler>>();
	}
}
