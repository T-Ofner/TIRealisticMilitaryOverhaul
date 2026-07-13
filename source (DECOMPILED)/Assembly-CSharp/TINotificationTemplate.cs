using System;
using System.Collections.Generic;

// Token: 0x020002CC RID: 716
public class TINotificationTemplate : TIDataTemplate
{
	// Token: 0x04000D53 RID: 3411
	public string alertHammerLoc;

	// Token: 0x04000D54 RID: 3412
	public bool allowAnyChanges;

	// Token: 0x04000D55 RID: 3413
	public bool allowAlertChanges;

	// Token: 0x04000D56 RID: 3414
	public NotificationAudience alertAudience;

	// Token: 0x04000D57 RID: 3415
	public bool firstAlertOverride;

	// Token: 0x04000D58 RID: 3416
	public NotificationAudience newsFeedAudience;

	// Token: 0x04000D59 RID: 3417
	public NotificationAudience timerAudience;

	// Token: 0x04000D5A RID: 3418
	public SummaryHandling summaryAudience;

	// Token: 0x04000D5B RID: 3419
	public StackingBehavior stacking;

	// Token: 0x04000D5C RID: 3420
	public List<string> unlockingObjectives;
}
