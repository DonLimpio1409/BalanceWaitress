using System.Collections.Generic;
using UnityEngine;

public class TrayMove : MonoBehaviour
{
	[Header("Tray")]
    private List<Joycon> joycons;
    private Joycon j;

    public int jc_ind = 0;

    public Quaternion currentOrientation;
    public Quaternion calibrationRotation;

    private bool calibrated = false;

	[Header("Mover al Waitress")]
	public Transform targetObject;
	public float moveSpeed = 3f;
	public Transform visualObject;
	public float rotationSpeed = 8f;

    void Start()
    {
        joycons = JoyconManager.Instance.j;

        if (joycons.Count <= jc_ind)
        {
            Debug.LogWarning("No JoyCon found");
        }
    }

    void Update()
    {
        if (!CheckIfJoyConConect())
            return;

        Calibrate();
        MoveByJoyCon();
    }

    private bool CheckIfJoyConConect()
    {
        if (joycons == null || joycons.Count <= jc_ind)
        {
            Debug.Log("There is not connected JoyCon");
            return false;
        }

        j = joycons[jc_ind];
        return true;
    }

	public void MoveByJoyCon()
	{
		if (!calibrated)
			return;

		currentOrientation = j.GetVector();

		Quaternion relativeRotation = calibrationRotation * currentOrientation;

		Quaternion joyConOffset = Quaternion.Euler(0f, 0f, 0f);

		transform.rotation = relativeRotation * joyConOffset;

		//MOVER AL CAMARERO
		Vector3 trayRight = transform.right;
		Vector3 trayForward = transform.forward;

		// Dirección de movimiento según la inclinación
		Vector3 moveDirection = new Vector3(trayRight.y, 0f, trayForward.y);
		
		// Mover el camarero
		targetObject.position += -moveDirection * moveSpeed * Time.deltaTime;

		//Rotarlo suavecito
		if (moveDirection.magnitude > 0.01f)
		{
			float targetZ = -Mathf.Atan2(moveDirection.x, moveDirection.z) * Mathf.Rad2Deg;
			Quaternion targetRotation = Quaternion.Euler(visualObject.eulerAngles.x, visualObject.eulerAngles.y, targetZ);
			visualObject.rotation = Quaternion.Slerp(visualObject.rotation, targetRotation, rotationSpeed * Time.deltaTime);
		}
	}
	
    public void Calibrate()
    {
        // ZR en el Joy-Con derecho
        if (j.GetButtonDown(Joycon.Button.SHOULDER_2))
        {
            currentOrientation = j.GetVector();

            calibrationRotation = Quaternion.Inverse(currentOrientation);

            calibrated = true;

            Debug.Log("Tray calibrated");
        }
    }
}