using System;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200034C RID: 844
public class OperationData
{
	// Token: 0x1700017F RID: 383
	// (get) Token: 0x06000EB2 RID: 3762 RVA: 0x00048BB0 File Offset: 0x00046DB0
	public IOperation operation
	{
		get
		{
			return this._operation ?? TemplateManager.Find<TIOperationTemplate>(this.operationDataName, false);
		}
	}

	// Token: 0x17000180 RID: 384
	// (get) Token: 0x06000EB3 RID: 3763 RVA: 0x00048BC8 File Offset: 0x00046DC8
	// (set) Token: 0x06000EB4 RID: 3764 RVA: 0x00048BD0 File Offset: 0x00046DD0
	public string operationDataName { get; private set; }

	// Token: 0x17000181 RID: 385
	// (get) Token: 0x06000EB5 RID: 3765 RVA: 0x00048BD9 File Offset: 0x00046DD9
	// (set) Token: 0x06000EB6 RID: 3766 RVA: 0x00048BE1 File Offset: 0x00046DE1
	public TIGameState target { get; private set; }

	// Token: 0x17000182 RID: 386
	// (get) Token: 0x06000EB7 RID: 3767 RVA: 0x00048BEA File Offset: 0x00046DEA
	// (set) Token: 0x06000EB8 RID: 3768 RVA: 0x00048BF2 File Offset: 0x00046DF2
	public TIDateTime startDate { get; private set; }

	// Token: 0x17000183 RID: 387
	// (get) Token: 0x06000EB9 RID: 3769 RVA: 0x00048BFB File Offset: 0x00046DFB
	// (set) Token: 0x06000EBA RID: 3770 RVA: 0x00048C03 File Offset: 0x00046E03
	public TIDateTime completionDate { get; private set; }

	// Token: 0x06000EBB RID: 3771 RVA: 0x00048C0C File Offset: 0x00046E0C
	public OperationData(IOperation operation, TIGameState target, TIDateTime startDate, TIDateTime completionDate)
	{
		this._operation = operation;
		this.operationDataName = (operation as TIOperationTemplate).dataName;
		this.target = target;
		this.startDate = startDate;
		this.completionDate = completionDate;
	}

	// Token: 0x06000EBC RID: 3772 RVA: 0x00048C42 File Offset: 0x00046E42
	public void OnOperationCancel(TIGameState actorState)
	{
		this.operation.OnOperationCancel(actorState, this.target, this.completionDate);
	}

	// Token: 0x06000EBD RID: 3773 RVA: 0x00048C5C File Offset: 0x00046E5C
	public void Reschedule(TIDateTime newTime)
	{
		this.completionDate = newTime;
	}

	// Token: 0x06000EBE RID: 3774 RVA: 0x00048C65 File Offset: 0x00046E65
	public void ChangeTarget(TIGameState newTarget)
	{
		this.target = newTarget;
	}

	// Token: 0x06000EBF RID: 3775 RVA: 0x00048C6E File Offset: 0x00046E6E
	public void RepairOperation(string operationDataName)
	{
		this.operationDataName = operationDataName;
		this._operation = null;
	}

	// Token: 0x04000E73 RID: 3699
	private IOperation _operation;
}
