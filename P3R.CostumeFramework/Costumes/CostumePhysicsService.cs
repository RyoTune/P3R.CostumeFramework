using riri.bpmodloader.Interfaces;
using UE.Toolkit.Core.Types.Unreal.Common.FunctionParam;
using UE.Toolkit.Core.Types.Unreal.Factories;
using UE.Toolkit.Core.Types.Unreal.Factories.Interfaces;
using UE.Toolkit.Interfaces;

namespace P3R.CostumeFramework.Costumes;

public unsafe class CostumePhysicsService
{
    private IUObject? ModActor;
    
    public CostumePhysicsService(IUnrealObjects toolkitObjects, IUnrealFactory toolkitFactory, IBPModLoader bpModLoader)
    {
        bpModLoader.AddModActorListener("Physics", newActor => ModActor = toolkitFactory.CreateUObject(newActor));

        toolkitObjects.OnObjectConstructed += BtlActor =>
        {
            var uobj = toolkitFactory.CreateUObject((nint)BtlActor.Self);
            var currClass = uobj.ClassPrivate;
            while (currClass != null)
            {
                if (currClass.NamePrivate.ToString() == "BtlActor")
                {
                    var btlActorPtr = (nint)BtlActor.Self;
                    ModActor?.ProcessEvent("CFBattleStartTriggerNyam", [
                        new ObjectParam(new(&btlActorPtr))], out _);
                    return;
                }
                currClass = currClass.GetSuperClass();
            }
        };
    }
}