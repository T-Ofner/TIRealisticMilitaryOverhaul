using System;
using System.Collections.Generic;
using Zenject;

namespace PavonisInteractive.TerraInvicta.Entities
{
	// Token: 0x0200095A RID: 2394
	public class Council
	{
		// Token: 0x17000F63 RID: 3939
		// (get) Token: 0x06005B25 RID: 23333 RVA: 0x002B3CDF File Offset: 0x002B1EDF
		public TIFactionState state { get; }

		// Token: 0x17000F64 RID: 3940
		// (get) Token: 0x06005B26 RID: 23334 RVA: 0x002B3CE7 File Offset: 0x002B1EE7
		public Player player { get; }

		// Token: 0x17000F65 RID: 3941
		// (get) Token: 0x06005B27 RID: 23335 RVA: 0x002B3CF0 File Offset: 0x002B1EF0
		public IReadOnlyCollection<Councilor> councilors
		{
			get
			{
				if (this.state.councilors.Count != this._councilors.Count)
				{
					this.ReloadCouncilors();
				}
				foreach (Councilor councilor in this._councilors)
				{
					if (!this.state.councilors.Contains(councilor.state))
					{
						this.ReloadCouncilors();
						break;
					}
				}
				return this._councilors;
			}
		}

		// Token: 0x06005B28 RID: 23336 RVA: 0x002B3D88 File Offset: 0x002B1F88
		public Council(TIFactionState councilState, Councilor.Factory councilorFactory)
		{
			this.state = councilState;
			this.councilorFactory = councilorFactory;
			this.ReloadCouncilors();
		}

		// Token: 0x06005B29 RID: 23337 RVA: 0x002B3DA4 File Offset: 0x002B1FA4
		private void ReloadCouncilors()
		{
			List<Councilor> councilors = new List<Councilor>();
			this._councilors = councilors;
			this.state.councilors.ForEach(delegate(TICouncilorState c)
			{
				councilors.Add(this.councilorFactory.Create(c));
			});
		}

		// Token: 0x040040FF RID: 16639
		private List<Councilor> _councilors;

		// Token: 0x04004100 RID: 16640
		private readonly Councilor.Factory councilorFactory;

		// Token: 0x02001306 RID: 4870
		public class Factory : Factory<TIFactionState, Council>
		{
		}
	}
}
