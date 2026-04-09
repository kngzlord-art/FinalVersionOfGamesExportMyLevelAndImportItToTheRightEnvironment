using UnityEngine;

public class House : MonoBehaviour
{
    private void
           OnTriggerEnter2D(Collider2D trig)
    {
        if (trig.CompareTag("Player"))
        {
            if
        (GameMNGR.instance.GetHasKey())
            {
                GameMNGR.instance.EnableWinScreen("You Have Won!");

            }
        }
    }
}