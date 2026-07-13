using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006DD RID: 1757
	public class EventManager : MonoBehaviour, IEventManager
	{
		// Token: 0x060028DC RID: 10460 RVA: 0x000D9FF0 File Offset: 0x000D81F0
		public void ClearAllEvents()
		{
			this.deferredQueue.Clear();
			this.allQueuedDelegates.Clear();
			this.delegates.Clear();
			this.delegateLookup.Clear();
			this.delegatePreFilters.Clear();
			this.delegateGOs.Clear();
			this.delegateRequireGO.Clear();
			this.delegatesQueueable.Clear();
			this.onceLookups.Clear();
		}

		// Token: 0x060028DD RID: 10461 RVA: 0x000DA060 File Offset: 0x000D8260
		private EventManager.EventDelegate AddDelegate<T>(EventManager.EventDelegate<T> del, string eventName = null) where T : GameEvent
		{
			EventManager.<>c__DisplayClass13_0<T> CS$<>8__locals1 = new EventManager.<>c__DisplayClass13_0<T>();
			CS$<>8__locals1.del = del;
			if (this.delegateLookup.ContainsKey(new ValueTuple<Delegate, string>(CS$<>8__locals1.del, eventName)))
			{
				return null;
			}
			this.delegateLookup[new ValueTuple<Delegate, string>(CS$<>8__locals1.del, eventName)] = new EventManager.EventDelegate(CS$<>8__locals1.<AddDelegate>g__internalDelegate|0);
			EventManager.EventKey eventKey = new EventManager.EventKey(typeof(T), eventName);
			EventManager.EventDelegate eventDelegate;
			if (this.delegates.TryGetValue(eventKey, out eventDelegate))
			{
				eventDelegate = (this.delegates[eventKey] = (EventManager.EventDelegate)Delegate.Combine(eventDelegate, new EventManager.EventDelegate(CS$<>8__locals1.<AddDelegate>g__internalDelegate|0)));
			}
			else
			{
				this.delegates[eventKey] = new EventManager.EventDelegate(CS$<>8__locals1.<AddDelegate>g__internalDelegate|0);
			}
			return new EventManager.EventDelegate(CS$<>8__locals1.<AddDelegate>g__internalDelegate|0);
		}

		// Token: 0x060028DE RID: 10462 RVA: 0x000DA128 File Offset: 0x000D8328
		public void AddListener<T>(EventManager.EventDelegate<T> del, string eventName = null, object preFilterObject = null, bool queueable = true, bool callOnce = false) where T : GameEvent
		{
			EventManager.EventDelegate eventDelegate = this.AddDelegate<T>(del, eventName);
			if (eventDelegate != null)
			{
				MonoBehaviour monoBehaviour = del.Target as MonoBehaviour;
				if (monoBehaviour != null)
				{
					this.delegateGOs[eventDelegate] = monoBehaviour;
					this.delegateRequireGO[eventDelegate] = true;
				}
				if (preFilterObject != null)
				{
					this.delegatePreFilters[eventDelegate] = preFilterObject;
				}
				if (queueable)
				{
					this.delegatesQueueable.Add(eventDelegate);
				}
				if (callOnce)
				{
					this.onceLookups[new ValueTuple<Delegate, string>(eventDelegate, eventName)] = del;
				}
			}
		}

		// Token: 0x060028DF RID: 10463 RVA: 0x000DA1A8 File Offset: 0x000D83A8
		public void RemoveListener<T>(EventManager.EventDelegate<T> del, string eventName = null) where T : GameEvent
		{
			EventManager.EventDelegate eventDelegate;
			if (this.delegateLookup.TryGetValue(new ValueTuple<Delegate, string>(del, eventName), out eventDelegate))
			{
				EventManager.EventKey eventKey = new EventManager.EventKey(typeof(T), eventName);
				EventManager.EventDelegate eventDelegate2;
				if (this.delegates.TryGetValue(eventKey, out eventDelegate2))
				{
					eventDelegate2 = (EventManager.EventDelegate)Delegate.Remove(eventDelegate2, eventDelegate);
					if (eventDelegate2 == null)
					{
						this.delegates.Remove(eventKey);
					}
					else
					{
						this.delegates[eventKey] = eventDelegate2;
					}
				}
				this.delegateLookup.Remove(new ValueTuple<Delegate, string>(del, eventName));
				if (this.delegateGOs.ContainsKey(del))
				{
					this.delegateGOs.Remove(del);
				}
				if (this.delegateRequireGO.ContainsKey(del))
				{
					this.delegateRequireGO.Remove(del);
				}
				if (this.delegatePreFilters.ContainsKey(del))
				{
					this.delegatePreFilters.Remove(del);
				}
				if (this.delegatesQueueable.Contains(del))
				{
					this.delegatesQueueable.Remove(del);
				}
				if (this.onceLookups.ContainsKey(new ValueTuple<Delegate, string>(del, eventName)))
				{
					this.onceLookups.Remove(new ValueTuple<Delegate, string>(del, eventName));
				}
			}
		}

		// Token: 0x060028E0 RID: 10464 RVA: 0x000DA2C4 File Offset: 0x000D84C4
		public void RemoveAll()
		{
			this.delegates.Clear();
			this.delegateLookup.Clear();
			this.delegateGOs.Clear();
			this.delegateRequireGO.Clear();
			this.delegatePreFilters.Clear();
			this.delegatesQueueable.Clear();
			this.onceLookups.Clear();
		}

		// Token: 0x060028E1 RID: 10465 RVA: 0x000DA31E File Offset: 0x000D851E
		public void ClearPendingEvents(GameEvent evt, string eventName = null, params object[] sourceObjects)
		{
			this.ClearQueueOfEvents(ref evt.immediateQueue, evt, eventName, sourceObjects);
			this.ClearQueueOfEvents(ref this.deferredQueue, evt, eventName, sourceObjects);
		}

		// Token: 0x060028E2 RID: 10466 RVA: 0x000DA340 File Offset: 0x000D8540
		private bool SameEvent(QueuedDelegate qd, QueuedDelegate qd2)
		{
			return qd.evt == qd2.evt && (qd.eventName == null || qd2.eventName == null || qd.eventName == qd2.eventName) && object.Equals(qd.sourceObjects, qd2.sourceObjects);
		}

		// Token: 0x060028E3 RID: 10467 RVA: 0x000DA394 File Offset: 0x000D8594
		private void ClearQueueOfEvents(ref List<QueuedDelegate> queue, GameEvent evt, string eventName = null, params object[] sourceObjects)
		{
			for (int i = 0; i < queue.Count; i++)
			{
				if (queue[i].evt == evt && (sourceObjects == null || sourceObjects == queue[i].sourceObjects) && (eventName == null || eventName == queue[i].eventName))
				{
					queue.RemoveAt(i);
				}
			}
		}

		// Token: 0x060028E4 RID: 10468 RVA: 0x000DA3F8 File Offset: 0x000D85F8
		public void TriggerEvent(GameEvent evt, string eventName = null, params object[] sourceObjects)
		{
			evt.immediateQueue = new List<QueuedDelegate>();
			QueuedDelegate queuedDelegate = new QueuedDelegate
			{
				evt = evt,
				sourceObjects = sourceObjects,
				eventName = eventName
			};
			EventManager.EventKey eventKey = new EventManager.EventKey(evt.GetType(), eventName);
			EventManager.EventDelegate eventDelegate;
			if (this.delegates.TryGetValue(eventKey, out eventDelegate))
			{
				Delegate[] invocationList = eventDelegate.GetInvocationList();
				for (int i = 0; i < invocationList.Length; i++)
				{
					EventManager.EventDelegate eventDelegate2 = invocationList[i] as EventManager.EventDelegate;
					object obj;
					if (eventDelegate2 != null && (!this.delegatePreFilters.TryGetValue(eventDelegate2, out obj) || (sourceObjects != null && sourceObjects.Contains(obj))))
					{
						queuedDelegate.del = eventDelegate2;
						this.allQueuedDelegates.Add(eventDelegate2);
						if (this.delegatesQueueable.Contains(eventDelegate2))
						{
							this.deferredQueue.Add(queuedDelegate);
						}
						else
						{
							evt.immediateQueue.Add(queuedDelegate);
						}
					}
				}
				foreach (EventManager.EventDelegate eventDelegate3 in this.delegates[eventKey].GetInvocationList())
				{
					if (this.allQueuedDelegates.Contains(eventDelegate3) && this.onceLookups.ContainsKey(new ValueTuple<Delegate, string>(eventDelegate3, eventName)))
					{
						Dictionary<EventManager.EventKey, EventManager.EventDelegate> dictionary = this.delegates;
						EventManager.EventKey eventKey2 = eventKey;
						dictionary[eventKey2] = (EventManager.EventDelegate)Delegate.Remove(dictionary[eventKey2], eventDelegate3);
						if (this.delegates[eventKey] == null)
						{
							this.delegates.Remove(eventKey);
						}
						this.delegateLookup.Remove(new ValueTuple<Delegate, string>(this.onceLookups[new ValueTuple<Delegate, string>(eventDelegate3, eventName)], eventName));
						this.onceLookups.Remove(new ValueTuple<Delegate, string>(eventDelegate3, eventName));
					}
				}
				this.allQueuedDelegates.Clear();
				while (evt.immediateQueue.Count > 0)
				{
					QueuedDelegate queuedDelegate2 = evt.immediateQueue[0];
					((EventManager.EventDelegate)queuedDelegate2.del)(queuedDelegate2.evt);
					if (evt.immediateQueue.Contains(queuedDelegate2))
					{
						evt.immediateQueue.Remove(queuedDelegate2);
					}
				}
				evt.immediateQueue.Clear();
			}
		}

		// Token: 0x060028E5 RID: 10469 RVA: 0x000DA624 File Offset: 0x000D8824
		private void Start()
		{
			for (int i = 0; i < 30; i++)
			{
				this.secondsWorkedPerUpdate.Enqueue(0f);
				this.eventsProcessedPerUpdate.Enqueue(0);
			}
			for (int j = 0; j < 90; j++)
			{
				this.eventsQueuedPerFrame.Enqueue(0);
			}
		}

		// Token: 0x060028E6 RID: 10470 RVA: 0x000DA674 File Offset: 0x000D8874
		private void Update()
		{
			float num = (float)Metrics.secondsSinceStartOfUpdate;
			float num2;
			if (Metrics.lastFramerate < 30f)
			{
				num2 = Mathf.Min(0.005f, Metrics.lastFrametime * 0.1f);
			}
			else
			{
				float num3 = 60f;
				if (Metrics.lastFramerate < 60f)
				{
					num3 = 30f;
				}
				num2 = 1f / num3 - num;
				num2 *= 0.9f;
			}
			float num4 = this.secondsWorkedPerUpdate.Sum() / (float)this.eventsProcessedPerUpdate.Sum();
			if (this.eventsProcessedPerUpdate.Sum() > 0)
			{
				float num5 = num4 * (float)this.deferredQueue.Count;
				float num6 = this.secondsWorkedPerUpdate.Average() / Metrics.lastFrametime;
				if (num5 / num6 > 1f)
				{
					float num7 = (float)this.eventsQueuedPerFrame.Average() * num4;
					float num8 = num5 / (2f * Metrics.lastFramerate);
					float num9 = num7 + num8;
					if (num9 + num > 0.1f)
					{
						num9 = Mathf.Max(0.1f - num, 0f);
					}
					num2 = Mathf.Max(num2, num9);
				}
			}
			num2 = Mathf.Max(num2, 0.0005f);
			int num10 = this.deferredQueue.Count - this.eventCountLastUpdate;
			this.eventsQueuedPerFrame.Enqueue(num10);
			this.eventsQueuedPerFrame.Dequeue();
			int num11 = 0;
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			while (this.deferredQueue.Count > 0 && stopwatch.GetElapsedSeconds() < (double)num2)
			{
				QueuedDelegate queuedDelegate = this.deferredQueue[0];
				bool flag = true;
				bool flag2;
				MonoBehaviour monoBehaviour;
				if (this.delegateRequireGO.TryGetValue(queuedDelegate.del, out flag2) && flag2 && (!this.delegateGOs.TryGetValue(queuedDelegate.del, out monoBehaviour) || monoBehaviour == null || monoBehaviour.gameObject == null))
				{
					flag = false;
				}
				if (flag)
				{
					((EventManager.EventDelegate)queuedDelegate.del)(queuedDelegate.evt);
				}
				this.deferredQueue.Remove(queuedDelegate);
				num11++;
			}
			stopwatch.Stop();
			this.secondsWorkedPerUpdate.Enqueue((float)stopwatch.GetElapsedSeconds());
			this.secondsWorkedPerUpdate.Dequeue();
			this.eventsProcessedPerUpdate.Enqueue(num11);
			this.eventsProcessedPerUpdate.Dequeue();
			this.eventCountLastUpdate = this.deferredQueue.Count;
		}

		// Token: 0x060028E7 RID: 10471 RVA: 0x000DA8C8 File Offset: 0x000D8AC8
		public void OnApplicationQuit()
		{
			this.RemoveAll();
		}

		// Token: 0x04001F03 RID: 7939
		private List<QueuedDelegate> deferredQueue = new List<QueuedDelegate>();

		// Token: 0x04001F04 RID: 7940
		private HashSet<Delegate> allQueuedDelegates = new HashSet<Delegate>();

		// Token: 0x04001F05 RID: 7941
		private Dictionary<EventManager.EventKey, EventManager.EventDelegate> delegates = new Dictionary<EventManager.EventKey, EventManager.EventDelegate>();

		// Token: 0x04001F06 RID: 7942
		private Dictionary<ValueTuple<Delegate, string>, EventManager.EventDelegate> delegateLookup = new Dictionary<ValueTuple<Delegate, string>, EventManager.EventDelegate>();

		// Token: 0x04001F07 RID: 7943
		private Dictionary<Delegate, object> delegatePreFilters = new Dictionary<Delegate, object>();

		// Token: 0x04001F08 RID: 7944
		private Dictionary<Delegate, MonoBehaviour> delegateGOs = new Dictionary<Delegate, MonoBehaviour>();

		// Token: 0x04001F09 RID: 7945
		private Dictionary<Delegate, bool> delegateRequireGO = new Dictionary<Delegate, bool>();

		// Token: 0x04001F0A RID: 7946
		private HashSet<Delegate> delegatesQueueable = new HashSet<Delegate>();

		// Token: 0x04001F0B RID: 7947
		[TupleElementNames(new string[] { "del", "eventName" })]
		private Dictionary<ValueTuple<Delegate, string>, Delegate> onceLookups = new Dictionary<ValueTuple<Delegate, string>, Delegate>();

		// Token: 0x04001F0C RID: 7948
		private Queue<float> secondsWorkedPerUpdate = new Queue<float>();

		// Token: 0x04001F0D RID: 7949
		private Queue<int> eventsProcessedPerUpdate = new Queue<int>();

		// Token: 0x04001F0E RID: 7950
		private Queue<int> eventsQueuedPerFrame = new Queue<int>();

		// Token: 0x04001F0F RID: 7951
		private int eventCountLastUpdate;

		// Token: 0x04001F10 RID: 7952
		private const float minAvailableSeconds = 0.0005f;

		// Token: 0x04001F11 RID: 7953
		private const float maxDelayInSeconds = 1f;

		// Token: 0x04001F12 RID: 7954
		private const float catchupTimeInSeconds = 2f;

		// Token: 0x04001F13 RID: 7955
		private const float maxFrametime = 0.1f;

		// Token: 0x02000D00 RID: 3328
		private struct EventKey
		{
			// Token: 0x06006E67 RID: 28263 RVA: 0x00301EEE File Offset: 0x003000EE
			public EventKey(Type myType, string myName = null)
			{
				this.eventType = myType;
				this.eventName = myName;
			}

			// Token: 0x06006E68 RID: 28264 RVA: 0x00301F00 File Offset: 0x00300100
			public override int GetHashCode()
			{
				if (string.IsNullOrEmpty(this.eventName))
				{
					return this.eventType.GetHashCode();
				}
				if (this.eventType.Equals(typeof(NamedEvent)))
				{
					return this.eventName.GetHashCode();
				}
				return (17 * 23 + this.eventType.GetHashCode()) * 23 + this.eventName.GetHashCode();
			}

			// Token: 0x04004FAA RID: 20394
			public Type eventType;

			// Token: 0x04004FAB RID: 20395
			public string eventName;
		}

		// Token: 0x02000D01 RID: 3329
		// (Invoke) Token: 0x06006E6A RID: 28266
		public delegate void EventDelegate<T>(T e) where T : GameEvent;

		// Token: 0x02000D02 RID: 3330
		// (Invoke) Token: 0x06006E6E RID: 28270
		private delegate void EventDelegate(GameEvent e);
	}
}
