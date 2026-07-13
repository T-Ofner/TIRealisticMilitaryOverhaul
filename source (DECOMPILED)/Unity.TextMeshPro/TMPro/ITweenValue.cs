using System;

namespace TMPro
{
	// Token: 0x0200001C RID: 28
	internal interface ITweenValue
	{
		// Token: 0x06000082 RID: 130
		void TweenValue(float floatPercentage);

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000083 RID: 131
		bool ignoreTimeScale { get; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000084 RID: 132
		float duration { get; }

		// Token: 0x06000085 RID: 133
		bool ValidTarget();
	}
}
