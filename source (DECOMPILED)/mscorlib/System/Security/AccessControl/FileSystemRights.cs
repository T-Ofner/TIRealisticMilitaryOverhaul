using System;

namespace System.Security.AccessControl
{
	// Token: 0x020005ED RID: 1517
	[Flags]
	public enum FileSystemRights
	{
		// Token: 0x040021A5 RID: 8613
		ListDirectory = 1,
		// Token: 0x040021A6 RID: 8614
		ReadData = 1,
		// Token: 0x040021A7 RID: 8615
		CreateFiles = 2,
		// Token: 0x040021A8 RID: 8616
		WriteData = 2,
		// Token: 0x040021A9 RID: 8617
		AppendData = 4,
		// Token: 0x040021AA RID: 8618
		CreateDirectories = 4,
		// Token: 0x040021AB RID: 8619
		ReadExtendedAttributes = 8,
		// Token: 0x040021AC RID: 8620
		WriteExtendedAttributes = 16,
		// Token: 0x040021AD RID: 8621
		ExecuteFile = 32,
		// Token: 0x040021AE RID: 8622
		Traverse = 32,
		// Token: 0x040021AF RID: 8623
		DeleteSubdirectoriesAndFiles = 64,
		// Token: 0x040021B0 RID: 8624
		ReadAttributes = 128,
		// Token: 0x040021B1 RID: 8625
		WriteAttributes = 256,
		// Token: 0x040021B2 RID: 8626
		Write = 278,
		// Token: 0x040021B3 RID: 8627
		Delete = 65536,
		// Token: 0x040021B4 RID: 8628
		ReadPermissions = 131072,
		// Token: 0x040021B5 RID: 8629
		Read = 131209,
		// Token: 0x040021B6 RID: 8630
		ReadAndExecute = 131241,
		// Token: 0x040021B7 RID: 8631
		Modify = 197055,
		// Token: 0x040021B8 RID: 8632
		ChangePermissions = 262144,
		// Token: 0x040021B9 RID: 8633
		TakeOwnership = 524288,
		// Token: 0x040021BA RID: 8634
		Synchronize = 1048576,
		// Token: 0x040021BB RID: 8635
		FullControl = 2032127
	}
}
