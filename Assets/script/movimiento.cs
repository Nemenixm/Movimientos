using UnityEngine;

public class movimiento : MonoBehaviour
{
    //Atributos
    public float velocidad=5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.right * Input.GetAxis("Horizontal") * Time.deltaTime * velocidad);
        transform.Translate(Vector3.forward * Input.GetAxis("Vertical") * Time.deltaTime * velocidad);
    }
}
