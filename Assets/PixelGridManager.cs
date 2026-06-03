using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class PixelGridManager : MonoBehaviour
{
    [Header("Tuval Ayarları")]
    public int gridWidth = 16;  
    public int gridHeight = 16; 
    public GameObject cellPrefab;   

    [Header("Aktif Durum")]
    public Color currentSelectedColor = Color.black; 

    private List<PixelCell> allCells = new List<PixelCell>();

    void Start()
    {
        GenerateBlankGrid();
    }

    void GenerateBlankGrid()
    {
        GridLayoutGroup gridLayout = GetComponent<GridLayoutGroup>();
        if (gridLayout != null)
        {
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = gridWidth;
        }

        for (int y = 0; y < gridHeight; y++)
        {
            for (int x = 0; x < gridWidth; x++)
            {
                GameObject newCell = Instantiate(cellPrefab, transform, false);
                PixelCell cellScript = newCell.GetComponent<PixelCell>();
                
                if (cellScript != null)
                {
                    cellScript.SetupForFreePaint(this); 
                    allCells.Add(cellScript);
                    
                    Button btn = newCell.GetComponent<Button>();
                    if (btn != null)
                    {
                        btn.onClick.AddListener(() => cellScript.OnCellClicked());
                    }
                }
            }
        }
    }

    public void SetSelectedColor(Color newColor)
    {
        currentSelectedColor = newColor;
    }

    // YENİ: Ekranı bembeyaz sıfır bir tuvale çevirir
    public void ClearGrid()
    {
        foreach(var cell in allCells)
        {
            if (cell.cellImage != null) cell.cellImage.color = Color.white;
            cell.isPainted = false;
        }
    }

    // YENİ: O anki renkleri hafızaya kaydeder
    public void SaveGridData(string saveKey)
    {
        string data = "";
        foreach(var cell in allCells)
        {
            // Rengi HTML koduna (#FFFFFF gibi) çevirip aralarına | koyuyoruz
            data += ColorUtility.ToHtmlStringRGBA(cell.cellImage.color) + "|";
        }
        PlayerPrefs.SetString(saveKey, data);
        PlayerPrefs.Save();
    }

    // YENİ: Hafızadaki renkleri tekrar ekrana çizer
    public void LoadGridData(string saveKey)
    {
        string data = PlayerPrefs.GetString(saveKey, "");
        if (string.IsNullOrEmpty(data)) return;

        string[] colors = data.Split('|');
        for (int i = 0; i < allCells.Count; i++)
        {
            if (i < colors.Length && !string.IsNullOrEmpty(colors[i]))
            {
                Color loadedColor;
                if (ColorUtility.TryParseHtmlString("#" + colors[i], out loadedColor))
                {
                    allCells[i].cellImage.color = loadedColor;
                    allCells[i].isPainted = true;
                }
            }
        }
    }

    public void CheckWinCondition()
    {
        foreach (var cell in allCells)
        {
            if (!cell.isPainted) return;
        }
    }
}