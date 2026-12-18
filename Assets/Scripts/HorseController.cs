using UnityEngine;

public class HorseController : MonoBehaviour
{

    // Movimiento y control del caballo.


    [Header("Movimiento")]
    public float fuerzaAvance = 10f;

    private Rigidbody rb;

    void Start()
    {
        // Obtenemos el Rigidbody del caballo
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        // Comprobamos si pulsamos espacio
        if (Input.GetKey(KeyCode.Space))
        {
            // Aplicamos una fuerza hacia delante
            rb.AddForce(transform.forward * fuerzaAvance);
        }
    }
}
