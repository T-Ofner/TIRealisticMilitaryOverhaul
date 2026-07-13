using System;
using PavonisInteractive.TerraInvicta.SpaceCombat;

// Token: 0x020003FD RID: 1021
public static class IWaypointExtension
{
	// Token: 0x060014FA RID: 5370 RVA: 0x00066494 File Offset: 0x00064694
	public static string ToDetailedString(this IWaypoint wp)
	{
		return string.Concat(new string[]
		{
			"P=",
			wp.Position.ToDetailedString(),
			", V=",
			wp.Velocity.ToDetailedString(),
			", H=",
			wp.Heading.ToDetailedString(),
			", T=",
			wp.Timing.ToString()
		});
	}
}
