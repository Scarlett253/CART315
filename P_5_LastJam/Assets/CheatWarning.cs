using System.Collections;
using UnityEngine;
using TMPro;

public class CheatWarning : MonoBehaviour
{
    [SerializeField] private GameObject _warningTextObject;
    [SerializeField] private float _displayDuration = 2f;

    private Coroutine _hideCoroutine;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (_warningTextObject != null)
        {
            _warningTextObject.SetActive(true);

            if (_hideCoroutine != null)
            {
                StopCoroutine(_hideCoroutine);
            }
            _hideCoroutine = StartCoroutine(HideAfterDelay());
        }
    }

    private IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(_displayDuration);
        if (_warningTextObject != null)
        {
            _warningTextObject.SetActive(false);
        }
    }
}
