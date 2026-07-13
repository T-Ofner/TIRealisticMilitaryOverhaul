using System;

namespace UnityEngine.Scripting.APIUpdating
{
	// Token: 0x020002B6 RID: 694
	internal struct MovedFromAttributeData
	{
		// Token: 0x06001C16 RID: 7190 RVA: 0x0002D888 File Offset: 0x0002BA88
		public void Set(bool autoUpdateAPI, string sourceNamespace = null, string sourceAssembly = null, string sourceClassName = null)
		{
			this.className = sourceClassName;
			this.classHasChanged = this.className != null;
			this.nameSpace = sourceNamespace;
			this.nameSpaceHasChanged = this.nameSpace != null;
			this.assembly = sourceAssembly;
			this.assemblyHasChanged = this.assembly != null;
			this.autoUdpateAPI = autoUpdateAPI;
		}

		// Token: 0x04000912 RID: 2322
		public string className;

		// Token: 0x04000913 RID: 2323
		public string nameSpace;

		// Token: 0x04000914 RID: 2324
		public string assembly;

		// Token: 0x04000915 RID: 2325
		public bool classHasChanged;

		// Token: 0x04000916 RID: 2326
		public bool nameSpaceHasChanged;

		// Token: 0x04000917 RID: 2327
		public bool assemblyHasChanged;

		// Token: 0x04000918 RID: 2328
		public bool autoUdpateAPI;
	}
}
