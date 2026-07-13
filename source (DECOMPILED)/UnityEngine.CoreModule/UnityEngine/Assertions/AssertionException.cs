using System;

namespace UnityEngine.Assertions
{
	// Token: 0x0200043E RID: 1086
	public class AssertionException : Exception
	{
		// Token: 0x06002544 RID: 9540 RVA: 0x0003E3EF File Offset: 0x0003C5EF
		public AssertionException(string message, string userMessage)
			: base(message)
		{
			this.m_UserMessage = userMessage;
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x06002545 RID: 9541 RVA: 0x0003E404 File Offset: 0x0003C604
		public override string Message
		{
			get
			{
				string text = base.Message;
				bool flag = this.m_UserMessage != null;
				if (flag)
				{
					text = this.m_UserMessage + "\n" + text;
				}
				return text;
			}
		}

		// Token: 0x04000E60 RID: 3680
		private string m_UserMessage;
	}
}
