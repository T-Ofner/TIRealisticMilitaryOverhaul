using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Contexts;

namespace System.Runtime.Remoting
{
	// Token: 0x02000769 RID: 1897
	[ComVisible(true)]
	public class WellKnownServiceTypeEntry : TypeEntry
	{
		// Token: 0x06004E5A RID: 20058 RVA: 0x0011B485 File Offset: 0x00119685
		public WellKnownServiceTypeEntry(Type type, string objectUri, WellKnownObjectMode mode)
		{
			base.AssemblyName = type.Assembly.FullName;
			base.TypeName = type.FullName;
			this.obj_type = type;
			this.obj_uri = objectUri;
			this.obj_mode = mode;
		}

		// Token: 0x06004E5B RID: 20059 RVA: 0x0011B4C0 File Offset: 0x001196C0
		public WellKnownServiceTypeEntry(string typeName, string assemblyName, string objectUri, WellKnownObjectMode mode)
		{
			base.AssemblyName = assemblyName;
			base.TypeName = typeName;
			Assembly assembly = Assembly.Load(assemblyName);
			this.obj_type = assembly.GetType(typeName);
			this.obj_uri = objectUri;
			this.obj_mode = mode;
			if (this.obj_type == null)
			{
				throw new RemotingException("Type not found: " + typeName + ", " + assemblyName);
			}
		}

		// Token: 0x17000D0D RID: 3341
		// (get) Token: 0x06004E5C RID: 20060 RVA: 0x0000A42E File Offset: 0x0000862E
		// (set) Token: 0x06004E5D RID: 20061 RVA: 0x00002194 File Offset: 0x00000394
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

		// Token: 0x17000D0E RID: 3342
		// (get) Token: 0x06004E5E RID: 20062 RVA: 0x0011B529 File Offset: 0x00119729
		public WellKnownObjectMode Mode
		{
			get
			{
				return this.obj_mode;
			}
		}

		// Token: 0x17000D0F RID: 3343
		// (get) Token: 0x06004E5F RID: 20063 RVA: 0x0011B531 File Offset: 0x00119731
		public Type ObjectType
		{
			get
			{
				return this.obj_type;
			}
		}

		// Token: 0x17000D10 RID: 3344
		// (get) Token: 0x06004E60 RID: 20064 RVA: 0x0011B539 File Offset: 0x00119739
		public string ObjectUri
		{
			get
			{
				return this.obj_uri;
			}
		}

		// Token: 0x06004E61 RID: 20065 RVA: 0x0011B541 File Offset: 0x00119741
		public override string ToString()
		{
			return string.Concat(new string[] { base.TypeName, ", ", base.AssemblyName, " ", this.ObjectUri });
		}

		// Token: 0x040029EC RID: 10732
		private Type obj_type;

		// Token: 0x040029ED RID: 10733
		private string obj_uri;

		// Token: 0x040029EE RID: 10734
		private WellKnownObjectMode obj_mode;
	}
}
