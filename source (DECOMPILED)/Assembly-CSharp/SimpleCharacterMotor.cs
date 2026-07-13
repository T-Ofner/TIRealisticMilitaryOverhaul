using System;
using UnityEngine;

// Token: 0x02000417 RID: 1047
[RequireComponent(typeof(CharacterController))]
public class SimpleCharacterMotor : MonoBehaviour
{
	// Token: 0x060015D7 RID: 5591 RVA: 0x0006F3B0 File Offset: 0x0006D5B0
	private void Awake()
	{
		this.controller = base.GetComponent<CharacterController>();
		Cursor.lockState = this.cursorLockMode;
		Cursor.visible = this.cursorVisible;
		this.targetRotation = (this.targetPivotRotation = Quaternion.identity);
	}

	// Token: 0x060015D8 RID: 5592 RVA: 0x0006F3F3 File Offset: 0x0006D5F3
	private void Update()
	{
		this.UpdateTranslation();
		this.UpdateLookRotation();
	}

	// Token: 0x060015D9 RID: 5593 RVA: 0x0006F404 File Offset: 0x0006D604
	private void UpdateLookRotation()
	{
		float num = Input.GetAxis("Mouse Y");
		float axis = Input.GetAxis("Mouse X");
		num *= (float)(this.invertY ? (-1) : 1);
		this.targetRotation = base.transform.localRotation * Quaternion.AngleAxis(axis * this.lookSpeed * Time.deltaTime, Vector3.up);
		this.targetPivotRotation = this.cameraPivot.localRotation * Quaternion.AngleAxis(num * this.lookSpeed * Time.deltaTime, Vector3.right);
		base.transform.localRotation = Quaternion.Slerp(base.transform.localRotation, this.targetRotation, Time.deltaTime * 15f);
		this.cameraPivot.localRotation = Quaternion.Slerp(this.cameraPivot.localRotation, this.targetPivotRotation, Time.deltaTime * 15f);
	}

	// Token: 0x060015DA RID: 5594 RVA: 0x0006F4EC File Offset: 0x0006D6EC
	private void UpdateTranslation()
	{
		if (this.controller.isGrounded)
		{
			float axis = Input.GetAxis("Horizontal");
			float axis2 = Input.GetAxis("Vertical");
			bool key = Input.GetKey(KeyCode.LeftShift);
			Vector3 vector = new Vector3(axis, 0f, axis2);
			this.speed = (key ? this.runSpeed : this.walkSpeed);
			this.movement = base.transform.TransformDirection(vector * this.speed);
		}
		else
		{
			this.movement.y = this.movement.y - this.gravity * Time.deltaTime;
		}
		this.finalMovement = Vector3.Lerp(this.finalMovement, this.movement, Time.deltaTime * this.movementAcceleration);
		this.controller.Move(this.finalMovement * Time.deltaTime);
	}

	// Token: 0x0400139B RID: 5019
	public CursorLockMode cursorLockMode = CursorLockMode.Locked;

	// Token: 0x0400139C RID: 5020
	public bool cursorVisible;

	// Token: 0x0400139D RID: 5021
	[Header("Movement")]
	public float walkSpeed = 2f;

	// Token: 0x0400139E RID: 5022
	public float runSpeed = 4f;

	// Token: 0x0400139F RID: 5023
	public float gravity = 9.8f;

	// Token: 0x040013A0 RID: 5024
	[Space]
	[Header("Look")]
	public Transform cameraPivot;

	// Token: 0x040013A1 RID: 5025
	public float lookSpeed = 45f;

	// Token: 0x040013A2 RID: 5026
	public bool invertY = true;

	// Token: 0x040013A3 RID: 5027
	[Space]
	[Header("Smoothing")]
	public float movementAcceleration = 1f;

	// Token: 0x040013A4 RID: 5028
	private CharacterController controller;

	// Token: 0x040013A5 RID: 5029
	private Vector3 movement;

	// Token: 0x040013A6 RID: 5030
	private Vector3 finalMovement;

	// Token: 0x040013A7 RID: 5031
	private float speed;

	// Token: 0x040013A8 RID: 5032
	private Quaternion targetRotation;

	// Token: 0x040013A9 RID: 5033
	private Quaternion targetPivotRotation;
}
