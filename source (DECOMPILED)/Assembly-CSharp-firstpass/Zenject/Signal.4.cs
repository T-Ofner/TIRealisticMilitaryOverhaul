using System;
using System.Collections.Generic;
using ModestTree;
using ModestTree.Util;

namespace Zenject
{
	// Token: 0x02000142 RID: 322
	public abstract class Signal<TDerived, TParam1, TParam2, TParam3> : SignalBase, ISignal<TParam1, TParam2, TParam3>, ISignalBase where TDerived : Signal<TDerived, TParam1, TParam2, TParam3>
	{
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060006DC RID: 1756 RVA: 0x000126D5 File Offset: 0x000108D5
		public int NumListeners
		{
			get
			{
				return this._listeners.Count;
			}
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x000126E2 File Offset: 0x000108E2
		public void Listen(Action<TParam1, TParam2, TParam3> listener)
		{
			if (this._listeners.Contains(listener))
			{
				throw Assert.CreateException("Tried to add method '{0}' to signal '{1}' but it has already been added", new object[]
				{
					listener.ToDebugString<TParam1, TParam2, TParam3>(),
					base.GetType()
				});
			}
			this._listeners.Add(listener);
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x00012721 File Offset: 0x00010921
		public void Unlisten(Action<TParam1, TParam2, TParam3> listener)
		{
			if (!this._listeners.Remove(listener))
			{
				throw Assert.CreateException("Tried to remove method '{0}' from signal '{1}' without adding it first", new object[]
				{
					listener.ToDebugString<TParam1, TParam2, TParam3>(),
					base.GetType()
				});
			}
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x00012754 File Offset: 0x00010954
		public static TDerived operator +(Signal<TDerived, TParam1, TParam2, TParam3> signal, Action<TParam1, TParam2, TParam3> listener)
		{
			signal.Listen(listener);
			return (TDerived)((object)signal);
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x00012763 File Offset: 0x00010963
		public static TDerived operator -(Signal<TDerived, TParam1, TParam2, TParam3> signal, Action<TParam1, TParam2, TParam3> listener)
		{
			signal.Unlisten(listener);
			return (TDerived)((object)signal);
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x00012774 File Offset: 0x00010974
		public void Fire(TParam1 p1, TParam2 p2, TParam3 p3)
		{
			bool flag = base.Manager.Trigger(base.SignalId, new object[] { p1, p2, p3 });
			flag |= this._listeners.Count > 0;
			this._tempListeners.Clear();
			for (int i = 0; i < this._listeners.Count; i++)
			{
				this._tempListeners.Add(this._listeners[i]);
			}
			for (int j = 0; j < this._tempListeners.Count; j++)
			{
				this._tempListeners[j](p1, p2, p3);
			}
			if (base.Settings.RequiresHandler && !flag)
			{
				throw Assert.CreateException("Signal '{0}' was fired but no handlers were attached and the signal is marked to require a handler!", new object[] { base.SignalId });
			}
		}

		// Token: 0x040001B4 RID: 436
		private readonly List<Action<TParam1, TParam2, TParam3>> _listeners = new List<Action<TParam1, TParam2, TParam3>>();

		// Token: 0x040001B5 RID: 437
		private readonly List<Action<TParam1, TParam2, TParam3>> _tempListeners = new List<Action<TParam1, TParam2, TParam3>>();
	}
}
