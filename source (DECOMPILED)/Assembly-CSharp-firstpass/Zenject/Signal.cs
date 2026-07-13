using System;
using System.Collections.Generic;
using ModestTree;
using ModestTree.Util;

namespace Zenject
{
	// Token: 0x0200013C RID: 316
	public abstract class Signal<TDerived> : SignalBase, ISignal, ISignalBase where TDerived : Signal<TDerived>
	{
		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060006BE RID: 1726 RVA: 0x00012246 File Offset: 0x00010446
		public int NumListeners
		{
			get
			{
				return this._listeners.Count;
			}
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x00012253 File Offset: 0x00010453
		public void Listen(Action listener)
		{
			if (this._listeners.Contains(listener))
			{
				throw Assert.CreateException("Tried to add method '{0}' to signal '{1}' but it has already been added", new object[]
				{
					listener.ToDebugString(),
					base.GetType()
				});
			}
			this._listeners.Add(listener);
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x00012292 File Offset: 0x00010492
		public void Unlisten(Action listener)
		{
			if (!this._listeners.Remove(listener))
			{
				throw Assert.CreateException("Tried to remove method '{0}' from signal '{1}' without adding it first", new object[]
				{
					listener.ToDebugString(),
					base.GetType()
				});
			}
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x000122C5 File Offset: 0x000104C5
		public static TDerived operator +(Signal<TDerived> signal, Action listener)
		{
			signal.Listen(listener);
			return (TDerived)((object)signal);
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x000122D4 File Offset: 0x000104D4
		public static TDerived operator -(Signal<TDerived> signal, Action listener)
		{
			signal.Unlisten(listener);
			return (TDerived)((object)signal);
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x000122E4 File Offset: 0x000104E4
		public void Fire()
		{
			bool flag = base.Manager.Trigger(base.SignalId, new object[0]);
			flag |= this._listeners.Count > 0;
			this._tempListeners.Clear();
			for (int i = 0; i < this._listeners.Count; i++)
			{
				this._tempListeners.Add(this._listeners[i]);
			}
			for (int j = 0; j < this._tempListeners.Count; j++)
			{
				this._tempListeners[j]();
			}
			if (base.Settings.RequiresHandler && !flag)
			{
				throw Assert.CreateException("Signal '{0}' was fired but no handlers were attached and the signal is marked to require a handler!", new object[] { base.SignalId });
			}
		}

		// Token: 0x040001AE RID: 430
		private readonly List<Action> _listeners = new List<Action>();

		// Token: 0x040001AF RID: 431
		private readonly List<Action> _tempListeners = new List<Action>();
	}
}
