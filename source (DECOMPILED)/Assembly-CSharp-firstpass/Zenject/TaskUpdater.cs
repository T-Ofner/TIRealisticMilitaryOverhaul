using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using ModestTree;

namespace Zenject
{
	// Token: 0x0200012F RID: 303
	[DebuggerStepThrough]
	public abstract class TaskUpdater<TTask>
	{
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000685 RID: 1669 RVA: 0x00011824 File Offset: 0x0000FA24
		private IEnumerable<TaskUpdater<TTask>.TaskInfo> AllTasks
		{
			get
			{
				return this.ActiveTasks.Concat<TaskUpdater<TTask>.TaskInfo>(this._queuedTasks);
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000686 RID: 1670 RVA: 0x00011837 File Offset: 0x0000FA37
		private IEnumerable<TaskUpdater<TTask>.TaskInfo> ActiveTasks
		{
			get
			{
				return this._tasks;
			}
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x0001183F File Offset: 0x0000FA3F
		public void AddTask(TTask task, int priority)
		{
			this.AddTaskInternal(task, priority);
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x0001184C File Offset: 0x0000FA4C
		private void AddTaskInternal(TTask task, int priority)
		{
			Assert.That(!this.AllTasks.Select<TaskUpdater<TTask>.TaskInfo, TTask>((TaskUpdater<TTask>.TaskInfo x) => x.Task).ContainsItem(task), "Duplicate task added to DependencyRoot with name '" + task.GetType().FullName + "'");
			this._queuedTasks.Add(new TaskUpdater<TTask>.TaskInfo(task, priority));
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x000118C4 File Offset: 0x0000FAC4
		public void RemoveTask(TTask task)
		{
			TaskUpdater<TTask>.TaskInfo taskInfo = this.AllTasks.Where<TaskUpdater<TTask>.TaskInfo>((TaskUpdater<TTask>.TaskInfo x) => x.Task == task).SingleOrDefault<TaskUpdater<TTask>.TaskInfo>();
			Assert.IsNotNull(taskInfo, "Tried to remove a task not added to DependencyRoot, task = " + task.GetType().Name);
			Assert.That(!taskInfo.IsRemoved, "Tried to remove task twice, task = " + task.GetType().Name);
			taskInfo.IsRemoved = true;
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x00011954 File Offset: 0x0000FB54
		public void OnFrameStart()
		{
			this.AddQueuedTasks();
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x0001195C File Offset: 0x0000FB5C
		public void UpdateAll()
		{
			this.UpdateRange(int.MinValue, int.MaxValue);
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x00011970 File Offset: 0x0000FB70
		public void UpdateRange(int minPriority, int maxPriority)
		{
			LinkedListNode<TaskUpdater<TTask>.TaskInfo> next;
			for (LinkedListNode<TaskUpdater<TTask>.TaskInfo> linkedListNode = this._tasks.First; linkedListNode != null; linkedListNode = next)
			{
				next = linkedListNode.Next;
				TaskUpdater<TTask>.TaskInfo value = linkedListNode.Value;
				if (!value.IsRemoved && value.Priority >= minPriority && (maxPriority == 2147483647 || value.Priority < maxPriority))
				{
					this.UpdateItem(value.Task);
				}
			}
			this.ClearRemovedTasks(this._tasks);
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x000119D8 File Offset: 0x0000FBD8
		private void ClearRemovedTasks(LinkedList<TaskUpdater<TTask>.TaskInfo> tasks)
		{
			LinkedListNode<TaskUpdater<TTask>.TaskInfo> next;
			for (LinkedListNode<TaskUpdater<TTask>.TaskInfo> linkedListNode = tasks.First; linkedListNode != null; linkedListNode = next)
			{
				next = linkedListNode.Next;
				if (linkedListNode.Value.IsRemoved)
				{
					tasks.Remove(linkedListNode);
				}
			}
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x00011A0C File Offset: 0x0000FC0C
		private void AddQueuedTasks()
		{
			for (int i = 0; i < this._queuedTasks.Count; i++)
			{
				TaskUpdater<TTask>.TaskInfo taskInfo = this._queuedTasks[i];
				if (!taskInfo.IsRemoved)
				{
					this.InsertTaskSorted(taskInfo);
				}
			}
			this._queuedTasks.Clear();
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x00011A58 File Offset: 0x0000FC58
		private void InsertTaskSorted(TaskUpdater<TTask>.TaskInfo task)
		{
			for (LinkedListNode<TaskUpdater<TTask>.TaskInfo> linkedListNode = this._tasks.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
			{
				if (linkedListNode.Value.Priority > task.Priority)
				{
					this._tasks.AddBefore(linkedListNode, task);
					return;
				}
			}
			this._tasks.AddLast(task);
		}

		// Token: 0x06000690 RID: 1680
		protected abstract void UpdateItem(TTask task);

		// Token: 0x0400019C RID: 412
		private readonly LinkedList<TaskUpdater<TTask>.TaskInfo> _tasks = new LinkedList<TaskUpdater<TTask>.TaskInfo>();

		// Token: 0x0400019D RID: 413
		private readonly List<TaskUpdater<TTask>.TaskInfo> _queuedTasks = new List<TaskUpdater<TTask>.TaskInfo>();

		// Token: 0x02000283 RID: 643
		private class TaskInfo
		{
			// Token: 0x06000BB7 RID: 2999 RVA: 0x0001DDEA File Offset: 0x0001BFEA
			public TaskInfo(TTask task, int priority)
			{
				this.Task = task;
				this.Priority = priority;
			}

			// Token: 0x04000527 RID: 1319
			public TTask Task;

			// Token: 0x04000528 RID: 1320
			public int Priority;

			// Token: 0x04000529 RID: 1321
			public bool IsRemoved;
		}
	}
}
