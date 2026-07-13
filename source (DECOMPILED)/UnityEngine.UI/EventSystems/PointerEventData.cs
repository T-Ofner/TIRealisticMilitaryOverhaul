using System;
using System.Collections.Generic;
using System.Text;

namespace UnityEngine.EventSystems
{
	// Token: 0x0200004F RID: 79
	public class PointerEventData : BaseEventData
	{
		// Token: 0x1700015B RID: 347
		// (get) Token: 0x0600050C RID: 1292 RVA: 0x00017260 File Offset: 0x00015460
		// (set) Token: 0x0600050D RID: 1293 RVA: 0x00017268 File Offset: 0x00015468
		public GameObject pointerEnter { get; set; }

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x0600050E RID: 1294 RVA: 0x00017271 File Offset: 0x00015471
		// (set) Token: 0x0600050F RID: 1295 RVA: 0x00017279 File Offset: 0x00015479
		public GameObject lastPress { get; private set; }

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000510 RID: 1296 RVA: 0x00017282 File Offset: 0x00015482
		// (set) Token: 0x06000511 RID: 1297 RVA: 0x0001728A File Offset: 0x0001548A
		public GameObject rawPointerPress { get; set; }

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000512 RID: 1298 RVA: 0x00017293 File Offset: 0x00015493
		// (set) Token: 0x06000513 RID: 1299 RVA: 0x0001729B File Offset: 0x0001549B
		public GameObject pointerDrag { get; set; }

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000514 RID: 1300 RVA: 0x000172A4 File Offset: 0x000154A4
		// (set) Token: 0x06000515 RID: 1301 RVA: 0x000172AC File Offset: 0x000154AC
		public GameObject pointerClick { get; set; }

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000516 RID: 1302 RVA: 0x000172B5 File Offset: 0x000154B5
		// (set) Token: 0x06000517 RID: 1303 RVA: 0x000172BD File Offset: 0x000154BD
		public RaycastResult pointerCurrentRaycast { get; set; }

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x000172C6 File Offset: 0x000154C6
		// (set) Token: 0x06000519 RID: 1305 RVA: 0x000172CE File Offset: 0x000154CE
		public RaycastResult pointerPressRaycast { get; set; }

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x0600051A RID: 1306 RVA: 0x000172D7 File Offset: 0x000154D7
		// (set) Token: 0x0600051B RID: 1307 RVA: 0x000172DF File Offset: 0x000154DF
		public bool eligibleForClick { get; set; }

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x0600051C RID: 1308 RVA: 0x000172E8 File Offset: 0x000154E8
		// (set) Token: 0x0600051D RID: 1309 RVA: 0x000172F0 File Offset: 0x000154F0
		public int pointerId { get; set; }

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x0600051E RID: 1310 RVA: 0x000172F9 File Offset: 0x000154F9
		// (set) Token: 0x0600051F RID: 1311 RVA: 0x00017301 File Offset: 0x00015501
		public Vector2 position { get; set; }

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000520 RID: 1312 RVA: 0x0001730A File Offset: 0x0001550A
		// (set) Token: 0x06000521 RID: 1313 RVA: 0x00017312 File Offset: 0x00015512
		public Vector2 delta { get; set; }

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000522 RID: 1314 RVA: 0x0001731B File Offset: 0x0001551B
		// (set) Token: 0x06000523 RID: 1315 RVA: 0x00017323 File Offset: 0x00015523
		public Vector2 pressPosition { get; set; }

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000524 RID: 1316 RVA: 0x0001732C File Offset: 0x0001552C
		// (set) Token: 0x06000525 RID: 1317 RVA: 0x00017334 File Offset: 0x00015534
		[Obsolete("Use either pointerCurrentRaycast.worldPosition or pointerPressRaycast.worldPosition")]
		public Vector3 worldPosition { get; set; }

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000526 RID: 1318 RVA: 0x0001733D File Offset: 0x0001553D
		// (set) Token: 0x06000527 RID: 1319 RVA: 0x00017345 File Offset: 0x00015545
		[Obsolete("Use either pointerCurrentRaycast.worldNormal or pointerPressRaycast.worldNormal")]
		public Vector3 worldNormal { get; set; }

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000528 RID: 1320 RVA: 0x0001734E File Offset: 0x0001554E
		// (set) Token: 0x06000529 RID: 1321 RVA: 0x00017356 File Offset: 0x00015556
		public float clickTime { get; set; }

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x0600052A RID: 1322 RVA: 0x0001735F File Offset: 0x0001555F
		// (set) Token: 0x0600052B RID: 1323 RVA: 0x00017367 File Offset: 0x00015567
		public int clickCount { get; set; }

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x0600052C RID: 1324 RVA: 0x00017370 File Offset: 0x00015570
		// (set) Token: 0x0600052D RID: 1325 RVA: 0x00017378 File Offset: 0x00015578
		public Vector2 scrollDelta { get; set; }

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x0600052E RID: 1326 RVA: 0x00017381 File Offset: 0x00015581
		// (set) Token: 0x0600052F RID: 1327 RVA: 0x00017389 File Offset: 0x00015589
		public bool useDragThreshold { get; set; }

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000530 RID: 1328 RVA: 0x00017392 File Offset: 0x00015592
		// (set) Token: 0x06000531 RID: 1329 RVA: 0x0001739A File Offset: 0x0001559A
		public bool dragging { get; set; }

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000532 RID: 1330 RVA: 0x000173A3 File Offset: 0x000155A3
		// (set) Token: 0x06000533 RID: 1331 RVA: 0x000173AB File Offset: 0x000155AB
		public PointerEventData.InputButton button { get; set; }

