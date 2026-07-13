using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000707 RID: 1799
	public static class TIFrameCounter
	{
		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x06002AFC RID: 11004 RVA: 0x000E99DE File Offset: 0x000E7BDE
		public static int FrameCount
		{
			get
			{
				return TIMutableFrameCounter.FrameCount;
			}
		}
	}
}
