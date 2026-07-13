using System;
using System.Collections.Generic;
using ModestTree;
using ModestTree.Util;

namespace Zenject
{
	// Token: 0x02000144 RID: 324
	public abstract class Signal<TDerived, TParam1, TParam2, TParam3, TParam4> : SignalBase, ISignal<TParam1, TParam2, TParam3, TParam4>, ISignalBase where TDerived : Signal<TDerived, TParam1, TParam2, TParam3, TParam4>
	{
		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060006E6 RID: 1766 RVA: 0x0001286F File Offset: 0x00010A6F
		public int NumListeners
		{
			get
			{
				return this._listeners.Count;
			}
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x0001287C File Offset: 0x00010A7C
		public void Listen(Action<TParam1, TParam2, TParam3, TParam4> listener)
		{
			if (this._listeners.Contains(listener))
			{
				throw Assert.CreateException("Tried to add method '{0}' to signal '{1}' but it has already been added", new object[]
				{
					listener.ToDebugString<TParam1, TParam2, TParam3, TParam4>(),
					base.GetType()
				});
			}
			this._listeners.Add(listener);
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x000128BB File Offset: 0x00010ABB
		public void Unlisten(Action<TParam1, TParam2, TParam3, TParam4> listener)
		{
			if (!this._listeners.Remove(listener))
			{
				throw Assert.CreateException("Tried to remove method '{0}' from signal '{1}' without adding it first", new object[]
				{
					listener.ToDebugString<TParam1, TParam2, TParam3, TParam4>(),
					base.GetType()
				});
			}
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x000128EE File Offset: 0x00010AEE
		public static TDerived operator +(Signal<TDerived, TParam1, TParam2, TParam3, TParam4> signal, Action<TParam1, TParam2, TParam3, TParam4> listener)
		{
			signal.Listen(listener);
			return (TDerived)((object)signal);
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x000128FD File Offset: 0x00010AFD
		public static TDerived operator -(Signal<TDerived, TParam1, TParam2, TParam3, TParam4> signal, Action<TParam1, TParam2, TParam3, TParam4> listener)
		{
			signal.Unlisten(listener);
			return (TDerived)((object)signal);
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x0001290C File Offset: 0x00010B0C
		public void Fire(TParam1 p1, TParam2 p2, TParam3 p3, TParam4 p4)
		{
			bool flag = base.Manager.Trigger(base.SignalId, new object[] { p1, p2, p3, p4 });
			flag |= this._listeners.Count > 0;
			this._tempListeners.Clear();
			for (int i = 0; i < this._listeners.Count; i++)
			{
				this._tempListeners.Add(this._listeners[i]);
			}
			for (int j = 0; j < this._tempListeners.Count; j++)
			{
				this._tempListeners[j](p1, p2, p3, p4);
			}
			if (base.Settings.RequiresHandler && !flag)
			{
				throw Assert.CreateException("Signal '{0}' was fired but no handlers were attached and the signal is marked to require a handler!", new object[] { base.SignalId });
			}
		}

		// Token: 0x040001B6 RID: 438
		private readonly List<Action<TParam1, TParam2, TParam3, TParam4>> _listeners = new List<Action<TParam1, TParam2, TParam3, TParam4>>();

		// Token: 0x040001B7 RID: 439
		private readonly List<Action<TParam1, TParam2, TParam3, TParam4>> _tempListeners = new List<Action<TParam1, TParam2, TParam3, TParam4>>();
	}
}
