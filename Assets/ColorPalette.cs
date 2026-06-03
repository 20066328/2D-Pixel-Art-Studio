using UnityEngine;
using UnityEngine.UI;

public class ColorPalette : MonoBehaviour
{
    [Header("Palet Rengi")]
    // Artık numaraya ihtiyacımız yok, sadece bu butonun taşıdığı rengi belirliyoruz.
    [SerializeField] public Color buttonColor; 

    private Button button;
    private Image buttonImage;
    private PixelGridManager manager; // Performans için manager referansını hafızada tutacağız

    void Start()
    {
        button = GetComponent<Button>();
        buttonImage = GetComponent<Image>();

        // Oyun başladığında manager'ı sadece bir kere buluyoruz
        manager = FindFirstObjectByType<PixelGridManager>();

        // Butonun ekrandaki rengini Inspector'dan seçtiğin renge otomatik boya
        if (buttonImage != null)
        {
            buttonImage.color = buttonColor;
        }

        // Tıklama olayını dinleyiciye ekle
        if (button != null)
        {
            button.onClick.AddListener(SelectColor);
        }
    }

    void SelectColor()
    {
        if (manager != null)
        {
            // Manager'a "Numara" değil, doğrudan "Renk" gönderiyoruz!
            manager.SetSelectedColor(buttonColor);
        }
        else
        {
            Debug.LogError("Sahnede PixelGridManager bulunamadı! Lütfen ColoringPanel objesini kontrol et.");
        }
    }
    // Sen Inspector'da bir şey değiştirdiğin an burası çalışır
    void OnValidate()
    {
        Image img = GetComponent<Image>();
        if (img != null)
        {
            img.color = buttonColor; // Rengi anında görsele uygula
        }
    }
}