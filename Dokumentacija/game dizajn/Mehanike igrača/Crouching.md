Omogućuje igraču da smanji svoju visinu

```
if (Input.GetKey(KeyCode.LeftControl) && canMove)
{
    targetHeight = crouchHeight;
}
else
{
    targetHeight = defaultHeight;
}

characterController.height = Mathf.Lerp(
    characterController.height,
    targetHeight,
    crouchTransitionSpeed * Time.deltaTime
);
```