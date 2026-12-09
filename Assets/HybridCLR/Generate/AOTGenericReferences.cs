using System.Collections.Generic;
public class AOTGenericReferences : UnityEngine.MonoBehaviour
{

    // {{ AOT assemblies
    public static readonly IReadOnlyList<string> PatchedAOTAssemblyList = new List<string>
    {
        "BehaviorDesigner.Runtime.dll",
        "DOTween.dll",
        "System.Core.dll",
        "System.dll",
        "UniTask.dll",
        "Unity.Addressables.dll",
        "Unity.InputSystem.dll",
        "Unity.ResourceManager.dll",
        "Unity.VisualScripting.Core.dll",
        "UnityEngine.CoreModule.dll",
        "UnityEngine.JSONSerializeModule.dll",
        "VContainer.dll",
        "mscorlib.dll",
    };
    // }}

    // {{ constraint implement type
    // }} 

    // {{ AOT generic types
    // BehaviorDesigner.Runtime.SharedVariable<UnityEngine.Color>
    // BehaviorDesigner.Runtime.SharedVariable<UnityEngine.LayerMask>
    // BehaviorDesigner.Runtime.SharedVariable<UnityEngine.Quaternion>
    // BehaviorDesigner.Runtime.SharedVariable<UnityEngine.Rect>
    // BehaviorDesigner.Runtime.SharedVariable<UnityEngine.Vector2>
    // BehaviorDesigner.Runtime.SharedVariable<UnityEngine.Vector2Int>
    // BehaviorDesigner.Runtime.SharedVariable<UnityEngine.Vector3>
    // BehaviorDesigner.Runtime.SharedVariable<UnityEngine.Vector3Int>
    // BehaviorDesigner.Runtime.SharedVariable<UnityEngine.Vector4>
    // BehaviorDesigner.Runtime.SharedVariable<byte>
    // BehaviorDesigner.Runtime.SharedVariable<float>
    // BehaviorDesigner.Runtime.SharedVariable<int>
    // BehaviorDesigner.Runtime.SharedVariable<object>
    // BehaviorDesigner.Runtime.SharedVariable<uint>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.CharacterVFX.<PlayVFXAsync>d__8>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.Core.BaseView.<Initialize>d__21>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.Core.BaseView.<Initialize>d__4<object>>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.Core.BaseView.<SetWidget>d__26<object>,object>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.Core.BaseWidget.<CreateWidget>d__35<object>,object>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.Core.BaseWidget.<Initialize>d__29>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.Core.BaseWidget.<InitializeCore>d__30>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.Core.GameLauncher.<InitGameplay>d__7>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.Core.GameLauncher.<InitServices>d__9>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.Core.GameLauncher.<LoadData>d__6>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.Core.GameLauncher.<LoadGame>d__5>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.Core.Pool.PrefabPoolManager.<GetPoolAsync>d__3<object>,object>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.Core.Resource.PrewarmRegister.<PrewarmAll>d__1>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.Core.ResourceScope.<Load>d__6<object>,object>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.Core.ResourceScope.<Loads>d__7<object>,object>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.Core.ResourceScope.<PreLoad>d__8<object>>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.Core.ResourcesLoader.<EnsureLoadedAsync>d__8<object>,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.Core.ResourcesLoader.<Load>d__7<object>,object>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.Core.ResourcesLoader.<LoadNoCache>d__12<object>,object>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.Core.ResourcesLoader.<Loads>d__13<object>,object>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.Core.ResourcesLoader.<StartAndCacheAsync>d__9<object>,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.Core.UIManager.<OpenView>d__10>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.Data.Catalog.OperatorCatalog.<BuildAsync>d__6>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.Data.User.UserDataService.<InitializeAsync>d__8>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.Data.User.UserDataService.<SaveAsync>d__11>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.EnemySpawner.<SpawnAsync>d__0,object>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.Module.Audio.AudioService.<InitializeAsync>d__2>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.Module.Combat.DamageTextSystem.<InitializeAsync>d__11>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.Module.UI.CombatHUDView.<OnInit>d__0>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.Module.UI.OperatorDisplayView.<InitAvatarList>d__18>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.Module.UI.OperatorDisplayView.<InitPreview>d__17>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.Module.UI.OperatorDisplayView.<OnInit>d__10>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.Module.UI.OperatorPreview.<Display>d__15>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.PerfectDodgeVisual.<EnsurePoolAndRimAsync>d__18>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.TeamManager.<InitializeAsync>d__14>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask.<>c<Endfield.TeamManager.<LoadTeamAsync>d__15>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.CharacterVFX.<PlayVFXAsync>d__8>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.Core.BaseView.<Initialize>d__21>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.Core.BaseView.<Initialize>d__4<object>>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.Core.BaseView.<SetWidget>d__26<object>,object>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.Core.BaseWidget.<CreateWidget>d__35<object>,object>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.Core.BaseWidget.<Initialize>d__29>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.Core.BaseWidget.<InitializeCore>d__30>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.Core.GameLauncher.<InitGameplay>d__7>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.Core.GameLauncher.<InitServices>d__9>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.Core.GameLauncher.<LoadData>d__6>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.Core.GameLauncher.<LoadGame>d__5>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.Core.Pool.PrefabPoolManager.<GetPoolAsync>d__3<object>,object>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.Core.Resource.PrewarmRegister.<PrewarmAll>d__1>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.Core.ResourceScope.<Load>d__6<object>,object>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.Core.ResourceScope.<Loads>d__7<object>,object>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.Core.ResourceScope.<PreLoad>d__8<object>>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.Core.ResourcesLoader.<EnsureLoadedAsync>d__8<object>,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.Core.ResourcesLoader.<Load>d__7<object>,object>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.Core.ResourcesLoader.<LoadNoCache>d__12<object>,object>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.Core.ResourcesLoader.<Loads>d__13<object>,object>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.Core.ResourcesLoader.<StartAndCacheAsync>d__9<object>,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.Core.UIManager.<OpenView>d__10>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.Data.Catalog.OperatorCatalog.<BuildAsync>d__6>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.Data.User.UserDataService.<InitializeAsync>d__8>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.Data.User.UserDataService.<SaveAsync>d__11>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.EnemySpawner.<SpawnAsync>d__0,object>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.Module.Audio.AudioService.<InitializeAsync>d__2>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.Module.Combat.DamageTextSystem.<InitializeAsync>d__11>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.Module.UI.CombatHUDView.<OnInit>d__0>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.Module.UI.OperatorDisplayView.<InitAvatarList>d__18>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.Module.UI.OperatorDisplayView.<InitPreview>d__17>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.Module.UI.OperatorDisplayView.<OnInit>d__10>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.Module.UI.OperatorPreview.<Display>d__15>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.PerfectDodgeVisual.<EnsurePoolAndRimAsync>d__18>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.TeamManager.<InitializeAsync>d__14>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<Endfield.TeamManager.<LoadTeamAsync>d__15>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<object>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid.<>c<Endfield.Core.TimeDirector.<SlowToAsync>d__1>
    // Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<Endfield.Core.TimeDirector.<SlowToAsync>d__1>
    // Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<object>
    // Cysharp.Threading.Tasks.ITaskPoolNode<object>
    // Cysharp.Threading.Tasks.IUniTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>>>
    // Cysharp.Threading.Tasks.IUniTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>>
    // Cysharp.Threading.Tasks.IUniTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>>
    // Cysharp.Threading.Tasks.IUniTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>
    // Cysharp.Threading.Tasks.IUniTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>
    // Cysharp.Threading.Tasks.IUniTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
    // Cysharp.Threading.Tasks.IUniTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>
    // Cysharp.Threading.Tasks.IUniTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
    // Cysharp.Threading.Tasks.IUniTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>
    // Cysharp.Threading.Tasks.IUniTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
    // Cysharp.Threading.Tasks.IUniTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>
    // Cysharp.Threading.Tasks.IUniTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
    // Cysharp.Threading.Tasks.IUniTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>
    // Cysharp.Threading.Tasks.IUniTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
    // Cysharp.Threading.Tasks.IUniTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>
    // Cysharp.Threading.Tasks.IUniTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
    // Cysharp.Threading.Tasks.IUniTaskSource<System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>
    // Cysharp.Threading.Tasks.IUniTaskSource<System.ValueTuple<byte,object>>
    // Cysharp.Threading.Tasks.IUniTaskSource<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // Cysharp.Threading.Tasks.IUniTaskSource<object>
    // Cysharp.Threading.Tasks.Internal.ArrayPool<Cysharp.Threading.Tasks.UniTask<object>>
    // Cysharp.Threading.Tasks.Internal.ArrayPoolUtil.RentArray<Cysharp.Threading.Tasks.UniTask<object>>
    // Cysharp.Threading.Tasks.Internal.MinimumQueue<object>
    // Cysharp.Threading.Tasks.UniTask.Awaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>>>
    // Cysharp.Threading.Tasks.UniTask.Awaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>>
    // Cysharp.Threading.Tasks.UniTask.Awaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>>
    // Cysharp.Threading.Tasks.UniTask.Awaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>
    // Cysharp.Threading.Tasks.UniTask.Awaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>
    // Cysharp.Threading.Tasks.UniTask.Awaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
    // Cysharp.Threading.Tasks.UniTask.Awaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>
    // Cysharp.Threading.Tasks.UniTask.Awaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
    // Cysharp.Threading.Tasks.UniTask.Awaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>
    // Cysharp.Threading.Tasks.UniTask.Awaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
    // Cysharp.Threading.Tasks.UniTask.Awaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>
    // Cysharp.Threading.Tasks.UniTask.Awaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
    // Cysharp.Threading.Tasks.UniTask.Awaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>
    // Cysharp.Threading.Tasks.UniTask.Awaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
    // Cysharp.Threading.Tasks.UniTask.Awaiter<System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>
    // Cysharp.Threading.Tasks.UniTask.Awaiter<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
    // Cysharp.Threading.Tasks.UniTask.Awaiter<System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>
    // Cysharp.Threading.Tasks.UniTask.Awaiter<System.ValueTuple<byte,object>>
    // Cysharp.Threading.Tasks.UniTask.Awaiter<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // Cysharp.Threading.Tasks.UniTask.Awaiter<object>
    // Cysharp.Threading.Tasks.UniTask.IsCanceledSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>>>
    // Cysharp.Threading.Tasks.UniTask.IsCanceledSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>>
    // Cysharp.Threading.Tasks.UniTask.IsCanceledSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>>
    // Cysharp.Threading.Tasks.UniTask.IsCanceledSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>
    // Cysharp.Threading.Tasks.UniTask.IsCanceledSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>
    // Cysharp.Threading.Tasks.UniTask.IsCanceledSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
    // Cysharp.Threading.Tasks.UniTask.IsCanceledSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>
    // Cysharp.Threading.Tasks.UniTask.IsCanceledSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
    // Cysharp.Threading.Tasks.UniTask.IsCanceledSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>
    // Cysharp.Threading.Tasks.UniTask.IsCanceledSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
    // Cysharp.Threading.Tasks.UniTask.IsCanceledSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>
    // Cysharp.Threading.Tasks.UniTask.IsCanceledSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
    // Cysharp.Threading.Tasks.UniTask.IsCanceledSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>
    // Cysharp.Threading.Tasks.UniTask.IsCanceledSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
    // Cysharp.Threading.Tasks.UniTask.IsCanceledSource<System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>
    // Cysharp.Threading.Tasks.UniTask.IsCanceledSource<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
    // Cysharp.Threading.Tasks.UniTask.IsCanceledSource<System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>
    // Cysharp.Threading.Tasks.UniTask.IsCanceledSource<System.ValueTuple<byte,object>>
    // Cysharp.Threading.Tasks.UniTask.IsCanceledSource<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // Cysharp.Threading.Tasks.UniTask.IsCanceledSource<object>
    // Cysharp.Threading.Tasks.UniTask.MemoizeSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>>>
    // Cysharp.Threading.Tasks.UniTask.MemoizeSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>>
    // Cysharp.Threading.Tasks.UniTask.MemoizeSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>>
    // Cysharp.Threading.Tasks.UniTask.MemoizeSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>
    // Cysharp.Threading.Tasks.UniTask.MemoizeSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>
    // Cysharp.Threading.Tasks.UniTask.MemoizeSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
    // Cysharp.Threading.Tasks.UniTask.MemoizeSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>
    // Cysharp.Threading.Tasks.UniTask.MemoizeSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
    // Cysharp.Threading.Tasks.UniTask.MemoizeSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>
    // Cysharp.Threading.Tasks.UniTask.MemoizeSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
    // Cysharp.Threading.Tasks.UniTask.MemoizeSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>
    // Cysharp.Threading.Tasks.UniTask.MemoizeSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
    // Cysharp.Threading.Tasks.UniTask.MemoizeSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>
    // Cysharp.Threading.Tasks.UniTask.MemoizeSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
    // Cysharp.Threading.Tasks.UniTask.MemoizeSource<System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>
    // Cysharp.Threading.Tasks.UniTask.MemoizeSource<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
    // Cysharp.Threading.Tasks.UniTask.MemoizeSource<System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>
    // Cysharp.Threading.Tasks.UniTask.MemoizeSource<System.ValueTuple<byte,object>>
    // Cysharp.Threading.Tasks.UniTask.MemoizeSource<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // Cysharp.Threading.Tasks.UniTask.MemoizeSource<object>
    // Cysharp.Threading.Tasks.UniTask.WhenAllPromise.<>c<object>
    // Cysharp.Threading.Tasks.UniTask.WhenAllPromise<object>
    // Cysharp.Threading.Tasks.UniTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>>>>
    // Cysharp.Threading.Tasks.UniTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>>>
    // Cysharp.Threading.Tasks.UniTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>>>
    // Cysharp.Threading.Tasks.UniTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>>
    // Cysharp.Threading.Tasks.UniTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>>
    // Cysharp.Threading.Tasks.UniTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>
    // Cysharp.Threading.Tasks.UniTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>
    // Cysharp.Threading.Tasks.UniTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
    // Cysharp.Threading.Tasks.UniTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>
    // Cysharp.Threading.Tasks.UniTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
    // Cysharp.Threading.Tasks.UniTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>
    // Cysharp.Threading.Tasks.UniTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
    // Cysharp.Threading.Tasks.UniTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>
    // Cysharp.Threading.Tasks.UniTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
    // Cysharp.Threading.Tasks.UniTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>
    // Cysharp.Threading.Tasks.UniTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
    // Cysharp.Threading.Tasks.UniTask<System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>
    // Cysharp.Threading.Tasks.UniTask<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
    // Cysharp.Threading.Tasks.UniTask<System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>
    // Cysharp.Threading.Tasks.UniTask<System.ValueTuple<byte,object>>
    // Cysharp.Threading.Tasks.UniTask<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // Cysharp.Threading.Tasks.UniTask<object>
    // Cysharp.Threading.Tasks.UniTaskCompletionSource<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // Cysharp.Threading.Tasks.UniTaskCompletionSourceCore<Cysharp.Threading.Tasks.AsyncUnit>
    // Cysharp.Threading.Tasks.UniTaskCompletionSourceCore<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // Cysharp.Threading.Tasks.UniTaskCompletionSourceCore<object>
    // DelegateList<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object>>
    // DelegateList<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // DelegateList<float>
    // System.Action<Cysharp.Threading.Tasks.UniTask<object>>
    // System.Action<Cysharp.Threading.Tasks.UniTask>
    // System.Action<Endfield.DamageInfo>
    // System.Action<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Action<System.ValueTuple<object,object>>
    // System.Action<UnityEngine.Color>
    // System.Action<UnityEngine.InputSystem.InputAction.CallbackContext>
    // System.Action<UnityEngine.LayerMask>
    // System.Action<UnityEngine.Quaternion>
    // System.Action<UnityEngine.Rect>
    // System.Action<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle,object>
    // System.Action<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object>>
    // System.Action<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Action<UnityEngine.Vector2>
    // System.Action<UnityEngine.Vector2Int>
    // System.Action<UnityEngine.Vector3>
    // System.Action<UnityEngine.Vector3Int>
    // System.Action<UnityEngine.Vector4>
    // System.Action<byte>
    // System.Action<float>
    // System.Action<int,object>
    // System.Action<int>
    // System.Action<object,object,object>
    // System.Action<object,object>
    // System.Action<object>
    // System.Action<uint>
    // System.Collections.Generic.ArraySortHelper<Cysharp.Threading.Tasks.UniTask<object>>
    // System.Collections.Generic.ArraySortHelper<Cysharp.Threading.Tasks.UniTask>
    // System.Collections.Generic.ArraySortHelper<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Collections.Generic.ArraySortHelper<System.ValueTuple<object,object>>
    // System.Collections.Generic.ArraySortHelper<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Collections.Generic.ArraySortHelper<byte>
    // System.Collections.Generic.ArraySortHelper<int>
    // System.Collections.Generic.ArraySortHelper<object>
    // System.Collections.Generic.Comparer<Cysharp.Threading.Tasks.UniTask<object>>
    // System.Collections.Generic.Comparer<Cysharp.Threading.Tasks.UniTask>
    // System.Collections.Generic.Comparer<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Collections.Generic.Comparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>>
    // System.Collections.Generic.Comparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>
    // System.Collections.Generic.Comparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>
    // System.Collections.Generic.Comparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
    // System.Collections.Generic.Comparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>
    // System.Collections.Generic.Comparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
    // System.Collections.Generic.Comparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>
    // System.Collections.Generic.Comparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
    // System.Collections.Generic.Comparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>
    // System.Collections.Generic.Comparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
    // System.Collections.Generic.Comparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>
    // System.Collections.Generic.Comparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
    // System.Collections.Generic.Comparer<System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>
    // System.Collections.Generic.Comparer<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
    // System.Collections.Generic.Comparer<System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>
    // System.Collections.Generic.Comparer<System.ValueTuple<byte,object>>
    // System.Collections.Generic.Comparer<System.ValueTuple<object,object>>
    // System.Collections.Generic.Comparer<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Collections.Generic.Comparer<byte>
    // System.Collections.Generic.Comparer<int>
    // System.Collections.Generic.Comparer<object>
    // System.Collections.Generic.Dictionary.Enumerator<int,object>
    // System.Collections.Generic.Dictionary.Enumerator<object,System.ValueTuple<object,object>>
    // System.Collections.Generic.Dictionary.Enumerator<object,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Collections.Generic.Dictionary.Enumerator<object,int>
    // System.Collections.Generic.Dictionary.Enumerator<object,object>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<int,object>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,System.ValueTuple<object,object>>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,int>
    // System.Collections.Generic.Dictionary.KeyCollection.Enumerator<object,object>
    // System.Collections.Generic.Dictionary.KeyCollection<int,object>
    // System.Collections.Generic.Dictionary.KeyCollection<object,System.ValueTuple<object,object>>
    // System.Collections.Generic.Dictionary.KeyCollection<object,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Collections.Generic.Dictionary.KeyCollection<object,int>
    // System.Collections.Generic.Dictionary.KeyCollection<object,object>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<int,object>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,System.ValueTuple<object,object>>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,int>
    // System.Collections.Generic.Dictionary.ValueCollection.Enumerator<object,object>
    // System.Collections.Generic.Dictionary.ValueCollection<int,object>
    // System.Collections.Generic.Dictionary.ValueCollection<object,System.ValueTuple<object,object>>
    // System.Collections.Generic.Dictionary.ValueCollection<object,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Collections.Generic.Dictionary.ValueCollection<object,int>
    // System.Collections.Generic.Dictionary.ValueCollection<object,object>
    // System.Collections.Generic.Dictionary<int,object>
    // System.Collections.Generic.Dictionary<object,System.ValueTuple<object,object>>
    // System.Collections.Generic.Dictionary<object,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Collections.Generic.Dictionary<object,int>
    // System.Collections.Generic.Dictionary<object,object>
    // System.Collections.Generic.EqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>>
    // System.Collections.Generic.EqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>
    // System.Collections.Generic.EqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>
    // System.Collections.Generic.EqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
    // System.Collections.Generic.EqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>
    // System.Collections.Generic.EqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
    // System.Collections.Generic.EqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>
    // System.Collections.Generic.EqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
    // System.Collections.Generic.EqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>
    // System.Collections.Generic.EqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
    // System.Collections.Generic.EqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>
    // System.Collections.Generic.EqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
    // System.Collections.Generic.EqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>
    // System.Collections.Generic.EqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
    // System.Collections.Generic.EqualityComparer<System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>
    // System.Collections.Generic.EqualityComparer<System.ValueTuple<byte,object>>
    // System.Collections.Generic.EqualityComparer<System.ValueTuple<object,object>>
    // System.Collections.Generic.EqualityComparer<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Collections.Generic.EqualityComparer<byte>
    // System.Collections.Generic.EqualityComparer<float>
    // System.Collections.Generic.EqualityComparer<int>
    // System.Collections.Generic.EqualityComparer<object>
    // System.Collections.Generic.HashSet.Enumerator<int>
    // System.Collections.Generic.HashSet.Enumerator<object>
    // System.Collections.Generic.HashSet<int>
    // System.Collections.Generic.HashSet<object>
    // System.Collections.Generic.HashSetEqualityComparer<int>
    // System.Collections.Generic.HashSetEqualityComparer<object>
    // System.Collections.Generic.ICollection<Cysharp.Threading.Tasks.UniTask<object>>
    // System.Collections.Generic.ICollection<Cysharp.Threading.Tasks.UniTask>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<int,object>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,System.ValueTuple<object,object>>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,int>>
    // System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Collections.Generic.ICollection<System.ValueTuple<object,object>>
    // System.Collections.Generic.ICollection<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Collections.Generic.ICollection<byte>
    // System.Collections.Generic.ICollection<int>
    // System.Collections.Generic.ICollection<object>
    // System.Collections.Generic.IComparer<Cysharp.Threading.Tasks.UniTask<object>>
    // System.Collections.Generic.IComparer<Cysharp.Threading.Tasks.UniTask>
    // System.Collections.Generic.IComparer<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Collections.Generic.IComparer<System.ValueTuple<object,object>>
    // System.Collections.Generic.IComparer<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Collections.Generic.IComparer<byte>
    // System.Collections.Generic.IComparer<int>
    // System.Collections.Generic.IComparer<object>
    // System.Collections.Generic.IEnumerable<Cysharp.Threading.Tasks.UniTask<object>>
    // System.Collections.Generic.IEnumerable<Cysharp.Threading.Tasks.UniTask>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<int,object>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,System.ValueTuple<object,object>>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,int>>
    // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Collections.Generic.IEnumerable<System.ValueTuple<object,object>>
    // System.Collections.Generic.IEnumerable<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Collections.Generic.IEnumerable<byte>
    // System.Collections.Generic.IEnumerable<int>
    // System.Collections.Generic.IEnumerable<object>
    // System.Collections.Generic.IEnumerator<Cysharp.Threading.Tasks.UniTask<object>>
    // System.Collections.Generic.IEnumerator<Cysharp.Threading.Tasks.UniTask>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<int,object>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,System.ValueTuple<object,object>>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,int>>
    // System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Collections.Generic.IEnumerator<System.ValueTuple<object,object>>
    // System.Collections.Generic.IEnumerator<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Collections.Generic.IEnumerator<byte>
    // System.Collections.Generic.IEnumerator<int>
    // System.Collections.Generic.IEnumerator<object>
    // System.Collections.Generic.IEqualityComparer<int>
    // System.Collections.Generic.IEqualityComparer<object>
    // System.Collections.Generic.IList<Cysharp.Threading.Tasks.UniTask<object>>
    // System.Collections.Generic.IList<Cysharp.Threading.Tasks.UniTask>
    // System.Collections.Generic.IList<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Collections.Generic.IList<System.ValueTuple<object,object>>
    // System.Collections.Generic.IList<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Collections.Generic.IList<byte>
    // System.Collections.Generic.IList<int>
    // System.Collections.Generic.IList<object>
    // System.Collections.Generic.IReadOnlyCollection<Cysharp.Threading.Tasks.UniTask<object>>
    // System.Collections.Generic.IReadOnlyCollection<int>
    // System.Collections.Generic.IReadOnlyCollection<object>
    // System.Collections.Generic.IReadOnlyList<int>
    // System.Collections.Generic.KeyValuePair<int,object>
    // System.Collections.Generic.KeyValuePair<object,System.ValueTuple<object,object>>
    // System.Collections.Generic.KeyValuePair<object,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Collections.Generic.KeyValuePair<object,int>
    // System.Collections.Generic.KeyValuePair<object,object>
    // System.Collections.Generic.LinkedList.Enumerator<object>
    // System.Collections.Generic.LinkedList<object>
    // System.Collections.Generic.LinkedListNode<object>
    // System.Collections.Generic.List.Enumerator<Cysharp.Threading.Tasks.UniTask<object>>
    // System.Collections.Generic.List.Enumerator<Cysharp.Threading.Tasks.UniTask>
    // System.Collections.Generic.List.Enumerator<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Collections.Generic.List.Enumerator<System.ValueTuple<object,object>>
    // System.Collections.Generic.List.Enumerator<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Collections.Generic.List.Enumerator<byte>
    // System.Collections.Generic.List.Enumerator<int>
    // System.Collections.Generic.List.Enumerator<object>
    // System.Collections.Generic.List<Cysharp.Threading.Tasks.UniTask<object>>
    // System.Collections.Generic.List<Cysharp.Threading.Tasks.UniTask>
    // System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Collections.Generic.List<System.ValueTuple<object,object>>
    // System.Collections.Generic.List<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Collections.Generic.List<byte>
    // System.Collections.Generic.List<int>
    // System.Collections.Generic.List<object>
    // System.Collections.Generic.ObjectComparer<Cysharp.Threading.Tasks.UniTask<object>>
    // System.Collections.Generic.ObjectComparer<Cysharp.Threading.Tasks.UniTask>
    // System.Collections.Generic.ObjectComparer<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Collections.Generic.ObjectComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>
    // System.Collections.Generic.ObjectComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
    // System.Collections.Generic.ObjectComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>
    // System.Collections.Generic.ObjectComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
    // System.Collections.Generic.ObjectComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>
    // System.Collections.Generic.ObjectComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
    // System.Collections.Generic.ObjectComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>
    // System.Collections.Generic.ObjectComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
    // System.Collections.Generic.ObjectComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>
    // System.Collections.Generic.ObjectComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
    // System.Collections.Generic.ObjectComparer<System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>
    // System.Collections.Generic.ObjectComparer<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
    // System.Collections.Generic.ObjectComparer<System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>
    // System.Collections.Generic.ObjectComparer<System.ValueTuple<byte,object>>
    // System.Collections.Generic.ObjectComparer<System.ValueTuple<object,object>>
    // System.Collections.Generic.ObjectComparer<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Collections.Generic.ObjectComparer<byte>
    // System.Collections.Generic.ObjectComparer<int>
    // System.Collections.Generic.ObjectComparer<object>
    // System.Collections.Generic.ObjectEqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>
    // System.Collections.Generic.ObjectEqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
    // System.Collections.Generic.ObjectEqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>
    // System.Collections.Generic.ObjectEqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
    // System.Collections.Generic.ObjectEqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>
    // System.Collections.Generic.ObjectEqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
    // System.Collections.Generic.ObjectEqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>
    // System.Collections.Generic.ObjectEqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
    // System.Collections.Generic.ObjectEqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>
    // System.Collections.Generic.ObjectEqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
    // System.Collections.Generic.ObjectEqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>
    // System.Collections.Generic.ObjectEqualityComparer<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
    // System.Collections.Generic.ObjectEqualityComparer<System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>
    // System.Collections.Generic.ObjectEqualityComparer<System.ValueTuple<byte,object>>
    // System.Collections.Generic.ObjectEqualityComparer<System.ValueTuple<object,object>>
    // System.Collections.Generic.ObjectEqualityComparer<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Collections.Generic.ObjectEqualityComparer<byte>
    // System.Collections.Generic.ObjectEqualityComparer<float>
    // System.Collections.Generic.ObjectEqualityComparer<int>
    // System.Collections.Generic.ObjectEqualityComparer<object>
    // System.Collections.Generic.Queue.Enumerator<int>
    // System.Collections.Generic.Queue.Enumerator<object>
    // System.Collections.Generic.Queue<int>
    // System.Collections.Generic.Queue<object>
    // System.Collections.Generic.Stack.Enumerator<int>
    // System.Collections.Generic.Stack.Enumerator<object>
    // System.Collections.Generic.Stack<int>
    // System.Collections.Generic.Stack<object>
    // System.Collections.ObjectModel.ReadOnlyCollection<Cysharp.Threading.Tasks.UniTask<object>>
    // System.Collections.ObjectModel.ReadOnlyCollection<Cysharp.Threading.Tasks.UniTask>
    // System.Collections.ObjectModel.ReadOnlyCollection<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Collections.ObjectModel.ReadOnlyCollection<System.ValueTuple<object,object>>
    // System.Collections.ObjectModel.ReadOnlyCollection<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Collections.ObjectModel.ReadOnlyCollection<byte>
    // System.Collections.ObjectModel.ReadOnlyCollection<int>
    // System.Collections.ObjectModel.ReadOnlyCollection<object>
    // System.Comparison<Cysharp.Threading.Tasks.UniTask<object>>
    // System.Comparison<Cysharp.Threading.Tasks.UniTask>
    // System.Comparison<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Comparison<System.ValueTuple<object,object>>
    // System.Comparison<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Comparison<byte>
    // System.Comparison<int>
    // System.Comparison<object>
    // System.Func<Cysharp.Threading.Tasks.UniTask>
    // System.Func<System.Collections.Generic.KeyValuePair<object,object>,byte>
    // System.Func<System.Collections.Generic.KeyValuePair<object,object>,object>
    // System.Func<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>
    // System.Func<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
    // System.Func<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>
    // System.Func<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
    // System.Func<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>
    // System.Func<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
    // System.Func<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>
    // System.Func<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
    // System.Func<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>
    // System.Func<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
    // System.Func<System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>
    // System.Func<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
    // System.Func<System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>
    // System.Func<System.ValueTuple<byte,object>>
    // System.Func<UnityEngine.Color>
    // System.Func<UnityEngine.LayerMask>
    // System.Func<UnityEngine.Quaternion>
    // System.Func<UnityEngine.Rect>
    // System.Func<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object>>
    // System.Func<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Func<UnityEngine.Vector2>
    // System.Func<UnityEngine.Vector2Int>
    // System.Func<UnityEngine.Vector3>
    // System.Func<UnityEngine.Vector3Int>
    // System.Func<UnityEngine.Vector4>
    // System.Func<byte>
    // System.Func<float>
    // System.Func<int>
    // System.Func<object,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>
    // System.Func<object,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
    // System.Func<object,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>
    // System.Func<object,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
    // System.Func<object,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>
    // System.Func<object,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
    // System.Func<object,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>
    // System.Func<object,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
    // System.Func<object,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>
    // System.Func<object,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
    // System.Func<object,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>
    // System.Func<object,System.ValueTuple<byte,System.ValueTuple<byte,object>>>
    // System.Func<object,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>
    // System.Func<object,System.ValueTuple<byte,object>>
    // System.Func<object,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Func<object,byte>
    // System.Func<object,object>
    // System.Func<object>
    // System.Func<uint>
    // System.Linq.Enumerable.Iterator<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Linq.Enumerable.Iterator<object>
    // System.Linq.Enumerable.WhereArrayIterator<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Linq.Enumerable.WhereEnumerableIterator<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Linq.Enumerable.WhereEnumerableIterator<object>
    // System.Linq.Enumerable.WhereListIterator<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Linq.Enumerable.WhereSelectArrayIterator<System.Collections.Generic.KeyValuePair<object,object>,object>
    // System.Linq.Enumerable.WhereSelectEnumerableIterator<System.Collections.Generic.KeyValuePair<object,object>,object>
    // System.Linq.Enumerable.WhereSelectListIterator<System.Collections.Generic.KeyValuePair<object,object>,object>
    // System.Nullable<float>
    // System.Nullable<int>
    // System.Predicate<Cysharp.Threading.Tasks.UniTask<object>>
    // System.Predicate<Cysharp.Threading.Tasks.UniTask>
    // System.Predicate<System.Collections.Generic.KeyValuePair<object,object>>
    // System.Predicate<System.ValueTuple<object,object>>
    // System.Predicate<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Predicate<byte>
    // System.Predicate<int>
    // System.Predicate<object>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<System.ValueTuple<byte,object>>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable.ConfiguredTaskAwaiter<object>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable<System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable<System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable<System.ValueTuple<byte,object>>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Runtime.CompilerServices.ConfiguredTaskAwaitable<object>
    // System.Runtime.CompilerServices.TaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>
    // System.Runtime.CompilerServices.TaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
    // System.Runtime.CompilerServices.TaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>
    // System.Runtime.CompilerServices.TaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
    // System.Runtime.CompilerServices.TaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>
    // System.Runtime.CompilerServices.TaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
    // System.Runtime.CompilerServices.TaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>
    // System.Runtime.CompilerServices.TaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
    // System.Runtime.CompilerServices.TaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>
    // System.Runtime.CompilerServices.TaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
    // System.Runtime.CompilerServices.TaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>
    // System.Runtime.CompilerServices.TaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
    // System.Runtime.CompilerServices.TaskAwaiter<System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>
    // System.Runtime.CompilerServices.TaskAwaiter<System.ValueTuple<byte,object>>
    // System.Runtime.CompilerServices.TaskAwaiter<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Runtime.CompilerServices.TaskAwaiter<object>
    // System.Runtime.CompilerServices.ValueTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>>
    // System.Runtime.CompilerServices.ValueTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>
    // System.Runtime.CompilerServices.ValueTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>
    // System.Runtime.CompilerServices.ValueTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
    // System.Runtime.CompilerServices.ValueTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>
    // System.Runtime.CompilerServices.ValueTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
    // System.Runtime.CompilerServices.ValueTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>
    // System.Runtime.CompilerServices.ValueTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
    // System.Runtime.CompilerServices.ValueTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>
    // System.Runtime.CompilerServices.ValueTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
    // System.Runtime.CompilerServices.ValueTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>
    // System.Runtime.CompilerServices.ValueTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
    // System.Runtime.CompilerServices.ValueTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>
    // System.Runtime.CompilerServices.ValueTaskAwaiter<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
    // System.Runtime.CompilerServices.ValueTaskAwaiter<System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>
    // System.Runtime.CompilerServices.ValueTaskAwaiter<System.ValueTuple<byte,object>>
    // System.Runtime.CompilerServices.ValueTaskAwaiter<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Runtime.CompilerServices.ValueTaskAwaiter<object>
    // System.Threading.Tasks.ContinuationTaskFromResultTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>
    // System.Threading.Tasks.ContinuationTaskFromResultTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
    // System.Threading.Tasks.ContinuationTaskFromResultTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>
    // System.Threading.Tasks.ContinuationTaskFromResultTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
    // System.Threading.Tasks.ContinuationTaskFromResultTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>
    // System.Threading.Tasks.ContinuationTaskFromResultTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
    // System.Threading.Tasks.ContinuationTaskFromResultTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>
    // System.Threading.Tasks.ContinuationTaskFromResultTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
    // System.Threading.Tasks.ContinuationTaskFromResultTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>
    // System.Threading.Tasks.ContinuationTaskFromResultTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
    // System.Threading.Tasks.ContinuationTaskFromResultTask<System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>
    // System.Threading.Tasks.ContinuationTaskFromResultTask<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
    // System.Threading.Tasks.ContinuationTaskFromResultTask<System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>
    // System.Threading.Tasks.ContinuationTaskFromResultTask<System.ValueTuple<byte,object>>
    // System.Threading.Tasks.ContinuationTaskFromResultTask<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Threading.Tasks.ContinuationTaskFromResultTask<object>
    // System.Threading.Tasks.Sources.IValueTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>>
    // System.Threading.Tasks.Sources.IValueTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>
    // System.Threading.Tasks.Sources.IValueTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>
    // System.Threading.Tasks.Sources.IValueTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
    // System.Threading.Tasks.Sources.IValueTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>
    // System.Threading.Tasks.Sources.IValueTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
    // System.Threading.Tasks.Sources.IValueTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>
    // System.Threading.Tasks.Sources.IValueTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
    // System.Threading.Tasks.Sources.IValueTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>
    // System.Threading.Tasks.Sources.IValueTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
    // System.Threading.Tasks.Sources.IValueTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>
    // System.Threading.Tasks.Sources.IValueTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
    // System.Threading.Tasks.Sources.IValueTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>
    // System.Threading.Tasks.Sources.IValueTaskSource<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
    // System.Threading.Tasks.Sources.IValueTaskSource<System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>
    // System.Threading.Tasks.Sources.IValueTaskSource<System.ValueTuple<byte,object>>
    // System.Threading.Tasks.Sources.IValueTaskSource<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Threading.Tasks.Sources.IValueTaskSource<object>
    // System.Threading.Tasks.Task<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>>
    // System.Threading.Tasks.Task<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>
    // System.Threading.Tasks.Task<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>
    // System.Threading.Tasks.Task<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
    // System.Threading.Tasks.Task<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>
    // System.Threading.Tasks.Task<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
    // System.Threading.Tasks.Task<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>
    // System.Threading.Tasks.Task<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
    // System.Threading.Tasks.Task<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>
    // System.Threading.Tasks.Task<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
    // System.Threading.Tasks.Task<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>
    // System.Threading.Tasks.Task<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
    // System.Threading.Tasks.Task<System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>
    // System.Threading.Tasks.Task<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
    // System.Threading.Tasks.Task<System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>
    // System.Threading.Tasks.Task<System.ValueTuple<byte,object>>
    // System.Threading.Tasks.Task<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Threading.Tasks.Task<object>
    // System.Threading.Tasks.TaskCompletionSource<object>
    // System.Threading.Tasks.TaskFactory<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>
    // System.Threading.Tasks.TaskFactory<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
    // System.Threading.Tasks.TaskFactory<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>
    // System.Threading.Tasks.TaskFactory<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
    // System.Threading.Tasks.TaskFactory<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>
    // System.Threading.Tasks.TaskFactory<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
    // System.Threading.Tasks.TaskFactory<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>
    // System.Threading.Tasks.TaskFactory<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
    // System.Threading.Tasks.TaskFactory<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>
    // System.Threading.Tasks.TaskFactory<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
    // System.Threading.Tasks.TaskFactory<System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>
    // System.Threading.Tasks.TaskFactory<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
    // System.Threading.Tasks.TaskFactory<System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>
    // System.Threading.Tasks.TaskFactory<System.ValueTuple<byte,object>>
    // System.Threading.Tasks.TaskFactory<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Threading.Tasks.TaskFactory<object>
    // System.Threading.Tasks.ValueTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>>>
    // System.Threading.Tasks.ValueTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>>
    // System.Threading.Tasks.ValueTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>>
    // System.Threading.Tasks.ValueTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>
    // System.Threading.Tasks.ValueTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>
    // System.Threading.Tasks.ValueTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
    // System.Threading.Tasks.ValueTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>
    // System.Threading.Tasks.ValueTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
    // System.Threading.Tasks.ValueTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>
    // System.Threading.Tasks.ValueTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
    // System.Threading.Tasks.ValueTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>
    // System.Threading.Tasks.ValueTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
    // System.Threading.Tasks.ValueTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>
    // System.Threading.Tasks.ValueTask<System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
    // System.Threading.Tasks.ValueTask<System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>
    // System.Threading.Tasks.ValueTask<System.ValueTuple<byte,System.ValueTuple<byte,object>>>
    // System.Threading.Tasks.ValueTask<System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>
    // System.Threading.Tasks.ValueTask<System.ValueTuple<byte,object>>
    // System.Threading.Tasks.ValueTask<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.Threading.Tasks.ValueTask<object>
    // System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>>>
    // System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>>
    // System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>>
    // System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>>
    // System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>>
    // System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>>
    // System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>>
    // System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>>
    // System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>>
    // System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>>
    // System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>>
    // System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>>
    // System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>>
    // System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>>
    // System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>>
    // System.ValueTuple<byte,System.ValueTuple<byte,System.ValueTuple<byte,object>>>
    // System.ValueTuple<byte,System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>>
    // System.ValueTuple<byte,System.ValueTuple<byte,object>>
    // System.ValueTuple<byte,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>
    // System.ValueTuple<byte,object>
    // System.ValueTuple<object,object>
    // UnityEngine.AddressableAssets.AddressablesImpl.<>c__DisplayClass78_0<object>
    // UnityEngine.AddressableAssets.AddressablesImpl.<>c__DisplayClass79_0<object>
    // UnityEngine.Events.InvokableCall<UnityEngine.Vector2>
    // UnityEngine.Events.UnityAction<UnityEngine.Vector2>
    // UnityEngine.Events.UnityEvent<UnityEngine.Vector2>
    // UnityEngine.InputSystem.InputBindingComposite<UnityEngine.Vector2>
    // UnityEngine.InputSystem.InputControl<UnityEngine.Vector2>
    // UnityEngine.InputSystem.InputProcessor<UnityEngine.Vector2>
    // UnityEngine.InputSystem.Utilities.InlinedArray<object>
    // UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationBase.<>c__DisplayClass60_0<object>
    // UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationBase.<>c__DisplayClass61_0<object>
    // UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationBase<object>
    // UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle.<>c<object>
    // UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object>
    // UnityEngine.ResourceManagement.ChainOperationTypelessDepedency<object>
    // UnityEngine.ResourceManagement.ResourceManager.CompletedOperation<object>
    // UnityEngine.ResourceManagement.Util.GlobalLinkedListNodeCache<object>
    // UnityEngine.ResourceManagement.Util.LinkedListNodeCache<object>
    // }}

