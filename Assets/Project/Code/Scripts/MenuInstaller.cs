using Audio;
using Storages.Abilities;
using Storages.Level;
using Storages.Money;
using Storages.Statistics;
using Utils;
using Zenject;

public sealed class MenuInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.Bind<AudioData>().AsSingle();
        Container.Bind<AbilitiesData>().AsSingle();
        Container.Bind<LevelData>().AsSingle();
        Container.Bind<MoneyData>().AsSingle();
        Container.Bind<StatsData>().AsSingle();

        Container.Bind<SceneLoader>().FromComponentInHierarchy().AsSingle();
        
        Container.Bind<AudioSoundsHolder>().FromComponentInHierarchy().AsSingle();
    }
}