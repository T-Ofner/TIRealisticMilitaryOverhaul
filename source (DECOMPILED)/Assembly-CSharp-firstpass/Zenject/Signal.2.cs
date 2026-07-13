using System;
using System.Collections.Generic;
using ModestTree;
using ModestTree.Util;

namespace Zenject
{
	// Token: 0x0200013E RID: 318
	public abstract class Signal<TDerived, TParam1> : SignalBase, ISignal<TParam1>, ISignalBase where TDerived : Signal<TDerived, TParam1>
	{
		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x000123C1 File Offset: 0x000105C1
		public int NumListeners
		{
			get
			{
				return this._listeners.Count;
			}
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x000123CE File Offset: 0x000105CE
		public void Listen(Action<TParam1> listener)
		{
			if (this._listeners.Contains(listener))
			{
				throw Assert.CreateException("Tried to add method '{0}' to signal '{1}' but it has already been added", new object[]
				{
					listener.ToDebugString<TParam1>(),
					base.GetType()
				});
			}
			this._listeners.Add(listener);
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x0001240D File Offset: 0x0001060D
		public void Unlisten(Action<TParam1> listener)
		{
			if (!this._listeners.Remove(listener))
			{
				throw Assert.CreateException("Tried to remove method '{0}' from signal '{1}' without adding it first", new object[]
				{
					listener.ToDebugString<TParam1>(),
					base.GetType()
				});
			}
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x00012440 File Offset: 0x00010640
		public static TDerived operator +(Signal<TDerived, TParam1> signal, Action<TParam1> listener)
		{
			signal.Listen(listener);
			return (TDerived)((object)signal);
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x0001244F File Offset: 0x0001064F
		public static TDerived operator -(Signal<TDerived, TParam1> signal, Action<TParam1> listener)
		{
			signal.Unlisten(listener);
			return (TDerived)((object)signal);
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x00012460 File Offset: 0x00010660
		public void Fire(TParam1 p1)
		{
			bool flag = base.Manager.Trigger(base.SignalId, new object[] { p1 });
			flag |= this._listeners.Count > 0;
			this._tempListeners.Clear();
			for (int i = 0; i < this._listeners.Count; i++)
			{
				this._tempListeners.Add(this._listeners[i]);
			}
			for (int j = 0; j < this._tempListeners.Count; j++)
			{
				this._tempListeners[j](p1);
			}
			if (base.Settings.RequiresHandler && !flag)
			{
				throw Assert.CreateException("Signal '{0}' was fired but no handlers were attached and the signal is marked to require a handler!", new object[] { base.SignalId });
			}
		}

		// Token: 0x040001B0 RID: 432
		private readonly List<Action<TParam1>> _listeners = new List<Action<TParam1>>();

		// Token: 0x040001B1 RID: 433
		private readonly List<Action<TParam1>> _tempListeners = new List<Action<TParam1>>();
	}
}