    public void RefMethods()
    {
        // System.Void BehaviorDesigner.Runtime.Behavior.RegisterEvent<object,object,object>(string,System.Action<object,object,object>)
        // System.Void BehaviorDesigner.Runtime.Behavior.RegisterEvent<object,object>(string,System.Action<object,object>)
        // System.Void BehaviorDesigner.Runtime.Behavior.RegisterEvent<object>(string,System.Action<object>)
        // System.Void BehaviorDesigner.Runtime.Behavior.SendEvent<object,object,object>(string,object,object,object)
        // System.Void BehaviorDesigner.Runtime.Behavior.SendEvent<object,object>(string,object,object)
        // System.Void BehaviorDesigner.Runtime.Behavior.SendEvent<object>(string,object)
        // System.Void BehaviorDesigner.Runtime.Behavior.UnregisterEvent<object,object,object>(string,System.Action<object,object,object>)
        // System.Void BehaviorDesigner.Runtime.Behavior.UnregisterEvent<object,object>(string,System.Action<object,object>)
        // System.Void BehaviorDesigner.Runtime.Behavior.UnregisterEvent<object>(string,System.Action<object>)
        // object BehaviorDesigner.Runtime.Tasks.Task.GetComponent<object>()
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter,Endfield.CharacterVFX.<PlayVFXAsync>d__8>(Cysharp.Threading.Tasks.UniTask.Awaiter&,Endfield.CharacterVFX.<PlayVFXAsync>d__8&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter,Endfield.Core.BaseView.<Initialize>d__21>(Cysharp.Threading.Tasks.UniTask.Awaiter&,Endfield.Core.BaseView.<Initialize>d__21&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter,Endfield.Core.BaseView.<Initialize>d__4<object>>(Cysharp.Threading.Tasks.UniTask.Awaiter&,Endfield.Core.BaseView.<Initialize>d__4<object>&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter,Endfield.Core.BaseWidget.<Initialize>d__29>(Cysharp.Threading.Tasks.UniTask.Awaiter&,Endfield.Core.BaseWidget.<Initialize>d__29&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter,Endfield.Core.GameLauncher.<InitGameplay>d__7>(Cysharp.Threading.Tasks.UniTask.Awaiter&,Endfield.Core.GameLauncher.<InitGameplay>d__7&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter,Endfield.Core.GameLauncher.<InitServices>d__9>(Cysharp.Threading.Tasks.UniTask.Awaiter&,Endfield.Core.GameLauncher.<InitServices>d__9&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter,Endfield.Core.GameLauncher.<LoadData>d__6>(Cysharp.Threading.Tasks.UniTask.Awaiter&,Endfield.Core.GameLauncher.<LoadData>d__6&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter,Endfield.Core.GameLauncher.<LoadGame>d__5>(Cysharp.Threading.Tasks.UniTask.Awaiter&,Endfield.Core.GameLauncher.<LoadGame>d__5&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter,Endfield.Core.Resource.PrewarmRegister.<PrewarmAll>d__1>(Cysharp.Threading.Tasks.UniTask.Awaiter&,Endfield.Core.Resource.PrewarmRegister.<PrewarmAll>d__1&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter,Endfield.Core.ResourceScope.<PreLoad>d__8<object>>(Cysharp.Threading.Tasks.UniTask.Awaiter&,Endfield.Core.ResourceScope.<PreLoad>d__8<object>&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter,Endfield.Core.UIManager.<OpenView>d__10>(Cysharp.Threading.Tasks.UniTask.Awaiter&,Endfield.Core.UIManager.<OpenView>d__10&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter,Endfield.Data.User.UserDataService.<SaveAsync>d__11>(Cysharp.Threading.Tasks.UniTask.Awaiter&,Endfield.Data.User.UserDataService.<SaveAsync>d__11&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter,Endfield.Module.UI.CombatHUDView.<OnInit>d__0>(Cysharp.Threading.Tasks.UniTask.Awaiter&,Endfield.Module.UI.CombatHUDView.<OnInit>d__0&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter,Endfield.Module.UI.OperatorDisplayView.<InitPreview>d__17>(Cysharp.Threading.Tasks.UniTask.Awaiter&,Endfield.Module.UI.OperatorDisplayView.<InitPreview>d__17&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter,Endfield.Module.UI.OperatorDisplayView.<OnInit>d__10>(Cysharp.Threading.Tasks.UniTask.Awaiter&,Endfield.Module.UI.OperatorDisplayView.<OnInit>d__10&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter,Endfield.TeamManager.<InitializeAsync>d__14>(Cysharp.Threading.Tasks.UniTask.Awaiter&,Endfield.TeamManager.<InitializeAsync>d__14&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter<object>,Endfield.CharacterVFX.<PlayVFXAsync>d__8>(Cysharp.Threading.Tasks.UniTask.Awaiter<object>&,Endfield.CharacterVFX.<PlayVFXAsync>d__8&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter<object>,Endfield.Core.BaseWidget.<InitializeCore>d__30>(Cysharp.Threading.Tasks.UniTask.Awaiter<object>&,Endfield.Core.BaseWidget.<InitializeCore>d__30&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter<object>,Endfield.Core.UIManager.<OpenView>d__10>(Cysharp.Threading.Tasks.UniTask.Awaiter<object>&,Endfield.Core.UIManager.<OpenView>d__10&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter<object>,Endfield.Data.User.UserDataService.<InitializeAsync>d__8>(Cysharp.Threading.Tasks.UniTask.Awaiter<object>&,Endfield.Data.User.UserDataService.<InitializeAsync>d__8&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter<object>,Endfield.Module.Audio.AudioService.<InitializeAsync>d__2>(Cysharp.Threading.Tasks.UniTask.Awaiter<object>&,Endfield.Module.Audio.AudioService.<InitializeAsync>d__2&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter<object>,Endfield.Module.Combat.DamageTextSystem.<InitializeAsync>d__11>(Cysharp.Threading.Tasks.UniTask.Awaiter<object>&,Endfield.Module.Combat.DamageTextSystem.<InitializeAsync>d__11&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter<object>,Endfield.Module.UI.CombatHUDView.<OnInit>d__0>(Cysharp.Threading.Tasks.UniTask.Awaiter<object>&,Endfield.Module.UI.CombatHUDView.<OnInit>d__0&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter<object>,Endfield.Module.UI.OperatorDisplayView.<InitAvatarList>d__18>(Cysharp.Threading.Tasks.UniTask.Awaiter<object>&,Endfield.Module.UI.OperatorDisplayView.<InitAvatarList>d__18&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter<object>,Endfield.Module.UI.OperatorPreview.<Display>d__15>(Cysharp.Threading.Tasks.UniTask.Awaiter<object>&,Endfield.Module.UI.OperatorPreview.<Display>d__15&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter<object>,Endfield.PerfectDodgeVisual.<EnsurePoolAndRimAsync>d__18>(Cysharp.Threading.Tasks.UniTask.Awaiter<object>&,Endfield.PerfectDodgeVisual.<EnsurePoolAndRimAsync>d__18&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter<object>,Endfield.TeamManager.<LoadTeamAsync>d__15>(Cysharp.Threading.Tasks.UniTask.Awaiter<object>&,Endfield.TeamManager.<LoadTeamAsync>d__15&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,Endfield.Data.Catalog.OperatorCatalog.<BuildAsync>d__6>(System.Runtime.CompilerServices.TaskAwaiter<object>&,Endfield.Data.Catalog.OperatorCatalog.<BuildAsync>d__6&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>,Endfield.Core.ResourcesLoader.<EnsureLoadedAsync>d__8<object>>(Cysharp.Threading.Tasks.UniTask.Awaiter<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>&,Endfield.Core.ResourcesLoader.<EnsureLoadedAsync>d__8<object>&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,Endfield.Core.ResourcesLoader.<StartAndCacheAsync>d__9<object>>(System.Runtime.CompilerServices.TaskAwaiter<object>&,Endfield.Core.ResourcesLoader.<StartAndCacheAsync>d__9<object>&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter,Endfield.Core.BaseView.<SetWidget>d__26<object>>(Cysharp.Threading.Tasks.UniTask.Awaiter&,Endfield.Core.BaseView.<SetWidget>d__26<object>&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter,Endfield.Core.BaseWidget.<CreateWidget>d__35<object>>(Cysharp.Threading.Tasks.UniTask.Awaiter&,Endfield.Core.BaseWidget.<CreateWidget>d__35<object>&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>,Endfield.Core.ResourcesLoader.<Load>d__7<object>>(Cysharp.Threading.Tasks.UniTask.Awaiter<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>&,Endfield.Core.ResourcesLoader.<Load>d__7<object>&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter<object>,Endfield.Core.Pool.PrefabPoolManager.<GetPoolAsync>d__3<object>>(Cysharp.Threading.Tasks.UniTask.Awaiter<object>&,Endfield.Core.Pool.PrefabPoolManager.<GetPoolAsync>d__3<object>&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter<object>,Endfield.Core.ResourceScope.<Load>d__6<object>>(Cysharp.Threading.Tasks.UniTask.Awaiter<object>&,Endfield.Core.ResourceScope.<Load>d__6<object>&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter<object>,Endfield.Core.ResourceScope.<Loads>d__7<object>>(Cysharp.Threading.Tasks.UniTask.Awaiter<object>&,Endfield.Core.ResourceScope.<Loads>d__7<object>&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter<object>,Endfield.Core.ResourcesLoader.<Loads>d__13<object>>(Cysharp.Threading.Tasks.UniTask.Awaiter<object>&,Endfield.Core.ResourcesLoader.<Loads>d__13<object>&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter<object>,Endfield.EnemySpawner.<SpawnAsync>d__0>(Cysharp.Threading.Tasks.UniTask.Awaiter<object>&,Endfield.EnemySpawner.<SpawnAsync>d__0&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<object>.AwaitUnsafeOnCompleted<System.Runtime.CompilerServices.TaskAwaiter<object>,Endfield.Core.ResourcesLoader.<LoadNoCache>d__12<object>>(System.Runtime.CompilerServices.TaskAwaiter<object>&,Endfield.Core.ResourcesLoader.<LoadNoCache>d__12<object>&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.Start<Endfield.CharacterVFX.<PlayVFXAsync>d__8>(Endfield.CharacterVFX.<PlayVFXAsync>d__8&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.Start<Endfield.Core.BaseView.<Initialize>d__21>(Endfield.Core.BaseView.<Initialize>d__21&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.Start<Endfield.Core.BaseView.<Initialize>d__4<object>>(Endfield.Core.BaseView.<Initialize>d__4<object>&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.Start<Endfield.Core.BaseWidget.<Initialize>d__29>(Endfield.Core.BaseWidget.<Initialize>d__29&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.Start<Endfield.Core.BaseWidget.<InitializeCore>d__30>(Endfield.Core.BaseWidget.<InitializeCore>d__30&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.Start<Endfield.Core.GameLauncher.<InitGameplay>d__7>(Endfield.Core.GameLauncher.<InitGameplay>d__7&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.Start<Endfield.Core.GameLauncher.<InitServices>d__9>(Endfield.Core.GameLauncher.<InitServices>d__9&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.Start<Endfield.Core.GameLauncher.<LoadData>d__6>(Endfield.Core.GameLauncher.<LoadData>d__6&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.Start<Endfield.Core.GameLauncher.<LoadGame>d__5>(Endfield.Core.GameLauncher.<LoadGame>d__5&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.Start<Endfield.Core.Resource.PrewarmRegister.<PrewarmAll>d__1>(Endfield.Core.Resource.PrewarmRegister.<PrewarmAll>d__1&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.Start<Endfield.Core.ResourceScope.<PreLoad>d__8<object>>(Endfield.Core.ResourceScope.<PreLoad>d__8<object>&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.Start<Endfield.Core.UIManager.<OpenView>d__10>(Endfield.Core.UIManager.<OpenView>d__10&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.Start<Endfield.Data.Catalog.OperatorCatalog.<BuildAsync>d__6>(Endfield.Data.Catalog.OperatorCatalog.<BuildAsync>d__6&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.Start<Endfield.Data.User.UserDataService.<InitializeAsync>d__8>(Endfield.Data.User.UserDataService.<InitializeAsync>d__8&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.Start<Endfield.Data.User.UserDataService.<SaveAsync>d__11>(Endfield.Data.User.UserDataService.<SaveAsync>d__11&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.Start<Endfield.Module.Audio.AudioService.<InitializeAsync>d__2>(Endfield.Module.Audio.AudioService.<InitializeAsync>d__2&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.Start<Endfield.Module.Combat.DamageTextSystem.<InitializeAsync>d__11>(Endfield.Module.Combat.DamageTextSystem.<InitializeAsync>d__11&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.Start<Endfield.Module.UI.CombatHUDView.<OnInit>d__0>(Endfield.Module.UI.CombatHUDView.<OnInit>d__0&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.Start<Endfield.Module.UI.OperatorDisplayView.<InitAvatarList>d__18>(Endfield.Module.UI.OperatorDisplayView.<InitAvatarList>d__18&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.Start<Endfield.Module.UI.OperatorDisplayView.<InitPreview>d__17>(Endfield.Module.UI.OperatorDisplayView.<InitPreview>d__17&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.Start<Endfield.Module.UI.OperatorDisplayView.<OnInit>d__10>(Endfield.Module.UI.OperatorDisplayView.<OnInit>d__10&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.Start<Endfield.Module.UI.OperatorPreview.<Display>d__15>(Endfield.Module.UI.OperatorPreview.<Display>d__15&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.Start<Endfield.PerfectDodgeVisual.<EnsurePoolAndRimAsync>d__18>(Endfield.PerfectDodgeVisual.<EnsurePoolAndRimAsync>d__18&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.Start<Endfield.TeamManager.<InitializeAsync>d__14>(Endfield.TeamManager.<InitializeAsync>d__14&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder.Start<Endfield.TeamManager.<LoadTeamAsync>d__15>(Endfield.TeamManager.<LoadTeamAsync>d__15&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>.Start<Endfield.Core.ResourcesLoader.<EnsureLoadedAsync>d__8<object>>(Endfield.Core.ResourcesLoader.<EnsureLoadedAsync>d__8<object>&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle>.Start<Endfield.Core.ResourcesLoader.<StartAndCacheAsync>d__9<object>>(Endfield.Core.ResourcesLoader.<StartAndCacheAsync>d__9<object>&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<object>.Start<Endfield.Core.BaseView.<SetWidget>d__26<object>>(Endfield.Core.BaseView.<SetWidget>d__26<object>&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<object>.Start<Endfield.Core.BaseWidget.<CreateWidget>d__35<object>>(Endfield.Core.BaseWidget.<CreateWidget>d__35<object>&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<object>.Start<Endfield.Core.Pool.PrefabPoolManager.<GetPoolAsync>d__3<object>>(Endfield.Core.Pool.PrefabPoolManager.<GetPoolAsync>d__3<object>&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<object>.Start<Endfield.Core.ResourceScope.<Load>d__6<object>>(Endfield.Core.ResourceScope.<Load>d__6<object>&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<object>.Start<Endfield.Core.ResourceScope.<Loads>d__7<object>>(Endfield.Core.ResourceScope.<Loads>d__7<object>&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<object>.Start<Endfield.Core.ResourcesLoader.<Load>d__7<object>>(Endfield.Core.ResourcesLoader.<Load>d__7<object>&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<object>.Start<Endfield.Core.ResourcesLoader.<LoadNoCache>d__12<object>>(Endfield.Core.ResourcesLoader.<LoadNoCache>d__12<object>&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<object>.Start<Endfield.Core.ResourcesLoader.<Loads>d__13<object>>(Endfield.Core.ResourcesLoader.<Loads>d__13<object>&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<object>.Start<Endfield.EnemySpawner.<SpawnAsync>d__0>(Endfield.EnemySpawner.<SpawnAsync>d__0&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter,Endfield.Core.TimeDirector.<SlowToAsync>d__1>(Cysharp.Threading.Tasks.UniTask.Awaiter&,Endfield.Core.TimeDirector.<SlowToAsync>d__1&)
        // System.Void Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<Endfield.Core.TimeDirector.<SlowToAsync>d__1>(Endfield.Core.TimeDirector.<SlowToAsync>d__1&)
        // System.Void Cysharp.Threading.Tasks.Internal.ArrayPoolUtil.EnsureCapacity<Cysharp.Threading.Tasks.UniTask<object>>(Cysharp.Threading.Tasks.UniTask<object>[]&,int,Cysharp.Threading.Tasks.Internal.ArrayPool<Cysharp.Threading.Tasks.UniTask<object>>)
        // System.Void Cysharp.Threading.Tasks.Internal.ArrayPoolUtil.EnsureCapacityCore<Cysharp.Threading.Tasks.UniTask<object>>(Cysharp.Threading.Tasks.UniTask<object>[]&,int,Cysharp.Threading.Tasks.Internal.ArrayPool<Cysharp.Threading.Tasks.UniTask<object>>)
        // Cysharp.Threading.Tasks.Internal.ArrayPoolUtil.RentArray<Cysharp.Threading.Tasks.UniTask<object>> Cysharp.Threading.Tasks.Internal.ArrayPoolUtil.Materialize<Cysharp.Threading.Tasks.UniTask<object>>(System.Collections.Generic.IEnumerable<Cysharp.Threading.Tasks.UniTask<object>>)
        // bool Cysharp.Threading.Tasks.Internal.RuntimeHelpersAbstraction.IsWellKnownNoReferenceContainsType<Cysharp.Threading.Tasks.UniTask<object>>()
        // Cysharp.Threading.Tasks.UniTask<object> Cysharp.Threading.Tasks.UniTask.FromResult<object>(object)
        // Cysharp.Threading.Tasks.UniTask<object[]> Cysharp.Threading.Tasks.UniTask.WhenAll<object>(System.Collections.Generic.IEnumerable<Cysharp.Threading.Tasks.UniTask<object>>)
        // object DG.Tweening.TweenSettingsExtensions.OnComplete<object>(object,DG.Tweening.TweenCallback)
        // object DG.Tweening.TweenSettingsExtensions.SetEase<object>(object,DG.Tweening.Ease)
        // object DG.Tweening.TweenSettingsExtensions.SetUpdate<object>(object,bool)
        // object System.Activator.CreateInstance<object>()
        // Cysharp.Threading.Tasks.UniTask<object>[] System.Array.Empty<Cysharp.Threading.Tasks.UniTask<object>>()
        // int[] System.Array.Empty<int>()
        // object[] System.Array.Empty<object>()
        // System.Collections.Generic.IEnumerable<object> System.Linq.Enumerable.Select<System.Collections.Generic.KeyValuePair<object,object>,object>(System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,object>>,System.Func<System.Collections.Generic.KeyValuePair<object,object>,object>)
        // System.Collections.Generic.List<object> System.Linq.Enumerable.ToList<object>(System.Collections.Generic.IEnumerable<object>)
        // System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,object>> System.Linq.Enumerable.Where<System.Collections.Generic.KeyValuePair<object,object>>(System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object,object>>,System.Func<System.Collections.Generic.KeyValuePair<object,object>,bool>)
        // System.Collections.Generic.IEnumerable<object> System.Linq.Enumerable.Iterator<System.Collections.Generic.KeyValuePair<object,object>>.Select<object>(System.Func<System.Collections.Generic.KeyValuePair<object,object>,object>)
        // System.Void System.Runtime.CompilerServices.AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter,Endfield.Core.BaseWidget.<Show>d__31>(Cysharp.Threading.Tasks.UniTask.Awaiter&,Endfield.Core.BaseWidget.<Show>d__31&)
        // System.Void System.Runtime.CompilerServices.AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<Cysharp.Threading.Tasks.UniTask.Awaiter<object>,Endfield.DebugSpawner.<SpawnDebug>d__4>(Cysharp.Threading.Tasks.UniTask.Awaiter<object>&,Endfield.DebugSpawner.<SpawnDebug>d__4&)
        // System.Void System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<Endfield.Core.BaseWidget.<Show>d__31>(Endfield.Core.BaseWidget.<Show>d__31&)
        // System.Void System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<Endfield.DebugSpawner.<SpawnDebug>d__4>(Endfield.DebugSpawner.<SpawnDebug>d__4&)
        // object& System.Runtime.CompilerServices.Unsafe.As<object,object>(object&)
        // System.Void* System.Runtime.CompilerServices.Unsafe.AsPointer<object>(object&)
        // System.Void* Unity.Collections.LowLevel.Unsafe.UnsafeUtility.AddressOf<UnityEngine.Vector2>(UnityEngine.Vector2&)
        // int Unity.Collections.LowLevel.Unsafe.UnsafeUtility.SizeOf<UnityEngine.Vector2>()
        // object Unity.VisualScripting.ComponentHolderProtocol.AddComponent<object>(UnityEngine.Object)
        // UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object> UnityEngine.AddressableAssets.Addressables.LoadAssetAsync<object>(UnityEngine.ResourceManagement.ResourceLocations.IResourceLocation)
        // UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object> UnityEngine.AddressableAssets.Addressables.LoadAssetAsync<object>(object)
        // System.Void UnityEngine.AddressableAssets.Addressables.Release<object>(UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object>)
        // UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object> UnityEngine.AddressableAssets.AddressablesImpl.LoadAssetAsync<object>(UnityEngine.ResourceManagement.ResourceLocations.IResourceLocation)
        // UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object> UnityEngine.AddressableAssets.AddressablesImpl.LoadAssetAsync<object>(object)
        // UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object> UnityEngine.AddressableAssets.AddressablesImpl.LoadAssetWithChain<object>(UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle,UnityEngine.ResourceManagement.ResourceLocations.IResourceLocation)
        // UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object> UnityEngine.AddressableAssets.AddressablesImpl.LoadAssetWithChain<object>(UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle,object)
        // UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object> UnityEngine.AddressableAssets.AddressablesImpl.TrackHandle<object>(UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object>)
        // object UnityEngine.Component.GetComponent<object>()
        // object[] UnityEngine.Component.GetComponentsInChildren<object>()
        // object[] UnityEngine.Component.GetComponentsInChildren<object>(bool)
        // bool UnityEngine.Component.TryGetComponent<object>(object&)
        // object UnityEngine.GameObject.AddComponent<object>()
        // object UnityEngine.GameObject.GetComponent<object>()
        // object UnityEngine.GameObject.GetComponentInChildren<object>(bool)
        // object[] UnityEngine.GameObject.GetComponents<object>()
        // object[] UnityEngine.GameObject.GetComponentsInChildren<object>(bool)
        // bool UnityEngine.GameObject.TryGetComponent<object>(object&)
        // UnityEngine.Vector2 UnityEngine.InputSystem.InputAction.ReadValue<UnityEngine.Vector2>()
        // UnityEngine.Vector2 UnityEngine.InputSystem.InputActionState.ApplyProcessors<UnityEngine.Vector2>(int,UnityEngine.Vector2,UnityEngine.InputSystem.InputControl<UnityEngine.Vector2>)
        // UnityEngine.Vector2 UnityEngine.InputSystem.InputActionState.ReadValue<UnityEngine.Vector2>(int,int,bool)
        // object UnityEngine.JsonUtility.FromJson<object>(string)
        // object UnityEngine.Object.FindObjectOfType<object>()
        // object UnityEngine.Object.Instantiate<object>(object,UnityEngine.Transform)
        // object UnityEngine.Object.Instantiate<object>(object,UnityEngine.Transform,bool)
        // object UnityEngine.Object.Instantiate<object>(object,UnityEngine.Vector3,UnityEngine.Quaternion)
        // UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object> UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle.Convert<object>()
        // UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object> UnityEngine.ResourceManagement.ResourceManager.CreateChainOperation<object>(UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle,System.Func<UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object>>)
        // UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object> UnityEngine.ResourceManagement.ResourceManager.CreateCompletedOperationInternal<object>(object,bool,System.Exception,bool)
        // UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object> UnityEngine.ResourceManagement.ResourceManager.CreateCompletedOperationWithException<object>(object,System.Exception)
        // object UnityEngine.ResourceManagement.ResourceManager.CreateOperation<object>(System.Type,int,UnityEngine.ResourceManagement.Util.IOperationCacheKey,System.Action<UnityEngine.ResourceManagement.AsyncOperations.IAsyncOperation>)
        // UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object> UnityEngine.ResourceManagement.ResourceManager.ProvideResource<object>(UnityEngine.ResourceManagement.ResourceLocations.IResourceLocation)
        // UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<object> UnityEngine.ResourceManagement.ResourceManager.StartOperation<object>(UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationBase<object>,UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle)
        // VContainer.RegistrationBuilder VContainer.ContainerBuilderExtensions.RegisterInstance<object>(VContainer.IContainerBuilder,object)
        // object VContainer.IContainerBuilder.Register<object>(object)
        // object VContainer.IObjectResolverExtensions.Resolve<object>(VContainer.IObjectResolver,object)
    }
}
