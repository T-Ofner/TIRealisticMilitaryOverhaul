using System;

namespace LapinerTools.Steam.Data
{
	// Token: 0x02000531 RID: 1329
	public class EventArgsBase : EventArgs
	{
		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x060021CD RID: 8653 RVA: 0x000B1171 File Offset: 0x000AF371
		// (set) Token: 0x060021CE RID: 8654 RVA: 0x000B1179 File Offset: 0x000AF379
		public bool IsError { get; set; }

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x060021CF RID: 8655 RVA: 0x000B1182 File Offset: 0x000AF382
		// (set) Token: 0x060021D0 RID: 8656 RVA: 0x000B118A File Offset: 0x000AF38A
		public string ErrorMessage { get; set; }

		// Token: 0x060021D1 RID: 8657 RVA: 0x000B1193 File Offset: 0x000AF393
		public EventArgsBase()
		{
		}

		// Token: 0x060021D2 RID: 8658 RVA: 0x000B119B File Offset: 0x000AF39B
		public EventArgsBase(EventArgsBase p_copyFromArgs)
		{
			if (p_copyFromArgs != null)
			{
				this.IsError = p_copyFromArgs.IsError;
				this.ErrorMessage = p_copyFromArgs.ErrorMessage;
			}
		}
	}
}
