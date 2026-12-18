using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MineCell : MonoBehaviour
{
    // このマスに爆弾があるか
    public bool HasBomb { get; private set; }

    // 周囲8マスにある爆弾の数
    public int AdjacentBombCount { get; private set; }

    // マスの数字を表示するText
    [SerializeField] private TMP_Text numberText;

    // 初期設定
    private void Awake()
    {
        if (numberText == null)
        {
            numberText = GetComponentInChildren<TMP_Text>();
        }
    }

    // 盤面生成時にマスの情報を設定する
    public void Setup(bool hasBomb, int adjacentBombCount)
    {
        HasBomb = hasBomb;
        AdjacentBombCount = adjacentBombCount;

        // 最初は数字を表示しない
        numberText.text = "";
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
