using System;

namespace FullSerializer
{
	// Token: 0x02000468 RID: 1128
	public abstract class fsObjectProcessor
	{
		// Token: 0x060017D3 RID: 6099 RVA: 0x0007BDA3 File Offset: 0x00079FA3
		public virtual bool CanProcess(Type type)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060017D4 RID: 6100 RVA: 0x0007BDAA File Offset: 0x00079FAA
		public virtual void OnBeforeSerialize(Type storageType, object instance)
		{
		}

		// Token: 0x060017D5 RID: 6101 RVA: 0x0007BDAC File Offset: 0x00079FAC
		public virtual void OnAfterSerialize(Type storageType, object instance, ref fsData data)
		{
		}

		// Token: 0x060017D6 RID: 6102 RVA: 0x0007BDAE File Offset: 0x00079FAE
		public virtual void OnBeforeDeserialize(Type storageType, ref fsData data)
		{
		}

		// Token: 0x060017D7 RID: 6103 RVA: 0x0007BDB0 File Offset: 0x00079FB0
		public virtual void OnBeforeDeserializeAfterInstanceCreation(Type storageType, object instance, ref fsData data)
		{
		}

		// Token: 0x060017D8 RID: 6104 RVA: 0x0007BDB2 File Offset: 0x00079FB2
		public virtual void OnAfterDeserialize(Type storageType, object instance)
		{
		}
	}
}
