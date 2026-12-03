Omogućuje igraču da poveća brzinu kretanja.

```
if (Input.GetKey(KeyCode.LeftShift) &&
    isGrounded && !isCrouching &&
    currentStamina > 0 && canSprint)
{
    isCurrentlyRunning = true;
}
else
{
    isCurrentlyRunning = false;
}
```
