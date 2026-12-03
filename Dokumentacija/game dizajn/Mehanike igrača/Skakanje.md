Omogućuje igraču da skače

```
if (Input.GetButton("Jump") && canMove && isGrounded)
{
    moveDirection.y = jumpPower;
}
```