using UnityEngine;
using System.Collections.Generic;
using System.Text;

public class MineBoard : MonoBehaviour
{

    [Header("盤面の設定")]
    [SerializeField] private int columns = 10;
    [SerializeField] private int rows = 10;
    [SerializeField] private int bombCount = 15;

    [Header("オブジェクトの設定")]
    [SerializeField] private RectTransform boardArea;
    [SerializeField] private MineCell cellPrefab;

    // 生成したマスを保存する配列
    private MineCell[,] cells;

    // 爆弾の情報を保存する配列
    private bool[,] bombMap;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GenerateBoard();
    }

    // 盤面を生成する
    private void GenerateBoard()
    {
        // 爆弾数が盤面のマス数を超えないようにする
        int totalCells = columns * rows;
        int actualBombCount = Mathf.Clamp(bombCount, 0, totalCells);

        cells = new MineCell[columns, rows];
        bombMap = new bool[columns, rows];

        // マスの番号をリストに追加
        List<int> positions = new List<int>();

        for (int i = 0; i < totalCells; i++)
        {
            positions.Add(i);
        }

        // 配置する順番をランダムにする
        for (int i = 0; i < actualBombCount; i++)
        {
            int randomIndex = Random.Range(i, positions.Count);

            int temp = positions[i];
            positions[i] = positions[randomIndex];
            positions[randomIndex] = temp;

            int x = positions[i] % columns;
            int y = positions[i] / columns;

            bombMap[x, y] = true;
        }

        // マスのオブジェクトを生成する
        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                MineCell cell = Instantiate(
                    cellPrefab,
                    boardArea
                );

                cells[x, y] = cell;
            }
        }

        // 各マスの周囲にある爆弾数を計算する
        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                int count = CountAdjacentBombs(x, y);

                cells[x, y].Setup(
                        this,
                        bombMap[x, y],
                        count
                );
            }
        }

        // 盤面の情報をConsoleに表示
        DebugPrintBoard();
    }

    // 周囲8マスの爆弾数を調べる
    private int CountAdjacentBombs(int x, int y)
    {
        int count = 0;

        for (int dy = -1; dy <= 1; dy++)
        {
            for (int dx = -1; dx <= 1; dx++)
            {
                // 自分自身のマスは調べない
                if (dx == 0 && dy == 0)
                {
                    continue;
                }

                int checkX = x + dx;
                int checkY = y + dy;

                // 盤面の外側は調べない
                if (checkX < 0 || checkX >= columns ||
                    checkY < 0 || checkY >= rows)
                {
                    continue;
                }

                if (bombMap[checkX, checkY])
                {
                    count++;
                }
            }
        }

        return count;
    }

    // デバッグ用：盤面の情報をConsoleに表示する
    private void DebugPrintBoard()
    {
        StringBuilder result = new StringBuilder();

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                if (bombMap[x, y])
                {
                    result.Append("B ");
                }
                else
                {
                    result.Append(
                        cells[x, y].AdjacentBombCount + " "
                    );
                }
            }

            result.AppendLine();
        }

        Debug.Log("生成された盤面：\n" + result.ToString());
    }

    // マスがクリックされたときの処理
    public void OnCellClicked(MineCell cell, bool rightClick)
    {
        // 右クリックなら旗を操作
        if (rightClick)
        {
            cell.ToggleFlag();
        }
        // 左クリックならマスを開く
        else
        {
            cell.Reveal();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
