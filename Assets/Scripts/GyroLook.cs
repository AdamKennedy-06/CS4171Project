using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GyroLook : MonoBehaviour
{
    public StarterAssets.StarterAssetsInputs inputs;
    public float sensitivity = 1f;
    public float deadZone = 3f;
    public bool invertX = false;
    public bool invertY = false;

    private void Start()
    {
        if (inputs == null) inputs = GetComponent<StarterAssets.StarterAssetsInputs>();

        if (SystemInfo.supportsGyroscope)
            Input.gyro.enabled = true;

        else
            enabled = false;
    }

    private void Update()
    {
        Vector3 rate = Input.gyro.rotationRateUnbiased * Mathf.Rad2Deg;
        if (rate.magnitude < deadZone) rate = Vector3.zero;

        float x = (invertX ? rate.y : -rate.y) * sensitivity;
        float y = (invertY ? rate.x : -rate.x) * sensitivity;

        inputs.LookInput(Vector2.Lerp(inputs.look, new Vector2(x, y), 0.3f)); 
    }

}
