using System;

namespace JetBrains.Annotations
{
	// Token: 0x020000BC RID: 188
	[AttributeUsage(AttributeTargets.Parameter)]
	public sealed class AssertionConditionAttribute : Attribute
	{
		// Token: 0x0600030C RID: 780 RVA: 0x00005811 File Offset: 0x00003A11
		public AssertionConditionAttribute(AssertionConditionType conditionType)
		{
			this.ConditionType = conditionType;
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600030D RID: 781 RVA: 0x00005822 File Offset: 0x00003A22
		public AssertionConditionType ConditionType { get; }
	}
}
