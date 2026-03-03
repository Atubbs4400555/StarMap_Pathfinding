using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpdateSliderText : MonoBehaviour
{
    //text for the slider
    [SerializeField]
    TextMeshProUGUI TMPro;

    //when run, get the value of the slider and make the text match
    public void ChangeText() {
        TMPro.text = "number of stars: " + GetComponent<Slider>().value;
    }
}
