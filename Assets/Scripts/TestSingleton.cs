using Localization.Unity;
using TMPro;
using UnityEngine;

public class TestSingleton : MonoBehaviour
{
    private TextMeshProUGUI _text;
    
    private void Start()
    {
        _text = GetComponent<TextMeshProUGUI>();
        _text.text = LocalizationLocator.Current.GetText("test");
    }
}