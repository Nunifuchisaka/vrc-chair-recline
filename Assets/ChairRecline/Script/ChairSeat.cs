using UdonSharp;
using VRC.SDKBase;

// 押すと、同じオブジェクトの VRC Station に座る
[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class ChairSeat : UdonSharpBehaviour
{
  public override void Interact()
  {
    Networking.LocalPlayer.UseAttachedStation();
  }
}