		// Token: 0x06000534 RID: 1332 RVA: 0x000173B4 File Offset: 0x000155B4
		public PointerEventData(EventSystem eventSystem)
			: base(eventSystem)
		{
			this.eligibleForClick = false;
			this.pointerId = -1;
			this.position = Vector2.zero;
			this.delta = Vector2.zero;
			this.pressPosition = Vector2.zero;
			this.clickTime = 0f;
			this.clickCount = 0;
			this.scrollDelta = Vector2.zero;
			this.useDragThreshold = true;
			this.dragging = false;
			this.button = PointerEventData.InputButton.Left;
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x00017434 File Offset: 0x00015634
		public bool IsPointerMoving()
		{
			return this.delta.sqrMagnitude > 0f;
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x00017458 File Offset: 0x00015658
		public bool IsScrolling()
		{
			return this.scrollDelta.sqrMagnitude > 0f;
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000537 RID: 1335 RVA: 0x0001747A File Offset: 0x0001567A
		public Camera enterEventCamera
		{
			get
			{
				if (!(this.pointerCurrentRaycast.module == null))
				{
					return this.pointerCurrentRaycast.module.eventCamera;
				}
				return null;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000538 RID: 1336 RVA: 0x000174A1 File Offset: 0x000156A1
		public Camera pressEventCamera
		{
			get
			{
				if (!(this.pointerPressRaycast.module == null))
				{
					return this.pointerPressRaycast.module.eventCamera;
				}
				return null;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x000174C8 File Offset: 0x000156C8
		// (set) Token: 0x0600053A RID: 1338 RVA: 0x000174D0 File Offset: 0x000156D0
		public GameObject pointerPress
		{
			get
			{
				return this.m_PointerPress;
			}
			set
			{
				if (this.m_PointerPress == value)
				{
					return;
				}
				this.lastPress = this.m_PointerPress;
				this.m_PointerPress = value;
			}
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x000174F4 File Offset: 0x000156F4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("<b>Position</b>: " + this.position.ToString());
			stringBuilder.AppendLine("<b>delta</b>: " + this.delta.ToString());
			stringBuilder.AppendLine("<b>eligibleForClick</b>: " + this.eligibleForClick.ToString());
			string text = "<b>pointerEnter</b>: ";
			GameObject pointerEnter = this.pointerEnter;
			stringBuilder.AppendLine(text + ((pointerEnter != null) ? pointerEnter.ToString() : null));
			string text2 = "<b>pointerPress</b>: ";
			GameObject pointerPress = this.pointerPress;
			stringBuilder.AppendLine(text2 + ((pointerPress != null) ? pointerPress.ToString() : null));
			string text3 = "<b>lastPointerPress</b>: ";
			GameObject lastPress = this.lastPress;
			stringBuilder.AppendLine(text3 + ((lastPress != null) ? lastPress.ToString() : null));
			string text4 = "<b>pointerDrag</b>: ";
			GameObject pointerDrag = this.pointerDrag;
			stringBuilder.AppendLine(text4 + ((pointerDrag != null) ? pointerDrag.ToString() : null));
			stringBuilder.AppendLine("<b>Use Drag Threshold</b>: " + this.useDragThreshold.ToString());
			stringBuilder.AppendLine("<b>Current Raycast:</b>");
			stringBuilder.AppendLine(this.pointerCurrentRaycast.ToString());
			stringBuilder.AppendLine("<b>Press Raycast:</b>");
			stringBuilder.AppendLine(this.pointerPressRaycast.ToString());
			return stringBuilder.ToString();
		}

		// Token: 0x040001AE RID: 430
		private GameObject m_PointerPress;

		// Token: 0x040001B5 RID: 437
		public List<GameObject> hovered = new List<GameObject>();

		// Token: 0x020000B9 RID: 185
		public enum InputButton
		{
			// Token: 0x04000314 RID: 788
			Left,
			// Token: 0x04000315 RID: 789
			Right,
			// Token: 0x04000316 RID: 790
			Middle
		}

		// Token: 0x020000BA RID: 186
		public enum FramePressState
		{
			// Token: 0x04000318 RID: 792
			Pressed,
			// Token: 0x04000319 RID: 793
			Released,
			// Token: 0x0400031A RID: 794
			PressedAndReleased,
			// Token: 0x0400031B RID: 795
			NotChanged
		}
	}
}
