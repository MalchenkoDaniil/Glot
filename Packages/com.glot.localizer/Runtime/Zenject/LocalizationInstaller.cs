#if LOCALIZATION_ZENJECT
using Localization.Abstractions;
using Localization.Core;
using Localization.Unity;
using UnityEngine;
using Zenject;

namespace Infrastructure.Localization
{
    /// <summary>Файл компилируется только если в проекте есть Zenject (define ставит ZenjectDefineSymbol).
    /// В проекте без Zenject он превращается в пустой файл и ничего не ломает.</summary>
    public class LocalizationInstaller : MonoInstaller
    {
        [SerializeField] private LocalizationConfig localizationConfig;

        [Tooltip("Включено: сервис доступен и через LocalizationLocator, поэтому уже написанные LocalizedText/LocalizedImage работают без изменений.\n" +
                 "Выключите, когда все потребители получают провайдер через Zenject/Construct.")]
        [SerializeField] private bool registerInLocator = true;

        private LocalizationService _service;

        public override void InstallBindings()
        {
            if (localizationConfig == null)
            {
                Debug.LogError("[Localization] Config is null.", this);
                return;
            }

            var tableLoader = new TextAssetTableLoader(localizationConfig.Table);

            _service = new LocalizationService(localizationConfig, tableLoader/*, storage*/);

            // Все интерфейсы сервиса (ITextProvider, ISpriteProvider, ILanguageSwitcher…) доступны для инъекции.
            // FromInstance уже означает «один экземпляр», .AsSingle() после него не нужен.
            Container.BindInterfacesAndSelfTo<LocalizationService>().FromInstance(_service);

            if (registerInLocator)
                LocalizationLocator.Register(_service);
        }

        private void OnDestroy()
        {
            // не оставляем в статике сервис, чей контейнер уже уничтожен
            if (_service != null)
                LocalizationLocator.Unregister(_service);
        }
    }
}
#endif