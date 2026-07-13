using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200092A RID: 2346
	[ComVisible(true)]
	[Flags]
	[Serializable]
	public enum TypeLibImporterFlags
	{
		// Token: 0x04002DF8 RID: 11768
		PrimaryInteropAssembly = 1,
		// Token: 0x04002DF9 RID: 11769
		UnsafeInterfaces = 2,
		// Token: 0x04002DFA RID: 11770
		SafeArrayAsSystemArray = 4,
		// Token: 0x04002DFB RID: 11771
		TransformDispRetVals = 8,
		// Token: 0x04002DFC RID: 11772
		None = 0,
		// Token: 0x04002DFD RID: 11773
		PreventClassMembers = 16,
		// Token: 0x04002DFE RID: 11774
		ImportAsAgnostic = 2048,
		// Token: 0x04002DFF RID: 11775
		ImportAsItanium = 1024,
		// Token: 0x04002E00 RID: 11776
		ImportAsX64 = 512,
		// Token: 0x04002E01 RID: 11777
		ImportAsX86 = 256,
		// Token: 0x04002E02 RID: 11778
		ReflectionOnlyLoading = 4096,
		// Token: 0x04002E03 RID: 11779
		SerializableValueClasses = 32,
		// Token: 0x04002E04 RID: 11780
		NoDefineVersionResource = 8192,
		// Token: 0x04002E05 RID: 11781
		ImportAsArm = 16384
	}
}
