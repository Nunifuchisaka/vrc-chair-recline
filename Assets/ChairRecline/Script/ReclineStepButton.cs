using UdonSharp;

// 押すと、決まった角度まで動かすボタン
[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class ReclineStepButton : UdonSharpBehaviour
{
  public ChairRecline chair; // 動かす椅子
  public float angle;        // 目標の角度

  public override void Interact()
  {
    chair.MoveTo(angle);
  }
}
