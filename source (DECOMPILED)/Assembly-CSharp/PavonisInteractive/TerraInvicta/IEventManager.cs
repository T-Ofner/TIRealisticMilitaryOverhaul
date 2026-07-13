using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006DF RID: 1759
	public interface IEventManager
	{
		// Token: 0x060028F5 RID: 10485
		void AddListener<T>(EventManager.EventDelegate<T> del, string eventName = null, object preFilterObject = null, bool queueable = true, bool callOnce = false) where T : GameEvent;

		// Token: 0x060028F6 RID: 10486
		void RemoveListener<T>(EventManager.EventDelegate<T> del, string eventName = null) where T : GameEvent;

		// Token: 0x060028F7 RID: 10487
		void TriggerEvent(GameEvent evt, string eventName = null, params object[] sourceObjects);
	}
}
