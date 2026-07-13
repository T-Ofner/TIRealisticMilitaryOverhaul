using System;
using System.Collections.Generic;
using ModestTree;
using ModestTree.Util;

namespace Zenject
{
	// Token: 0x02000140 RID: 320
	public abstract class Signal<TDerived, TParam1, TParam2> : SignalBase, ISignal<TParam1, TParam2>, ISignalBase where TDerived : Signal<TDerived, TParam1, TParam2>
	{
		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060006D2 RID: 1746 RVA: 0x00012547 File Offset: 0x00010747
		public int NumListeners
		{
			get
			{
				return this._listeners.Count;
			}
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x00012554 File Offset: 0x00010754
		public void Listen(Action<TParam1, TParam2> listener)
		{
			if (this._listeners.Contains(listener))
			{
				Assert.CreateException("Tried to add method '{0}' to signal '{1}' but it has already been added", new object[]
				{
					listener.ToDebugString<TParam1, TParam2>(),
					base.GetType()
				});
			}
			this._listeners.Add(listener);
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x00012593 File Offset: 0x00010793
		public void Unlisten(Action<TParam1, TParam2> listener)
		{
			if (!this._listeners.Remove(listener))
			{
				Assert.CreateException("Tried to remove method '{0}' from signal '{1}' without adding it first", new object[]
				{
					listener.ToDebugString<TParam1, TParam2>(),
					base.GetType()
				});
			}
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x000125C6 File Offset: 0x000107C6
		public static TDerived operator +(Signal<TDerived, TParam1, TParam2> signal, Action<TParam1, TParam2> listener)
		{
			signal.Listen(listener);
			return (TDerived)((object)signal);
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x000125D5 File Offset: 0x000107D5
		public static TDerived operator -(Signal<TDerived, TParam1, TParam2> signal, Action<TParam1, TParam2> listener)
		{
			signal.Unlisten(listener);
			return (TDerived)((object)signal);
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x000125E4 File Offset: 0x000107E4
		public void Fire(TParam1 p1, TParam2 p2)
		{
			bool flag = base.Manager.Trigger(base.SignalId, new object[] { p1, p2 });
			flag |= this._listeners.Count > 0;
			this._tempListeners.Clear();
			for (int i = 0; i < this._listeners.Count; i++)
			{
				this._tempListeners.Add(this._listeners[i]);
			}
			for (int j = 0; j < this._tempListeners.Count; j++)
			{
				this._tempListeners[j](p1, p2);
			}
			if (base.Settings.RequiresHandler && !flag)
			{
				throw Assert.CreateException("Signal '{0}' was fired but no handlers were attached and the signal is marked to require a handler!", new object[] { base.SignalId });
			}
		}

		// Token: 0x040001B2 RID: 434
		private readonly List<Action<TParam1, TParam2>> _listeners = new List<Action<TParam1, TParam2>>();

		// Token: 0x040001B3 RID: 435
		private readonly List<Action<TParam1, TParam2>> _tempListeners = new List<Action<TParam1, TParam2>>();
	}
}
