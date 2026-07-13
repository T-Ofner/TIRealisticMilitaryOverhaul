using System;
using UnityEngine;

// Token: 0x02000421 RID: 1057
public class ShipModelViewer : MonoBehaviour
{
	// Token: 0x06001602 RID: 5634 RVA: 0x0007024C File Offset: 0x0006E44C
	private void Update()
	{
		if (this.isDragging && this.shipT != null)
		{
			this.lastMousePos = TIInputManager.lastMousePos;
			if (Input.mousePosition != this.lastMousePos)
			{
				Vector3 vector = new Vector3(0f, 0f, 0f);
				if (Input.mousePosition.x > this.lastMousePos.x)
				{
					vector.y = this.rotateSpeed * Mathf.Abs(this.lastMousePos.x - Input.mousePosition.x);
				}
				if (Input.mousePosition.x < this.lastMousePos.x)
				{
					vector.y = -this.rotateSpeed * Mathf.Abs(this.lastMousePos.x - Input.mousePosition.x);
				}
				if (Input.mousePosition.y > this.lastMousePos.y)
				{
					vector.z = this.rotateSpeed * Mathf.Abs(this.lastMousePos.y - Input.mousePosition.y);
				}
				if (Input.mousePosition.y < this.lastMousePos.y)
				{
					vector.z = -this.rotateSpeed * Mathf.Abs(this.lastMousePos.y - Input.mousePosition.y);
				}
				Vector3 vector2 = this.shipT.localRotation.eulerAngles + vector;
				this.shipT.localRotation = Quaternion.Euler(vector2);
			}
		}
	}

	// Token: 0x040013E7 RID: 5095
	public bool isDragging;

	// Token: 0x040013E8 RID: 5096
	public Transform shipT;

	// Token: 0x040013E9 RID: 5097
	private Vector3 lastMousePos;

	// Token: 0x040013EA RID: 5098
	private float rotateSpeed = 0.2f;
}
