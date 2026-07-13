using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x020002EF RID: 751
public interface IOperationCapableState
{
	// Token: 0x06000B68 RID: 2920
	void OnTimedOperationComplete(TimeEventStart e);

	// Token: 0x06000B69 RID: 2921
	List<IOperation> VisibleOperationList(TINaturalSpaceObjectState naturalSpaceObject = null);

	// Token: 0x06000B6A RID: 2922
	List<IOperation> AvailableOperationList(TINaturalSpaceObjectState naturalSpaceObject = null);

	// Token: 0x06000B6B RID: 2923
	List<OperationData> CurrentOperations();
}
