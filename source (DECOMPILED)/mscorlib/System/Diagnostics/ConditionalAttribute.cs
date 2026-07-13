using System;
using System.Runtime.InteropServices;

namespace System.Diagnostics
{
	// Token: 0x02000A5F RID: 2655
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
	[ComVisible(true)]
	[Serializable]
	public sealed class ConditionalAttribute : Attribute
	{
		// Token: 0x06006169 RID: 24937 RVA: 0x00140232 File Offset: 0x0013E432
		public ConditionalAttribute(string conditionString)
		{
			this.m_conditionString = conditionString;
		}

		// Token: 0x1700116B RID: 4459
		// (get) Token: 0x0600616A RID: 24938 RVA: 0x00140241 File Offset: 0x0013E441
		public string ConditionString
		{
			get
			{
				return this.m_conditionString;
			}
		}

		// Token: 0x040030A5 RID: 12453
		private string m_conditionString;
	}
}
