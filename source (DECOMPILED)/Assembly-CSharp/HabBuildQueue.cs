using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta;

// Token: 0x0200014F RID: 335
public class HabBuildQueue
{
	// Token: 0x06000523 RID: 1315 RVA: 0x00016BC5 File Offset: 0x00014DC5
	public void AddItemToList(TIHabModuleTemplate module, int position)
	{
		if (position >= this.orderedBuildList.Count)
		{
			this.orderedBuildList.Add(module);
			return;
		}
		this.orderedBuildList.Insert(position, module);
	}

	// Token: 0x06000524 RID: 1316 RVA: 0x00016BEF File Offset: 0x00014DEF
	public void RemoveItemFromList(int position)
	{
		this.orderedBuildList.RemoveAt(position);
	}

	// Token: 0x06000525 RID: 1317 RVA: 0x00016C00 File Offset: 0x00014E00
	public bool RepositionItemInList(int position, bool up)
	{
		if ((position == 0 && up) || (position == this.orderedBuildList.Count - 1 && !up))
		{
			return false;
		}
		TIHabModuleTemplate tihabModuleTemplate = this.orderedBuildList[position];
		this.orderedBuildList.RemoveAt(position);
		if (up)
		{
			this.orderedBuildList.Insert(position - 1, tihabModuleTemplate);
		}
		else
		{
			this.orderedBuildList.Insert(position + 1, tihabModuleTemplate);
		}
		return true;
	}

	// Token: 0x06000526 RID: 1318 RVA: 0x00016C67 File Offset: 0x00014E67
	public void ApplyQueueToHab(TIHabState hab)
	{
	}

	// Token: 0x0400025F RID: 607
	public List<TIHabModuleTemplate> orderedBuildList = new List<TIHabModuleTemplate>();
}
