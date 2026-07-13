using System;
using System.Runtime.InteropServices;

namespace System.Diagnostics
{
	// Token: 0x02000A64 RID: 2660
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Module, AllowMultiple = false)]
	public sealed class DebuggableAttribute : Attribute
	{
		// Token: 0x0600616F RID: 24943 RVA: 0x00140249 File Offset: 0x0013E449
		public DebuggableAttribute(bool isJITTrackingEnabled, bool isJITOptimizerDisabled)
		{
			this.m_debuggingModes = DebuggableAttribute.DebuggingModes.None;
			if (isJITTrackingEnabled)
			{
				this.m_debuggingModes |= DebuggableAttribute.DebuggingModes.Default;
			}
			if (isJITOptimizerDisabled)
			{
				this.m_debuggingModes |= DebuggableAttribute.DebuggingModes.DisableOptimizations;
			}
		}

		// Token: 0x06006170 RID: 24944 RVA: 0x0014027E File Offset: 0x0013E47E
		public DebuggableAttribute(DebuggableAttribute.DebuggingModes modes)
		{
			this.m_debuggingModes = modes;
		}

		// Token: 0x1700116C RID: 4460
		// (get) Token: 0x06006171 RID: 24945 RVA: 0x0014028D File Offset: 0x0013E48D
		public bool IsJITTrackingEnabled
		{
			get
			{
				return (this.m_debuggingModes & DebuggableAttribute.DebuggingModes.Default) > DebuggableAttribute.DebuggingModes.None;
			}
		}

		// Token: 0x1700116D RID: 4461
		// (get) Token: 0x06006172 RID: 24946 RVA: 0x0014029A File Offset: 0x0013E49A
		public bool IsJITOptimizerDisabled
		{
			get
			{
				return (this.m_debuggingModes & DebuggableAttribute.DebuggingModes.DisableOptimizations) > DebuggableAttribute.DebuggingModes.None;
			}
		}

		// Token: 0x1700116E RID: 4462
		// (get) Token: 0x06006173 RID: 24947 RVA: 0x001402AB File Offset: 0x0013E4AB
		public DebuggableAttribute.DebuggingModes DebuggingFlags
		{
			get
			{
				return this.m_debuggingModes;
			}
		}

		// Token: 0x040030A6 RID: 12454
		private DebuggableAttribute.DebuggingModes m_debuggingModes;

		// Token: 0x02000A65 RID: 2661
		[Flags]
		[ComVisible(true)]
		public enum DebuggingModes
		{
			// Token: 0x040030A8 RID: 12456
			None = 0,
			// Token: 0x040030A9 RID: 12457
			Default = 1,
			// Token: 0x040030AA RID: 12458
			DisableOptimizations = 256,
			// Token: 0x040030AB RID: 12459
			IgnoreSymbolStoreSequencePoints = 2,
			// Token: 0x040030AC RID: 12460
			EnableEditAndContinue = 4
		}
	}
}
