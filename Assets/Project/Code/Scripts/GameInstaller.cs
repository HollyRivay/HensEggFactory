using Audio;
using Game;
using Game.Money;
using Game.Trays;
using Storages.Abilities;
using Storages.Level;
using Storages.Money;
using Storages.Statistics;
using Utils;
using Zenject;

public sealed class GameInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.BindInterfacesAndSelfTo<TimeController>().AsSingle();
        
        Container.Bind<AudioData>().AsSingle();
        Container.Bind<AbilitiesData>().AsSingle();
        Container.Bind<LevelData>().AsSingle();
        Container.Bind<MoneyData>().AsSingle();
        Container.Bind<StatsData>().AsSingle();
        
        Container.Bind<SceneLoader>().FromComponentInHierarchy().AsSingle();
        Container.Bind<TrayFactory>().FromComponentInHierarchy().AsSingle();
        Container.Bind<MoneyCoinsFactory>().FromComponentInHierarchy().AsSingle();
        Container.Bind<GameTimer>().FromComponentInHierarchy().AsSingle();
        Container.Bind<GameFinishHandler>().FromComponentInHierarchy().AsSingle();

        Container.BindInterfacesAndSelfTo<StatsGameHandler>().AsSingle();
        
        Container.Bind<AudioSoundsHolder>().FromComponentInHierarchy().AsSingle();
    }
}