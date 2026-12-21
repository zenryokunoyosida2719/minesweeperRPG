using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;


public class MineCell : MonoBehaviour, IPointerClickHandler
{

    // このマスに爆弾があるか
    public bool HasBomb { get; private set; }

    // 周囲8マスにある爆弾の数
    public int AdjacentBombCount { get; private set; }

    // マスの表示に使う部品
    [SerializeField] private TMP_Text numberText;
    [SerializeField] private Image backgroundImage;

    // 盤面管理スクリプト
    private MineBoard board;

    // マスが開いているか
    public bool IsRevealed { get; private set; }

    // 旗が立っているか
    public bool IsFlagged { get; private set; }

    private void Awake()
    {
        if (numberText == null)
        {
            numberText = GetComponentInChildren<TMP_Text>();
        }

        if (backgroundImage == null)
        {
            backgroundImage = GetComponent<Image>();
        }
    }

    // 盤面生成時にマスの情報を設定する
    public void Setup(
        MineBoard owner,
        bool hasBomb,
        int adjacentBombCount
    )
    {
        board = owner;
        HasBomb = hasBomb;
        AdjacentBombCount = adjacentBombCount;

        IsRevealed = false;
        IsFlagged = false;

        numberText.text = "";
        backgroundImage.color = Color.white;
    }

    // マウスクリックを受け取る
    public void OnPointerClick(PointerEventData eventData)
    {
        // 右クリックなら旗の操作
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            board.OnCellClicked(this, true);
        }
        // 左クリックならマスを開く
        else if (eventData.button == PointerEventData.InputButton.Left)
        {
            board.OnCellClicked(this, false);
        }
    }

    // マスを開く
    public void Reveal()
    {
        if (IsRevealed || IsFlagged)
        {
            return;
        }

        IsRevealed = true;

        // 爆弾ならBを表示
        if (HasBomb)
        {
            numberText.text = "B";
            backgroundImage.color = new Color(1f, 0.5f, 0.5f);
        }
        // 数字が0なら何も表示しない
        else if (AdjacentBombCount == 0)
        {
            numberText.text = "";
            backgroundImage.color = new Color(0.85f, 0.85f, 0.85f);
        }
        // 1以上なら数字を表示
        else
        {
            numberText.text = AdjacentBombCount.ToString();
            backgroundImage.color = new Color(0.85f, 0.85f, 0.85f);
        }
    }

    // 旗を立てる・外す
    public void ToggleFlag()
    {
        // 開いたマスには旗を立てられない
        if (IsRevealed)
        {
            return;
        }

        IsFlagged = !IsFlagged;

        if (IsFlagged)
        {
            numberText.text = "F";
            backgroundImage.color = new Color(1f, 0.9f, 0.5f);
        }
        else
        {
            numberText.text = "";
            backgroundImage.color = Color.white;
        }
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
