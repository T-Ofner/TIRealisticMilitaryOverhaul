using System;
using System.Text;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x020003F5 RID: 1013
public class TIDataTemplate : TIDataClass
{
	// Token: 0x17000315 RID: 789
	// (get) Token: 0x060014BE RID: 5310 RVA: 0x0006568F File Offset: 0x0006388F
	// (set) Token: 0x060014BF RID: 5311 RVA: 0x00065697 File Offset: 0x00063897
	public string dataName { get; protected set; }

	// Token: 0x17000316 RID: 790
	// (get) Token: 0x060014C0 RID: 5312 RVA: 0x000656A0 File Offset: 0x000638A0
	// (set) Token: 0x060014C1 RID: 5313 RVA: 0x000656A8 File Offset: 0x000638A8
	public string friendlyName { get; protected set; }

	// Token: 0x17000317 RID: 791
	// (get) Token: 0x060014C2 RID: 5314 RVA: 0x000656B1 File Offset: 0x000638B1
	// (set) Token: 0x060014C3 RID: 5315 RVA: 0x000656B9 File Offset: 0x000638B9
	public bool disable { get; protected set; }

	// Token: 0x17000318 RID: 792
	// (get) Token: 0x060014C4 RID: 5316 RVA: 0x000656C4 File Offset: 0x000638C4
	public virtual string displayName
	{
		get
		{
			if (this._displayName == null)
			{
				this._displayName = Loc.T(new StringBuilder(base.GetType().Name).Append(".displayName.").Append(this.dataName).ToString());
			}
			return this._displayName;
		}
	}

	// Token: 0x060014C5 RID: 5317 RVA: 0x00065714 File Offset: 0x00063914
	public string displayNameCurrentForStartScreen()
	{
		return Loc.T(new StringBuilder(base.GetType().Name).Append(".displayName.").Append(this.dataName).ToString());
	}

	// Token: 0x060014C6 RID: 5318 RVA: 0x00065745 File Offset: 0x00063945
	public TIDataTemplate()
	{
	}

	// Token: 0x060014C7 RID: 5319 RVA: 0x0006574D File Offset: 0x0006394D
	public TIDataTemplate(string templateName)
	{
		this.dataName = templateName;
		this.friendlyName = templateName;
	}

	// Token: 0x060014C8 RID: 5320 RVA: 0x00065763 File Offset: 0x00063963
	public virtual TIGameState CreateGameState()
	{
		return null;
	}

	// Token: 0x060014C9 RID: 5321 RVA: 0x00065766 File Offset: 0x00063966
	public virtual bool IsValid(out string error)
	{
		if (string.IsNullOrEmpty(this.dataName))
		{
			error = "empty or null dataName";
			return false;
		}
		error = string.Empty;
		return true;
	}

	// Token: 0x060014CA RID: 5322 RVA: 0x00065786 File Offset: 0x00063986
	public void RenameDataName(string dataName_)
	{
		this.dataName = dataName_;
	}

	// Token: 0x060014CB RID: 5323 RVA: 0x0006578F File Offset: 0x0006398F
	public override string ToString()
	{
		return string.Format("{0}: {1}", base.ToString(), this.dataName);
	}

	// Token: 0x04001226 RID: 4646
	[SerializeField]
	protected string _displayName;
}
