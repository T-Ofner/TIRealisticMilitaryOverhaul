using System;
using System.Collections.Generic;

// Token: 0x020002A9 RID: 681
public static class PolicyManager
{
	// Token: 0x06000967 RID: 2407 RVA: 0x0002FC14 File Offset: 0x0002DE14
	public static void Initialize()
	{
		PolicyManager.policies.Clear();
		PolicyManager.policies.Add(PolicyType.ProposeAllianceOption, new ProposeAllianceOption());
		PolicyManager.policies.Add(PolicyType.EndAllianceOption, new EndAllianceOption());
		PolicyManager.policies.Add(PolicyType.InitiateRivalryOption, new InitiateRivalryOption());
		PolicyManager.policies.Add(PolicyType.EndRivalryOption, new EndRivalryOption());
		PolicyManager.policies.Add(PolicyType.WarOption, new WarOption());
		PolicyManager.policies.Add(PolicyType.EndWarOption, new EndWarOption());
		PolicyManager.policies.Add(PolicyType.JoinFederationOption, new JoinFederationOption());
		PolicyManager.policies.Add(PolicyType.LeaveFederationOption, new LeaveFederationOption());
		PolicyManager.policies.Add(PolicyType.UnificationOption, new UnificationOption());
		PolicyManager.policies.Add(PolicyType.PeacefulBreakupOption, new PeacefulBreakupOption());
		PolicyManager.policies.Add(PolicyType.TransferRegionsOption, new TransferRegionsOption());
		PolicyManager.policies.Add(PolicyType.DisbandArmyOption, new DisbandArmyOption());
		PolicyManager.policies.Add(PolicyType.DisarmNuclearWeaponsOption, new DisarmNuclearWeaponsOption());
		PolicyManager.policies.Add(PolicyType.DeclareIndependenceOption, new DeclareIndependenceOption());
		PolicyManager.policies.Add(PolicyType.EmployNuclearWeaponsOption, new EmployNuclearWeaponsOption());
		PolicyManager.policies.Add(PolicyType.CancelOption, new CancelOption());
	}

	// Token: 0x0400081C RID: 2076
	public static Dictionary<PolicyType, IPolicyOption> policies = new Dictionary<PolicyType, IPolicyOption>();

	// Token: 0x0400081D RID: 2077
	public static readonly List<PolicyType> RegularPolicyNames_SetPolicy = new List<PolicyType>
	{
		PolicyType.WarOption,
		PolicyType.EndWarOption,
		PolicyType.JoinFederationOption,
		PolicyType.UnificationOption,
		PolicyType.LeaveFederationOption
	};

	// Token: 0x0400081E RID: 2078
	public static readonly List<PolicyType> ImproveRelationsPolicyNames_SetPolicy = new List<PolicyType>
	{
		PolicyType.EndWarOption,
		PolicyType.JoinFederationOption,
		PolicyType.UnificationOption,
		PolicyType.TransferRegionsOption
	};

	// Token: 0x0400081F RID: 2079
	public static readonly List<PolicyType> DegradeRelationsPolicyNames_SetPolicy = new List<PolicyType>
	{
		PolicyType.WarOption,
		PolicyType.LeaveFederationOption,
		PolicyType.DeclareIndependenceOption
	};

	// Token: 0x04000820 RID: 2080
	public static readonly List<PolicyType> WeakenNationPolicyNames_SetPolicy = new List<PolicyType>
	{
		PolicyType.TransferRegionsOption,
		PolicyType.DisbandArmyOption,
		PolicyType.DisarmNuclearWeaponsOption,
		PolicyType.PeacefulBreakupOption
	};

	// Token: 0x04000821 RID: 2081
	public static readonly List<PolicyType> StabilizeNationPolicyNames_SetPolicy = new List<PolicyType>
	{
		PolicyType.WarOption,
		PolicyType.TransferRegionsOption,
		PolicyType.PeacefulBreakupOption,
		PolicyType.JoinFederationOption,
		PolicyType.UnificationOption,
		PolicyType.EndWarOption
	};

	// Token: 0x04000822 RID: 2082
	public static readonly List<PolicyType> ImproveRelationsPolicyNames_Faction = new List<PolicyType>
	{
		PolicyType.ProposeAllianceOption,
		PolicyType.EndRivalryOption
	};

	// Token: 0x04000823 RID: 2083
	public static readonly List<PolicyType> DegradeRelationsPolicyNames_Faction = new List<PolicyType>
	{
		PolicyType.EndAllianceOption,
		PolicyType.InitiateRivalryOption
	};

	// Token: 0x04000824 RID: 2084
	public static readonly List<PolicyType> AllPolicyNames_Faction = new List<PolicyType>
	{
		PolicyType.ProposeAllianceOption,
		PolicyType.EndAllianceOption,
		PolicyType.EndRivalryOption,
		PolicyType.InitiateRivalryOption
	};

	// Token: 0x04000825 RID: 2085
	public static readonly List<PolicyType> NormalizeRelationsPolicyNames_Faction = new List<PolicyType>
	{
		PolicyType.EndAllianceOption,
		PolicyType.EndRivalryOption
	};
}
