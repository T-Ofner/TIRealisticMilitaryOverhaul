using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000921 RID: 2337
	[Flags]
	public enum RegistrationClassContext
	{
		// Token: 0x04002DBF RID: 11711
		DisableActivateAsActivator = 32768,
		// Token: 0x04002DC0 RID: 11712
		EnableActivateAsActivator = 65536,
		// Token: 0x04002DC1 RID: 11713
		EnableCodeDownload = 8192,
		// Token: 0x04002DC2 RID: 11714
		FromDefaultContext = 131072,
		// Token: 0x04002DC3 RID: 11715
		InProcessHandler = 2,
		// Token: 0x04002DC4 RID: 11716
		InProcessHandler16 = 32,
		// Token: 0x04002DC5 RID: 11717
		InProcessServer = 1,
		// Token: 0x04002DC6 RID: 11718
		InProcessServer16 = 8,
		// Token: 0x04002DC7 RID: 11719
		LocalServer = 4,
		// Token: 0x04002DC8 RID: 11720
		NoCodeDownload = 1024,
		// Token: 0x04002DC9 RID: 11721
		NoCustomMarshal = 4096,
		// Token: 0x04002DCA RID: 11722
		NoFailureLog = 16384,
		// Token: 0x04002DCB RID: 11723
		RemoteServer = 16,
		// Token: 0x04002DCC RID: 11724
		Reserved1 = 64,
		// Token: 0x04002DCD RID: 11725
		Reserved2 = 128,
		// Token: 0x04002DCE RID: 11726
		Reserved3 = 256,
		// Token: 0x04002DCF RID: 11727
		Reserved4 = 512,
		// Token: 0x04002DD0 RID: 11728
		Reserved5 = 2048
	}
}
