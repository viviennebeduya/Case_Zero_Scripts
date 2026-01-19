using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Tiles : MonoBehaviour
{
    public GameObject tiles;
    public GameObject secretClue; 
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        HandleClick();
    }

    private void HandleClick()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
            return;

        Vector2 pos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Collider2D hit = Physics2D.OverlapPoint(pos);
        if (!hit) return;

        GameObject clicked = hit.gameObject;

        if(clicked == tiles)
        {
            Destroy(tiles);
            secretClue.SetActive(true);
        }
    }
}
