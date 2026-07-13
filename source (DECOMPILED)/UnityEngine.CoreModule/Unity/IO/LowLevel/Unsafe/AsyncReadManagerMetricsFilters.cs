using System;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace Unity.IO.LowLevel.Unsafe
{
	// Token: 0x02000074 RID: 116
	[NativeConditional("ENABLE_PROFILER")]
	[NativeAsStruct]
	[RequiredByNativeCode]
	[StructLayout(LayoutKind.Sequential)]
	public class AsyncReadManagerMetricsFilters
	{
		// Token: 0x060001DC RID: 476 RVA: 0x00003C99 File Offset: 0x00001E99
		public AsyncReadManagerMetricsFilters()
		{
			this.ClearFilters();
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00003CAA File Offset: 0x00001EAA
		public AsyncReadManagerMetricsFilters(ulong typeID)
		{
			this.ClearFilters();
			this.SetTypeIDFilter(typeID);
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public AsyncReadManagerMetricsFilters(ProcessingState state)
		{
			this.ClearFilters();
			this.SetStateFilter(state);
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00003CDC File Offset: 0x00001EDC
		public AsyncReadManagerMetricsFilters(FileReadType readType)
		{
			this.ClearFilters();
			this.SetReadTypeFilter(readType);
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00003CF5 File Offset: 0x00001EF5
		public AsyncReadManagerMetricsFilters(Priority priorityLevel)
		{
			this.ClearFilters();
			this.SetPriorityFilter(priorityLevel);
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x00003D0E File Offset: 0x00001F0E
		public AsyncReadManagerMetricsFilters(AssetLoadingSubsystem subsystem)
		{
			this.ClearFilters();
			this.SetSubsystemFilter(subsystem);
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00003D27 File Offset: 0x00001F27
		public AsyncReadManagerMetricsFilters(ulong[] typeIDs)
		{
			this.ClearFilters();
			this.SetTypeIDFilter(typeIDs);
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00003D40 File Offset: 0x00001F40
		public AsyncReadManagerMetricsFilters(ProcessingState[] states)
		{
			this.ClearFilters();
			this.SetStateFilter(states);
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00003D59 File Offset: 0x00001F59
		public AsyncReadManagerMetricsFilters(FileReadType[] readTypes)
		{
			this.ClearFilters();
			this.SetReadTypeFilter(readTypes);
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00003D72 File Offset: 0x00001F72
		public AsyncReadManagerMetricsFilters(Priority[] priorityLevels)
		{
			this.ClearFilters();
			this.SetPriorityFilter(priorityLevels);
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00003D8B File Offset: 0x00001F8B
		public AsyncReadManagerMetricsFilters(AssetLoadingSubsystem[] subsystems)
		{
			this.ClearFilters();
			this.SetSubsystemFilter(subsystems);
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00003DA4 File Offset: 0x00001FA4
		public AsyncReadManagerMetricsFilters(ulong[] typeIDs, ProcessingState[] states, FileReadType[] readTypes, Priority[] priorityLevels, AssetLoadingSubsystem[] subsystems)
		{
			this.ClearFilters();
			this.SetTypeIDFilter(typeIDs);
			this.SetStateFilter(states);
			this.SetReadTypeFilter(readTypes);
			this.SetPriorityFilter(priorityLevels);
			this.SetSubsystemFilter(subsystems);
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00003DDF File Offset: 0x00001FDF
		public void SetTypeIDFilter(ulong[] _typeIDs)
		{
			this.TypeIDs = _typeIDs;
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x00003DE9 File Offset: 0x00001FE9
		public void SetStateFilter(ProcessingState[] _states)
		{
			this.States = _states;
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00003DF3 File Offset: 0x00001FF3
		public void SetReadTypeFilter(FileReadType[] _readTypes)
		{
			this.ReadTypes = _readTypes;
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00003DFD File Offset: 0x00001FFD
		public void SetPriorityFilter(Priority[] _priorityLevels)
		{
			this.PriorityLevels = _priorityLevels;
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00003E07 File Offset: 0x00002007
		public void SetSubsystemFilter(AssetLoadingSubsystem[] _subsystems)
		{
			this.Subsystems = _subsystems;
		}

		// Token: 0x060001ED RID: 493 RVA: 0x00003E11 File Offset: 0x00002011
		public void SetTypeIDFilter(ulong _typeID)
		{
			this.TypeIDs = new ulong[] { _typeID };
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00003E24 File Offset: 0x00002024
		public void SetStateFilter(ProcessingState _state)
		{
			this.States = new ProcessingState[] { _state };
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00003E37 File Offset: 0x00002037
		public void SetReadTypeFilter(FileReadType _readType)
		{
			this.ReadTypes = new FileReadType[] { _readType };
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00003E4A File Offset: 0x0000204A
		public void SetPriorityFilter(Priority _priorityLevel)
		{
			this.PriorityLevels = new Priority[] { _priorityLevel };
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00003E5D File Offset: 0x0000205D
		public void SetSubsystemFilter(AssetLoadingSubsystem _subsystem)
		{
			this.Subsystems = new AssetLoadingSubsystem[] { _subsystem };
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x00003E70 File Offset: 0x00002070
		public void RemoveTypeIDFilter()
		{
			this.TypeIDs = null;
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00003E7A File Offset: 0x0000207A
		public void RemoveStateFilter()
		{
			this.States = null;
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x00003E84 File Offset: 0x00002084
		public void RemoveReadTypeFilter()
		{
			this.ReadTypes = null;
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x00003E8E File Offset: 0x0000208E
		public void RemovePriorityFilter()
		{
			this.PriorityLevels = null;
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00003E98 File Offset: 0x00002098
		public void RemoveSubsystemFilter()
		{
			this.Subsystems = null;
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00003EA2 File Offset: 0x000020A2
		public void ClearFilters()
		{
			this.RemoveTypeIDFilter();
			this.RemoveStateFilter();
			this.RemoveReadTypeFilter();
			this.RemovePriorityFilter();
			this.RemoveSubsystemFilter();
		}

		// Token: 0x040001BE RID: 446
		[NativeName("typeIDs")]
		internal ulong[] TypeIDs;

		// Token: 0x040001BF RID: 447
		[NativeName("states")]
		internal ProcessingState[] States;

		// Token: 0x040001C0 RID: 448
		[NativeName("readTypes")]
		internal FileReadType[] ReadTypes;

		// Token: 0x040001C1 RID: 449
		[NativeName("priorityLevels")]
		internal Priority[] PriorityLevels;

		// Token: 0x040001C2 RID: 450
		[NativeName("subsystems")]
		internal AssetLoadingSubsystem[] Subsystems;
	}
}
