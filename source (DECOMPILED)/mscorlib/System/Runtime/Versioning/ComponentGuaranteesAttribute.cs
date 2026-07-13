using System;

namespace System.Runtime.Versioning
{
	// Token: 0x020006BD RID: 1725
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Module | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Event | AttributeTargets.Interface | AttributeTargets.Delegate, AllowMultiple = false, Inherited = false)]
	public sealed class ComponentGuaranteesAttribute : Attribute
	{
		// Token: 0x0600497B RID: 18811 RVA: 0x00107EC9 File Offset: 0x001060C9
		public ComponentGuaranteesAttribute(ComponentGuaranteesOptions guarantees)
		{
			this._guarantees = guarantees;
		}

		// Token: 0x17000C57 RID: 3159
		// (get) Token: 0x0600497C RID: 18812 RVA: 0x00107ED8 File Offset: 0x001060D8
		public ComponentGuaranteesOptions Guarantees
		{
			get
			{
				return this._guarantees;
			}
		}

		// Token: 0x04002687 RID: 9863
		private ComponentGuaranteesOptions _guarantees;
	}
}
