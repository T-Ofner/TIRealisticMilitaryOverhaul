using System;
using Mono.Collections.Generic;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002FC RID: 764
	internal sealed class StateMachineScopeDebugInformation : CustomDebugInformation
	{
		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06001378 RID: 4984 RVA: 0x0003E044 File Offset: 0x0003C244
		public Collection<StateMachineScope> Scopes
		{
			get
			{
				Collection<StateMachineScope> collection;
				if ((collection = this.scopes) == null)
				{
					collection = (this.scopes = new Collection<StateMachineScope>());
				}
				return collection;
			}
		}

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x06001379 RID: 4985 RVA: 0x000196B5 File Offset: 0x000178B5
		public override CustomDebugInformationKind Kind
		{
			get
			{
				return CustomDebugInformationKind.StateMachineScope;
			}
		}

		// Token: 0x0600137A RID: 4986 RVA: 0x0003E069 File Offset: 0x0003C269
		public StateMachineScopeDebugInformation()
			: base(StateMachineScopeDebugInformation.KindIdentifier)
		{
		}

		// Token: 0x040009BA RID: 2490
		internal Collection<StateMachineScope> scopes;

		// Token: 0x040009BB RID: 2491
		public static Guid KindIdentifier = new Guid("{6DA9A61E-F8C7-4874-BE62-68BC5630DF71}");
	}
}
