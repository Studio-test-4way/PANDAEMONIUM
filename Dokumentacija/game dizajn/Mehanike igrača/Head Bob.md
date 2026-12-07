Dodaje efekt pomicanja kamere tijekom hodanja, trčanja i skakanja.

```
bobTimer += Time.deltaTime * bobSpeed;

float bobY = Mathf.Sin(bobTimer) * bobAmount;

playerCamera.transform.localPosition = new Vector3(
    originalCameraPosition.x,
    originalCameraPosition.y + bobY,
    originalCameraPosition.z
);
```
