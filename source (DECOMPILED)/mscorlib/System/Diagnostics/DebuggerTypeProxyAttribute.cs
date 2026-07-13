using System;
using System.Runtime.InteropServices;

namespace System.Diagnostics
{
	// Token: 0x02000A68 RID: 2664
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = true)]
	public sealed class DebuggerTypeProxyAttribute : Attribute
	{
		// Token: 0x06006176 RID: 24950 RVA: 0x001402DD File Offset: 0x0013E4DD
		public DebuggerTypeProxyAttribute(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			this.typeName = type.AssemblyQualifiedName;
		}

		// Token: 0x06006177 RID: 24951 RVA: 0x00140305 File Offset: 0x0013E505
		public DebuggerTypeProxyAttribute(string typeName)
		{
			this.typeName = typeName;
		}

		// Token: 0x17001170 RID: 4464
		// (get) Token: 0x06006178 RID: 24952 RVA: 0x00140314 File Offset: 0x0013E514
		public string ProxyTypeName
		{
			get
			{
				return this.typeName;
			}
		}

		// Token: 0x17001171 RID: 4465
		// (get) Token: 0x0600617A RID: 24954 RVA: 0x00140345 File Offset: 0x0013E545
		// (set) Token: 0x06006179 RID: 24953 RVA: 0x0014031C File Offset: 0x0013E51C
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

		// Token: 0x17001172 RID: 4466
		// (get) Token: 0x0600617B RID: 24955 RVA: 0x0014034D File Offset: 0x0013E54D
		// (set) Token: 0x0600617C RID: 24956 RVA: 0x00140355 File Offset: 0x0013E555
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

		// Token: 0x040030B2 RID: 12466
		private string typeName;

		// Token: 0x040030B3 RID: 12467
		private string targetName;

		// Token: 0x040030B4 RID: 12468
		private Type target;
	}
}
