using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Contexts;

namespace System.Runtime.Remoting
{
	// Token: 0x02000747 RID: 1863
	[ComVisible(true)]
	public class ActivatedClientTypeEntry : TypeEntry
	{
		// Token: 0x06004D2B RID: 19755 RVA: 0x00116E24 File Offset: 0x00115024
		public ActivatedClientTypeEntry(Type type, string appUrl)
		{
			base.AssemblyName = type.Assembly.FullName;
			base.TypeName = type.FullName;
			this.applicationUrl = appUrl;
			this.obj_type = type;
		}

		// Token: 0x06004D2C RID: 19756 RVA: 0x00116E58 File Offset: 0x00115058
		public ActivatedClientTypeEntry(string typeName, string assemblyName, string appUrl)
		{
			base.AssemblyName = assemblyName;
			base.TypeName = typeName;
			this.applicationUrl = appUrl;
			Assembly assembly = Assembly.Load(assemblyName);
			this.obj_type = assembly.GetType(typeName);
			if (this.obj_type == null)
			{
				throw new RemotingException("Type not found: " + typeName + ", " + assemblyName);
			}
		}

		// Token: 0x17000CDD RID: 3293
		// (get) Token: 0x06004D2D RID: 19757 RVA: 0x00116EB9 File Offset: 0x001150B9
		public string ApplicationUrl
		{
			get
			{
				return this.applicationUrl;
			}
		}

		// Token: 0x17000CDE RID: 3294
		// (get) Token: 0x06004D2E RID: 19758 RVA: 0x0000A42E File Offset: 0x0000862E
		// (set) Token: 0x06004D2F RID: 19759 RVA: 0x00002194 File Offset: 0x00000394
		public IContextAttribute[] ContextAttributes
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x17000CDF RID: 3295
		// (get) Token: 0x06004D30 RID: 19760 RVA: 0x00116EC1 File Offset: 0x001150C1
		public Type ObjectType
		{
			get
			{
				return this.obj_type;
			}
		}

		// Token: 0x06004D31 RID: 19761 RVA: 0x00116EC9 File Offset: 0x001150C9
		public override string ToString()
		{
			return base.TypeName + base.AssemblyName + this.ApplicationUrl;
		}

		// Token: 0x0400298C RID: 10636
		private string applicationUrl;

		// Token: 0x0400298D RID: 10637
		private Type obj_type;
	}
}
