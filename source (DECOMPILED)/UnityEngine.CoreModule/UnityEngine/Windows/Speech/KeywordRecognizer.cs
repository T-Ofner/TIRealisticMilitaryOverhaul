using System;
using System.Collections.Generic;

namespace UnityEngine.Windows.Speech
{
	// Token: 0x02000274 RID: 628
	public sealed class KeywordRecognizer : PhraseRecognizer
	{
		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x06001AA7 RID: 6823 RVA: 0x0002A99E File Offset: 0x00028B9E
		// (set) Token: 0x06001AA8 RID: 6824 RVA: 0x0002A9A6 File Offset: 0x00028BA6
		public IEnumerable<string> Keywords { get; private set; }

		// Token: 0x06001AA9 RID: 6825 RVA: 0x0002A9AF File Offset: 0x00028BAF
		public KeywordRecognizer(string[] keywords)
			: this(keywords, ConfidenceLevel.Medium)
		{
		}

		// Token: 0x06001AAA RID: 6826 RVA: 0x0002A9BC File Offset: 0x00028BBC
		public KeywordRecognizer(string[] keywords, ConfidenceLevel minimumConfidence)
		{
			bool flag = keywords == null;
			if (flag)
			{
				throw new ArgumentNullException("keywords");
			}
			bool flag2 = keywords.Length == 0;
			if (flag2)
			{
				throw new ArgumentException("At least one keyword must be specified.", "keywords");
			}
			int num = keywords.Length;
			for (int i = 0; i < num; i++)
			{
				bool flag3 = keywords[i] == null;
				if (flag3)
				{
					throw new ArgumentNullException(string.Format("Keyword at index {0} is null.", i));
				}
			}
			this.Keywords = keywords;
			this.m_Recognizer = PhraseRecognizer.CreateFromKeywords(this, keywords, minimumConfidence);
		}
	}
}
