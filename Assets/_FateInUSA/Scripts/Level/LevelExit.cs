using TMPro;
using UnityEngine;

public class LevelExit : MonoBehaviour
{
    public TMP_Text label;
    private bool done;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (done || !other.CompareTag("Player")) return;

        done = true;
        if (label != null)
        {
            label.text = "Nivel 1 completado — Barrio de Logan";
            label.enabled = true;
        }

        GameObject introObject = GameObject.Find("LevelIntroLabel");
        if (introObject != null) introObject.SetActive(false);
        Debug.Log($"LevelExit activated for {other.name}; completion label bound: {label != null}; intro found: {introObject != null}.", this);
    }
}