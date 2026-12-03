Stamina se troši tijekom trčanja, a obnavlja kada igrač prestane trčati. UI prikazuje koliko stamine igrač trenutno ima.


```
if (isCurrentlyRunning)
{
    currentStamina -= staminaDrain * Time.deltaTime;
}
else
{
    currentStamina += staminaRegen * Time.deltaTime;
}

currentStamina = Mathf.Clamp(currentStamina, 0f, maxStamina);
```

```
staminaBar.maxValue = maxStamina;
staminaBar.minValue = 0;
staminaBar.value = currentStamina;
```