Omogućuje igraču da skače, skakanje troši staminu

```
if (Input.GetButton("Jump") && canMove && isGrounded)
{
    moveDirection.y = jumpPower;
}
```
