using System;
using UnityEngine.Scripting;

namespace UnityEngine.Playables
{
	// Token: 0x020003F0 RID: 1008
	[RequiredByNativeCode]
	public interface INotificationReceiver
	{
		// Token: 0x0600228A RID: 8842
		[RequiredByNativeCode]
		void OnNotify(Playable origin, INotification notification, object context);
	}
}
