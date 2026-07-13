using System;

namespace UnityEngine.Windows.Speech
{
	// Token: 0x02000275 RID: 629
	public sealed class GrammarRecognizer : PhraseRecognizer
	{
		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x06001AAB RID: 6827 RVA: 0x0002AA4D File Offset: 0x00028C4D
		// (set) Token: 0x06001AAC RID: 6828 RVA: 0x0002AA55 File Offset: 0x00028C55
		public string GrammarFilePath { get; private set; }

		// Token: 0x06001AAD RID: 6829 RVA: 0x0002AA5E File Offset: 0x00028C5E
		public GrammarRecognizer(string grammarFilePath)
			: this(grammarFilePath, ConfidenceLevel.Medium)
		{
		}

		// Token: 0x06001AAE RID: 6830 RVA: 0x0002AA6C File Offset: 0x00028C6C
		public GrammarRecognizer(string grammarFilePath, ConfidenceLevel minimumConfidence)
		{
			bool flag = grammarFilePath == null;
			if (flag)
			{
				throw new ArgumentNullException("grammarFilePath");
			}
			bool flag2 = grammarFilePath.Length == 0;
			if (flag2)
			{
				throw new ArgumentException("Grammar file path cannot be empty.");
			}
			this.GrammarFilePath = grammarFilePath;
			this.m_Recognizer = PhraseRecognizer.CreateFromGrammarFile(this, grammarFilePath, minimumConfidence);
		}
	}
}
