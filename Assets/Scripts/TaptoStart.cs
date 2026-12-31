using TMPro;
using UnityEngine;

public class TaptoStart : MonoBehaviour
{
    [SerializeField] private TMP_Text Touchtext;
    [SerializeField] private StartDelay countdown;

    private void Update()
    {
        if (Input.touchCount == 0 && !Input.GetMouseButtonDown(0)) return;
        Touchtext.text = "";
        countdown.Begin();
        enabled = false;
    }
}
