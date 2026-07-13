using System;
using System.Runtime.InteropServices;

namespace System.Diagnostics
{
	// Token: 0x02000A69 RID: 2665
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Delegate, AllowMultiple = true)]
	[ComVisible(true)]
	public sealed class DebuggerDisplayAttribute : Attribute
	{
		// Token: 0x0600617D RID: 24957 RVA: 0x0014035E File Offset: 0x0013E55E
		public DebuggerDisplayAttribute(string value)
		{
			if (value == null)
			{
				this.value = "";
			}
			else
			{
				this.value = value;
			}
			this.name = "";
			this.type = "";
		}

		// Token: 0x17001173 RID: 4467
		// (get) Token: 0x0600617E RID: 24958 RVA: 0x00140393 File Offset: 0x0013E593
		public string Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x17001174 RID: 4468
		// (get) Token: 0x0600617F RID: 24959 RVA: 0x0014039B File Offset: 0x0013E59B
		// (set) Token: 0x06006180 RID: 24960 RVA: 0x001403A3 File Offset: 0x0013E5A3
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x17001175 RID: 4469
		// (get) Token: 0x06006181 RID: 24961 RVA: 0x001403AC File Offset: 0x0013E5AC
		// (set) Token: 0x06006182 RID: 24962 RVA: 0x001403B4 File Offset: 0x0013E5B4
		public string Type
		{
			get
			{
				return this.type;
			}
			set
			{
				this.type = value;
			}
		}

		// Token: 0x17001176 RID: 4470
		// (get) Token: 0x06006184 RID: 24964 RVA: 0x001403E6 File Offset: 0x0013E5E6
		// (set) Token: 0x06006183 RID: 24963 RVA: 0x001403BD File Offset: 0x0013E5BD
		public Type Target
		{
			get
			{
				return this.target;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.targetName = value.AssemblyQualifiedName;
				this.target = value;
			}
		}

		// Token: 0x17001177 RID: 4471
		// (get) Token: 0x06006185 RID: 24965 RVA: 0x001403EE File Offset: 0x0013E5EE
		// (set) Token: 0x06006186 RID: 24966 RVA: 0x001403F6 File Offset: 0x0013E5F6
		public string TargetTypeName
		{
			get
			{
				return this.targetName;
			}
			set
			{
				this.targetName = value;
			}
		}

		// Token: 0x040030B5 RID: 12469
		private string name;

		// Token: 0x040030B6 RID: 12470
		private string value;

		// Token: 0x040030B7 RID: 12471
		private string type;

		// Token: 0x040030B8 RID: 12472
		private string targetName;

		// Token: 0x040030B9 RID: 12473
		private Type target;
	}
}
