using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x0200058E RID: 1422
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[Serializable]
	public sealed class FileIOPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x06003FA0 RID: 16288 RVA: 0x000E3028 File Offset: 0x000E1228
		public FileIOPermissionAttribute(SecurityAction action)
			: base(action)
		{
		}

		// Token: 0x17000A6C RID: 2668
		// (get) Token: 0x06003FA1 RID: 16289 RVA: 0x000E3031 File Offset: 0x000E1231
		// (set) Token: 0x06003FA2 RID: 16290 RVA: 0x000E3E7C File Offset: 0x000E207C
		[Obsolete("use newer properties")]
		public string All
		{
			get
			{
				throw new NotSupportedException("All");
			}
			set
			{
				this.append = value;
				this.path = value;
				this.read = value;
				this.write = value;
			}
		}

		// Token: 0x17000A6D RID: 2669
		// (get) Token: 0x06003FA3 RID: 16291 RVA: 0x000E3E9A File Offset: 0x000E209A
		// (set) Token: 0x06003FA4 RID: 16292 RVA: 0x000E3EA2 File Offset: 0x000E20A2
		public string Append
		{
			get
			{
				return this.append;
			}
			set
			{
				this.append = value;
			}
		}

		// Token: 0x17000A6E RID: 2670
		// (get) Token: 0x06003FA5 RID: 16293 RVA: 0x000E3EAB File Offset: 0x000E20AB
		// (set) Token: 0x06003FA6 RID: 16294 RVA: 0x000E3EB3 File Offset: 0x000E20B3
		public string PathDiscovery
		{
			get
			{
				return this.path;
			}
			set
			{
				this.path = value;
			}
		}

		// Token: 0x17000A6F RID: 2671
		// (get) Token: 0x06003FA7 RID: 16295 RVA: 0x000E3EBC File Offset: 0x000E20BC
		// (set) Token: 0x06003FA8 RID: 16296 RVA: 0x000E3EC4 File Offset: 0x000E20C4
		public string Read
		{
			get
			{
				return this.read;
			}
			set
			{
				this.read = value;
			}
		}

		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x06003FA9 RID: 16297 RVA: 0x000E3ECD File Offset: 0x000E20CD
		// (set) Token: 0x06003FAA RID: 16298 RVA: 0x000E3ED5 File Offset: 0x000E20D5
		public string Write
		{
			get
			{
				return this.write;
			}
			set
			{
				this.write = value;
			}
		}

		// Token: 0x17000A71 RID: 2673
		// (get) Token: 0x06003FAB RID: 16299 RVA: 0x000E3EDE File Offset: 0x000E20DE
		// (set) Token: 0x06003FAC RID: 16300 RVA: 0x000E3EE6 File Offset: 0x000E20E6
		public FileIOPermissionAccess AllFiles
		{
			get
			{
				return this.allFiles;
			}
			set
			{
				this.allFiles = value;
			}
		}

		// Token: 0x17000A72 RID: 2674
		// (get) Token: 0x06003FAD RID: 16301 RVA: 0x000E3EEF File Offset: 0x000E20EF
		// (set) Token: 0x06003FAE RID: 16302 RVA: 0x000E3EF7 File Offset: 0x000E20F7
		public FileIOPermissionAccess AllLocalFiles
		{
			get
			{
				return this.allLocalFiles;
			}
			set
			{
				this.allLocalFiles = value;
			}
		}

		// Token: 0x17000A73 RID: 2675
		// (get) Token: 0x06003FAF RID: 16303 RVA: 0x000E3F00 File Offset: 0x000E2100
		// (set) Token: 0x06003FB0 RID: 16304 RVA: 0x000E3F08 File Offset: 0x000E2108
		public string ChangeAccessControl
		{
			get
			{
				return this.changeAccessControl;
			}
			set
			{
				this.changeAccessControl = value;
			}
		}

		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x06003FB1 RID: 16305 RVA: 0x000E3F11 File Offset: 0x000E2111
		// (set) Token: 0x06003FB2 RID: 16306 RVA: 0x000E3F19 File Offset: 0x000E2119
		public string ViewAccessControl
		{
			get
			{
				return this.viewAccessControl;
			}
			set
			{
				this.viewAccessControl = value;
			}
		}

		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x06003FB3 RID: 16307 RVA: 0x00014B5A File Offset: 0x00012D5A
		// (set) Token: 0x06003FB4 RID: 16308 RVA: 0x000E3E7C File Offset: 0x000E207C
		public string ViewAndModify
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				this.append = value;
				this.path = value;
				this.read = value;
				this.write = value;
			}
		}

		// Token: 0x06003FB5 RID: 16309 RVA: 0x000E3F24 File Offset: 0x000E2124
		public override IPermission CreatePermission()
		{
			FileIOPermission fileIOPermission;
			if (base.Unrestricted)
			{
				fileIOPermission = new FileIOPermission(PermissionState.Unrestricted);
			}
			else
			{
				fileIOPermission = new FileIOPermission(PermissionState.None);
				if (this.append != null)
				{
					fileIOPermission.AddPathList(FileIOPermissionAccess.Append, this.append);
				}
				if (this.path != null)
				{
					fileIOPermission.AddPathList(FileIOPermissionAccess.PathDiscovery, this.path);
				}
				if (this.read != null)
				{
					fileIOPermission.AddPathList(FileIOPermissionAccess.Read, this.read);
				}
				if (this.write != null)
				{
					fileIOPermission.AddPathList(FileIOPermissionAccess.Write, this.write);
				}
			}
			return fileIOPermission;
		}

		// Token: 0x0400203F RID: 8255
		private string append;

		// Token: 0x04002040 RID: 8256
		private string path;

		// Token: 0x04002041 RID: 8257
		private string read;

		// Token: 0x04002042 RID: 8258
		private string write;

		// Token: 0x04002043 RID: 8259
		private FileIOPermissionAccess allFiles;

		// Token: 0x04002044 RID: 8260
		private FileIOPermissionAccess allLocalFiles;

		// Token: 0x04002045 RID: 8261
		private string changeAccessControl;

		// Token: 0x04002046 RID: 8262
		private string viewAccessControl;
	}
}
