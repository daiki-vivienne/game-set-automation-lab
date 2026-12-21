
// 攻撃対象の判定に使う座標と、攻撃を受けたあとも保持する残りHPを持つ。
public class Enemy
{
    private int x;
    private int y;
    private int hp;

    // 呼び出し元が指定した座標と初期HPを、この敵のフィールドに保存する。
    public Enemy(int enemyX, int enemyY, int enemyHp)
    {
        x = enemyX;
        y = enemyY;
        hp = enemyHp;
    }
    public int X
    {
        get { return x; }
    }
    public int Y
    {
        get { return y; }
    }
    public int HP
    {
        get { return hp; }
    }

    // 残りHPの更新は、その値を保持する敵自身が行う。
    public void TakeDamage(int damage)
    {
        hp = hp - damage;
    }
}