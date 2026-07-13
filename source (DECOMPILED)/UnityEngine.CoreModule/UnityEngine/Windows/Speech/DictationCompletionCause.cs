using System;

namespace UnityEngine.Windows.Speech
{
	// Token: 0x02000271 RID: 625
	public enum DictationCompletionCause
	{
		// Token: 0x0400089E RID: 2206
		Complete,
		// Token: 0x0400089F RID: 2207
		AudioQualityFailure,
		// Token: 0x040008A0 RID: 2208
		Canceled,
		// Token: 0x040008A1 RID: 2209
		TimeoutExceeded,
		// Token: 0x040008A2 RID: 2210
		PauseLimitExceeded,
		// Token: 0x040008A3 RID: 2211
		NetworkFailure,
		// Token: 0x040008A4 RID: 2212
		MicrophoneUnavailable,
		// Token: 0x040008A5 RID: 2213
		UnknownError
	}
}
