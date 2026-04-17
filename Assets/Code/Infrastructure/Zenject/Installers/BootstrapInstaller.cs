using Code.Gameplay.Signals;
using Code.Infrastructure.Services;
using Code.Infrastructure.Services.EventBus;
using Code.Infrastructure.Services.Input;
using Code.UI;
using UnityEngine;
using Zenject;

namespace Code.Infrastructure.Zenject.Installers
{
  public class BootstrapInstaller : MonoInstaller
  {
    override public void InstallBindings()
    {
      Debug.Log("ProjectContext Install");
      BindInputService();
      BindSignalBus();
      BindCardService();
    }

    private void BindInputService()
    {
      Container.Bind<IInputService>().To<InputService>().AsSingle();
    }

    private void BindCardService()
    {
      Container.BindInterfacesTo<CardService>().AsSingle();
      Debug.Log("CardService was bound!");
    }

    private void BindSignalBus()
    {
      SignalBusInstaller.Install(Container);
      Container.Bind<IEventBus>().To<ZenjectEventBus>().AsSingle();
      Container.DeclareSignal<UnitSelectedSignal>();
      Container.DeclareSignal<UnitUnselectedSignal>();
      Container.DeclareSignal<AttackEnemySignal>();
      Container.DeclareSignal<UnitDiedSignal>();
      Container.DeclareSignal<UnitClickedSignal>();
    }
  }
}