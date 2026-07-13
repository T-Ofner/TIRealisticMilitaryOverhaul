using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200091E RID: 2334
	internal class ManagedErrorInfo : IErrorInfo
	{
		// Token: 0x06005603 RID: 22019 RVA: 0x0012988B File Offset: 0x00127A8B
		public ManagedErrorInfo(Exception e)
		{
			this.m_Exception = e;
		}

		// Token: 0x17000F08 RID: 3848
		// (get) Token: 0x06005604 RID: 22020 RVA: 0x0012989A File Offset: 0x00127A9A
		public Exception Exception
		{
			get
			{
				return this.m_Exception;
			}
		}

		// Token: 0x06005605 RID: 22021 RVA: 0x001298A2 File Offset: 0x00127AA2
		public int GetGUID(out Guid guid)
		{
			guid = Guid.Empty;
			return 0;
		}

		// Token: 0x06005606 RID: 22022 RVA: 0x001298B0 File Offset: 0x00127AB0
		public int GetSource(out string source)
		{
			source = this.m_Exception.Source;
			return 0;
		}

		// Token: 0x06005607 RID: 22023 RVA: 0x001298C0 File Offset: 0x00127AC0
		public int GetDescription(out string description)
		{
			description = this.m_Exception.Message;
			return 0;
		}

		// Token: 0x06005608 RID: 22024 RVA: 0x001298D0 File Offset: 0x00127AD0
		public int GetHelpFile(out string helpFile)
		{
			helpFile = this.m_Exception.HelpLink;
			return 0;
		}

		// Token: 0x06005609 RID: 22025 RVA: 0x001298E0 File Offset: 0x00127AE0
		public int GetHelpContext(out uint helpContext)
		{
			helpContext = 0U;
			return 0;
		}

		// Token: 0x04002DAF RID: 11695
		private Exception m_Exception;
	}
}
