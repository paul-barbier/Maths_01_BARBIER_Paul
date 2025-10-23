using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InvertGravity : MonoBehaviour
{
    public PlayerCharacter character;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        character.ActionTwo();
    }
}
