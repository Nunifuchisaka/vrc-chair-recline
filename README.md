# vrc-chair-recline

VRChat のワールド用のギミックです。座面と背もたれが分かれた椅子の背もたれを、スイッチで倒したり起こしたりします。スイッチは 2 種類あります。

- **段階スイッチ**: 押すと、決めた角度（0°、20°、40° など）までなめらかに動きます。
- **押している間だけ動くスイッチ**: クレーンゲームのように、押している間だけ倒れ（起き）、離すとその角度で止まります。

角度は全員で同期するように作ってあります（2 人以上での動作は、まだ確かめていません。[確かめた範囲](#確かめた範囲)）。

![見本の椅子](docs/overview.png)

**English**: A small UdonSharp gimmick for VRChat worlds. It reclines a chair's backrest with two kinds of switches: step buttons that move to a fixed angle, and hold buttons that move only while pressed. The angle uses Manual sync. Tested in ClientSim only; multiplayer sync has not been tested yet. Import the `.unitypackage` from Releases and open `Assets/ChairRecline/Sample/ChairReclineSample.unity`. MIT License.

## 必要なもの

- Unity 2022.3.22f1
- VRChat Worlds SDK 3.10.7（UdonSharp と ClientSim は SDK に入っています）

ほかのバージョンでは試していません。

## 見本を動かす

1. ワールド用の Unity プロジェクトを用意します（VCC や ALCOM で作れます）。
2. [Releases](../../releases) から `ChairRecline-1.0.0.unitypackage` をダウンロードして、プロジェクトに取り込みます。
3. `Assets/ChairRecline/Sample/ChairReclineSample.unity` を開きます。
4. Play を押します。座った人から見て、白い 3 つのボタンが左から 0°、20°、40°、オレンジが「倒す（押している間）」、青が「起こす（押している間）」です。

`Assets/ChairRecline/ChairRecline.prefab` を自分のワールドに置けば、見本の椅子をそのまま使えます。

## 自分の椅子に付ける

座面と背もたれが、別々のオブジェクトに分かれている椅子が必要です。

1. 椅子のルート（一番上のオブジェクト）の子に、空の GameObject を作ります。名前は `BackrestPivot` にします。
2. `BackrestPivot` を、背もたれの蝶番の位置（背もたれの下の辺）に動かします。向きは、Z（青い矢印）が椅子の正面を向くようにします。
3. 背もたれのオブジェクトを `BackrestPivot` の子にします。背もたれの Static はオフにします。
4. 椅子のルートに `ChairRecline` を付け、`Backrest Pivot` の欄に `BackrestPivot` を入れます。
5. ボタンにするオブジェクト（Cube など）を置きます。**Collider が無いと押せません。**
6. 段階スイッチには `ReclineStepButton` を付け、`Chair` に椅子のルート、`Angle` に角度を入れます。
7. 押している間だけ動くスイッチには `ReclineHoldButton` を付け、`Chair` に椅子のルートを入れます。`Recline` がオンなら倒すボタン、オフなら起こすボタンになります。
8. `Interaction Text` に、ボタンを狙ったときに出る文字（「倒す」など）を入れます。

`BackrestPivot` を置かずに背もたれを直接回すと、背もたれの真ん中が軸になり、座面から離れて浮きます。

![左は背もたれを直接回したところ、右は BackrestPivot を回したところ](docs/pivot.png)

同期の方法（Synchronization Method）は、スクリプトの中で Manual に決めてあります。Inspector で選ぶ必要はありません。

### 欄の意味

| スクリプト | 欄 | 意味 |
|---|---|---|
| `ChairRecline` | Backrest Pivot | 背もたれの回転の軸 |
| | Min Angle / Max Angle | 起こしきった角度、倒しきった角度 |
| | Speed | 1 秒に動く角度 |
| `ReclineStepButton` | Chair / Angle | 動かす椅子、目標の角度 |
| `ReclineHoldButton` | Chair / Recline | 動かす椅子、オンなら倒す |
| `ChairSeat` | なし | 同じオブジェクトの VRC Station に座る |

## しくみ

同期するのは「目標の角度」1 つだけです。

- 段階スイッチは、目標をその角度にします。
- 押している間だけ動くスイッチは、押したときに目標を端の角度にして、離したときに目標を今の角度にします。

それぞれの人の画面で、背もたれが同じ速さで目標へ近づきます。押している間に何度も送らないので、通信は押したときと離したときの 2 回で済みます。

## 知っておいてほしいこと

- 背もたれが倒れても、座っている人の体は一緒に倒れません。座る場所（VRC Station）は動かないためです。
- 2 人が同時に押したときは、あとから押した人を優先するように作ってあります。
- 押している間に ClientSim でメニューを開くと、離しても止まらず、端の角度まで動きます。VRChat の公式の文書には、メニューを開くと押していた入力は離した扱いになると書かれています。

## 確かめた範囲

| 内容 | 状態 |
|---|---|
| 段階スイッチ、押している間だけ動くスイッチ、端の角度で止まること | ClientSim で確認 |
| 座ったまま全部のボタンを押せること | ClientSim で確認 |
| 別のプロジェクトへの取り込み（参照が欠けないこと） | Unity で確認 |
| 2 人以上での同期、後から入った人の見え方 | 未確認 |
| VRChat のクライアントでの動作（デスクトップ、VR、スマホ） | 未確認 |

ワールドに入れるときは、SDK の Build & Test で Number of Clients を 2 にして、ほかの人の画面でも同じ角度になるかを確かめてください。スマホでは、押している間だけ動くスイッチが使えるかどうか分からないので、段階スイッチも一緒に置くことをおすすめします。

## ライセンス

[MIT License](LICENSE)
