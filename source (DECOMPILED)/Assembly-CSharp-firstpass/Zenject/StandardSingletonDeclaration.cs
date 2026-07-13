using System;
using System.Collections.Generic;

namespace Zenject
{
	// Token: 0x02000103 RID: 259
	public class StandardSingletonDeclaration
	{
		// Token: 0x06000608 RID: 1544 RVA: 0x0000FA51 File Offset: 0x0000DC51
		public StandardSingletonDeclaration(SingletonId id, List<TypeValuePair> args, SingletonTypes type, object singletonSpecificId)
		{
			this.Id = id;
			this.Type = type;
			this.SpecificId = singletonSpecificId;
			this.Arguments = args;
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x0000FA76 File Offset: 0x0000DC76
		public StandardSingletonDeclaration(Type concreteType, object concreteIdentifier, List<TypeValuePair> args, SingletonTypes type, object singletonSpecificId)
			: this(new SingletonId(concreteType, concreteIdentifier), args, type, singletonSpecificId)
		{
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600060A RID: 1546 RVA: 0x0000FA8A File Offset: 0x0000DC8A
		// (set) Token: 0x0600060B RID: 1547 RVA: 0x0000FA92 File Offset: 0x0000DC92
		public List<TypeValuePair> Arguments { get; private set; }

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600060C RID: 1548 RVA: 0x0000FA9B File Offset: 0x0000DC9B
		// (set) Token: 0x0600060D RID: 1549 RVA: 0x0000FAA3 File Offset: 0x0000DCA3
		public SingletonId Id { get; private set; }

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600060E RID: 1550 RVA: 0x0000FAAC File Offset: 0x0000DCAC
		// (set) Token: 0x0600060F RID: 1551 RVA: 0x0000FAB4 File Offset: 0x0000DCB4
		public SingletonTypes Type { get; private set; }

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x0000FABD File Offset: 0x0000DCBD
		// (set) Token: 0x06000611 RID: 1553 RVA: 0x0000FAC5 File Offset: 0x0000DCC5
		public object SpecificId { get; private set; }
	}
}
