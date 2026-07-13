using System;
using System.Collections.Generic;
using Zenject;

namespace PavonisInteractive.TerraInvicta.Entities
{
	// Token: 0x0200095B RID: 2395
	public class Councilor
	{
		// Token: 0x17000F66 RID: 3942
		// (get) Token: 0x06005B2A RID: 23338 RVA: 0x002B3DF1 File Offset: 0x002B1FF1
		public TICouncilorState state { get; }

		// Token: 0x06005B2B RID: 23339 RVA: 0x002B3DF9 File Offset: 0x002B1FF9
		public Councilor(TICouncilorState councilorState)
		{
			this.state = councilorState;
		}

		// Token: 0x17000F67 RID: 3943
		// (get) Token: 0x06005B2C RID: 23340 RVA: 0x002B3E08 File Offset: 0x002B2008
		public bool HasMission
		{
			get
			{
				return this.state.HasMission;
			}
		}

		// Token: 0x06005B2D RID: 23341 RVA: 0x002B3E15 File Offset: 0x002B2015
		public IReadOnlyList<TIMissionTemplate> GetPossibleMissionList(bool filterForCouncilorConditions = false)
		{
			return this.state.GetPossibleMissionList(filterForCouncilorConditions, false, true, null, false);
		}

		// Token: 0x02001308 RID: 4872
		public class Factory : Factory<TICouncilorState, Councilor>
		{
		}
	}
}
