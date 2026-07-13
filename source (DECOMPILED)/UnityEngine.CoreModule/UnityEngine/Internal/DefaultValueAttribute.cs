using System;

namespace UnityEngine.Internal
{
	// Token: 0x0200035D RID: 861
	[AttributeUsage(AttributeTargets.Parameter | AttributeTargets.GenericParameter)]
	[Serializable]
	public class DefaultValueAttribute : Attribute
	{
		// Token: 0x06001CDB RID: 7387 RVA: 0x0002ED28 File Offset: 0x0002CF28
		public DefaultValueAttribute(string value)
		{
			this.DefaultValue = value;
		}

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x06001CDC RID: 7388 RVA: 0x0002ED3C File Offset: 0x0002CF3C
		public object Value
		{
			get
			{
				return this.DefaultValue;
			}
		}

		// Token: 0x06001CDD RID: 7389 RVA: 0x0002ED54 File Offset: 0x0002CF54
		public override bool Equals(object obj)
		{
			DefaultValueAttribute defaultValueAttribute = obj as DefaultValueAttribute;
			bool flag = defaultValueAttribute == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = this.DefaultValue == null;
				if (flag3)
				{
					flag2 = defaultValueAttribute.Value == null;
				}
				else
				{
					flag2 = this.DefaultValue.Equals(defaultValueAttribute.Value);
				}
			}
			return flag2;
		}

		// Token: 0x06001CDE RID: 7390 RVA: 0x0002EDA4 File Offset: 0x0002CFA4
		public override int GetHashCode()
		{
			bool flag = this.DefaultValue == null;
			int num;
			if (flag)
			{
				num = base.GetHashCode();
			}
			else
			{
				num = this.DefaultValue.GetHashCode();
			}
			return num;
		}

		// Token: 0x04000956 RID: 2390
		private object DefaultValue;
	}
}
