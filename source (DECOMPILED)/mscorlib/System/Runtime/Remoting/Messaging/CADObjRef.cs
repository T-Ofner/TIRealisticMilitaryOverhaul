using System;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020007FB RID: 2043
	internal class CADObjRef
	{
		// Token: 0x060051F1 RID: 20977 RVA: 0x00121D2C File Offset: 0x0011FF2C
		public CADObjRef(ObjRef o, int sourceDomain)
		{
			this.objref = o;
			this.TypeInfo = o.SerializeType();
			this.SourceDomain = sourceDomain;
		}

		// Token: 0x17000DF8 RID: 3576
		// (get) Token: 0x060051F2 RID: 20978 RVA: 0x00121D4E File Offset: 0x0011FF4E
		public string TypeName
		{
			get
			{
				return this.objref.TypeInfo.TypeName;
			}
		}

		// Token: 0x17000DF9 RID: 3577
		// (get) Token: 0x060051F3 RID: 20979 RVA: 0x00121D60 File Offset: 0x0011FF60
		public string URI
		{
			get
			{
				return this.objref.URI;
			}
		}

		// Token: 0x04002AEA RID: 10986
		internal ObjRef objref;

		// Token: 0x04002AEB RID: 10987
		internal int SourceDomain;

		// Token: 0x04002AEC RID: 10988
		internal byte[] TypeInfo;
	}
}
