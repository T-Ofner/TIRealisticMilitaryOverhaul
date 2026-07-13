using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Contexts;

namespace System.Runtime.Remoting
{
	// Token: 0x02000748 RID: 1864
	[ComVisible(true)]
	public class ActivatedServiceTypeEntry : TypeEntry
	{
		// Token: 0x06004D32 RID: 19762 RVA: 0x00116EE2 File Offset: 0x001150E2
		public ActivatedServiceTypeEntry(Type type)
		{
			base.AssemblyName = type.Assembly.FullName;
			base.TypeName = type.FullName;
			this.obj_type = type;
		}

		// Token: 0x06004D33 RID: 19763 RVA: 0x00116F10 File Offset: 0x00115110
		public ActivatedServiceTypeEntry(string typeName, string assemblyName)
		{
			base.AssemblyName = assemblyName;
			base.TypeName = typeName;
			Assembly assembly = Assembly.Load(assemblyName);
			this.obj_type = assembly.GetType(typeName);
			if (this.obj_type == null)
			{
				throw new RemotingException("Type not found: " + typeName + ", " + assemblyName);
			}
		}

		// Token: 0x17000CE0 RID: 3296
		// (get) Token: 0x06004D34 RID: 19764 RVA: 0x0000A42E File Offset: 0x0000862E
		// (set) Token: 0x06004D35 RID: 19765 RVA: 0x00002194 File Offset: 0x00000394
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

		// Token: 0x17000CE1 RID: 3297
		// (get) Token: 0x06004D36 RID: 19766 RVA: 0x00116F6A File Offset: 0x0011516A
		public Type ObjectType
		{
			get
			{
				return this.obj_type;
			}
		}

		// Token: 0x06004D37 RID: 19767 RVA: 0x00116F72 File Offset: 0x00115172
		public override string ToString()
		{
			return base.AssemblyName + base.TypeName;
		}

		// Token: 0x0400298E RID: 10638
		private Type obj_type;
	}
}
