using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting
{
	// Token: 0x02000767 RID: 1895
	[ComVisible(true)]
	public class WellKnownClientTypeEntry : TypeEntry
	{
		// Token: 0x06004E53 RID: 20051 RVA: 0x0011B391 File Offset: 0x00119591
		public WellKnownClientTypeEntry(Type type, string objectUrl)
		{
			base.AssemblyName = type.Assembly.FullName;
			base.TypeName = type.FullName;
			this.obj_type = type;
			this.obj_url = objectUrl;
		}

		// Token: 0x06004E54 RID: 20052 RVA: 0x0011B3C4 File Offset: 0x001195C4
		public WellKnownClientTypeEntry(string typeName, string assemblyName, string objectUrl)
		{
			this.obj_url = objectUrl;
			base.AssemblyName = assemblyName;
			base.TypeName = typeName;
			Assembly assembly = Assembly.Load(assemblyName);
			this.obj_type = assembly.GetType(typeName);
			if (this.obj_type == null)
			{
				throw new RemotingException("Type not found: " + typeName + ", " + assemblyName);
			}
		}

		// Token: 0x17000D0A RID: 3338
		// (get) Token: 0x06004E55 RID: 20053 RVA: 0x0011B425 File Offset: 0x00119625
		// (set) Token: 0x06004E56 RID: 20054 RVA: 0x0011B42D File Offset: 0x0011962D
		public string ApplicationUrl
		{
			get
			{
				return this.app_url;
			}
			set
			{
				this.app_url = value;
			}
		}

		// Token: 0x17000D0B RID: 3339
		// (get) Token: 0x06004E57 RID: 20055 RVA: 0x0011B436 File Offset: 0x00119636
		public Type ObjectType
		{
			get
			{
				return this.obj_type;
			}
		}

		// Token: 0x17000D0C RID: 3340
		// (get) Token: 0x06004E58 RID: 20056 RVA: 0x0011B43E File Offset: 0x0011963E
		public string ObjectUrl
		{
			get
			{
				return this.obj_url;
			}
		}

		// Token: 0x06004E59 RID: 20057 RVA: 0x0011B446 File Offset: 0x00119646
		public override string ToString()
		{
			if (this.ApplicationUrl != null)
			{
				return base.TypeName + base.AssemblyName + this.ObjectUrl + this.ApplicationUrl;
			}
			return base.TypeName + base.AssemblyName + this.ObjectUrl;
		}

		// Token: 0x040029E6 RID: 10726
		private Type obj_type;

		// Token: 0x040029E7 RID: 10727
		private string obj_url;

		// Token: 0x040029E8 RID: 10728
		private string app_url;
	}
}
