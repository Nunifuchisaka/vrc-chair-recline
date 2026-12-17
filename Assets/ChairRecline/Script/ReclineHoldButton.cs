using UdonSharp;
using VRC.Udon.Common;

// 押している間だけ動かすボタン
[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class ReclineHoldButton : UdonSharpBehaviour
{
  public ChairRecline chair; // 動かす椅子
  public bool recline;       // オン＝倒す、オフ＝起こす

  private bool holding; // このボタンを押している間だけ true

  // 押した：端の角度まで動かし始める
  public override void Interact()
  {
    holding = true;
    chair.MoveTo(recline ? chair.maxAngle : chair.minAngle);
  }

  // 離した：今の角度で止める
  public override void InputUse(bool value, UdonInputEventArgs args)
  {
    // ほかの所をクリックしたときも呼ばれるので、自分を押していたときだけ進む
    if (value || !holding) return;

    holding = false;
    chair.Stop();
  }
}
