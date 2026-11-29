using Localization.Core;
using TMPro;
using UnityEngine;
using Zenject;

public class TestZenject : MonoBehaviour
{
    private LocalizationService  _localizationService;
    private TextMeshProUGUI _text;

    [Inject]
    public void Construct(LocalizationService localizationService)
    {
        _localizationService = localizationService;
    }

    private void Start()
    {
        _text = GetComponent<TextMeshProUGUI>();
        _text.text = _localizationService.GetText("test");
    }
}
