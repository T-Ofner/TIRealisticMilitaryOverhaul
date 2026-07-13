using System;

namespace UnityEngine.Windows.Speech
{
	// Token: 0x0200026F RID: 623
	public enum SpeechError
	{
		// Token: 0x0400088F RID: 2191
		NoError,
		// Token: 0x04000890 RID: 2192
		TopicLanguageNotSupported,
		// Token: 0x04000891 RID: 2193
		GrammarLanguageMismatch,
		// Token: 0x04000892 RID: 2194
		GrammarCompilationFailure,
		// Token: 0x04000893 RID: 2195
		AudioQualityFailure,
		// Token: 0x04000894 RID: 2196
		PauseLimitExceeded,
		// Token: 0x04000895 RID: 2197
		TimeoutExceeded,
		// Token: 0x04000896 RID: 2198
		NetworkFailure,
		// Token: 0x04000897 RID: 2199
		MicrophoneUnavailable,
		// Token: 0x04000898 RID: 2200
		UnknownError
	}
}
