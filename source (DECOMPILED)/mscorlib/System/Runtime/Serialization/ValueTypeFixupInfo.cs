using System;
using System.Reflection;

namespace System.Runtime.Serialization
{
	// Token: 0x020006F8 RID: 1784
	internal class ValueTypeFixupInfo
	{
		// Token: 0x06004B19 RID: 19225 RVA: 0x0010CA1C File Offset: 0x0010AC1C
		public ValueTypeFixupInfo(long containerID, FieldInfo member, int[] parentIndex)
		{
			if (member == null && parentIndex == null)
			{
				throw new ArgumentException(Environment.GetResourceString("When supplying the ID of a containing object, the FieldInfo that identifies the current field within that object must also be supplied."));
			}
			if (containerID == 0L && member == null)
			{
				this.m_containerID = containerID;
				this.m_parentField = member;
				this.m_parentIndex = parentIndex;
			}
			if (member != null)
			{
				if (parentIndex != null)
				{
					throw new ArgumentException(Environment.GetResourceString("Cannot supply both a MemberInfo and an Array to indicate the parent of a value type."));
				}
				if (member.FieldType.IsValueType && containerID == 0L)
				{
					throw new ArgumentException(Environment.GetResourceString("When supplying a FieldInfo for fixing up a nested type, a valid ID for that containing object must also be supplied."));
				}
			}
			this.m_containerID = containerID;
			this.m_parentField = member;
			this.m_parentIndex = parentIndex;
		}

		// Token: 0x17000CA2 RID: 3234
		// (get) Token: 0x06004B1A RID: 19226 RVA: 0x0010CABD File Offset: 0x0010ACBD
		public long ContainerID
		{
			get
			{
				return this.m_containerID;
			}
		}

		// Token: 0x17000CA3 RID: 3235
		// (get) Token: 0x06004B1B RID: 19227 RVA: 0x0010CAC5 File Offset: 0x0010ACC5
		public FieldInfo ParentField
		{
			get
			{
				return this.m_parentField;
			}
		}

		// Token: 0x17000CA4 RID: 3236
		// (get) Token: 0x06004B1C RID: 19228 RVA: 0x0010CACD File Offset: 0x0010ACCD
		public int[] ParentIndex
		{
			get
			{
				return this.m_parentIndex;
			}
		}

		// Token: 0x04002736 RID: 10038
		private long m_containerID;

		// Token: 0x04002737 RID: 10039
		private FieldInfo m_parentField;

		// Token: 0x04002738 RID: 10040
		private int[] m_parentIndex;
	}
}
