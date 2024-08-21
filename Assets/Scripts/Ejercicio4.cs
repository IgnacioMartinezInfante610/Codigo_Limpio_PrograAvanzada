using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ejercicio4 : MonoBehaviour
{
    public float moveSpeed; 
    public float rotationSpeed; 
    public float jumpForce; 

    private bool isJumping;
    private Rigidbody2D rb; 
    private float rotationZ; 

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>(); 
    }

    private void Update()
    {
        Movimiento();
        Rotacion();
        Salto();
    }

    private void Movimiento()
    {
        float movimiento_x = Input.GetAxis("Horizontal");

        // Movimiento del jugador
        if (movimiento_x != 0)
        {
            MoverJugador(movimiento_x);
        }
    }

    private void MoverJugador(float movimiento_x)
    {
        rb.velocity = new Vector2(movimiento_x * moveSpeed, rb.velocity.y);
    }

    private void Rotacion()
    {
        if (Input.GetKey(KeyCode.R))
        {
            RotarJugador();
        }
    }

    private void RotarJugador()
    {
        rotationZ += Time.deltaTime * rotationSpeed;
        transform.rotation = Quaternion.Euler(0, 0, rotationZ);
    }

    private void Salto()
    {
        if (Input.GetButtonDown("Jump") && !isJumping)
        {
            SaltarJugador();
        }
    }

    private void SaltarJugador()
    {
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        Debug.Log("Estoy saltando Wiiii");
        isJumping = true; 
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isJumping = false; 
        }
    }
}

//Estoy descomponiendo el condicional IF para lograr la refactorización