using System;

namespace UnityEngine.Playables
{
	// Token: 0x020003F4 RID: 1012
	public class Notification : INotification
	{
		// Token: 0x06002295 RID: 8853 RVA: 0x0003A447 File Offset: 0x00038647
		public Notification(string name)
		{
			this.id = new PropertyName(name);
		}

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x06002296 RID: 8854 RVA: 0x0003A45D File Offset: 0x0003865D
		public PropertyName id { get; }
	}
}
