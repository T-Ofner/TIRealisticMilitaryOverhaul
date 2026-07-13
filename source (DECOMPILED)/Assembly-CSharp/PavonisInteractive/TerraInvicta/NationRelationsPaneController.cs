using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CSharp.RuntimeBinder;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200088A RID: 2186
	public class NationRelationsPaneController : MonoBehaviour
	{
		// Token: 0x17000ECB RID: 3787
		// (get) Token: 0x0600526B RID: 21099 RVA: 0x00247669 File Offset: 0x00245869
		// (set) Token: 0x0600526C RID: 21100 RVA: 0x00247671 File Offset: 0x00245871
		public TIFactionState faction { get; private set; }

		// Token: 0x0600526D RID: 21101 RVA: 0x0024767A File Offset: 0x0024587A
		public void SetFactionAndNation(TIFactionState faction, TINationState nation, NationInfoController mainController)
		{
			this.faction = faction;
			this.nation = nation;
			this.unaligned = faction == null;
			this.controller = mainController;
			this.initialized = true;
		}

		// Token: 0x0600526E RID: 21102 RVA: 0x002476A5 File Offset: 0x002458A5
		public void OnEnable()
		{
			if (this.initialized)
			{
				this.controller.ResetProposedChanges();
				this.SetNationsList();
			}
		}

		// Token: 0x0600526F RID: 21103 RVA: 0x002476C0 File Offset: 0x002458C0
		public void SetNationsList()
		{
			TIFactionState activePlayer = GameControl.control.activePlayer;
			List<TINationState> list2;
			if (this.unaligned)
			{
				IEnumerable<TINationState> enumerable = from x in GameStateManager.AllExtantNations()
					where x.executiveFaction == null
					select x;
				List<TINationState> list;
				if (enumerable == null)
				{
					list = null;
				}
				else
				{
					list = enumerable.OrderByDescending<TINationState, double>((TINationState x) => x.GDP).ToList<TINationState>();
				}
				list2 = list;
			}
			else
			{
				IOrderedEnumerable<TINationState> orderedEnumerable = this.faction.executiveNations.OrderByDescending<TINationState, double>((TINationState x) => x.GDP);
				list2 = ((orderedEnumerable != null) ? orderedEnumerable.ToList<TINationState>() : null);
				list2.Remove(this.nation);
			}
			this.nationsList.SetListSize<NationRelationsListItemController>(list2.Count, false, false);
			int num = 0;
			using (IEnumerator<object> enumerator = this.nationsList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (NationRelationsPaneController.<>o__11.<>p__0 == null)
					{
						NationRelationsPaneController.<>o__11.<>p__0 = CallSite<Func<CallSite, object, NationRelationsListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(NationRelationsListItemController), typeof(NationRelationsPaneController)));
					}
					NationRelationsPaneController.<>o__11.<>p__0.Target(NationRelationsPaneController.<>o__11.<>p__0, enumerator.Current).SetListItem(this.nation, list2[num++], this);
				}
			}
		}

		// Token: 0x06005270 RID: 21104 RVA: 0x0024782C File Offset: 0x00245A2C
		public void UpdateNationRelationsList()
		{
			using (IEnumerator<object> enumerator = this.nationsList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (NationRelationsPaneController.<>o__12.<>p__0 == null)
					{
						NationRelationsPaneController.<>o__12.<>p__0 = CallSite<Func<CallSite, object, NationRelationsListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(NationRelationsListItemController), typeof(NationRelationsPaneController)));
					}
					NationRelationsPaneController.<>o__12.<>p__0.Target(NationRelationsPaneController.<>o__12.<>p__0, enumerator.Current).UpdateListItem();
				}
			}
		}

		// Token: 0x06005271 RID: 21105 RVA: 0x002478B8 File Offset: 0x00245AB8
		public bool Allof(RelationChange change)
		{
			int num = 0;
			using (IEnumerator<object> enumerator = this.nationsList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (NationRelationsPaneController.<>o__13.<>p__0 == null)
					{
						NationRelationsPaneController.<>o__13.<>p__0 = CallSite<Func<CallSite, object, NationRelationsListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(NationRelationsListItemController), typeof(NationRelationsPaneController)));
					}
					NationRelationsListItemController nationRelationsListItemController = NationRelationsPaneController.<>o__13.<>p__0.Target(NationRelationsPaneController.<>o__13.<>p__0, enumerator.Current);
					switch (change)
					{
					case RelationChange.NormalToAlly:
						num += (nationRelationsListItemController.allyToggle.isOn ? 1 : 0);
						break;
					case RelationChange.AllyToNormal:
					case RelationChange.RivalToNormal:
						num += (nationRelationsListItemController.normalToggle.isOn ? 1 : 0);
						break;
					case RelationChange.NormalToRival:
						num += (nationRelationsListItemController.rivalToggle.isOn ? 1 : 0);
						break;
					}
				}
			}
			return num == this.nationsList.size;
		}

		// Token: 0x04003751 RID: 14161
		public ListManagerBase nationsList;

		// Token: 0x04003753 RID: 14163
		private TINationState nation;

		// Token: 0x04003754 RID: 14164
		private bool unaligned;

		// Token: 0x04003755 RID: 14165
		private bool initialized;

		// Token: 0x04003756 RID: 14166
		[HideInInspector]
		public NationInfoController controller;
	}
}
