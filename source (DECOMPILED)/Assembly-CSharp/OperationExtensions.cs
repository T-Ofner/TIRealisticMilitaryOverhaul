using System;

// Token: 0x0200034E RID: 846
public static class OperationExtensions
{
	// Token: 0x06000EC0 RID: 3776 RVA: 0x00048C7E File Offset: 0x00046E7E
	public static TIOperationTargeting GetOperationTargeting(this IOperation operation)
	{
		return Activator.CreateInstance(operation.GetTargetingMethod()) as TIOperationTargeting;
	}
}
