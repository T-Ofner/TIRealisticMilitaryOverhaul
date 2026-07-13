using System;

namespace UnityEngine.EventSystems
{
	// Token: 0x02000067 RID: 103
	public class BaseInput : UIBehaviour
	{
		// Token: 0x1700018F RID: 399
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x000183F9 File Offset: 0x000165F9
		public virtual string compositionString
		{
			get
			{
				return Input.compositionString;
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060005AE RID: 1454 RVA: 0x00018400 File Offset: 0x00016600
		// (set) Token: 0x060005AF RID: 1455 RVA: 0x00018407 File Offset: 0x00016607
		public virtual IMECompositionMode imeCompositionMode
		{
			get
			{
				return Input.imeCompositionMode;
			}
			set
			{
				Input.imeCompositionMode = value;
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060005B0 RID: 1456 RVA: 0x0001840F File Offset: 0x0001660F
		// (set) Token: 0x060005B1 RID: 1457 RVA: 0x00018416 File Offset: 0x00016616
		public virtual Vector2 compositionCursorPos
		{
			get
			{
				return Input.compositionCursorPos;
			}
			set
			{
				Input.compositionCursorPos = value;
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060005B2 RID: 1458 RVA: 0x0001841E File Offset: 0x0001661E
		public virtual bool mousePresent
		{
			get
			{
				return Input.mousePresent;
			}
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x00018425 File Offset: 0x00016625
		public virtual bool GetMouseButtonDown(int button)
		{
			return Input.GetMouseButtonDown(button);
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x0001842D File Offset: 0x0001662D
		public virtual bool GetMouseButtonUp(int button)
		{
			return Input.GetMouseButtonUp(button);
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x00018435 File Offset: 0x00016635
		public virtual bool GetMouseButton(int button)
		{
			return Input.GetMouseButton(button);
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060005B6 RID: 1462 RVA: 0x0001843D File Offset: 0x0001663D
		public virtual Vector2 mousePosition
		{
			get
			{
				return Input.mousePosition;
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x00018449 File Offset: 0x00016649
		public virtual Vector2 mouseScrollDelta
		{
			get
			{
				return Input.mouseScrollDelta;
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060005B8 RID: 1464 RVA: 0x00018450 File Offset: 0x00016650
		public virtual bool touchSupported
		{
			get
			{
				return Input.touchSupported;
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x00018457 File Offset: 0x00016657
		public virtual int touchCount
		{
			get
			{
				return Input.touchCount;
			}
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x0001845E File Offset: 0x0001665E
		public virtual Touch GetTouch(int index)
		{
			return Input.GetTouch(index);
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x00018466 File Offset: 0x00016666
		public virtual float GetAxisRaw(string axisName)
		{
			return Input.GetAxisRaw(axisName);
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x0001846E File Offset: 0x0001666E
		public virtual bool GetButtonDown(string buttonName)
		{
			return Input.GetButtonDown(buttonName);
		}
	}
}
