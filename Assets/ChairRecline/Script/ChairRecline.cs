using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

// 椅子の背もたれを、目標の角度まで少しずつ動かす
[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class ChairRecline : UdonSharpBehaviour
{
  public Transform backrestPivot; // 背もたれの回転の軸
  public float minAngle = 0f;     // 起こしきった角度
  public float maxAngle = 60f;    // 倒しきった角度
  public float speed = 30f;       // 1 秒に動く角度

  [UdonSynced] private float targetAngle; // 目標の角度（全員で同じ値）
  private float currentAngle;             // 今の角度
  private Quaternion startRotation;       // 最初の向き

  void Start()
  {
    startRotation = backrestPivot.localRotation;
  }

  void Update()
  {
    if (currentAngle == targetAngle) return;

    currentAngle = Mathf.MoveTowards(currentAngle, targetAngle, speed * Time.deltaTime);
    backrestPivot.localRotation = startRotation * Quaternion.Euler(-currentAngle, 0f, 0f);
  }

  // 目標の角度を変えて、全員に送る
  public void MoveTo(float angle)
  {
    Networking.SetOwner(Networking.LocalPlayer, gameObject);
    targetAngle = Mathf.Clamp(angle, minAngle, maxAngle);
    RequestSerialization();
  }

  // 今の角度で止める
  public void Stop()
  {
    // 途中で別の人がボタンを押したら、その人を優先する
    if (!Networking.IsOwner(gameObject)) return;

    MoveTo(currentAngle);
  }
}
