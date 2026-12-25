// ゲームの位置・向き・ターン数を保持し、外から現在の状態を読めるようにする型。

using System.Runtime.ExceptionServices;

public class GameState
{
    // このGameStateの状態を保存するフィールド。外から直接書き換えさせないためprivateにする。
    private Direction facing;
    // ここで用意した0は、コンストラクターに渡された開始位置に置き換わる。
    private int x = 0;
    private int y = 0;
    // 作った直後のターン数は0。今のコンストラクターでは開始ターン数を受け取らない。
    private int turnCount = 0;
    
    // new GameState(...)で状態を作るときに動くコンストラクター。
    // テストなど作る側が、開始位置と向きを指定できるようにする。
    public GameState(int startX, int startY, Direction startFacing)
    {
        // startXなどは受け取った値の名前。あとからも使えるよう、xなどのフィールドに保存する。
        x = startX;
        y = startY;
        facing = startFacing;
    }
    
    // テストや将来の画面表示が状態を読めるようにする。setを設けず、外からの代入は許可しない。
    // Xを読むとgetが動き、横位置を保存しているxの値をreturnで読み手へ渡す。
    public int X
    {
        get { return x; }
    }
    // 縦位置を読む窓口。同じGameStateが保持しているyの現在の値を返す。
    public int Y
    {
        get { return y; }
    }
    // 位置とは別に、現在向いている方向をDirectionの値として読む窓口。
    public Direction Facing
    {
        get { return facing; }
    }

    // 経過したターン数を読む窓口。作成直後の0もここから確認できる。
    public int TurnCount
    {
        get { return turnCount; }
    }
    // 指定された座標から、指定された方向の1マス先の座標を計算して返す。
    private (int X, int Y) GetNextPosition(int startX, int startY, Direction direction)
    {
        int nextX = startX;
        int nextY = startY;
        // Rightという値を受け取った場合、候補のXを1増やすことで右移動を表す。
        if (direction == Direction.Right)
        {
            nextX = nextX + 1;
        }

        // 左はXを減らす。現在位置ではなく、候補だけを変える。
        if (direction == Direction.Left)
        {
            nextX = nextX - 1;
        }

        // 上でYが増える座標方針に合わせ、候補のYを1増やす。
        if (direction == Direction.Up)
        {
            nextY = nextY + 1;
        }

        // 下では候補のYを1減らす。
        if (direction == Direction.Down)
        {
            nextY = nextY - 1;
        }
        return (nextX, nextY);
    }
    // 渡された方向へ移動を試み、成功したときは移動前後の座標を返す。
    // 上下左右に対応。mapは呼び出す側が用意した地図を受け取る。
    public ActorMoved Move( Direction direction, FixedMap map )
    {
        // 歩けるかどうかに関係なく、入力された方向を向く。
        facing = direction;
        (int nextX, int nextY) = GetNextPosition(x, y, direction);
        // 地形の判定は地図に任せる。壁や地図外なら、この中の状態更新を行わない。
        if (map.IsWalkable( nextX, nextY ))
        {
            // 移動結果に出発地点も含めるため、座標を更新する前に現在位置を控える。
            int beforeX = x;
            int beforeY = y;
            // 歩けると分かった候補を現在位置に反映し、移動分の1ターンを加える。
            x = nextX;
            y = nextY;
            turnCount = turnCount + 1;
            // コンストラクターで移動前後の座標をまとめ、Moveの呼び出し元に渡す。
            return new ActorMoved( beforeX, beforeY, nextX, nextY );
        }
        // 壁や地図外で止まったときは、移動した出来事がないため null を返す。
        return null;
    }
    // 移動せず、指定された方向を向く命令。地形を調べないため地図は受け取らない。
    // 位置とターン数は変更せず、変更後の向きはFacingから読み取る。
    public void ChangeFacing(Direction direction)
    {
        facing = direction;
    }

    // プレイヤーの前方1マスを攻撃先にする。
    public void Attack(Enemy enemy)
    {
        (int targetX, int targetY) = GetNextPosition(x, y, facing);
        // XとYの両方を比べて、攻撃先のマスにいる敵だけにダメージを与える。
        if (targetX == enemy.X && targetY == enemy.Y)
        {
            enemy.TakeDamage(1);
        }
    }
}
