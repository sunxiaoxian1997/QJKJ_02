using UnityEngine;
using UnityEngine.UI;

public sealed class TimelineYearController : MonoBehaviour
{
    private const int FirstYear = 2015;
    private const int LastYear = 2026;

    private void Awake()
    {
        var details = new GameObject[LastYear - FirstYear + 1];
        for (var year = FirstYear; year <= LastYear; year++)
        {
            var index = year - FirstYear;
            var buttonObject = GameObject.Find($"Button_{year}");
            details[index] = transform.Find($"Image_{year}").gameObject;

            var selectedDetail = details[index];
            buttonObject.GetComponent<Button>().onClick.AddListener(() => Select(selectedDetail, details));
        }
    }

    private static void Select(GameObject selectedDetail, GameObject[] details)
    {
        foreach (var detail in details)
            detail.SetActive(detail == selectedDetail);
    }
}
