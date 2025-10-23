using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bumper : MonoBehaviour
{
    public PlayerCharacter character;

    private void OnTriggerEnter2D(Collider2D other)
    {
        character.StartJump();
        character.Gravity();
    }
}
