using System;

namespace UnityEngine.Windows.Speech
{
	// Token: 0x02000273 RID: 627
	public struct PhraseRecognizedEventArgs
	{
		// Token: 0x06001AA6 RID: 6822 RVA: 0x0002A976 File Offset: 0x00028B76
		internal PhraseRecognizedEventArgs(string text, ConfidenceLevel confidence, SemanticMeaning[] semanticMeanings, DateTime phraseStartTime, TimeSpan phraseDuration)
		{
			this.text = text;
			this.confidence = confidence;
			this.semanticMeanings = semanticMeanings;
			this.phraseStartTime = phraseStartTime;
			this.phraseDuration = phraseDuration;
		}

		// Token: 0x040008A8 RID: 2216
		public readonly ConfidenceLevel confidence;

		// Token: 0x040008A9 RID: 2217
		public readonly SemanticMeaning[] semanticMeanings;

		// Token: 0x040008AA RID: 2218
		public readonly string text;

		// Token: 0x040008AB RID: 2219
		public readonly DateTime phraseStartTime;

		// Token: 0x040008AC RID: 2220
		public readonly TimeSpan phraseDuration;
	}
}
