Omogućuje kretanje u četiri smjera.

```
Vector3 forward = transform.TransformDirection(Vector3.forward);
Vector3 right = transform.TransformDirection(Vector3.right);

float curSpeedX = currentSpeed * Input.GetAxis("Vertical");
float curSpeedY = currentSpeed * Input.GetAxis("Horizontal");

moveDirection = (forward * curSpeedX) + (right * curSpeedY);
```