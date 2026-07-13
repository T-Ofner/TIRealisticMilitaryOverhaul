using System;

namespace System.Security.AccessControl
{
	// Token: 0x020005CB RID: 1483
	public enum AceType : byte
	{
		// Token: 0x04002139 RID: 8505
		AccessAllowed,
		// Token: 0x0400213A RID: 8506
		AccessDenied,
		// Token: 0x0400213B RID: 8507
		SystemAudit,
		// Token: 0x0400213C RID: 8508
		SystemAlarm,
		// Token: 0x0400213D RID: 8509
		AccessAllowedCompound,
		// Token: 0x0400213E RID: 8510
		AccessAllowedObject,
		// Token: 0x0400213F RID: 8511
		AccessDeniedObject,
		// Token: 0x04002140 RID: 8512
		SystemAuditObject,
		// Token: 0x04002141 RID: 8513
		SystemAlarmObject,
		// Token: 0x04002142 RID: 8514
		AccessAllowedCallback,
		// Token: 0x04002143 RID: 8515
		AccessDeniedCallback,
		// Token: 0x04002144 RID: 8516
		AccessAllowedCallbackObject,
		// Token: 0x04002145 RID: 8517
		AccessDeniedCallbackObject,
		// Token: 0x04002146 RID: 8518
		SystemAuditCallback,
		// Token: 0x04002147 RID: 8519
		SystemAlarmCallback,
		// Token: 0x04002148 RID: 8520
		SystemAuditCallbackObject,
		// Token: 0x04002149 RID: 8521
		SystemAlarmCallbackObject,
		// Token: 0x0400214A RID: 8522
		MaxDefinedAceType = 16
	}
}
