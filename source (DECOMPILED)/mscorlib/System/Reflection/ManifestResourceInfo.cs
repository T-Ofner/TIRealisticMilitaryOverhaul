using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002E5 RID: 741
	[ComVisible(true)]
	public class ManifestResourceInfo
	{
		// Token: 0x0600206F RID: 8303 RVA: 0x0007E387 File Offset: 0x0007C587
		public ManifestResourceInfo(Assembly containingAssembly, string containingFileName, ResourceLocation resourceLocation)
		{
			this._containingAssembly = containingAssembly;
			this._containingFileName = containingFileName;
			this._resourceLocation = resourceLocation;
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06002070 RID: 8304 RVA: 0x0007E3A4 File Offset: 0x0007C5A4
		public virtual Assembly ReferencedAssembly
		{
			get
			{
				return this._containingAssembly;
			}
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06002071 RID: 8305 RVA: 0x0007E3AC File Offset: 0x0007C5AC
		public virtual string FileName
		{
			get
			{
				return this._containingFileName;
			}
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06002072 RID: 8306 RVA: 0x0007E3B4 File Offset: 0x0007C5B4
		public virtual ResourceLocation ResourceLocation
		{
			get
			{
				return this._resourceLocation;
			}
		}

		// Token: 0x040011CB RID: 4555
		private Assembly _containingAssembly;

		// Token: 0x040011CC RID: 4556
		private string _containingFileName;

		// Token: 0x040011CD RID: 4557
		private ResourceLocation _resourceLocation;
	}
}
