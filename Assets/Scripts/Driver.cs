using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Driver : MonoBehaviour
{
    [SerializeField] float movementSpeed = 5f;
    [SerializeField] float rotationSpeed = 200f;
    [SerializeField] float boostSpeed = 10f;
    [SerializeField] float normalSpeed = 5f;
    [SerializeField] TMP_Text boostText;
    bool isBoosted;

    void Start()
    {
        boostText.gameObject.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Booster") && !isBoosted)
        {
            movementSpeed = boostSpeed;
            boostText.gameObject.SetActive(true);
            isBoosted = true;
            Destroy(other.gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        movementSpeed = normalSpeed;
        boostText.gameObject.SetActive(false);
        isBoosted = false;
    }

    void Update()
    {

        float move = 0;
        float steer = 0;

        if (Keyboard.current.wKey.isPressed)
        {
            move = 1f;
        }
        else if (Keyboard.current.sKey.isPressed)
        {
            move = -1f;
        }

        if (Keyboard.current.aKey.isPressed)
        {
            steer = 1f;
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            steer = -1f;
        }

        float moveAmount = move * movementSpeed * Time.deltaTime;
        float steerAmount = steer * rotationSpeed * Time.deltaTime;

        transform.Translate(0, moveAmount, 0);
        transform.Rotate(0, 0, steerAmount);
    }
}