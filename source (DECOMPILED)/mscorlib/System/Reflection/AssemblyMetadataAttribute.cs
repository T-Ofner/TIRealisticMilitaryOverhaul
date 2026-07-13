using System;

namespace System.Reflection
{
	// Token: 0x020002D1 RID: 721
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true, Inherited = false)]
	public sealed class AssemblyMetadataAttribute : Attribute
	{
		// Token: 0x06002047 RID: 8263 RVA: 0x0007E280 File Offset: 0x0007C480
		public AssemblyMetadataAttribute(string key, string value)
		{
			this.m_key = key;
			this.m_value = value;
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06002048 RID: 8264 RVA: 0x0007E296 File Offset: 0x0007C496
		public string Key
		{
			get
			{
				return this.m_key;
			}
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06002049 RID: 8265 RVA: 0x0007E29E File Offset: 0x0007C49E
		public string Value
		{
			get
			{
				return this.m_value;
			}
		}

		// Token: 0x04001174 RID: 4468
		private string m_key;

		// Token: 0x04001175 RID: 4469
		private string m_value;
	}
}
