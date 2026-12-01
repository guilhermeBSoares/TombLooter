using System;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class movimentoPersonagem : MonoBehaviour
{
    public gerenciarPontuacao gerenciarPontuacao;

    private Rigidbody2D rb2d;
    public float jumpForce = 10f;

    private bool isOnFloor = true;
    private bool isJumping = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Keyboard.current.spaceKey.wasPressedThisFrame && isOnFloor == true)
        {
            Pular();
        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        isOnFloor = true;
        isJumping = false;

        Debug.Log("Voltou pro chão.");
    }

    void Pular()
    {
        isOnFloor = false;
        isJumping = true;
        rb2d.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

        gerenciarPontuacao.AdicionarPontos(1);
    }
}
