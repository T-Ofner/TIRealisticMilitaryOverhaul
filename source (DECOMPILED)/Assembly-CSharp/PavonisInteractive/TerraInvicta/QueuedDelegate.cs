using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006DA RID: 1754
	public struct QueuedDelegate
	{
		// Token: 0x04001EFD RID: 7933
		public Delegate del;

		// Token: 0x04001EFE RID: 7934
		public GameEvent evt;

		// Token: 0x04001EFF RID: 7935
		public object[] sourceObjects;

		// Token: 0x04001F00 RID: 7936
		public string eventName;
	}
}
